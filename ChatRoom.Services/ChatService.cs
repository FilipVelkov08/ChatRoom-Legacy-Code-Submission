using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Message;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services;

public class ChatService(ApplicationDbContext dbContext) : IChatService
{
    public async Task<(OperationStatus Status, ChatRoomViewModel? Room)> GetChatDetailsAsync(int roomId, string userId)
    {
        var room = await dbContext.ChatRooms
            .Where(room => room.Id == roomId && room.Members.Any(member => member.ChatUserId == userId))
            .Select(room => new ChatRoomViewModel
            {
                Id = room.Id,
                OwnerId = room.OwnerId,
                CurrentUser = room.Members
                    .Where(member => member.ChatUserId == userId)
                    .Select(member => member.ChatUser.UserName)
                    .FirstOrDefault() ?? string.Empty,
                Messages = room.Messages
                    .OrderBy(message => message.Id)
                    .Select(message => new MessageViewModel
                    {
                        Content = message.Content,
                        Owner = message.Owner.UserName ?? string.Empty
                    })
                    .ToList(),
                Members = room.Members
                    .OrderBy(member => member.ChatUser.UserName)
                    .Select(member => member.ChatUser.UserName ?? string.Empty)
                    .ToList()
            })
            .SingleOrDefaultAsync();

        if (room is not null)
        {
            return (OperationStatus.Success, room);
        }

        bool exists = await dbContext.ChatRooms.AnyAsync(room => room.Id == roomId);
        return (exists ? OperationStatus.Forbidden : OperationStatus.NotFound, null);
    }

    public async Task<int> SaveChatRoomAsync(ChatRoomFormModel model, string ownerId)
    {
        var room = new Data.ChatRoom { Name = model.Name, OwnerId = ownerId };
        room.Members.Add(new ChatRoomUser { ChatUserId = ownerId });
        dbContext.ChatRooms.Add(room);

        await dbContext.SaveChangesAsync();
        return room.Id;
    }

    public async Task<(OperationStatus Status, ChatRoomModel? Room)> GetOwnedRoomAsync(int roomId, string userId)
    {
        var room = await dbContext.ChatRooms
            .Where(room => room.Id == roomId)
            .Select(room => new { room.Id, room.Name, room.OwnerId })
            .SingleOrDefaultAsync();

        if (room is null)
        {
            return (OperationStatus.NotFound, null);
        }

        if (room.OwnerId != userId)
        {
            return (OperationStatus.Forbidden, null);
        }

        return (OperationStatus.Success, new ChatRoomModel
        {
            Id = room.Id,
            Name = room.Name
        });
    }

    public async Task<OperationStatus> EditChatRoomAsync(int roomId, ChatRoomFormModel model, string userId)
    {
        var room = await dbContext.ChatRooms.FindAsync(roomId);
        if (room is null)
        {
            return OperationStatus.NotFound;
        }

        if (room.OwnerId != userId)
        {
            return OperationStatus.Forbidden;
        }

        room.Name = model.Name;
        await dbContext.SaveChangesAsync();
        return OperationStatus.Success;
    }

    public async Task<OperationStatus> DeleteChatRoomAsync(int roomId, string userId)
    {
        var (status, _) = await GetOwnedRoomAsync(roomId, userId);
        if (status != OperationStatus.Success)
        {
            return status;
        }

        var room = await dbContext.ChatRooms
            .AsSplitQuery()
            .Include(room => room.Members)
            .Include(room => room.Messages)
            .SingleOrDefaultAsync(room => room.Id == roomId);

        if (room is null)
        {
            return OperationStatus.NotFound;
        }

        dbContext.ChatRooms.Remove(room);
        await dbContext.SaveChangesAsync();
        return OperationStatus.Success;
    }
}

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.Message;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services;

public class MessageService(ApplicationDbContext dbContext) : IMessageService
{
    public async Task<OperationStatus> SaveMessageAsync(int roomId, MessageFormModel model, string userId)
    {
        var room = await dbContext.ChatRooms
            .Where(room => room.Id == roomId)
            .Select(room => new { IsMember = room.Members.Any(member => member.ChatUserId == userId) })
            .SingleOrDefaultAsync();

        if (room is null)
        {
            return OperationStatus.NotFound;
        }

        if (!room.IsMember)
        {
            return OperationStatus.Forbidden;
        }

        dbContext.Messages.Add(new Message
        {
            Content = model.NewMessage,
            ChatRoomId = roomId,
            OwnerId = userId
        });

        await dbContext.SaveChangesAsync();
        return OperationStatus.Success;
    }
}

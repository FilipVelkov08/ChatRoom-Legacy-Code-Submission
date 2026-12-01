using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services;

public class UserService(ApplicationDbContext dbContext, IChatService chatService) : IUserService
{
    public Task<(OperationStatus Status, UserFormModel? Form)> GetUsersToAddAsync(int roomId, string ownerId)
    {
        return GetCandidatesAsync(roomId, ownerId, includeMembers: false);
    }

    public Task<(OperationStatus Status, UserFormModel? Form)> GetUsersToRemoveAsync(int roomId, string ownerId)
    {
        return GetCandidatesAsync(roomId, ownerId, includeMembers: true);
    }

    public async Task<OperationStatus> AddUserToRoomAsync(int roomId, string userId, string ownerId)
    {
        var (status, _) = await chatService.GetOwnedRoomAsync(roomId, ownerId);
        if (status != OperationStatus.Success)
        {
            return status;
        }

        if (!await dbContext.Users.AnyAsync(user => user.Id == userId))
        {
            return OperationStatus.NotFound;
        }

        if (await MembershipExistsAsync(roomId, userId))
        {
            return OperationStatus.AlreadyMember;
        }

        var membership = new ChatRoomUser { ChatRoomId = roomId, ChatUserId = userId };
        dbContext.ChatRoomsUsers.Add(membership);

        try
        {
            await dbContext.SaveChangesAsync();
            return OperationStatus.Success;
        }
        catch (DbUpdateException)
        {
            // The composite key also guards against two requests adding the same member.
            dbContext.Entry(membership).State = EntityState.Detached;
            if (await MembershipExistsAsync(roomId, userId))
            {
                return OperationStatus.AlreadyMember;
            }

            if (!await dbContext.ChatRooms.AnyAsync(room => room.Id == roomId)
                || !await dbContext.Users.AnyAsync(user => user.Id == userId))
            {
                return OperationStatus.NotFound;
            }

            throw;
        }
    }

    public async Task<OperationStatus> RemoveUserFromRoomAsync(int roomId, string userId, string ownerId)
    {
        var (status, _) = await chatService.GetOwnedRoomAsync(roomId, ownerId);
        if (status != OperationStatus.Success)
        {
            return status;
        }

        if (userId == ownerId)
        {
            return OperationStatus.Forbidden;
        }

        var membership = await dbContext.ChatRoomsUsers
            .SingleOrDefaultAsync(member => member.ChatRoomId == roomId && member.ChatUserId == userId);

        if (membership is null)
        {
            return OperationStatus.NotFound;
        }

        dbContext.ChatRoomsUsers.Remove(membership);

        try
        {
            await dbContext.SaveChangesAsync();
            return OperationStatus.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            dbContext.Entry(membership).State = EntityState.Detached;
            return OperationStatus.NotFound;
        }
    }

    private async Task<(OperationStatus Status, UserFormModel? Form)> GetCandidatesAsync(
        int roomId, string ownerId, bool includeMembers)
    {
        var (status, room) = await chatService.GetOwnedRoomAsync(roomId, ownerId);
        if (status != OperationStatus.Success)
        {
            return (status, null);
        }

        var users = await dbContext.Users
            .Where(user => dbContext.ChatRoomsUsers
                .Any(member => member.ChatRoomId == roomId && member.ChatUserId == user.Id) == includeMembers)
            .OrderBy(user => user.UserName)
            .Select(user => new RoomMemberModel(user.Id, user.UserName ?? string.Empty))
            .ToListAsync();

        return (OperationStatus.Success, new UserFormModel
        {
            Id = roomId,
            RoomName = room!.Name,
            OwnerId = ownerId,
            Users = users
        });
    }

    private Task<bool> MembershipExistsAsync(int roomId, string userId)
    {
        return dbContext.ChatRoomsUsers.AnyAsync(member => member.ChatRoomId == roomId && member.ChatUserId == userId);
    }
}

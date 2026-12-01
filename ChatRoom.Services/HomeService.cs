using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Home;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services;

public class HomeService(ApplicationDbContext dbContext) : IHomeService
{
    public async Task<HomeViewModel> GetUserRoomsAsync(string userId)
    {
        var rooms = await dbContext.ChatRooms
            .Where(room => room.Members.Any(member => member.ChatUserId == userId))
            .OrderBy(room => room.Name)
            .ThenBy(room => room.Id)
            .Select(room => new ChatRoomModel
            {
                Id = room.Id,
                Name = room.Name,
                Owner = room.Owner.UserName ?? string.Empty
            })
            .ToListAsync();

        return new HomeViewModel { ChatRooms = rooms };
    }
}

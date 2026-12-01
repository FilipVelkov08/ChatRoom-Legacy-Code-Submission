using ChatRoom.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ChatRoom.Tests.Common;

public class TestDb
{
    private readonly DbContextOptions<ApplicationDbContext> options =
        new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("ChatRoomTests", new InMemoryDatabaseRoot())
            .Options;

    public ChatUser GuestUser { get; private set; } = null!;
    public ChatUser GuestUserTwo { get; private set; } = null!;
    public ChatUser UserMaria { get; private set; } = null!;
    public Data.ChatRoom LondonChatRoom { get; private set; } = null!;
    public Data.ChatRoom UniChatRoom { get; private set; } = null!;

    public ApplicationDbContext CreateDbContext() => new(options);

    public async Task InitializeAsync()
    {
        await using var dbContext = CreateDbContext();
        await dbContext.Database.EnsureCreatedAsync();

        GuestUser = await dbContext.Users.SingleAsync(user => user.UserName == "guest");
        GuestUserTwo = await dbContext.Users.SingleAsync(user => user.UserName == "guest2");
        UserMaria = await dbContext.Users.SingleAsync(user => user.UserName == "maria");
        LondonChatRoom = await dbContext.ChatRooms.SingleAsync(room => room.Id == 1);
        UniChatRoom = await dbContext.ChatRooms.SingleAsync(room => room.Id == 2);
    }
}

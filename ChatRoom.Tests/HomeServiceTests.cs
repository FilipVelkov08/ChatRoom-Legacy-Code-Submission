using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using NUnit.Framework;

namespace ChatRoom.Tests;

[TestFixture]
public class HomeServiceTests : UnitTestsBase
{
    private IHomeService homeService = null!;

    [SetUp]
    public void SetUp()
    {
        homeService = new HomeService(dbContext);
    }

    [Test]
    public async Task Test_GetUserRooms_ReturnsCorrectChatRooms()
    {
        var home = await homeService.GetUserRoomsAsync(testDb.GuestUser.Id);

        Assert.That(home.ChatRooms.Select(room => (room.Id, room.Name, room.Owner)), Is.EquivalentTo(new[]
        {
            (testDb.LondonChatRoom.Id, testDb.LondonChatRoom.Name, "guest"),
            (testDb.UniChatRoom.Id, testDb.UniChatRoom.Name, "guest2")
        }));
    }

    [Test]
    public async Task Test_GetUserRooms_ExcludesRoomsWithoutMembership()
    {
        var home = await homeService.GetUserRoomsAsync(testDb.UserMaria.Id);
        Assert.That(home.ChatRooms, Is.Empty);
    }
}

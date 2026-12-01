using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace ChatRoom.Tests;

[TestFixture]
public class ChatServiceTests : UnitTestsBase
{
    private IChatService chatService = null!;

    [SetUp]
    public void SetUp()
    {
        chatService = new ChatService(dbContext);
    }

    [Test]
    public async Task Test_GetChatDetails_ReturnsCorrectInfo()
    {
        var (status, room) = await chatService.GetChatDetailsAsync(testDb.LondonChatRoom.Id, testDb.GuestUserTwo.Id);

        Assert.That(status, Is.EqualTo(OperationStatus.Success));
        Assert.That(room, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(room!.Id, Is.EqualTo(testDb.LondonChatRoom.Id));
            Assert.That(room.OwnerId, Is.EqualTo(testDb.GuestUser.Id));
            Assert.That(room.CurrentUser, Is.EqualTo(testDb.GuestUserTwo.UserName));
            Assert.That(room.Members, Is.EquivalentTo(new[] { testDb.GuestUser.UserName, testDb.GuestUserTwo.UserName }));
            Assert.That(room.Messages.Select(message => (message.Content, message.Owner)), Is.EqualTo(new[]
            {
                ("Hello Guest Two", "guest"),
                ("Hello Guest!", "guest2")
            }));
        });
    }

    [Test]
    public async Task Test_GetChatDetails_RejectsMissingRoomAndNonMember()
    {
        var missing = await chatService.GetChatDetailsAsync(int.MaxValue, testDb.GuestUser.Id);
        var forbidden = await chatService.GetChatDetailsAsync(testDb.LondonChatRoom.Id, testDb.UserMaria.Id);

        Assert.Multiple(() =>
        {
            Assert.That(missing, Is.EqualTo((OperationStatus.NotFound, (ChatRoomViewModel?)null)));
            Assert.That(forbidden, Is.EqualTo((OperationStatus.Forbidden, (ChatRoomViewModel?)null)));
        });
    }

    [Test]
    public async Task Test_SaveChatRoom_AddsCorrectly()
    {
        int roomId = await chatService.SaveChatRoomAsync(
            new ChatRoomFormModel { Name = "New study room" }, testDb.UserMaria.Id);

        await using var check = testDb.CreateDbContext();
        var room = await check.ChatRooms.Include(room => room.Members).SingleAsync(room => room.Id == roomId);
        Assert.Multiple(() =>
        {
            Assert.That(room.Name, Is.EqualTo("New study room"));
            Assert.That(room.OwnerId, Is.EqualTo(testDb.UserMaria.Id));
            Assert.That(room.Members.Select(member => member.ChatUserId), Is.EqualTo(new[] { testDb.UserMaria.Id }));
        });
    }

    [Test]
    public async Task Test_DeleteChatRoom_RemovesCorrectly()
    {
        int roomId = testDb.LondonChatRoom.Id;
        var status = await chatService.DeleteChatRoomAsync(roomId, testDb.GuestUser.Id);

        await using var check = testDb.CreateDbContext();
        Assert.That(status, Is.EqualTo(OperationStatus.Success));
        Assert.That(await check.ChatRooms.AnyAsync(room => room.Id == roomId), Is.False);
        Assert.That(await check.ChatRoomsUsers.AnyAsync(member => member.ChatRoomId == roomId), Is.False);
        Assert.That(await check.Messages.AnyAsync(message => message.ChatRoomId == roomId), Is.False);
        Assert.That(await check.ChatRooms.AnyAsync(room => room.Id == testDb.UniChatRoom.Id), Is.True);
    }

    [Test]
    public async Task Test_EditChatRoom_ChangesCorrectly()
    {
        var status = await chatService.EditChatRoomAsync(testDb.LondonChatRoom.Id,
            new ChatRoomFormModel { Name = "Renamed study room" }, testDb.GuestUser.Id);

        await using var check = testDb.CreateDbContext();
        var room = await check.ChatRooms.SingleAsync(room => room.Id == testDb.LondonChatRoom.Id);
        Assert.Multiple(() =>
        {
            Assert.That(status, Is.EqualTo(OperationStatus.Success));
            Assert.That(room.Name, Is.EqualTo("Renamed study room"));
            Assert.That(room.OwnerId, Is.EqualTo(testDb.GuestUser.Id));
        });
    }

    [Test]
    public async Task Test_GetOwnedRoom_ReturnsOnlyTheOwnersRoom()
    {
        int roomId = testDb.LondonChatRoom.Id;
        var allowed = await chatService.GetOwnedRoomAsync(roomId, testDb.GuestUser.Id);
        var forbidden = await chatService.GetOwnedRoomAsync(roomId, testDb.GuestUserTwo.Id);
        var missing = await chatService.GetOwnedRoomAsync(int.MaxValue, testDb.GuestUser.Id);

        Assert.Multiple(() =>
        {
            Assert.That(allowed.Status, Is.EqualTo(OperationStatus.Success));
            Assert.That(allowed.Room?.Id, Is.EqualTo(roomId));
            Assert.That(allowed.Room?.Name, Is.EqualTo(testDb.LondonChatRoom.Name));
            Assert.That(forbidden, Is.EqualTo((OperationStatus.Forbidden, (ChatRoomModel?)null)));
            Assert.That(missing, Is.EqualTo((OperationStatus.NotFound, (ChatRoomModel?)null)));
        });
    }

    [TestCase(true, OperationStatus.NotFound)]
    [TestCase(false, OperationStatus.Forbidden)]
    public async Task Test_EditAndDelete_RejectInvalidRequests(bool missingRoom, OperationStatus expectedStatus)
    {
        int roomId = missingRoom ? int.MaxValue : testDb.LondonChatRoom.Id;
        string userId = testDb.GuestUserTwo.Id;
        var editStatus = await chatService.EditChatRoomAsync(roomId,
            new ChatRoomFormModel { Name = "Unexpected change" }, userId);
        var deleteStatus = await chatService.DeleteChatRoomAsync(roomId, userId);

        await using var check = testDb.CreateDbContext();
        var original = await check.ChatRooms.SingleAsync(room => room.Id == testDb.LondonChatRoom.Id);
        Assert.Multiple(() =>
        {
            Assert.That(editStatus, Is.EqualTo(expectedStatus));
            Assert.That(deleteStatus, Is.EqualTo(expectedStatus));
            Assert.That(original.Name, Is.EqualTo(testDb.LondonChatRoom.Name));
        });
    }
}

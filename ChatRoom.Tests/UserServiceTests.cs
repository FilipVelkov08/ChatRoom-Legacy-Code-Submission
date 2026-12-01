using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace ChatRoom.Tests;

[TestFixture]
public class UserServiceTests : UnitTestsBase
{
    private IUserService userService = null!;

    [SetUp]
    public void SetUp()
    {
        userService = new UserService(dbContext, new ChatService(dbContext));
    }

    [Test]
    public async Task Test_GetUsersToAdd_ReturnsCorrectUsers()
    {
        var (status, form) = await userService.GetUsersToAddAsync(testDb.LondonChatRoom.Id, testDb.GuestUser.Id);

        Assert.Multiple(() =>
        {
            Assert.That(status, Is.EqualTo(OperationStatus.Success));
            Assert.That(form?.Id, Is.EqualTo(testDb.LondonChatRoom.Id));
            Assert.That(form?.RoomName, Is.EqualTo(testDb.LondonChatRoom.Name));
            Assert.That(form?.Users, Is.EqualTo(new[] { new RoomMemberModel(testDb.UserMaria.Id, "maria") }));
        });
    }

    [Test]
    public async Task Test_AddUserToRoom_AddsCorrectly()
    {
        int roomId = testDb.LondonChatRoom.Id;
        var status = await userService.AddUserToRoomAsync(roomId, testDb.UserMaria.Id, testDb.GuestUser.Id);

        await using var check = testDb.CreateDbContext();
        Assert.That(status, Is.EqualTo(OperationStatus.Success));
        Assert.That(await check.ChatRoomsUsers.AnyAsync(member =>
            member.ChatRoomId == roomId && member.ChatUserId == testDb.UserMaria.Id), Is.True);
        Assert.That(await check.ChatRoomsUsers.AnyAsync(member =>
            member.ChatRoomId == testDb.UniChatRoom.Id && member.ChatUserId == testDb.UserMaria.Id), Is.False);
    }

    [Test]
    public async Task Test_GetUsersToRemove_ReturnsCorrectUsers()
    {
        var (status, form) = await userService.GetUsersToRemoveAsync(testDb.LondonChatRoom.Id, testDb.GuestUser.Id);

        Assert.Multiple(() =>
        {
            Assert.That(status, Is.EqualTo(OperationStatus.Success));
            Assert.That(form?.OwnerId, Is.EqualTo(testDb.GuestUser.Id));
            Assert.That(form?.Users.Select(user => user.Id),
                Is.EquivalentTo(new[] { testDb.GuestUser.Id, testDb.GuestUserTwo.Id }));
        });
    }

    [Test]
    public async Task Test_RemoveUserFromRoom_RemovesCorrectly()
    {
        int roomId = testDb.LondonChatRoom.Id;
        var status = await userService.RemoveUserFromRoomAsync(roomId, testDb.GuestUserTwo.Id, testDb.GuestUser.Id);

        await using var check = testDb.CreateDbContext();
        Assert.That(status, Is.EqualTo(OperationStatus.Success));
        Assert.That(await check.ChatRoomsUsers.AnyAsync(member =>
            member.ChatRoomId == roomId && member.ChatUserId == testDb.GuestUserTwo.Id), Is.False);
        Assert.That(await check.ChatRoomsUsers.AnyAsync(member =>
            member.ChatRoomId == testDb.UniChatRoom.Id && member.ChatUserId == testDb.GuestUserTwo.Id), Is.True);
        Assert.That(await check.Messages.AnyAsync(message =>
            message.ChatRoomId == roomId && message.OwnerId == testDb.GuestUserTwo.Id), Is.True);
    }

    [Test]
    public async Task Test_AddUserToRoom_RejectsDuplicate()
    {
        int roomId = testDb.LondonChatRoom.Id;
        var status = await userService.AddUserToRoomAsync(roomId, testDb.GuestUserTwo.Id, testDb.GuestUser.Id);

        await using var check = testDb.CreateDbContext();
        Assert.That(status, Is.EqualTo(OperationStatus.AlreadyMember));
        Assert.That(await check.ChatRoomsUsers.CountAsync(member =>
            member.ChatRoomId == roomId && member.ChatUserId == testDb.GuestUserTwo.Id), Is.EqualTo(1));
    }

    [TestCase(true, false, OperationStatus.NotFound)]
    [TestCase(false, true, OperationStatus.NotFound)]
    [TestCase(false, false, OperationStatus.Forbidden)]
    public async Task Test_MembershipChanges_RejectInvalidRequests(bool missingRoom, bool missingUser, OperationStatus expected)
    {
        int roomId = missingRoom ? int.MaxValue : testDb.LondonChatRoom.Id;
        string actingUser = missingRoom || missingUser ? testDb.GuestUser.Id : testDb.GuestUserTwo.Id;
        string addUser = missingUser ? "missing-user" : testDb.UserMaria.Id;
        string removeUser = missingUser ? "missing-user" : testDb.GuestUserTwo.Id;

        var addStatus = await userService.AddUserToRoomAsync(roomId, addUser, actingUser);
        var removeStatus = await userService.RemoveUserFromRoomAsync(roomId, removeUser, actingUser);

        await using var check = testDb.CreateDbContext();
        var members = await check.ChatRoomsUsers.Where(member => member.ChatRoomId == testDb.LondonChatRoom.Id)
            .Select(member => member.ChatUserId).ToListAsync();
        Assert.Multiple(() =>
        {
            Assert.That(addStatus, Is.EqualTo(expected));
            Assert.That(removeStatus, Is.EqualTo(expected));
            Assert.That(members, Is.EquivalentTo(new[] { testDb.GuestUser.Id, testDb.GuestUserTwo.Id }));
        });
    }

    [TestCase(true, OperationStatus.NotFound)]
    [TestCase(false, OperationStatus.Forbidden)]
    public async Task Test_GetMembershipCandidates_RejectsMissingRoomAndNonOwner(bool missingRoom, OperationStatus expected)
    {
        int roomId = missingRoom ? int.MaxValue : testDb.LondonChatRoom.Id;
        var add = await userService.GetUsersToAddAsync(roomId, testDb.GuestUserTwo.Id);
        var remove = await userService.GetUsersToRemoveAsync(roomId, testDb.GuestUserTwo.Id);

        Assert.Multiple(() =>
        {
            Assert.That(add, Is.EqualTo((expected, (UserFormModel?)null)));
            Assert.That(remove, Is.EqualTo((expected, (UserFormModel?)null)));
        });
    }

    [Test]
    public async Task Test_RemoveUserFromRoom_KeepsOwner()
    {
        int roomId = testDb.LondonChatRoom.Id;
        string ownerId = testDb.GuestUser.Id;
        var status = await userService.RemoveUserFromRoomAsync(roomId, ownerId, ownerId);

        Assert.That(status, Is.EqualTo(OperationStatus.Forbidden));
        Assert.That(await dbContext.ChatRoomsUsers.AnyAsync(member =>
            member.ChatRoomId == roomId && member.ChatUserId == ownerId), Is.True);
    }

    [Test]
    public async Task Test_RemoveUserFromRoom_RejectsExistingNonMember()
    {
        var status = await userService.RemoveUserFromRoomAsync(
            testDb.LondonChatRoom.Id, testDb.UserMaria.Id, testDb.GuestUser.Id);

        Assert.That(status, Is.EqualTo(OperationStatus.NotFound));
    }
}

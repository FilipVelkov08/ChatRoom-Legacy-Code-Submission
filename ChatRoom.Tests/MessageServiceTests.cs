using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.Message;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace ChatRoom.Tests;

[TestFixture]
public class MessageServiceTests : UnitTestsBase
{
    private IMessageService messageService = null!;

    [SetUp]
    public void SetUp()
    {
        messageService = new MessageService(dbContext);
    }

    [Test]
    public async Task Test_SaveComment_AddsCorrectly()
    {
        const string content = "See you in London!";
        int roomId = testDb.LondonChatRoom.Id;
        var status = await messageService.SaveMessageAsync(roomId,
            new MessageFormModel { NewMessage = content }, testDb.GuestUserTwo.Id);

        await using var check = testDb.CreateDbContext();
        var message = await check.Messages.SingleAsync(message => message.Content == content);
        Assert.Multiple(() =>
        {
            Assert.That(status, Is.EqualTo(OperationStatus.Success));
            Assert.That(message.OwnerId, Is.EqualTo(testDb.GuestUserTwo.Id));
            Assert.That(message.ChatRoomId, Is.EqualTo(roomId));
        });
    }

    [TestCase(true, OperationStatus.NotFound)]
    [TestCase(false, OperationStatus.Forbidden)]
    public async Task Test_SaveComment_RejectsMissingRoomAndNonMember(bool missingRoom, OperationStatus expectedStatus)
    {
        const string content = "This message should never be saved.";
        int roomId = missingRoom ? int.MaxValue : testDb.LondonChatRoom.Id;
        var status = await messageService.SaveMessageAsync(roomId,
            new MessageFormModel { NewMessage = content }, testDb.UserMaria.Id);

        await using var check = testDb.CreateDbContext();
        Assert.That(status, Is.EqualTo(expectedStatus));
        Assert.That(await check.Messages.AnyAsync(message => message.Content == content), Is.False);
    }
}

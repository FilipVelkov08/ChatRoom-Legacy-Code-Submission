using System;
using System.Threading.Tasks;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.WebApp.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers;

[Authorize]
public class ChatRoomController(IChatService chatService, IUserService userService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var (status, room) = await chatService.GetChatDetailsAsync(id, User.Id());
        return status == OperationStatus.Success ? View(room) : MembershipError(status);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ChatRoomFormModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(ChatRoomFormModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await chatService.SaveChatRoomAsync(model, User.Id());
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var (status, room) = await chatService.GetOwnedRoomAsync(id, User.Id());
        return status == OperationStatus.Success
            ? View(new ChatRoomFormModel { Name = room.Name })
            : MembershipError(status);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ChatRoomFormModel model)
    {
        if (!ModelState.IsValid)
        {
            var (ownerStatus, _) = await chatService.GetOwnedRoomAsync(id, User.Id());
            return ownerStatus == OperationStatus.Success ? View(model) : MembershipError(ownerStatus);
        }

        var status = await chatService.EditChatRoomAsync(id, model, User.Id());
        return status == OperationStatus.Success ? RedirectToAction("Index", "Home") : MembershipError(status);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var (status, room) = await chatService.GetOwnedRoomAsync(id, User.Id());
        return status == OperationStatus.Success ? View(room) : MembershipError(status);
    }

    [HttpPost]
    [ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var status = await chatService.DeleteChatRoomAsync(id, User.Id());
        return status == OperationStatus.Success ? RedirectToAction("Index", "Home") : MembershipError(status);
    }

    [HttpGet]
    public async Task<IActionResult> AddUser(int chatRoomId)
    {
        var (status, form) = await userService.GetUsersToAddAsync(chatRoomId, User.Id());
        return status == OperationStatus.Success ? View(form) : MembershipError(status);
    }

    [HttpPost]
    public async Task<IActionResult> AddUser(int chatRoomId, string userId)
    {
        var status = await userService.AddUserToRoomAsync(chatRoomId, userId, User.Id());
        return status == OperationStatus.Success
            ? RedirectToAction(nameof(Details), new { id = chatRoomId })
            : MembershipError(status);
    }

    [HttpGet]
    public async Task<IActionResult> RemoveUser(int chatRoomId)
    {
        var (status, form) = await userService.GetUsersToRemoveAsync(chatRoomId, User.Id());
        return status == OperationStatus.Success ? View(form) : MembershipError(status);
    }

    [HttpPost]
    public async Task<IActionResult> RemoveUser(int chatRoomId, string userId)
    {
        var status = await userService.RemoveUserFromRoomAsync(chatRoomId, userId, User.Id());
        return status == OperationStatus.Success
            ? RedirectToAction(nameof(Details), new { id = chatRoomId })
            : MembershipError(status);
    }

    private IActionResult MembershipError(OperationStatus status)
    {
        return status switch
        {
            OperationStatus.NotFound => NotFound(),
            OperationStatus.Forbidden => Unauthorized(),
            OperationStatus.AlreadyMember => Conflict("This user is already a room member."),
            _ => throw new ArgumentOutOfRangeException(nameof(status))
        };
    }
}

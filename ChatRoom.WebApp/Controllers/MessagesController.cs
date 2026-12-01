using System.Linq;
using System.Threading.Tasks;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.Message;
using ChatRoom.WebApp.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers;

[Authorize]
public class MessagesController(IMessageService messageService) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Create(int chatRoomId, MessageFormModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values.SelectMany(entry => entry.Errors)
                .First().ErrorMessage;
            return RedirectToAction("Details", "ChatRoom", new { id = chatRoomId });
        }

        var status = await messageService.SaveMessageAsync(chatRoomId, model, User.Id());
        return status switch
        {
            OperationStatus.Success => RedirectToAction("Details", "ChatRoom", new { id = chatRoomId }),
            OperationStatus.NotFound => NotFound(),
            _ => Unauthorized()
        };
    }
}

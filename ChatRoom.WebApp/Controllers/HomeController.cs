using System.Threading.Tasks;
using ChatRoom.Services.Contracts;
using ChatRoom.WebApp.Claims;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers;

public class HomeController(IHomeService homeService) : Controller
{
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return View();
        }

        return View(await homeService.GetUserRoomsAsync(User.Id()));
    }

    public IActionResult Error401() => View();

    public IActionResult Error404() => View();
}

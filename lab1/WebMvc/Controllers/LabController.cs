using Microsoft.AspNetCore.Mvc;

namespace WebMvc.Controllers;

public class LabController : Controller
{
    [Route("info")]
    public IActionResult Info()
    {
        ViewBag.Number = 1;
        ViewBag.Topic = "Основи ASP.NET Core";
        ViewBag.Goal = "Ознайомлення з базовими принципами";
        ViewBag.Performer = "Андрій ІГНАТЮК";

        return View();
    }
}

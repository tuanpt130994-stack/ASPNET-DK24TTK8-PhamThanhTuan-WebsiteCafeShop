using Microsoft.AspNetCore.Mvc;

namespace CafeShop.Controllers;

public class LoiController : Controller
{
    [Route("loi/{ma:int}")]
    [AcceptVerbs("GET", "POST")]
    [IgnoreAntiforgeryToken]
    public IActionResult Index(int ma)
    {
        Response.StatusCode = ma is >= 400 and <= 599 ? ma : 404;
        return View(Response.StatusCode);
    }
}

using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverter.API.Controllers;

[ApiController]
[Route("/")]
public class HomeController : ControllerBase
{
    /// <summary>
    /// Root endpoint - redirects to Swagger UI
    /// </summary>
    [HttpGet]
    public IActionResult Get()
    {
        return Redirect("/swagger");
    }
}

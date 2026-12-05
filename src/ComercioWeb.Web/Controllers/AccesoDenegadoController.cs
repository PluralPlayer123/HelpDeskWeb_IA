using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComercioWeb.Web.Controllers;

[AllowAnonymous]
public sealed class AccesoDenegadoController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }
}

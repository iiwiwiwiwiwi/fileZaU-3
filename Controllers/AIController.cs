using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace eGradjaninFBiH.Controllers;
[Authorize(Roles="Citizen")]
public class AIController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();
}

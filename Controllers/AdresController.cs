using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OgrenciDersYonetim.Filters;
using OgrenciDersYonetim.Services;

namespace OgrenciDersYonetim.Controllers;

[Authorize]
[SessionAuthorize]
public class AdresController : Controller
{
    private readonly AdresJsonService _adresJsonService;

    public AdresController(AdresJsonService adresJsonService)
    {
        _adresJsonService = adresJsonService;
    }

    [HttpGet]
    public IActionResult Iller()
    {
        return Json(_adresJsonService.GetIller().Select(x => new { value = x, text = x }));
    }

    [HttpGet]
    public IActionResult Ilceler(string il)
    {
        return Json(_adresJsonService.GetIlceler(il).Select(x => new { value = x, text = x }));
    }
}

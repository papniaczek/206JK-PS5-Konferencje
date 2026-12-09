using Konferencje.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Konferencje.MVC.Controllers;

public class SpeakersController : Controller
{
    private readonly ISpeakerService _speakerService;

    public SpeakersController(ISpeakerService speakerService)
    {
        _speakerService = speakerService;
    }

    public async Task<IActionResult> Index(string? query)
    {
        ViewBag.Query = query;
        var speakers = await _speakerService.SearchAsync(query);
        return View(speakers);
    }
}
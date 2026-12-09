using Konferencje.Application.Interfaces;
using Konferencje.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Konferencje.MVC.Controllers;

public class EventsController : Controller
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var events = await _eventService.GetAllAsync();
        return View(events);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Name,Description,StartDate,EndDate,Location,MaxParticipants,Type,Mode")] Event newEvent)
    {
        if (newEvent.StartDate != default
            && newEvent.EndDate != default
            && newEvent.EndDate <= newEvent.StartDate)
        {
            ModelState.AddModelError(
                nameof(newEvent.EndDate),
                "Data zakończenia musi być późniejsza niż data rozpoczęcia.");
        }

        if (!ModelState.IsValid)
        {
            return View(newEvent);
        }

        await _eventService.CreateAsync(newEvent);
        TempData["SuccessMessage"] = "Wydarzenie zostało pomyślnie dodane.";

        return RedirectToAction(nameof(Index));
    }
}

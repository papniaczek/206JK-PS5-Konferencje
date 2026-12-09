using Konferencje.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Konferencje.MVC.Controllers;

public class AgendaController : Controller
{
    private readonly IAgendaService _agendaService;

    public AgendaController(IAgendaService agendaService)
    {
        _agendaService = agendaService;
    }

    public async Task<IActionResult> Index(int eventId = 1)
    {
        ViewBag.EventId = eventId;
        var sessions = await _agendaService.GetByEventIdAsync(eventId);
        return View(sessions);
    }
}
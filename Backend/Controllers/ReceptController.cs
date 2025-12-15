using DTO.Models;
using Microsoft.AspNetCore.Mvc;
using BLL.Services;
using DAL.Mappers;

namespace MVC.Controllers;

public class ReceptController : Controller
{
    private readonly ReceptService _service;

    public ReceptController(ReceptService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? cpr)
    {
        if (string.IsNullOrWhiteSpace(cpr))
        {
            return View(new List<ReceptDto>());
        }
        var recepter = await _service.GetRecepterByCpr(cpr);
        ViewBag.Cpr = cpr;

        return View(recepter);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var recept = await _service.GetRecept(id);
        if (recept == null)
        {
            return NotFound();
        }
        return View(recept);
    }

    [HttpGet]
    public async Task<IActionResult> Assigned(int apotekId = 1)
    {
        var recepter = await _service.GetRecepterForApotek(apotekId);
        var DtoRecepter = recepter.Select(r => ReceptMapper.map(r)).ToList();
        ViewBag.ApotekId = apotekId;
        return View(DtoRecepter);
    }

    [HttpPost]
    public async Task<IActionResult> Deliver(int ordinationId)
    {
        var recept = await _service.GetReceptByOrdinationId(ordinationId);

        if (recept == null)
        {
            return NotFound();
        }

        var ord = recept.Ordinationer.First(o => o.Id == ordinationId);

        if (ord.ForetagneUdleveringer >= ord.AntalUdleveringer)
        {
            TempData["Error"] = "Der kan ikke foretages flere udleveringer på denne ordination.";
        }
        else
        {
            ord.ForetagneUdleveringer++;

            if(recept.Ordinationer.All(o => o.ForetagneUdleveringer >= o.AntalUdleveringer))
            {
                recept.Lukket = true;
            }


            await _service.UpdateOrdination(ord);
            
            TempData["Message"] = "Udlevering registreret.";
        }

        return RedirectToAction("Details", new { id = recept.Id });
    }
}

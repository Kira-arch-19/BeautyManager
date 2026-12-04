using BeautyManager.Application.DTOs.Services;
using BeautyManager.Application.Interfaces;
using BeautyManager.Application.Security;
using BeautyManager.Domain.Exceptions;
using BeautyManager.Web.ViewModels.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeautyManager.Web.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Operator)]
[AutoValidateAntiforgeryToken]
public class ServicesController : Controller
{
    private readonly IServiceService _serviceService;

    public ServicesController(
        IServiceService serviceService)
    {
        _serviceService = serviceService;
    }

    // ELENCO TRATTAMENTI

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        string filter = "active",
        int page = 1)
    {
        filter = filter is "active" or "inactive" or "all"
            ? filter
            : "active";

        bool? isActive = filter switch
        {
            "active" => true,
            "inactive" => false,
            _ => null
        };

        var services =
            await _serviceService.GetAllAsync(
                search,
                isActive,
                page,
                12);

        return View(new ServiceIndexViewModel
        {
            Search = search,
            Filter = filter,
            Services = services
        });
    }

    // CREAZIONE

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ServiceFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        ServiceFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _serviceService.CreateAsync(
                MapToDto(model));

            TempData["SuccessMessage"] =
                "Trattamento creato correttamente.";

            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(
                string.Empty, ex.Message);

            return View(model);
        }
    }

    // MODIFICA

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var service =
            await _serviceService.GetByIdAsync(id);

        if (service is null)
            return NotFound();

        return View(new ServiceFormViewModel
        {
            Id = service.Id,
            Name = service.Name,
            Description = service.Description,
            DurationMinutes = service.DurationMinutes,
            Price = service.Price,
            Color = service.Color
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(
        Guid id,
        ServiceFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var updated =
                await _serviceService.UpdateAsync(
                    id,
                    MapToDto(model));

            if (!updated)
                return NotFound();

            TempData["SuccessMessage"] =
                "Trattamento aggiornato correttamente.";

            return RedirectToAction(
                nameof(Index),
                new { filter = "all" });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(
                string.Empty, ex.Message);

            return View(model);
        }
    }

    // DISATTIVAZIONE

    [HttpPost]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        var result =
            await _serviceService.DeactivateAsync(id);

        if (!result)
            return NotFound();

        TempData["SuccessMessage"] =
            "Trattamento disattivato correttamente.";

        return RedirectToAction(
            nameof(Index),
            new { filter = "all" });
    }

    // RIATTIVAZIONE

    [HttpPost]
    public async Task<IActionResult> Activate(Guid id)
    {
        var result =
            await _serviceService.ActivateAsync(id);

        if (!result)
            return NotFound();

        TempData["SuccessMessage"] =
            "Trattamento riattivato correttamente.";

        return RedirectToAction(nameof(Index));
    }

    // ELIMINAZIONE DEFINITIVA

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var deleted =
                await _serviceService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            TempData["SuccessMessage"] =
                "Trattamento eliminato definitivamente.";
        }
        catch (DomainException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] =
                "Impossibile eliminare il trattamento. " +
                "Potrebbero essere presenti dati associati.";
        }

        return RedirectToAction(
            nameof(Index),
            new { filter = "all" });
    }

    // MAPPING

    private static SaveServiceDto MapToDto(
        ServiceFormViewModel model)
    {
        return new SaveServiceDto(
            model.Name,
            model.Description,
            model.DurationMinutes,
            model.Price,
            model.Color);
    }
}
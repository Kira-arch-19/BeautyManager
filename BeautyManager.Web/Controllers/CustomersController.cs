using BeautyManager.Application.DTOs.Customers;
using BeautyManager.Application.Interfaces;
using BeautyManager.Application.Security;
using BeautyManager.Domain.Exceptions;
using BeautyManager.Web.ViewModels.Customers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeautyManager.Web.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Operator)]
[AutoValidateAntiforgeryToken]
public class CustomersController : Controller
{
    private readonly ICustomerService _customerService;

    public CustomersController(
        ICustomerService customerService)
    {
        _customerService = customerService;
    }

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

        var customers =
            await _customerService.GetAllAsync(
                search,
                isActive,
                page,
                20);

        return View(new CustomerIndexViewModel
        {
            Search = search,
            Filter = filter,
            Customers = customers
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var customer =
            await _customerService.GetByIdAsync(id);

        if (customer is null)
            return NotFound();

        var appointments =
            await _customerService.GetAppointmentsAsync(id);

        return View(new CustomerDetailsViewModel
        {
            Customer = customer,
            Appointments = appointments
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CustomerFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CustomerFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var id =
                await _customerService.CreateAsync(
                    MapToDto(model));

            TempData["SuccessMessage"] =
                "Cliente registrato correttamente.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(
                string.Empty, ex.Message);

            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var customer =
            await _customerService.GetByIdAsync(id);

        if (customer is null)
            return NotFound();

        return View(new CustomerFormViewModel
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            PhoneNumber = customer.PhoneNumber,
            Email = customer.Email,
            Notes = customer.Notes,
            WhatsAppOptIn = customer.WhatsAppOptIn
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(
        Guid id,
        CustomerFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var updated =
                await _customerService.UpdateAsync(
                    id,
                    MapToDto(model));

            if (!updated)
                return NotFound();

            TempData["SuccessMessage"] =
                "Cliente aggiornato correttamente.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(
                string.Empty, ex.Message);

            return View(model);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        var result =
            await _customerService.DeactivateAsync(id);

        if (!result)
            return NotFound();

        TempData["SuccessMessage"] =
            "Cliente disattivato correttamente.";

        return RedirectToAction(
            nameof(Details),
            new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Activate(Guid id)
    {
        var result =
            await _customerService.ActivateAsync(id);

        if (!result)
            return NotFound();

        TempData["SuccessMessage"] =
            "Cliente riattivato correttamente.";

        return RedirectToAction(
            nameof(Details),
            new { id });
    }

    private static SaveCustomerDto MapToDto(
        CustomerFormViewModel model)
    {
        return new SaveCustomerDto(
            model.FirstName,
            model.LastName,
            model.PhoneNumber,
            model.Email,
            model.Notes,
            model.WhatsAppOptIn);
    }

    [HttpPost]
[Authorize(Roles = AppRoles.Admin)]
public async Task<IActionResult> Delete(Guid id)
{
    try
    {
        var deleted =
            await _customerService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        TempData["SuccessMessage"] =
            "Cliente eliminato definitivamente.";

        return RedirectToAction(nameof(Index));
    }
    catch (DomainException ex)
    {
        TempData["ErrorMessage"] = ex.Message;

        return RedirectToAction(
            nameof(Details),
            new { id });
    }
    catch (DbUpdateException)
    {
        TempData["ErrorMessage"] =
            "Impossibile eliminare il cliente. " +
            "Potrebbero essere presenti dati associati.";

        return RedirectToAction(
            nameof(Details),
            new { id });
    }
}
}
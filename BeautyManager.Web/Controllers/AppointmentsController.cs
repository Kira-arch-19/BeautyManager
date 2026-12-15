using BeautyManager.Application.DTOs.Appointments;
using BeautyManager.Application.Interfaces;
using BeautyManager.Application.Security;
using BeautyManager.Domain.Enums;
using BeautyManager.Domain.Exceptions;
using BeautyManager.Web.ViewModels.Appointments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BeautyManager.Web.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Operator)]
[AutoValidateAntiforgeryToken]
public class AppointmentsController : Controller
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(
        IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    // ========================================
    // ELENCO APPUNTAMENTI
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Index(
        DateTime? from,
        DateTime? to,
        AppointmentStatus? status,
        Guid? customerId,
        int page = 1)
    {
        if (!ModelState.IsValid)
            return BadRequest("Filtri non validi.");

        var options =
            await _appointmentService.GetOptionsAsync();

        if (from.HasValue &&
            to.HasValue &&
            to.Value.Date < from.Value.Date)
        {
            TempData["ErrorMessage"] =
                "L'intervallo di date non è valido.";

            return RedirectToAction(nameof(Index));
        }

        if (to.HasValue &&
            to.Value.Date == DateTime.MaxValue.Date)
        {
            return BadRequest("Data finale non valida.");
        }

        var localFrom = from?.Date;
        var localTo = to?.Date.AddDays(1);

        var appointments =
            await _appointmentService.GetAllAsync(
                localFrom,
                localTo,
                status,
                customerId,
                page,
                20);

        return View(new AppointmentIndexViewModel
        {
            From = from,
            To = to,
            Status = status,
            CustomerId = customerId,
            Customers = options.Customers,
            TimeZoneId = options.TimeZoneId,
            Appointments = appointments
        });
    }

    // ========================================
    // DETTAGLI
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var appointment =
            await _appointmentService.GetByIdAsync(id);

        if (appointment is null)
            return NotFound();

        var options =
            await _appointmentService.GetOptionsAsync();

        ViewData["TimeZoneId"] = options.TimeZoneId;

        return View(appointment);
    }

    // ========================================
    // CREATE GET
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Create(
        Guid? customerId,
        DateTime? date,
        TimeOnly? time)
    {
        var options =
            await _appointmentService.GetOptionsAsync();

        var timeZone =
            TimeZoneInfo.FindSystemTimeZoneById(
                options.TimeZoneId);

        var now = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.UtcNow,
            timeZone);

        return View(new AppointmentCreateViewModel
        {
            CustomerId = customerId,
            Date = date?.Date ?? now.Date,
            StartTime = time ?? options.OpeningTime,
            ReminderEnabled = true,
            Options = options,

            Services = new List<AppointmentServiceItemViewModel>
            {
                new()
            }
        });
    }

    // ========================================
    // CREATE POST
    // ========================================

    [HttpPost]
    public async Task<IActionResult> Create(
        AppointmentCreateViewModel model,
        bool createAnother = false)
    {
        if (model.Services.Count == 0)
        {
            ModelState.AddModelError(
                nameof(model.Services),
                "Seleziona almeno un trattamento.");
        }

        if (!ModelState.IsValid)
        {
            model.Options =
                await _appointmentService.GetOptionsAsync();

            return View(model);
        }

        try
        {
            var localStart =
                model.Date!.Value.Date.Add(
                    model.StartTime!.Value.ToTimeSpan());

            var services = model.Services
                .Select(x => new SaveAppointmentServiceItemDto(
                    x.ServiceId!.Value,
                    x.DurationMinutes,
                    x.Price))
                .ToList();

           var dto = new CreateAppointmentDto(
    model.CustomerId!.Value,
    localStart,
    services,
    model.Notes,
    model.ReminderEnabled);
            var id =
                await _appointmentService.CreateAsync(dto);

            TempData["SuccessMessage"] =
                "Appuntamento registrato correttamente.";

            if (createAnother)
            {
                return RedirectToAction(
                    nameof(Create),
                    new
                    {
                        date = model.Date,
                        time = model.StartTime
                    });
            }

            return RedirectToAction(
                nameof(Details),
                new { id });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(
                string.Empty,
                ex.Message);

            model.Options =
                await _appointmentService.GetOptionsAsync();

            return View(model);
        }
    }

    // ========================================
    // EDIT GET
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var appointment =
            await _appointmentService.GetByIdAsync(id);

        if (appointment is null)
            return NotFound();

        if (!appointment.IsEditable)
        {
            TempData["ErrorMessage"] =
                "L'appuntamento non è più modificabile.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }

        var options =
            await _appointmentService.GetOptionsAsync();

        var timeZone =
            TimeZoneInfo.FindSystemTimeZoneById(
                options.TimeZoneId);

        var localStart =
            TimeZoneInfo.ConvertTimeFromUtc(
                appointment.StartAt,
                timeZone);

        var services = appointment.ServiceItems
            .OrderBy(x => x.SortOrder)
            .Select(x => new AppointmentServiceItemViewModel
            {
                ItemId = x.Id,
                ServiceId = x.ServiceId,
                DurationMinutes = x.DurationMinutes,
                Price = x.Price
            })
            .ToList();

    
        return View(new AppointmentEditViewModel
        {
            Id = appointment.Id,
            CustomerName = appointment.CustomerName,
            ServiceName = appointment.ServiceName,
            ServiceColor = appointment.ServiceColor,
            DurationMinutes = appointment.DurationMinutes,

            CustomerWhatsAppOptIn =
                appointment.CustomerWhatsAppOptIn,

            Date = localStart.Date,
            StartTime = TimeOnly.FromDateTime(localStart),
            Price = appointment.Price,
            Notes = appointment.Notes,
            ReminderEnabled = appointment.ReminderEnabled,
            Options = options,
            Services = services
        });
    }

    // ========================================
    // EDIT POST
    // ========================================

    [HttpPost]
    public async Task<IActionResult> Edit(
        Guid id,
        AppointmentEditViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        var appointment =
            await _appointmentService.GetByIdAsync(id);

        if (appointment is null)
            return NotFound();

        if (!appointment.IsEditable)
        {
            TempData["ErrorMessage"] =
                "L'appuntamento non è più modificabile.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }

        PopulateEditModel(model, appointment);

        model.Options =
            await _appointmentService.GetOptionsAsync();

        if (model.Services.Count == 0)
        {
            ModelState.AddModelError(
                nameof(model.Services),
                "Seleziona almeno un trattamento.");
        }

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var localStart =
                model.Date!.Value.Date.Add(
                    model.StartTime!.Value.ToTimeSpan());

            var services = model.Services
                .Select(x => new SaveAppointmentServiceItemDto(
                    x.ServiceId!.Value,
                    x.DurationMinutes,
                    x.Price,
                    x.ItemId))
                .ToList();

            var dto = new UpdateAppointmentDto(
    localStart,
    model.Notes,
    model.ReminderEnabled,
    services);

            var updated =
                await _appointmentService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound();

            TempData["SuccessMessage"] =
                "Appuntamento aggiornato correttamente.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(
                string.Empty,
                ex.Message);

            return View(model);
        }
    }

    // ========================================
    // MODIFICA MANUALE DELLO STATO
    // ========================================

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> ChangeStatus(
        AppointmentChangeStatusViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] =
                "Lo stato o la motivazione non sono validi.";

            return RedirectToAction(
                nameof(Details),
                new { id = model.Id });
        }

        return await ExecuteActionAsync(
            model.Id,
            () => _appointmentService.ChangeStatusAsync(
                model.Id,
                model.Status!.Value,
                model.CancellationReason),
            "Stato appuntamento aggiornato correttamente.");
    }

    // ========================================
    // CONFERMA
    // ========================================

    [HttpPost]
    public async Task<IActionResult> Confirm(Guid id)
    {
        return await ExecuteActionAsync(
            id,
            () => _appointmentService.ConfirmAsync(id),
            "Appuntamento confermato.");
    }

    // ========================================
    // COMPLETAMENTO
    // ========================================

    [HttpPost]
    public async Task<IActionResult> Complete(Guid id)
    {
        return await ExecuteActionAsync(
            id,
            () => _appointmentService.CompleteAsync(id),
            "Appuntamento completato.");
    }

    // ========================================
    // ANNULLAMENTO
    // ========================================

    [HttpPost]
    public async Task<IActionResult> Cancel(
        AppointmentCancelViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] =
                "La motivazione inserita non è valida.";

            return RedirectToAction(
                nameof(Details),
                new { id = model.Id });
        }

        return await ExecuteActionAsync(
            model.Id,
            () => _appointmentService.CancelAsync(
                model.Id,
                model.Reason),
            "Appuntamento annullato.");
    }

    // ========================================
    // CLIENTE NON PRESENTATO
    // ========================================

    [HttpPost]
    public async Task<IActionResult> NoShow(Guid id)
    {
        return await ExecuteActionAsync(
            id,
            () => _appointmentService.MarkAsNoShowAsync(id),
            "Cliente registrato come non presentato.");
    }

    // ========================================
    // METODI PRIVATI
    // ========================================

    private async Task<IActionResult> ExecuteActionAsync(
        Guid id,
        Func<Task<bool>> action,
        string successMessage)
    {
        try
        {
            var result = await action();

            if (!result)
                return NotFound();

            TempData["SuccessMessage"] =
                successMessage;
        }
        catch (DomainException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(
            nameof(Details),
            new { id });
    }

    private static void PopulateEditModel(
        AppointmentEditViewModel model,
        AppointmentDto appointment)
    {
        model.CustomerName =
            appointment.CustomerName;

        model.ServiceName =
            appointment.ServiceName;

        model.ServiceColor =
            appointment.ServiceColor;

        model.DurationMinutes =
            appointment.DurationMinutes;

        model.CustomerWhatsAppOptIn =
            appointment.CustomerWhatsAppOptIn;

        model.Price = appointment.Price;
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (!ModelState.IsValid || id == Guid.Empty)
            return BadRequest();

        try
        {
            var deleted = await _appointmentService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            TempData["SuccessMessage"] =
                "Appuntamento eliminato correttamente.";

            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            TempData["ErrorMessage"] = ex.Message;

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
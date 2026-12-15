using BeautyManager.Application.Interfaces;
using BeautyManager.Application.Security;
using BeautyManager.Domain.Enums;
using BeautyManager.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BeautyManager.Web.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Operator)]
[AutoValidateAntiforgeryToken]
public class CalendarController : Controller
{
    private readonly IAppointmentService _appointmentService;

    public CalendarController(
        IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index()
    {
        var options =
            await _appointmentService.GetOptionsAsync();

        return View(options);
    }

    [HttpGet]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Events(
        DateTimeOffset start,
        DateTimeOffset end,
        Guid? customerId,
        Guid? serviceId,
        AppointmentStatus? status)
    {
        if (!ModelState.IsValid ||
            start == default ||
            end == default ||
            end <= start ||
            end - start > TimeSpan.FromDays(62))
        {
            return BadRequest(new
            {
                message = "Intervallo non valido."
            });
        }

        if (status.HasValue &&
            !Enum.IsDefined(status.Value))
        {
            return BadRequest(new
            {
                message = "Stato non valido."
            });
        }

        try
        {
            var options =
                await _appointmentService.GetOptionsAsync();

            var timeZone =
                TimeZoneInfo.FindSystemTimeZoneById(
                    options.TimeZoneId);

            var localFrom =
                TimeZoneInfo.ConvertTime(
                    start, timeZone).DateTime;

            var localTo =
                TimeZoneInfo.ConvertTime(
                    end, timeZone).DateTime;

            var events = new List<object>();

            const int pageSize = 100;
            var page = 1;

            while (true)
            {
                var result =
                    await _appointmentService.GetAllAsync(
                        localFrom,
                        localTo,
                        status,
                        customerId,
                        page,
                        pageSize);

                foreach (var appointment in result.Items)
                {
                    if (serviceId.HasValue &&
                        !appointment.ServiceItems.Any(
                            x => x.ServiceId == serviceId.Value))
                    {
                        continue;
                    }

                    events.Add(new
                    {
                        id = appointment.Id.ToString(),

                        title =
                            $"{appointment.CustomerName} - {appointment.ServiceName}",

                        start = appointment.StartAt,
                        end = appointment.EndAt,

                        allDay = false,

                        editable = appointment.IsEditable,

                        durationEditable = false,

                        backgroundColor =
                            appointment.ServiceColor,

                        borderColor =
                            appointment.ServiceColor,

                        url = Url.Action(
                            "Details",
                            "Appointments",
                            new { id = appointment.Id }),

                        extendedProps = new
                        {
                            status =
                                appointment.Status.ToString(),

                            customerName =
                                appointment.CustomerName,

                            serviceName =
                                appointment.ServiceName,

                            price =
                                appointment.Price,

                            duration =
                                appointment.DurationMinutes
                        }
                    });
                }

                if (!result.HasNextPage)
                    break;

                page++;
            }

            return Json(events);
        }
        catch (DomainException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reschedule(
        Guid id,
        DateTimeOffset start)
    {
        if (!ModelState.IsValid ||
            id == Guid.Empty ||
            start == default)
        {
            return BadRequest(new
            {
                message = "Dati non validi."
            });
        }

        try
        {
            var appointment =
                await _appointmentService.GetByIdAsync(id);

            if (appointment is null)
                return NotFound();

            if (!appointment.IsEditable)
            {
                return Conflict(new
                {
                    message =
                        "L'appuntamento non e modificabile."
                });
            }

            var options =
                await _appointmentService.GetOptionsAsync();

            var timeZone =
                TimeZoneInfo.FindSystemTimeZoneById(
                    options.TimeZoneId);

            var localStart =
                TimeZoneInfo.ConvertTime(
                    start, timeZone).DateTime;

            var success =
                await _appointmentService.RescheduleAsync(
                    id,
                    localStart);

            if (!success)
                return NotFound();

            return Ok(new
            {
                success = true,
                message =
                    "Appuntamento spostato correttamente."
            });
        }
        catch (DomainException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}
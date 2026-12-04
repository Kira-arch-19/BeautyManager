using BeautyManager.Application.DTOs;
using BeautyManager.Application.DTOs.Appointments;
using BeautyManager.Domain.Enums;

namespace BeautyManager.Web.ViewModels.Appointments;

public class AppointmentIndexViewModel
{
    public DateTime? From { get; set; }

    public DateTime? To { get; set; }

    public AppointmentStatus? Status { get; set; }

    public Guid? CustomerId { get; set; }

    public string TimeZoneId { get; set; } = "Europe/Rome";

    public IReadOnlyList<CustomerOptionDto> Customers
        { get; set; } = Array.Empty<CustomerOptionDto>();

    public PagedResult<AppointmentDto> Appointments
        { get; set; } = null!;
}
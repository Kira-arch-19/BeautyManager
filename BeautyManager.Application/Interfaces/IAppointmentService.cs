using BeautyManager.Application.DTOs;
using BeautyManager.Application.DTOs.Appointments;
using BeautyManager.Domain.Enums;

namespace BeautyManager.Application.Interfaces;

public interface IAppointmentService
{
    Task<PagedResult<AppointmentDto>> GetAllAsync(
        DateTime? localFrom,
        DateTime? localTo,
        AppointmentStatus? status,
        Guid? customerId,
        int page = 1,
        int pageSize = 20);

    Task<AppointmentDto?> GetByIdAsync(Guid id);

    Task<AppointmentOptionsDto> GetOptionsAsync();

    Task<Guid> CreateAsync(
        CreateAppointmentDto dto);

    Task<bool> UpdateAsync(
        Guid id,
        UpdateAppointmentDto dto);

    Task<bool> RescheduleAsync(
        Guid id,
        DateTime localStartAt);

    Task<bool> ConfirmAsync(Guid id);

    Task<bool> CompleteAsync(Guid id);

    Task<bool> CancelAsync(
        Guid id,
        string? reason);

    Task<bool> MarkAsNoShowAsync(Guid id);
    Task<bool> ChangeStatusAsync(
    Guid id,
    AppointmentStatus status,
    string? cancellationReason = null);

    Task<bool> DeleteAsync(Guid id);
}
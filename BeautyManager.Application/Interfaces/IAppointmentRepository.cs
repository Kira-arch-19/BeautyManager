using BeautyManager.Application.DTOs;
using BeautyManager.Domain.Entities;
using BeautyManager.Domain.Enums;

namespace BeautyManager.Application.Interfaces;

public interface IAppointmentRepository
{
    Task<PagedResult<Appointment>> GetAllAsync(
        DateTime? fromUtc,
        DateTime? toUtc,
        AppointmentStatus? status,
        Guid? customerId,
        int page,
        int pageSize);

    Task<Appointment?> GetByIdAsync(Guid id);

    Task<Customer?> GetCustomerAsync(Guid id);

    Task<Service?> GetServiceAsync(Guid id);

    Task<IReadOnlyList<Customer>>
        GetActiveCustomersAsync();

    Task<IReadOnlyList<Service>>
        GetActiveServicesAsync();

    Task<BusinessSettings?> GetBusinessSettingsAsync();

    Task<bool> HasOverlapAsync(
        DateTime startAt,
        DateTime endAt,
        Guid? excludedAppointmentId = null);

    Task AddAsync(Appointment appointment);

    Task SaveChangesAsync();
    Task<IReadOnlyList<Service>> GetServicesAsync(
    IEnumerable<Guid> serviceIds);

    Task RemoveAsync(Appointment appointment);
}
using BeautyManager.Application.DTOs;
using BeautyManager.Application.DTOs.Customers;

namespace BeautyManager.Application.Interfaces;

public interface ICustomerService
{
    Task<PagedResult<CustomerDto>> GetAllAsync(
        string? search,
        bool? isActive,
        int page = 1,
        int pageSize = 20);

    Task<CustomerDto?> GetByIdAsync(Guid id);

    Task<Guid> CreateAsync(SaveCustomerDto dto);

    Task<bool> UpdateAsync(
        Guid id,
        SaveCustomerDto dto);

    Task<bool> ActivateAsync(Guid id);

    Task<bool> DeactivateAsync(Guid id);

    Task<IReadOnlyList<CustomerAppointmentDto>>
        GetAppointmentsAsync(Guid customerId);
    Task<bool> DeleteAsync(Guid id);
}
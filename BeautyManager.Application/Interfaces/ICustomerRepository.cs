using BeautyManager.Application.DTOs;
using BeautyManager.Application.DTOs.Customers;
using BeautyManager.Domain.Entities;

namespace BeautyManager.Application.Interfaces;

public interface ICustomerRepository
{
    Task<PagedResult<Customer>> GetAllAsync(
        string? search,
        bool? isActive,
        int page,
        int pageSize);

    Task<Customer?> GetByIdAsync(Guid id);

    Task AddAsync(Customer customer);

    Task SaveChangesAsync();

    Task<IReadOnlyList<CustomerAppointmentDto>>
        GetAppointmentsAsync(Guid customerId);

    Task<bool> HasAppointmentsAsync(Guid customerId);

    void Remove(Customer customer);
}
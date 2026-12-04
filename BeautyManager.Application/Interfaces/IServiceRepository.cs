using BeautyManager.Application.DTOs;
using BeautyManager.Domain.Entities;

namespace BeautyManager.Application.Interfaces;

public interface IServiceRepository
{
    Task<PagedResult<Service>> GetAllAsync(
        string? search,
        bool? isActive,
        int page,
        int pageSize);

    Task<Service?> GetByIdAsync(Guid id);

    Task AddAsync(Service service);

    Task<bool> HasAppointmentsAsync(Guid serviceId);

    void Remove(Service service);

    Task SaveChangesAsync();
}
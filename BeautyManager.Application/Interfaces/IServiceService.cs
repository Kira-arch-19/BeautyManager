using BeautyManager.Application.DTOs;
using BeautyManager.Application.DTOs.Services;

namespace BeautyManager.Application.Interfaces;

public interface IServiceService
{
    Task<PagedResult<ServiceDto>> GetAllAsync(
        string? search,
        bool? isActive,
        int page = 1,
        int pageSize = 20);

    Task<ServiceDto?> GetByIdAsync(Guid id);

    Task<Guid> CreateAsync(SaveServiceDto dto);

    Task<bool> UpdateAsync(
        Guid id,
        SaveServiceDto dto);

    Task<bool> ActivateAsync(Guid id);

    Task<bool> DeactivateAsync(Guid id);

    Task<bool> DeleteAsync(Guid id);
}
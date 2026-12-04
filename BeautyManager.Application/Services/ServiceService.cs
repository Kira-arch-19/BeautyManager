using BeautyManager.Application.DTOs;
using BeautyManager.Application.DTOs.Services;
using BeautyManager.Application.Interfaces;
using BeautyManager.Domain.Entities;
using BeautyManager.Domain.Exceptions;

namespace BeautyManager.Application.Services;

public class ServiceService : IServiceService
{
    private readonly IServiceRepository _repository;

    public ServiceService(
        IServiceRepository repository)
    {
        _repository = repository;
    }

    // GET ALL

    public async Task<PagedResult<ServiceDto>> GetAllAsync(
        string? search,
        bool? isActive,
        int page = 1,
        int pageSize = 20)
    {
        page = Math.Clamp(page, 1, 100000);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var result = await _repository.GetAllAsync(
            search,
            isActive,
            page,
            pageSize);

        return new PagedResult<ServiceDto>(
            result.Items.Select(MapToDto).ToList(),
            result.TotalCount,
            result.Page,
            result.PageSize);
    }

    // GET BY ID

    public async Task<ServiceDto?> GetByIdAsync(Guid id)
    {
        var service =
            await _repository.GetByIdAsync(id);

        return service is null
            ? null
            : MapToDto(service);
    }

    // CREATE

    public async Task<Guid> CreateAsync(
        SaveServiceDto dto)
    {
        Validate(dto);

        var service = new Service(
            dto.Name,
            dto.DurationMinutes,
            dto.Price,
            dto.Description,
            dto.Color);

        await _repository.AddAsync(service);

        await _repository.SaveChangesAsync();

        return service.Id;
    }

    // UPDATE

    public async Task<bool> UpdateAsync(
        Guid id,
        SaveServiceDto dto)
    {
        var service =
            await _repository.GetByIdAsync(id);

        if (service is null)
            return false;

        Validate(dto);

        service.Update(
            dto.Name,
            dto.DurationMinutes,
            dto.Price,
            dto.Description,
            dto.Color);

        await _repository.SaveChangesAsync();

        return true;
    }

    // ACTIVATE

    public async Task<bool> ActivateAsync(Guid id)
    {
        var service =
            await _repository.GetByIdAsync(id);

        if (service is null)
            return false;

        service.Activate();

        await _repository.SaveChangesAsync();

        return true;
    }

    // DEACTIVATE

    public async Task<bool> DeactivateAsync(Guid id)
    {
        var service =
            await _repository.GetByIdAsync(id);

        if (service is null)
            return false;

        service.Deactivate();

        await _repository.SaveChangesAsync();

        return true;
    }

    // DELETE

    public async Task<bool> DeleteAsync(Guid id)
    {
        var service =
            await _repository.GetByIdAsync(id);

        if (service is null)
            return false;

        var hasAppointments =
            await _repository.HasAppointmentsAsync(id);

        if (hasAppointments)
        {
            throw new DomainException(
                "Impossibile eliminare il trattamento " +
                "perché possiede appuntamenti associati. " +
                "Puoi disattivarlo.");
        }

        _repository.Remove(service);

        await _repository.SaveChangesAsync();

        return true;
    }

    // VALIDATION

    private static void Validate(SaveServiceDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new DomainException(
                "Il nome del trattamento è obbligatorio.");
        }

        if (dto.Name.Trim().Length > 150)
        {
            throw new DomainException(
                "Il nome non può superare 150 caratteri.");
        }

        if (dto.Description?.Trim().Length > 2000)
        {
            throw new DomainException(
                "La descrizione non può superare " +
                "2000 caratteri.");
        }

        if (dto.Price < 0 ||
            dto.Price > 99999999.99m)
        {
            throw new DomainException(
                "Il prezzo del trattamento non è valido.");
        }

        if (decimal.Round(dto.Price, 2) != dto.Price)
        {
            throw new DomainException(
                "Il prezzo può contenere al massimo " +
                "due cifre decimali.");
        }
    }

    // MAPPING

    private static ServiceDto MapToDto(Service service)
    {
        return new ServiceDto(
            service.Id,
            service.Name,
            service.Description,
            service.DurationMinutes,
            service.Price,
            service.Color,
            service.IsActive,
            service.CreatedAt,
            service.UpdatedAt);
    }
}
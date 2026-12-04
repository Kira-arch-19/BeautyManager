using BeautyManager.Application.DTOs;
using BeautyManager.Application.DTOs.Customers;
using BeautyManager.Application.Interfaces;
using BeautyManager.Domain.Entities;
using BeautyManager.Domain.Exceptions;

namespace BeautyManager.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(
        ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<CustomerDto>> GetAllAsync(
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

        return new PagedResult<CustomerDto>(
            result.Items.Select(MapToDto).ToList(),
            result.TotalCount,
            result.Page,
            result.PageSize);
    }

    public async Task<CustomerDto?> GetByIdAsync(Guid id)
    {
        var customer =
            await _repository.GetByIdAsync(id);

        return customer is null
            ? null
            : MapToDto(customer);
    }

    public async Task<Guid> CreateAsync(
        SaveCustomerDto dto)
    {
        var customer = new Customer(
            dto.FirstName,
            dto.LastName,
            dto.PhoneNumber,
            dto.Email,
            dto.Notes);

        if (dto.WhatsAppOptIn)
        {
            customer.GrantWhatsAppConsent();
        }

        await _repository.AddAsync(customer);

        await _repository.SaveChangesAsync();

        return customer.Id;
    }

    public async Task<bool> UpdateAsync(
        Guid id,
        SaveCustomerDto dto)
    {
        var customer =
            await _repository.GetByIdAsync(id);

        if (customer is null)
            return false;

        var previousPhone = customer.PhoneNumber;

        customer.UpdatePersonalData(
            dto.FirstName,
            dto.LastName,
            dto.PhoneNumber,
            dto.Email,
            dto.Notes);

        var phoneChanged =
            previousPhone != customer.PhoneNumber;

        if (dto.WhatsAppOptIn &&
            customer.IsActive &&
            !phoneChanged)
        {
            if (!customer.WhatsAppOptIn)
            {
                customer.GrantWhatsAppConsent();
            }
        }
        else
        {
            customer.RevokeWhatsAppConsent();
        }

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ActivateAsync(Guid id)
    {
        var customer =
            await _repository.GetByIdAsync(id);

        if (customer is null)
            return false;

        customer.Activate();

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeactivateAsync(Guid id)
    {
        var customer =
            await _repository.GetByIdAsync(id);

        if (customer is null)
            return false;

        customer.Deactivate();

        await _repository.SaveChangesAsync();

        return true;
    }

    public Task<IReadOnlyList<CustomerAppointmentDto>>
        GetAppointmentsAsync(Guid customerId)
    {
        return _repository.GetAppointmentsAsync(
            customerId);
    }

    private static CustomerDto MapToDto(
        Customer customer)
    {
        return new CustomerDto(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.PhoneNumber,
            customer.Email,
            customer.Notes,
            customer.IsActive,
            customer.WhatsAppOptIn,
            customer.WhatsAppOptInAt,
            customer.CreatedAt);
    }
public async Task<bool> DeleteAsync(Guid id)
{
    var customer = await _repository.GetByIdAsync(id);

    if (customer is null)
        return false;

    var hasAppointments =
        await _repository.HasAppointmentsAsync(id);

    if (hasAppointments)
    {
        throw new DomainException(
            "Impossibile eliminare il cliente perché " +
            "possiede appuntamenti associati. " +
            "Puoi disattivarlo.");
    }

    _repository.Remove(customer);

    await _repository.SaveChangesAsync();

    return true;
}
}
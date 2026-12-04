using BeautyManager.Application.DTOs;
using BeautyManager.Application.DTOs.Customers;
using BeautyManager.Application.Interfaces;
using BeautyManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BeautyManager.Infrastructure.Persistence.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly ApplicationDbContext _context;

    public CustomerRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Customer>> GetAllAsync(
        string? search,
        bool? isActive,
        int page,
        int pageSize)
    {
        var query = _context.Customers
            .AsNoTracking()
            .AsQueryable();

        if (isActive.HasValue)
        {
            query = query.Where(
                x => x.IsActive == isActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim()
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_");

            var pattern = $"%{term}%";

            query = query.Where(x =>
                EF.Functions.ILike(
                    x.FirstName, pattern, "\\") ||

                EF.Functions.ILike(
                    x.LastName, pattern, "\\") ||

                EF.Functions.ILike(
                    x.FirstName + " " + x.LastName,
                    pattern, "\\") ||

                EF.Functions.ILike(
                    x.PhoneNumber, pattern, "\\") ||

                (x.Email != null &&
                 EF.Functions.ILike(
                    x.Email, pattern, "\\")));
        }

        var totalCount = await query.CountAsync();

        var totalPages = Math.Max(
            1,
            (int)Math.Ceiling(
                totalCount / (double)pageSize));

        page = Math.Clamp(page, 1, totalPages);

        var customers = await query
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Customer>(
            customers,
            totalCount,
            page,
            pageSize);
    }

    public async Task<Customer?> GetByIdAsync(Guid id)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(Customer customer)
    {
        await _context.Customers.AddAsync(customer);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

   public async Task<IReadOnlyList<CustomerAppointmentDto>>
    GetAppointmentsAsync(Guid customerId)
{
    var appointments = await _context.Appointments
        .AsNoTracking()
        .Include(x => x.Service)
        .Include(x => x.ServiceItems)
        .Where(x => x.CustomerId == customerId)
        .OrderByDescending(x => x.StartAt)
        .Take(100)
        .ToListAsync();

    return appointments
        .Select(x => new CustomerAppointmentDto(
            x.Id,

            x.ServiceItems.Count > 0
                ? string.Join(
                    " + ",
                    x.ServiceItems
                        .OrderBy(i => i.SortOrder)
                        .Select(i => i.ServiceName))
                : x.Service.Name,

            x.StartAt,
            x.EndAt,
            x.Price,
            x.Status))
        .ToList();
}
    public async Task<bool> HasAppointmentsAsync(Guid customerId)
    {
    return await _context.Appointments
        .AnyAsync(x => x.CustomerId == customerId);
    }

    public void Remove(Customer customer)
    {
    _context.Customers.Remove(customer);
    }
}
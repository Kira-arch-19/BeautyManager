using BeautyManager.Application.DTOs;
using BeautyManager.Application.Interfaces;
using BeautyManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BeautyManager.Infrastructure.Persistence.Repositories;

public class ServiceRepository : IServiceRepository
{
    private readonly ApplicationDbContext _context;

    public ServiceRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Service>> GetAllAsync(
        string? search,
        bool? isActive,
        int page,
        int pageSize)
    {
        var query = _context.Services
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
                    x.Name,
                    pattern,
                    "\\") ||

                (x.Description != null &&
                 EF.Functions.ILike(
                    x.Description,
                    pattern,
                    "\\")));
        }

        var totalCount = await query.CountAsync();

        var totalPages = Math.Max(
            1,
            (int)Math.Ceiling(
                totalCount / (double)pageSize));

        page = Math.Clamp(page, 1, totalPages);

        var items = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Service>(
            items,
            totalCount,
            page,
            pageSize);
    }

    public async Task<Service?> GetByIdAsync(Guid id)
    {
        return await _context.Services
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(Service service)
    {
        await _context.Services.AddAsync(service);
    }

    public async Task<bool> HasAppointmentsAsync(
    Guid serviceId)
{
    return await _context.Appointments
        .AnyAsync(x => x.ServiceId == serviceId)

        || await _context.AppointmentServiceItems
        .AnyAsync(x => x.ServiceId == serviceId);
}

    public void Remove(Service service)
    {
        _context.Services.Remove(service);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
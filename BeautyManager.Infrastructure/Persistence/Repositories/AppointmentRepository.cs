using BeautyManager.Application.DTOs;
using BeautyManager.Application.Interfaces;
using BeautyManager.Domain.Entities;
using BeautyManager.Domain.Enums;
using BeautyManager.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BeautyManager.Infrastructure.Persistence.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly ApplicationDbContext _context;

    public AppointmentRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Appointment>> GetAllAsync(
        DateTime? fromUtc,
        DateTime? toUtc,
        AppointmentStatus? status,
        Guid? customerId,
        int page,
        int pageSize)
    {
        var query = _context.Appointments
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Service)
            .Include(x => x.ServiceItems)
            .AsQueryable();

        if (fromUtc.HasValue)
        {
            query = query.Where(
                x => x.EndAt > fromUtc.Value);
        }

        if (toUtc.HasValue)
        {
            query = query.Where(
                x => x.StartAt < toUtc.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(
                x => x.Status == status.Value);
        }

        if (customerId.HasValue)
        {
            query = query.Where(
                x => x.CustomerId == customerId.Value);
        }

        var totalCount = await query.CountAsync();

        var totalPages = Math.Max(
            1,
            (int)Math.Ceiling(
                totalCount / (double)pageSize));

        page = Math.Clamp(
            page,
            1,
            totalPages);

        var items = await query
            .OrderBy(x => x.StartAt)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Appointment>(
            items,
            totalCount,
            page,
            pageSize);
    }
public async Task<IReadOnlyList<Service>> GetServicesAsync(
    IEnumerable<Guid> serviceIds)
{
    var ids = serviceIds
        .Distinct()
        .ToArray();

    return await _context.Services
        .AsNoTracking()
        .Where(x => ids.Contains(x.Id))
        .ToListAsync();
}
    public async Task<Appointment?> GetByIdAsync(
        Guid id)
    {
        return await _context.Appointments
            .Include(x => x.Customer)
            .Include(x => x.Service)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Customer?> GetCustomerAsync(
        Guid id)
    {
        return await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Service?> GetServiceAsync(
        Guid id)
    {
        return await _context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<IReadOnlyList<Customer>>
        GetActiveCustomersAsync()
    {
        return await _context.Customers
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Service>>
        GetActiveServicesAsync()
    {
        return await _context.Services
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<BusinessSettings?>
        GetBusinessSettingsAsync()
    {
        return await _context.BusinessSettings
            .AsNoTracking()
            .SingleOrDefaultAsync();
    }

    public async Task<bool> HasOverlapAsync(
        DateTime startAt,
        DateTime endAt,
        Guid? excludedAppointmentId = null)
    {
        var query = _context.Appointments
            .AsNoTracking()
            .Where(x =>
                x.Status == AppointmentStatus.Scheduled ||
                x.Status == AppointmentStatus.Confirmed);

        if (excludedAppointmentId.HasValue)
        {
            query = query.Where(x =>
                x.Id != excludedAppointmentId.Value);
        }

        return await query.AnyAsync(x =>
            x.StartAt < endAt &&
            x.EndAt > startAt);
    }

    public async Task AddAsync(
        Appointment appointment)
    {
        await _context.Appointments
            .AddAsync(appointment);
    }

    public async Task SaveChangesAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg &&
                  pg.SqlState == "23P01" &&
                  pg.ConstraintName == "EX_Appointments_NoOverlap")
        {
            throw new DomainException(
                "La fascia oraria selezionata è già occupata.");
        }
    }
}
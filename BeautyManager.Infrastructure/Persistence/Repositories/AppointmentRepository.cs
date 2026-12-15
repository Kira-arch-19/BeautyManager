using BeautyManager.Application.DTOs;
using BeautyManager.Application.Interfaces;
using BeautyManager.Domain.Entities;
using BeautyManager.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BeautyManager.Infrastructure.Persistence.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly ApplicationDbContext _context;

    public AppointmentRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    // ========================================
    // GET ALL APPOINTMENTS
    // ========================================

    public async Task<PagedResult<Appointment>> GetAllAsync(
        DateTime? fromUtc,
        DateTime? toUtc,
        AppointmentStatus? status,
        Guid? customerId,
        int page,
        int pageSize)
    {
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Appointments
            .AsNoTracking()
            .Include(x => x.Customer)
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

    // ========================================
    // GET APPOINTMENT BY ID
    // ========================================

    public async Task<Appointment?> GetByIdAsync(
        Guid id)
    {
        return await _context.Appointments
            .Include(x => x.Customer)
            .Include(x => x.ServiceItems)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    // ========================================
    // GET CUSTOMER
    // ========================================

    public async Task<Customer?> GetCustomerAsync(
        Guid id)
    {
        return await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    // ========================================
    // GET SERVICE
    // ========================================

    public async Task<Service?> GetServiceAsync(
        Guid id)
    {
        return await _context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    // ========================================
    // GET MULTIPLE SERVICES
    // ========================================

    public async Task<IReadOnlyList<Service>> GetServicesAsync(
        IEnumerable<Guid> serviceIds)
    {
        var ids = serviceIds
            .Distinct()
            .ToArray();

        if (ids.Length == 0)
        {
            return Array.Empty<Service>();
        }

        return await _context.Services
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .ToListAsync();
    }

    // ========================================
    // GET ACTIVE CUSTOMERS
    // ========================================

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

    // ========================================
    // GET ACTIVE SERVICES
    // ========================================

    public async Task<IReadOnlyList<Service>>
        GetActiveServicesAsync()
    {
        return await _context.Services
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    // ========================================
    // BUSINESS SETTINGS
    // ========================================

    public async Task<BusinessSettings?>
        GetBusinessSettingsAsync()
    {
        return await _context.BusinessSettings
            .AsNoTracking()
            .SingleOrDefaultAsync();
    }

    // ========================================
    // OVERLAP CHECK
    // Utilizzabile per eventuali avvisi
    // Non impedisce il salvataggio
    // ========================================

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

    // ========================================
    // ADD APPOINTMENT
    // ========================================

    public async Task AddAsync(
        Appointment appointment)
    {
        await _context.Appointments
            .AddAsync(appointment);
    }

    // ========================================
    // SAVE CHANGES
    // ========================================

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(Appointment appointment)
    {
        var reminderLogs = await _context.ReminderLogs
            .Where(x => x.AppointmentId == appointment.Id)
            .ToListAsync();

        _context.ReminderLogs.RemoveRange(reminderLogs);

        _context.Appointments.Remove(appointment);
    }
}
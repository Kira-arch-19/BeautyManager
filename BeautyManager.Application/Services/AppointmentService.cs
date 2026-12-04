using BeautyManager.Application.DTOs;
using BeautyManager.Application.DTOs.Appointments;
using BeautyManager.Application.Interfaces;
using BeautyManager.Domain.Entities;
using BeautyManager.Domain.Enums;
using BeautyManager.Domain.Exceptions;

namespace BeautyManager.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _repository;

    public AppointmentService(
        IAppointmentRepository repository)
    {
        _repository = repository;
    }

    // ========================================
    // GET ALL
    // ========================================

    public async Task<PagedResult<AppointmentDto>> GetAllAsync(
        DateTime? localFrom,
        DateTime? localTo,
        AppointmentStatus? status,
        Guid? customerId,
        int page = 1,
        int pageSize = 20)
    {
        page = Math.Clamp(page, 1, 100000);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var settings = await GetSettingsAsync();

        DateTime? fromUtc = localFrom.HasValue
            ? ConvertToUtc(localFrom.Value, settings.TimeZoneId)
            : null;

        DateTime? toUtc = localTo.HasValue
            ? ConvertToUtc(localTo.Value, settings.TimeZoneId)
            : null;

        if (fromUtc.HasValue &&
            toUtc.HasValue &&
            toUtc.Value <= fromUtc.Value)
        {
            throw new DomainException(
                "Intervallo di ricerca non valido.");
        }

        var result = await _repository.GetAllAsync(
            fromUtc,
            toUtc,
            status,
            customerId,
            page,
            pageSize);

        return new PagedResult<AppointmentDto>(
            result.Items.Select(MapToDto).ToList(),
            result.TotalCount,
            result.Page,
            result.PageSize);
    }

    // ========================================
    // GET BY ID
    // ========================================

    public async Task<AppointmentDto?> GetByIdAsync(Guid id)
    {
        var appointment =
            await _repository.GetByIdAsync(id);

        return appointment is null
            ? null
            : MapToDto(appointment);
    }

    // ========================================
    // FORM OPTIONS
    // ========================================

    public async Task<AppointmentOptionsDto> GetOptionsAsync()
    {
        var customers =
            await _repository.GetActiveCustomersAsync();

        var services =
            await _repository.GetActiveServicesAsync();

        var settings =
            await GetSettingsAsync();

        return new AppointmentOptionsDto(
            customers.Select(x =>
                new CustomerOptionDto(
                    x.Id,
                    x.FullName,
                    x.PhoneNumber,
                    x.WhatsAppOptIn))
                .ToList(),

            services.Select(x =>
                new ServiceOptionDto(
                    x.Id,
                    x.Name,
                    x.DurationMinutes,
                    x.Price,
                    x.Color))
                .ToList(),

            settings.TimeZoneId,
            settings.OpeningTime,
            settings.ClosingTime,
            settings.CalendarSlotMinutes,
            settings.RemindersEnabled,
            settings.ReminderHoursBefore);
    }

    // ========================================
    // CREATE
    // ========================================

    public async Task<Guid> CreateAsync(
        CreateAppointmentDto dto)
    {
        var customer =
            await _repository.GetCustomerAsync(
                dto.CustomerId);

        if (customer is null || !customer.IsActive)
        {
            throw new DomainException(
                "Il cliente selezionato non è disponibile.");
        }

        var service =
            await _repository.GetServiceAsync(
                dto.ServiceId);

        if (service is null || !service.IsActive)
        {
            throw new DomainException(
                "Il trattamento selezionato non è disponibile.");
        }

        var settings = await GetSettingsAsync();

        var startAt = ConvertToUtc(
            dto.LocalStartAt,
            settings.TimeZoneId);

        var endAt = startAt.AddMinutes(
            service.DurationMinutes);

        var price = dto.Price ?? service.Price;

        ValidatePrice(price);
        ValidateNotes(dto.Notes);

        ValidateSchedule(
            startAt,
            endAt,
            settings);

        await EnsureNoOverlapAsync(
            startAt,
            endAt);

        var appointment = new Appointment(
            customer.Id,
            service.Id,
            startAt,
            endAt,
            price,
            dto.Notes,
            dto.ReminderEnabled &&
            customer.WhatsAppOptIn);

        await _repository.AddAsync(appointment);

        await _repository.SaveChangesAsync();

        return appointment.Id;
    }

    // ========================================
    // UPDATE
    // ========================================

    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateAppointmentDto dto)
    {
        var appointment =
            await _repository.GetByIdAsync(id);

        if (appointment is null)
            return false;

        EnsureEditable(appointment);

        ValidatePrice(dto.Price);
        ValidateNotes(dto.Notes);

        var settings = await GetSettingsAsync();

        var currentLocalStart =
            TimeZoneInfo.ConvertTimeFromUtc(
                appointment.StartAt,
                TimeZoneInfo.FindSystemTimeZoneById(
                    settings.TimeZoneId));

        // Conserva l'istante UTC originale se
        // l'orario locale non viene modificato.

        var startAt =
            dto.LocalStartAt == currentLocalStart
                ? appointment.StartAt
                : ConvertToUtc(
                    dto.LocalStartAt,
                    settings.TimeZoneId);

        // Conserva la durata originale
        // dell'appuntamento.

        var endAt = startAt.Add(
            appointment.EndAt - appointment.StartAt);

        if (startAt != appointment.StartAt)
        {
            EnsureBookingAvailable(appointment);

            ValidateSchedule(
                startAt,
                endAt,
                settings);

            await EnsureNoOverlapAsync(
                startAt,
                endAt,
                appointment.Id);
        }

        appointment.Reschedule(
            startAt,
            endAt);

        appointment.UpdatePrice(dto.Price);

        appointment.UpdateNotes(dto.Notes);

        appointment.SetReminderEnabled(
            dto.ReminderEnabled &&
            appointment.Customer.IsActive &&
            appointment.Customer.WhatsAppOptIn);

        await _repository.SaveChangesAsync();

        return true;
    }

    // ========================================
    // RESCHEDULE
    // ========================================

    public async Task<bool> RescheduleAsync(
        Guid id,
        DateTime localStartAt)
    {
        var appointment =
            await _repository.GetByIdAsync(id);

        if (appointment is null)
            return false;

        return await UpdateAsync(
            id,
            new UpdateAppointmentDto(
                localStartAt,
                appointment.Price,
                appointment.Notes,
                appointment.ReminderEnabled));
    }

    // ========================================
    // CONFIRM
    // ========================================

    public async Task<bool> ConfirmAsync(Guid id)
    {
        var appointment =
            await _repository.GetByIdAsync(id);

        if (appointment is null)
            return false;

        appointment.Confirm();

        await _repository.SaveChangesAsync();

        return true;
    }

    // ========================================
    // COMPLETE
    // ========================================

    public async Task<bool> CompleteAsync(Guid id)
    {
        var appointment =
            await _repository.GetByIdAsync(id);

        if (appointment is null)
            return false;

        appointment.Complete();

        await _repository.SaveChangesAsync();

        return true;
    }

    // ========================================
    // CANCEL
    // ========================================

    public async Task<bool> CancelAsync(
        Guid id,
        string? reason)
    {
        var appointment =
            await _repository.GetByIdAsync(id);

        if (appointment is null)
            return false;

        if (reason?.Trim().Length > 500)
        {
            throw new DomainException(
                "La motivazione non può superare 500 caratteri.");
        }

        appointment.Cancel(reason);

        await _repository.SaveChangesAsync();

        return true;
    }

    // ========================================
    // NO SHOW
    // ========================================

    public async Task<bool> MarkAsNoShowAsync(Guid id)
    {
        var appointment =
            await _repository.GetByIdAsync(id);

        if (appointment is null)
            return false;

        appointment.MarkAsNoShow();

        await _repository.SaveChangesAsync();

        return true;
    }

    // ========================================
    // BUSINESS SETTINGS
    // ========================================

    private async Task<BusinessSettings> GetSettingsAsync()
    {
        return await _repository.GetBusinessSettingsAsync()
            ?? throw new DomainException(
                "Impostazioni dell'attività non configurate.");
    }

    // ========================================
    // OVERLAP VALIDATION
    // ========================================

    private async Task EnsureNoOverlapAsync(
        DateTime startAt,
        DateTime endAt,
        Guid? excludedAppointmentId = null)
    {
        var overlaps =
            await _repository.HasOverlapAsync(
                startAt,
                endAt,
                excludedAppointmentId);

        if (overlaps)
        {
            throw new DomainException(
                "La fascia oraria selezionata è già occupata.");
        }
    }

    // ========================================
    // SCHEDULE VALIDATION
    // ========================================

    private static void ValidateSchedule(
        DateTime startAt,
        DateTime endAt,
        BusinessSettings settings)
    {
        if (startAt <= DateTime.UtcNow)
        {
            throw new DomainException(
                "Non puoi prenotare un appuntamento nel passato.");
        }

        var timeZone =
            TimeZoneInfo.FindSystemTimeZoneById(
                settings.TimeZoneId);

        var localStart =
            TimeZoneInfo.ConvertTimeFromUtc(
                startAt,
                timeZone);

        var localEnd =
            TimeZoneInfo.ConvertTimeFromUtc(
                endAt,
                timeZone);

        if (localStart.Date != localEnd.Date)
        {
            throw new DomainException(
                "L'appuntamento deve terminare nello stesso giorno.");
        }

        if (TimeOnly.FromDateTime(localStart)
                < settings.OpeningTime ||
            TimeOnly.FromDateTime(localEnd)
                > settings.ClosingTime)
        {
            throw new DomainException(
                $"L'appuntamento deve rispettare gli orari " +
                $"di apertura: {settings.OpeningTime:HH:mm} - " +
                $"{settings.ClosingTime:HH:mm}.");
        }
    }

    // ========================================
    // TIME ZONE CONVERSION
    // ========================================

    private static DateTime ConvertToUtc(
        DateTime localDateTime,
        string timeZoneId)
    {
        var timeZone =
            TimeZoneInfo.FindSystemTimeZoneById(
                timeZoneId);

        var unspecified =
            DateTime.SpecifyKind(
                localDateTime,
                DateTimeKind.Unspecified);

        if (timeZone.IsInvalidTime(unspecified))
        {
            throw new DomainException(
                "L'orario selezionato non è valido " +
                "a causa del cambio dell'ora.");
        }

        if (timeZone.IsAmbiguousTime(unspecified))
        {
            throw new DomainException(
                "L'orario selezionato è ambiguo " +
                "a causa del cambio dell'ora.");
        }

        return TimeZoneInfo.ConvertTimeToUtc(
            unspecified,
            timeZone);
    }

    // ========================================
    // PRICE VALIDATION
    // ========================================

    private static void ValidatePrice(decimal price)
    {
        if (price < 0 ||
            price > 99999999.99m)
        {
            throw new DomainException(
                "Il prezzo dell'appuntamento non è valido.");
        }

        if (decimal.Round(price, 2) != price)
        {
            throw new DomainException(
                "Il prezzo può contenere al massimo " +
                "due cifre decimali.");
        }
    }

    // ========================================
    // NOTES VALIDATION
    // ========================================

    private static void ValidateNotes(string? notes)
    {
        if (notes?.Trim().Length > 4000)
        {
            throw new DomainException(
                "Le note non possono superare 4000 caratteri.");
        }
    }

    private static void EnsureEditable(
        Appointment appointment)
    {
        if (appointment.Status != AppointmentStatus.Scheduled &&
            appointment.Status != AppointmentStatus.Confirmed)
        {
            throw new DomainException(
                "L'appuntamento non è più modificabile.");
        }
    }

    private static void EnsureBookingAvailable(
        Appointment appointment)
    {
        if (!appointment.Customer.IsActive)
        {
            throw new DomainException(
                "Il cliente non è più attivo.");
        }

        if (!appointment.Service.IsActive)
        {
            throw new DomainException(
                "Il trattamento non è più attivo.");
        }
    }

    // ========================================
    // MAPPING
    // ========================================

    private static AppointmentDto MapToDto(
        Appointment appointment)
    {
        return new AppointmentDto(
            appointment.Id,
            appointment.CustomerId,
            appointment.Customer.FullName,
            appointment.Customer.PhoneNumber,
            appointment.Customer.WhatsAppOptIn,
            appointment.ServiceId,
            appointment.Service.Name,
            appointment.Service.Color,
            appointment.StartAt,
            appointment.EndAt,
            appointment.Price,
            appointment.Notes,
            appointment.Status,
            appointment.ReminderEnabled,
            appointment.ScheduleVersion,
            appointment.CancellationReason,
            appointment.CreatedAt,
            appointment.UpdatedAt);
    }
}
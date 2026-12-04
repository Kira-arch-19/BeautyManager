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
    var customer = await _repository
        .GetCustomerAsync(dto.CustomerId);

    if (customer is null)
    {
        throw new DomainException(
            "Cliente non trovato.");
    }

    if (!customer.IsActive)
    {
        throw new DomainException(
            "Il cliente non è attivo.");
    }

    var settings = await _repository
        .GetBusinessSettingsAsync()
        ?? throw new DomainException(
            "Configurazione attività non trovata.");

    // Supporto temporaneo alla vecchia interfaccia.

    var requestedServices = dto.Services
        ?? new List<SaveAppointmentServiceItemDto>
        {
            new(
                dto.ServiceId,
                null,
                dto.Price)
        };

    var selections = await ResolveServicesAsync(
        requestedServices);

    var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
        settings.TimeZoneId);

    var localStart = DateTime.SpecifyKind(
        dto.LocalStartAt,
        DateTimeKind.Unspecified);

    if (timeZone.IsInvalidTime(localStart) ||
        timeZone.IsAmbiguousTime(localStart))
    {
        throw new DomainException(
            "Orario locale non valido o ambiguo.");
    }

    var startAt = TimeZoneInfo.ConvertTimeToUtc(
        localStart,
        timeZone);

    var totalDuration = selections.Sum(
        x => x.DurationMinutes);

    var endAt = startAt.AddMinutes(totalDuration);

    ValidateSchedule(
        startAt,
        endAt,
        settings);

    ValidateNotes(dto.Notes);

    var appointment = new Appointment(
        customer.Id,
        startAt,
        selections,
        dto.Notes,
        dto.ReminderEnabled
            && customer.WhatsAppOptIn
            && startAt > DateTime.UtcNow);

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
    var appointment = await _repository.GetByIdAsync(id);

    if (appointment is null)
        return false;

    if (appointment.Status != AppointmentStatus.Scheduled &&
        appointment.Status != AppointmentStatus.Confirmed)
    {
        throw new DomainException(
            "L'appuntamento non è modificabile.");
    }

    var settings = await _repository
        .GetBusinessSettingsAsync()
        ?? throw new DomainException(
            "Configurazione attività non trovata.");

    ValidateNotes(dto.Notes);

    var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
        settings.TimeZoneId);

    var localStart = DateTime.SpecifyKind(
        dto.LocalStartAt,
        DateTimeKind.Unspecified);

    var currentLocalStart = TimeZoneInfo.ConvertTimeFromUtc(
        appointment.StartAt,
        timeZone);

    DateTime startAt;

    if (localStart == currentLocalStart)
    {
        startAt = appointment.StartAt;
    }
    else
    {
        if (timeZone.IsInvalidTime(localStart) ||
            timeZone.IsAmbiguousTime(localStart))
        {
            throw new DomainException(
                "Orario locale non valido o ambiguo.");
        }

        startAt = TimeZoneInfo.ConvertTimeToUtc(
            localStart,
            timeZone);
    }

    IReadOnlyList<AppointmentServiceSelection> selections;

    if (dto.Services is not null)
    {
        selections = await ResolveUpdatedServicesAsync(
            appointment,
            dto.Services);
    }
    else
    {
        // Compatibilità con la vecchia interfaccia.

        selections = appointment.ServiceItems
            .OrderBy(x => x.SortOrder)
            .Select(x => new AppointmentServiceSelection(
                x.ServiceId,
                x.ServiceName,
                x.ServiceColor,
                x.DurationMinutes,
                x.Price))
            .ToList();

        if (selections.Count == 0)
        {
            selections = new List<AppointmentServiceSelection>
            {
                new(
                    appointment.ServiceId,
                    appointment.Service.Name,
                    appointment.Service.Color,
                    appointment.DurationMinutes,
                    dto.Price)
            };
        }
        else if (selections.Count == 1)
        {
            ValidatePrice(dto.Price);

            selections = new List<AppointmentServiceSelection>
            {
                selections[0] with
                {
                    Price = dto.Price
                }
            };
        }
        else if (dto.Price != appointment.Price)
        {
            throw new DomainException(
                "Modificare i prezzi dei singoli trattamenti.");
        }
    }

    var totalDuration = selections.Sum(
        x => x.DurationMinutes);

    var endAt = startAt.AddMinutes(totalDuration);

    ValidateSchedule(
        startAt,
        endAt,
        settings);

    ValidatePrice(selections.Sum(x => x.Price));

    appointment.Reschedule(
        startAt,
        endAt);

    var currentServices = appointment.ServiceItems
        .OrderBy(x => x.SortOrder)
        .Select(x => new AppointmentServiceSelection(
            x.ServiceId,
            x.ServiceName,
            x.ServiceColor,
            x.DurationMinutes,
            x.Price))
        .ToList();

    if (!currentServices.SequenceEqual(selections))
    {
        appointment.SetServices(selections);
    }

    appointment.UpdateNotes(dto.Notes);

    appointment.SetReminderEnabled(
        dto.ReminderEnabled
        && appointment.Customer.IsActive
        && appointment.Customer.WhatsAppOptIn
        && startAt > DateTime.UtcNow);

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
public async Task<bool> ChangeStatusAsync(
    Guid id,
    AppointmentStatus status,
    string? cancellationReason = null)
{
    var appointment = await _repository
        .GetByIdAsync(id);

    if (appointment is null)
        return false;

    if (cancellationReason?.Length > 500)
    {
        throw new DomainException(
            "La motivazione non può superare 500 caratteri.");
    }

    appointment.ChangeStatus(
        status,
        cancellationReason);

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
     
        if(endAt <= startAt){
            throw new DomainException(
                "L'orario di fine dev'essere successivo all'inizio ");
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
private async Task<IReadOnlyList<AppointmentServiceSelection>>
    ResolveServicesAsync(
        IReadOnlyList<SaveAppointmentServiceItemDto> requestedServices)
{
    if (requestedServices is null ||
        requestedServices.Count == 0)
    {
        throw new DomainException(
            "Selezionare almeno un trattamento.");
    }

    var serviceIds = requestedServices
        .Select(x => x.ServiceId)
        .Distinct()
        .ToArray();

    var services = await _repository
        .GetServicesAsync(serviceIds);

    var serviceMap = services.ToDictionary(x => x.Id);

    var result = new List<AppointmentServiceSelection>();

    foreach (var requested in requestedServices)
    {
        if (!serviceMap.TryGetValue(
                requested.ServiceId,
                out var service))
        {
            throw new DomainException(
                "Uno dei trattamenti selezionati non esiste.");
        }

        if (!service.IsActive)
        {
            throw new DomainException(
                $"Il trattamento {service.Name} non è attivo.");
        }

        var duration = requested.DurationMinutes
            ?? service.DurationMinutes;

        var price = requested.Price
            ?? service.Price;

        if (duration is < 1 or > 1440)
        {
            throw new DomainException(
                $"Durata non valida per {service.Name}.");
        }

        ValidatePrice(price);

        result.Add(new AppointmentServiceSelection(
            service.Id,
            service.Name,
            service.Color,
            duration,
            price));
    }

    if (result.Sum(x => (long)x.DurationMinutes) > 1440)
    {
        throw new DomainException(
            "La durata complessiva non può superare 24 ore.");
    }

    ValidatePrice(result.Sum(x => x.Price));

    return result;
}

private async Task<IReadOnlyList<AppointmentServiceSelection>>
    ResolveUpdatedServicesAsync(
        Appointment appointment,
        IReadOnlyList<SaveAppointmentServiceItemDto> requestedServices)
{
    if (requestedServices.Count == 0)
    {
        throw new DomainException(
            "Selezionare almeno un trattamento.");
    }

    var existingItems = appointment.ServiceItems
        .ToDictionary(x => x.Id);

    var usedItemIds = new HashSet<Guid>();

    var services = await _repository.GetServicesAsync(
        requestedServices.Select(x => x.ServiceId));

    var serviceMap = services.ToDictionary(x => x.Id);

    var result = new List<AppointmentServiceSelection>();

    foreach (var requested in requestedServices)
    {
        if (requested.ItemId.HasValue)
        {
            if (!usedItemIds.Add(requested.ItemId.Value))
            {
                throw new DomainException(
                    "Trattamento duplicato.");
            }

            if (!existingItems.TryGetValue(
                    requested.ItemId.Value,
                    out var existing))
            {
                throw new DomainException(
                    "Trattamento associato non trovato.");
            }

            if (existing.ServiceId != requested.ServiceId)
            {
                throw new DomainException(
                    "Il riferimento al trattamento non è valido.");
            }

            var duration = requested.DurationMinutes
                ?? existing.DurationMinutes;

            var price = requested.Price
                ?? existing.Price;

            ValidatePrice(price);

            result.Add(new AppointmentServiceSelection(
                existing.ServiceId,
                existing.ServiceName,
                existing.ServiceColor,
                duration,
                price));

            continue;
        }

        if (!serviceMap.TryGetValue(
                requested.ServiceId,
                out var service))
        {
            throw new DomainException(
                "Trattamento non trovato.");
        }

        if (!service.IsActive)
        {
            throw new DomainException(
                $"Il trattamento {service.Name} non è attivo.");
        }

        var newDuration = requested.DurationMinutes
            ?? service.DurationMinutes;

        var newPrice = requested.Price
            ?? service.Price;

        ValidatePrice(newPrice);

        result.Add(new AppointmentServiceSelection(
            service.Id,
            service.Name,
            service.Color,
            newDuration,
            newPrice));
    }

    if (result.Any(x => x.DurationMinutes is < 1 or > 1440))
    {
        throw new DomainException(
            "Durata trattamento non valida.");
    }

    if (result.Sum(x => (long)x.DurationMinutes) > 1440)
    {
        throw new DomainException(
            "Durata complessiva non valida.");
    }

    ValidatePrice(result.Sum(x => x.Price));

    return result;
}
    // ========================================
    // MAPPING
    // ========================================
private static AppointmentDto MapToDto(
    Appointment appointment)
{
    var serviceItems = appointment.ServiceItems
        .OrderBy(x => x.SortOrder)
        .ToList();

    return new AppointmentDto(
        appointment.Id,
        appointment.CustomerId,
        appointment.Customer.FullName,
        appointment.Customer.PhoneNumber,
        appointment.Customer.WhatsAppOptIn,
        appointment.ServiceId,

        serviceItems.Count > 0
            ? string.Join(
                " + ",
                serviceItems.Select(x => x.ServiceName))
            : appointment.Service.Name,

        serviceItems.FirstOrDefault()?.ServiceColor
            ?? appointment.Service.Color,

        appointment.StartAt,
        appointment.EndAt,
        appointment.Price,
        appointment.Notes,
        appointment.Status,
        appointment.ReminderEnabled,
        appointment.ScheduleVersion,
        appointment.CancellationReason,
        appointment.CreatedAt,
        appointment.UpdatedAt)
    {
        ServiceItems = serviceItems
            .Select(x => new AppointmentServiceItemDto(
                x.Id,
                x.ServiceId,
                x.ServiceName,
                x.ServiceColor,
                x.DurationMinutes,
                x.Price,
                x.SortOrder))
            .ToList()
    };
}
}
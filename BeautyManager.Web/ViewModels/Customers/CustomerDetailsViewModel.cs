using BeautyManager.Application.DTOs.Customers;

namespace BeautyManager.Web.ViewModels.Customers;

public class CustomerDetailsViewModel
{
    public CustomerDto Customer { get; set; } = null!;

    public IReadOnlyList<CustomerAppointmentDto>
        Appointments { get; set; } =
            Array.Empty<CustomerAppointmentDto>();
}
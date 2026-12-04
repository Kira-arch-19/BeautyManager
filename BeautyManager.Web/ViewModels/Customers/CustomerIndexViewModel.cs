using BeautyManager.Application.DTOs;
using BeautyManager.Application.DTOs.Customers;

namespace BeautyManager.Web.ViewModels.Customers;

public class CustomerIndexViewModel
{
    public string? Search { get; set; }

    public string Filter { get; set; } = "active";

    public PagedResult<CustomerDto> Customers
        { get; set; } = null!;
}
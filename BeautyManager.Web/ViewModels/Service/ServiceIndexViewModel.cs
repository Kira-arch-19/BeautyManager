using BeautyManager.Application.DTOs;
using BeautyManager.Application.DTOs.Services;

namespace BeautyManager.Web.ViewModels.Services;

public class ServiceIndexViewModel
{
    public string? Search { get; set; }

    public string Filter { get; set; } = "active";

    public PagedResult<ServiceDto> Services
        { get; set; } = null!;
}
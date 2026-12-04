using BeautyManager.Domain.Entities;
using BeautyManager.Domain.Exceptions;
using Xunit;

namespace BeautyManager.Tests.Domain;

public class ServiceTests
{
    [Fact]
    public void Constructor_ShouldCreateService()
    {
        var service = new Service("Manicure", 45, 25m);

        Assert.Equal("Manicure", service.Name);
        Assert.Equal(45, service.DurationMinutes);
        Assert.Equal(25m, service.Price);
        Assert.True(service.IsActive);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-30)]
    [InlineData(1500)]
    public void Constructor_ShouldRejectInvalidDuration(
        int duration)
    {
        Assert.Throws<DomainException>(() =>
            new Service("Manicure", duration, 25m));
    }

    [Fact]
    public void Constructor_ShouldRejectNegativePrice()
    {
        Assert.Throws<DomainException>(() =>
            new Service("Manicure", 45, -25m));
    }

    [Fact]
    public void Deactivate_ShouldDisableService()
    {
        var service = new Service("Manicure", 45, 25m);

        service.Deactivate();

        Assert.False(service.IsActive);
    }
}
using BeautyManager.Domain.Entities;
using BeautyManager.Domain.Exceptions;
using Xunit;

namespace BeautyManager.Tests.Domain;

public class CustomerTests
{
    [Fact]
    public void Constructor_ShouldCreateCustomer()
    {
        var customer = new Customer(
            "Mario",
            "Rossi",
            "+393331234567");

        Assert.NotEqual(Guid.Empty, customer.Id);
        Assert.Equal("Mario Rossi", customer.FullName);
        Assert.True(customer.IsActive);
        Assert.False(customer.WhatsAppOptIn);
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyName()
    {
        Assert.Throws<DomainException>(() =>
            new Customer("", "Rossi", "+393331234567"));
    }

    [Fact]
    public void Constructor_ShouldRejectInvalidPhone()
    {
        Assert.Throws<DomainException>(() =>
            new Customer("Mario", "Rossi", "123"));
    }

    [Fact]
    public void GrantConsent_ShouldEnableWhatsApp()
    {
        var customer = new Customer(
            "Mario", "Rossi", "+393331234567");

        customer.GrantWhatsAppConsent();

        Assert.True(customer.WhatsAppOptIn);
        Assert.NotNull(customer.WhatsAppOptInAt);
    }

    [Fact]
    public void Deactivate_ShouldRevokeConsent()
    {
        var customer = new Customer(
            "Mario", "Rossi", "+393331234567");

        customer.GrantWhatsAppConsent();
        customer.Deactivate();

        Assert.False(customer.IsActive);
        Assert.False(customer.WhatsAppOptIn);
    }

    [Fact]
    public void ChangePhone_ShouldRevokeConsent()
    {
        var customer = new Customer(
            "Mario", "Rossi", "+393331234567");

        customer.GrantWhatsAppConsent();

        customer.UpdatePersonalData(
            "Mario",
            "Rossi",
            "+393331234568",
            null,
            null);

        Assert.False(customer.WhatsAppOptIn);
    }
}
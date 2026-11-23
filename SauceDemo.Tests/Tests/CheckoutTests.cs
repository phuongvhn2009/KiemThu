using NUnit.Framework;
using SauceDemo.Tests.Core;

namespace SauceDemo.Tests.Tests;

[TestFixture, Category("Checkout")]
public class CheckoutTests : BaseTest
{
    [Test, Category("Smoke"), Description("Kich ban dat hang thanh cong Sauce Labs Backpack qua toan bo quy trinh Checkout")]
    public void CompleteOrderWithBackpack()
    {
        var inventory = Login.DangNhap("standard_user", "secret_sauce");
        Assert.That(inventory.Title, Is.EqualTo("Products"));

        inventory.AddBackpack();
        var cart = inventory.OpenCart();
        Assert.That(cart.Url, Does.EndWith("/cart.html"));

        var checkout = cart.Checkout();
        Assert.Multiple(() =>
        {
            Assert.That(checkout.Url, Does.EndWith("/checkout-step-one.html"));
            Assert.That(checkout.Title, Is.EqualTo("Checkout: Your Information"));
        });

        checkout.NhapThongTin("Nguyen", "An", "70000")
                .TiepTucDenTongQuan();

        Assert.Multiple(() =>
        {
            Assert.That(checkout.Url, Does.EndWith("/checkout-step-two.html"));
            Assert.That(checkout.Title, Is.EqualTo("Checkout: Overview"));
            Assert.That(checkout.Subtotal, Is.EqualTo("Item total: $29.99"));
            Assert.That(checkout.Tax, Is.EqualTo("Tax: $2.40"));
            Assert.That(checkout.Total, Is.EqualTo("Total: $32.39"));
        });

        checkout.HoanTat();
        Assert.Multiple(() =>
        {
            Assert.That(checkout.Url, Does.EndWith("/checkout-complete.html"));
            Assert.That(checkout.Title, Is.EqualTo("Checkout: Complete!"));
            Assert.That(checkout.TieuDeHoanTat, Is.EqualTo("Thank you for your order!"));
        });

        var backToProducts = checkout.QuayVeTrangChu();
        Assert.That(backToProducts.Url, Does.EndWith("/inventory.html"));
    }

    [TestCase("", "An", "70000", "Error: First Name is required", Description = "Kich ban loi bo trong First Name khi Checkout")]
    [TestCase("Nguyen", "", "70000", "Error: Last Name is required", Description = "Kich ban loi bo trong Last Name khi Checkout")]
    [TestCase("Nguyen", "An", "", "Error: Postal Code is required", Description = "Kich ban loi bo trong Postal Code khi Checkout")]
    public void CheckoutMissingRequiredField(string firstName, string lastName, string postalCode, string expectedError)
    {
        var inventory = Login.DangNhap("standard_user", "secret_sauce");
        inventory.AddBackpack();
        var checkout = inventory.OpenCart().Checkout();

        checkout.NhapThongTin(firstName, lastName, postalCode)
                .TiepTuc();

        Assert.Multiple(() =>
        {
            Assert.That(checkout.Url, Does.EndWith("/checkout-step-one.html"));
            Assert.That(checkout.LayThongBaoLoi(), Is.EqualTo(expectedError));
        });
    }

    [Test, Description("Kich ban bien Postal Code chua chu va dau gach van duoc chap nhan qua buoc Overview")]
    public void CheckoutAcceptsAlphanumericPostalCode()
    {
        var inventory = Login.DangNhap("standard_user", "secret_sauce");
        inventory.AddBackpack();
        var checkout = inventory.OpenCart().Checkout();

        checkout.NhapThongTin("Nguyen", "An", "HCM-70000")
                .TiepTucDenTongQuan();

        Assert.Multiple(() =>
        {
            Assert.That(checkout.Url, Does.EndWith("/checkout-step-two.html"));
            Assert.That(checkout.Subtotal, Is.EqualTo("Item total: $29.99"));
        });
    }
}

namespace SauceDemo.Tests.Data;

public record CheckoutErrorCase(
    string FirstName,
    string LastName,
    string PostalCode,
    string ExpectedError,
    string GhiChu);

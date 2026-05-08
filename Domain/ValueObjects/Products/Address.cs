namespace Domain.ValueObjects.Products;

public sealed record Address (string Line1, string City, string State, string Country, string ZipCode);
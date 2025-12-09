namespace ServerApp.Models
{
    // DTOs representing the API JSON shape
    public record CategoryDto(int Id, string Name);
    public record ProductDto(int Id, string Name, double Price, int Stock, CategoryDto Category);
}

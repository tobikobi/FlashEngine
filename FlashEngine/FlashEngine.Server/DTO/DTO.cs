using static FlashEngine.Domain.Enum.Enums;

namespace FlashEngine.Server.DTOs;

//User DTOs
public record RegisterRequest(string UserName, string Email, string Password, UserRole Role = UserRole.Customer);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token);
public record UserProfileResponse(int UserId, string UserName, string Email, UserRole Role);

//Product DTOs
public record CreateProductRequest(string ProductName, decimal ProductPrice, int ProductStock, DateTime SaleStartUtc, DateTime SaleEndUtc);
public record UpdateProductRequest(string ProductName, decimal ProductPrice, int ProductStock, DateTime SaleStartUtc, DateTime SaleEndUtc);
public record ProductResponse(int ProductId, string ProductName, decimal ProductPrice, int ProductStock, DateTime SaleStartUtc, DateTime SaleEndUtc);
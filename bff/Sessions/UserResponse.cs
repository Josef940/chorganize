namespace Chorganize.Bff.Sessions;

public record UserResponse
{
    public required string? Name { get; init; }
    public required string? Email { get; init; }
}

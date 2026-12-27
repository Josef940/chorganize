namespace Chorganize.Bff.Tests;

public record ReceivedApiCall
{
    public required string Method { get; init; }
    public required string Path { get; init; }
    public required string Authorization { get; init; }
    public required string Cookie { get; init; }
}

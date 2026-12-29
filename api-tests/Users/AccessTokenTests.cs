using System.Net;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Chorganize.Api.Tests.Users;

public class AccessTokenTests : IClassFixture<TestApi>
{
    private readonly TestApi _testApi;

    public AccessTokenTests(TestApi testApi)
    {
        _testApi = testApi;
    }

    [Fact]
    public async Task A_valid_token_is_accepted()
    {
        var response = await GetChores(_testApi.CreateLoggedInClient());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("GET", "/api/chores")]
    [InlineData("POST", "/api/chores")]
    [InlineData("POST", "/api/chores/0199a1b2-0000-7000-8000-000000000000/completions")]
    [InlineData("DELETE", "/api/chores/0199a1b2-0000-7000-8000-000000000000/completions/2026-12-20")]
    public async Task Chores_require_a_token(string method, string path)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), path);

        var response = await _testApi.CreateClient().SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task The_status_does_not_require_a_token()
    {
        var response = await _testApi.CreateClient().GetAsync("/api/status", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task An_expired_token_is_rejected()
    {
        var token = TestKeycloak.CreateTokenDescriptor(TestApi.UserId);
        token.Expires = DateTime.UtcNow.AddMinutes(-10);

        await AssertRejected(token);
    }

    [Fact]
    public async Task A_token_meant_for_another_app_is_rejected()
    {
        var token = TestKeycloak.CreateTokenDescriptor(TestApi.UserId);
        token.Audience = "another-app";

        await AssertRejected(token);
    }

    [Fact]
    public async Task A_token_from_another_issuer_is_rejected()
    {
        var token = TestKeycloak.CreateTokenDescriptor(TestApi.UserId);
        token.Issuer = "https://another-issuer.test";

        await AssertRejected(token);
    }

    [Fact]
    public async Task A_token_signed_with_another_key_is_rejected()
    {
        var token = TestKeycloak.CreateTokenDescriptor(TestApi.UserId);
        token.SigningCredentials = new SigningCredentials(
            TestKeycloak.CreateSigningKey(),
            SecurityAlgorithms.RsaSha256);

        await AssertRejected(token);
    }

    [Fact]
    public async Task A_token_without_a_user_is_rejected()
    {
        var token = TestKeycloak.CreateTokenDescriptor(TestApi.UserId);
        token.Claims.Remove("sub");

        await AssertRejected(token);
    }

    private async Task AssertRejected(SecurityTokenDescriptor token)
    {
        var client = _testApi.CreateClientWithToken(TestKeycloak.CreateToken(token));

        var response = await GetChores(client);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static Task<HttpResponseMessage> GetChores(HttpClient client)
    {
        return client.GetAsync("/api/chores", TestContext.Current.CancellationToken);
    }
}

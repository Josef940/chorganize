using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Chorganize.Bff.Tests;

public class ApiForwardingTests : IClassFixture<TestBff>
{
    private static readonly TimeSpan LongLifetime = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan AlmostExpired = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan AlreadyExpired = TimeSpan.FromSeconds(-10);

    private readonly TestBff _testBff;
    private readonly HttpClient _browser;

    public ApiForwardingTests(TestBff testBff)
    {
        _testBff = testBff;
        _browser = testBff.CreateBrowser();
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("POST")]
    public async Task The_api_receives_the_access_token_but_not_the_cookie(string method)
    {
        var cookie = await LogIn(LongLifetime, TestTokenEndpoint.ValidRefreshToken);

        var response = await CallApi(cookie, method);

        var expectedCall = new ReceivedApiCall
        {
            Method = method,
            Path = "/api/chores",
            Authorization = $"Bearer {TestBff.AccessTokenFromLogin}",
            Cookie = ""
        };
        Assert.Equal(expectedCall, await ReadReceivedCall(response));
    }

    [Fact]
    public async Task A_call_without_a_session_is_rejected()
    {
        var response = await CallApi(cookie: null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task A_call_without_the_csrf_header_is_rejected()
    {
        var cookie = await LogIn(LongLifetime, TestTokenEndpoint.ValidRefreshToken);
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/chores");
        request.Headers.Add("Cookie", cookie);

        var response = await _browser.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task An_access_token_that_is_about_to_expire_is_refreshed_and_saved()
    {
        var cookie = await LogIn(AlmostExpired, TestTokenEndpoint.ValidRefreshToken);

        var firstCall = await ReadReceivedCall(await CallApi(cookie));
        var secondCall = await ReadReceivedCall(await CallApi(cookie));

        Assert.StartsWith("Bearer refreshed-", firstCall.Authorization);
        Assert.Equal(firstCall.Authorization, secondCall.Authorization);
    }

    [Fact]
    public async Task The_session_ends_when_keycloak_refuses_to_refresh()
    {
        var cookie = await LogIn(AlmostExpired, TestTokenEndpoint.ExpiredRefreshToken);

        var response = await CallApi(cookie);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var setCookieHeader = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.StartsWith("__Host-chorganize=;", setCookieHeader);
    }

    [Fact]
    public async Task The_session_continues_when_keycloak_is_down()
    {
        var cookie = await LogIn(AlmostExpired, TestTokenEndpoint.RefreshTokenWhileKeycloakIsDown);

        var receivedCall = await ReadReceivedCall(await CallApi(cookie));

        Assert.Equal($"Bearer {TestBff.AccessTokenFromLogin}", receivedCall.Authorization);
    }

    [Fact]
    public async Task The_api_is_unavailable_but_the_user_stays_logged_in_when_the_token_expired_while_keycloak_is_down()
    {
        var cookie = await LogIn(AlreadyExpired, TestTokenEndpoint.RefreshTokenWhileKeycloakIsDown);

        var apiResponse = await CallApi(cookie);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, apiResponse.StatusCode);

        var userRequest = new HttpRequestMessage(HttpMethod.Get, "/bff/user");
        userRequest.Headers.Add("Cookie", cookie);
        var userResponse = await _browser.SendAsync(userRequest, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, userResponse.StatusCode);
    }

    private Task<string> LogIn(TimeSpan accessTokenLifetime, string refreshToken)
    {
        return _testBff.LogInAndGetCookie(
            _browser,
            accessTokenLifetime,
            refreshToken,
            TestContext.Current.CancellationToken);
    }

    private async Task<HttpResponseMessage> CallApi(string? cookie, string method = "GET")
    {
        var request = new HttpRequestMessage(new HttpMethod(method), "/api/chores");
        request.Headers.Add("X-Csrf", "1");
        if (cookie != null)
        {
            request.Headers.Add("Cookie", cookie);
        }

        return await _browser.SendAsync(request, TestContext.Current.CancellationToken);
    }

    private static async Task<ReceivedApiCall> ReadReceivedCall(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var receivedCall = await response.Content.ReadFromJsonAsync<ReceivedApiCall>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(receivedCall);
        return receivedCall;
    }
}

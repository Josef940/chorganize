using System.Net;
using System.Net.Http.Json;
using Chorganize.Bff.Sessions;
using Microsoft.AspNetCore.WebUtilities;
using Xunit;

namespace Chorganize.Bff.Tests;

public class SessionTests : IClassFixture<TestBff>
{
    private readonly TestBff _testBff;
    private readonly HttpClient _browser;

    public SessionTests(TestBff testBff)
    {
        _testBff = testBff;
        _browser = testBff.CreateBrowser();
    }

    [Fact]
    public async Task Logging_in_sends_the_user_to_keycloak()
    {
        var response = await _browser.GetAsync("/bff/login", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = GetLocation(response);
        Assert.Equal(TestBff.KeycloakLoginUrl, location.GetLeftPart(UriPartial.Path));

        var query = QueryHelpers.ParseQuery(location.Query);
        Assert.Equal("chorganize-bff", query["client_id"]);
        Assert.Equal("code", query["response_type"]);
        Assert.Equal("https://localhost:7100/signin-oidc", query["redirect_uri"]);
    }

    [Fact]
    public async Task The_user_is_unauthorized_without_a_login()
    {
        var response = await GetUser(cookie: null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task The_user_is_returned_after_a_login()
    {
        var cookie = await LogInAndGetCookie();

        var response = await GetUser(cookie);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<UserResponse>(TestContext.Current.CancellationToken);
        Assert.Equal(new UserResponse { Name = "Test User", Email = "test.user@example.com" }, user);
    }

    [Fact]
    public async Task The_cookie_is_protected_and_does_not_contain_the_tokens()
    {
        var setCookieHeader = await _testBff.LogInAndGetSetCookieHeader(
            _browser,
            TestContext.Current.CancellationToken);

        Assert.Contains("; secure", setCookieHeader);
        Assert.Contains("; httponly", setCookieHeader);
        Assert.Contains("; samesite=strict", setCookieHeader);
        Assert.True(setCookieHeader.Length < TestBff.IdToken.Length);
    }

    [Fact]
    public async Task Logging_out_ends_the_session_in_the_bff_and_in_keycloak()
    {
        var cookie = await LogInAndGetCookie();

        var logoutResponse = await Send(_browser, HttpMethod.Post, "/bff/logout", cookie);

        Assert.Equal(HttpStatusCode.Redirect, logoutResponse.StatusCode);
        var location = GetLocation(logoutResponse);
        Assert.Equal(TestBff.KeycloakLogoutUrl, location.GetLeftPart(UriPartial.Path));

        // The old cookie must stop working, even if somebody has kept a copy of it.
        var userResponse = await GetUser(cookie);
        Assert.Equal(HttpStatusCode.Unauthorized, userResponse.StatusCode);
    }

    [Fact]
    public async Task Another_website_cannot_log_the_user_out()
    {
        // The browser leaves out the cookie when the call comes from another website.
        var response = await Send(_browser, HttpMethod.Post, "/bff/logout", cookie: null);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/", GetLocation(response).ToString());
        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Theory]
    [InlineData("access_denied")]
    [InlineData("server_error")]
    public async Task A_refused_login_returns_to_the_front_page(string error)
    {
        var loginResponse = await _browser.GetAsync("/bff/login", TestContext.Current.CancellationToken);
        var state = QueryHelpers.ParseQuery(GetLocation(loginResponse).Query)["state"].ToString();
        var loginCookies = loginResponse.Headers.GetValues("Set-Cookie").Select(cookie => cookie.Split(';')[0]);

        var response = await Send(
            _browser,
            HttpMethod.Get,
            $"/signin-oidc?error={error}&state={Uri.EscapeDataString(state)}",
            string.Join("; ", loginCookies));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/?loginFailed", GetLocation(response).ToString());
    }

    [Fact]
    public async Task Returning_to_an_old_login_address_returns_to_the_front_page()
    {
        var response = await Send(_browser, HttpMethod.Get, "/signin-oidc?code=old&state=old", cookie: null);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/?loginFailed", GetLocation(response).ToString());
    }

    [Fact]
    public async Task A_session_is_shared_between_bff_nodes()
    {
        var anotherNode = _testBff.CreateBrowserForAnotherNode();
        var cookie = await LogInAndGetCookie();

        var responseAfterLogin = await Send(anotherNode, HttpMethod.Get, "/bff/user", cookie);
        Assert.Equal(HttpStatusCode.OK, responseAfterLogin.StatusCode);

        await Send(anotherNode, HttpMethod.Post, "/bff/logout", cookie);
        var responseAfterLogout = await GetUser(cookie);
        Assert.Equal(HttpStatusCode.Unauthorized, responseAfterLogout.StatusCode);
    }

    private async Task<string> LogInAndGetCookie()
    {
        var setCookieHeader = await _testBff.LogInAndGetSetCookieHeader(
            _browser,
            TestContext.Current.CancellationToken);
        return setCookieHeader.Split(';')[0];
    }

    private Task<HttpResponseMessage> GetUser(string? cookie)
    {
        return Send(_browser, HttpMethod.Get, "/bff/user", cookie);
    }

    private static async Task<HttpResponseMessage> Send(
        HttpClient browser,
        HttpMethod method,
        string path,
        string? cookie)
    {
        var request = new HttpRequestMessage(method, path);
        if (cookie != null)
        {
            request.Headers.Add("Cookie", cookie);
        }

        return await browser.SendAsync(request, TestContext.Current.CancellationToken);
    }

    private static Uri GetLocation(HttpResponseMessage response)
    {
        var location = response.Headers.Location;
        Assert.NotNull(location);
        return location;
    }
}

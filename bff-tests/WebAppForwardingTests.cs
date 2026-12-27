using System.Net;
using Xunit;

namespace Chorganize.Bff.Tests;

public class WebAppForwardingTests : IClassFixture<TestBff>
{
    private readonly HttpClient _browser;

    public WebAppForwardingTests(TestBff testBff)
    {
        _browser = testBff.CreateBrowser();
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/src/main.tsx")]
    public async Task Other_addresses_are_forwarded_to_the_web_app(string path)
    {
        var page = await _browser.GetStringAsync(path, TestContext.Current.CancellationToken);

        Assert.Equal(TestBff.WebAppPage, page);
    }

    [Fact]
    public async Task The_login_cookie_is_not_forwarded_to_the_web_app()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, TestBff.ReceivedCookiePath);
        request.Headers.Add("Cookie", "__Host-chorganize=session");

        var response = await _browser.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var receivedCookie = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Empty(receivedCookie);
    }

    [Fact]
    public async Task Unknown_bff_addresses_are_not_forwarded()
    {
        var response = await _browser.GetAsync("/bff/unknown", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

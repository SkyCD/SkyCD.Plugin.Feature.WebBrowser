using System;
using System.Net;
using SkyCD.Plugin.Feature.WebBrowser.Views;
using Xunit;

namespace SkyCD.Plugin.Feature.WebBrowser.Tests;

public sealed class WebBrowserCookieScopeTests
{
    [Theory]
    [InlineData("ap.magix.com", true)]
    [InlineData(".magix.com", true)]
    [InlineData("magix.com", false)]
    [InlineData(".notmagix.com", false)]
    [InlineData("other.magix.com", false)]
    public void ScopesCookiesToTheSignInHost(string domain, bool expected)
    {
        var cookie = new Cookie("session", "sample", "/", domain);

        Assert.Equal(expected, WebBrowserCookieSession.MatchesDomain(new Uri("https://ap.magix.com/"), cookie));
    }
}

using System;
using SkyCD.Plugin.Feature.WebBrowser.Views;
using Xunit;

namespace SkyCD.Plugin.Feature.WebBrowser.Tests;

public sealed class WebBrowserLocationTests
{
    [Theory]
    [InlineData(" localhost:49191/check ", "https://localhost:49191/check")]
    [InlineData("example.com:8443/path?q=one#two", "https://example.com:8443/path?q=one#two")]
    [InlineData("intranet:8443?mode=test", "https://intranet:8443/?mode=test")]
    [InlineData("intranet:8443#section", "https://intranet:8443/#section")]
    [InlineData("intranet:8443", "https://intranet:8443/")]
    [InlineData("127.0.0.1:49191/check", "https://127.0.0.1:49191/check")]
    [InlineData("[::1]:49191/check", "https://[::1]:49191/check")]
    [InlineData("example.com/check", "https://example.com/check")]
    [InlineData("http://localhost:49191/check", "http://localhost:49191/check")]
    [InlineData("https://localhost:49191/check", "https://localhost:49191/check")]
    [InlineData("about:blank", "about:blank")]
    public void LocationResolvesToExpectedUri(string input, string expected)
    {
        Assert.True(WebBrowserWindow.TryResolveUri(input, out var uri));
        Assert.Equal(new Uri(expected), uri);
    }

    [Theory]
    [InlineData("localhost:65536/check")]
    [InlineData(" ")]
    public void InvalidLocationDoesNotResolve(string input)
    {
        Assert.False(WebBrowserWindow.TryResolveUri(input, out _));
    }
}
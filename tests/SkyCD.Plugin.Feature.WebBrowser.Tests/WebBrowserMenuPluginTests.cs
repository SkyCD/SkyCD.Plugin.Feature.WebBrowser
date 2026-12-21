using SkyCD.SDK.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Menu;
using Microsoft.Extensions.Logging;
using SkyCD.SDK.Localization;
using System.Reflection;
using SkyCD.SDK.Attributes;
using SkyCD.Testing;
using Xunit;

namespace SkyCD.Plugin.Feature.WebBrowser.Tests;

public sealed class WebBrowserMenuPluginTests
{
    [Fact]
    public void PluginAssembly_DeclaresWebBrowserCapabilityAndHostRange()
    {
        var assembly = typeof(WebBrowserMenuPlugin).Assembly;

        Assert.Equal("SkyCD.Plugin.WebBrowser", assembly.GetCustomAttribute<PluginIdAttribute>()?.Id);
        Assert.Equal(3, assembly.GetName().Version?.Major);
        Assert.Equal("3.0.0", assembly.GetCustomAttribute<MinHostVersionAttribute>()?.Version);
        Assert.Equal(3, Version.Parse(assembly.GetCustomAttribute<MaxHostVersionAttribute>()!.Version).Major);
        Assert.True(typeof(IMenuPluginCapability).IsAssignableFrom(typeof(WebBrowserMenuPlugin)));
        var constructor = Assert.Single(typeof(WebBrowserMenuPlugin).GetConstructors());
        Assert.Collection(constructor.GetParameters(),
            parameter => Assert.Equal(typeof(ILogger), parameter.ParameterType),
            parameter => Assert.Equal(typeof(ITranslationService), parameter.ParameterType));
    }

    [Fact]
    public void ContributesTheBrowserCommandAndShipsAnIcon()
    {
        var contribution = Assert.Single(new WebBrowserMenuPlugin(new RecordingLogger()).MenuContributions);
        Assert.Equal("webbrowser.open", contribution.CommandId);
        Assert.Equal("Web Browser", contribution.Title);
        Assert.Equal("Tools", contribution.Location);

        using var icon = typeof(WebBrowserMenuPlugin).Assembly.GetManifestResourceStream("SkyCD.Plugin.Icon.ico");
        Assert.NotNull(icon);
        Assert.True(icon.Length > 0);
    }

    [Fact]
    public async Task ExecuteMenuCommandAsync_NoContextUrl_UsesAboutBlank()
    {
        Uri? launchedUrl = null;
        var plugin = new WebBrowserMenuPlugin((uri, _) =>
        {
            launchedUrl = uri;
            return Task.FromResult(true);
        });

        await plugin.ExecuteMenuCommandAsync("webbrowser.open", new MenuCommandContext());

        Assert.Equal(new Uri("about:blank"), launchedUrl);
    }

    [Fact]
    public async Task ExecuteMenuCommandAsync_InvalidUrl_NotifiesHostAndSkipsLaunch()
    {
        var hostApi = new RecordingHostCommandApi();
        var launchCalled = false;
        var plugin = new WebBrowserMenuPlugin((_, _) =>
        {
            launchCalled = true;
            return Task.FromResult(true);
        });

        await plugin.ExecuteMenuCommandAsync("webbrowser.open", new MenuCommandContext
        {
            Properties = new Dictionary<string, string> { ["url"] = "javascript:alert(1)" },
            HostApi = hostApi
        });

        Assert.False(launchCalled);
        Assert.Single(hostApi.Notifications);
        Assert.Contains("Unsupported URL scheme", hostApi.Notifications[0]);
    }

    [Fact]
    public async Task ExecuteMenuCommandAsync_ValidUrl_LaunchesResolvedUrl()
    {
        Uri? launchedUrl = null;
        var hostApi = new RecordingHostCommandApi();
        var plugin = new WebBrowserMenuPlugin((uri, _) =>
        {
            launchedUrl = uri;
            return Task.FromResult(true);
        });

        await plugin.ExecuteMenuCommandAsync("webbrowser.open", new MenuCommandContext
        {
            Properties = new Dictionary<string, string> { ["url"] = "https://skycd.example/" },
            HostApi = hostApi
        });

        Assert.Equal(new Uri("https://skycd.example/"), launchedUrl);
        Assert.Empty(hostApi.Notifications);
    }

    [Fact]
    public async Task ExecuteMenuCommandAsync_LaunchFailure_NotifiesHost()
    {
        var hostApi = new RecordingHostCommandApi();
        var logger = new RecordingLogger();
        var plugin = new WebBrowserMenuPlugin((_, _) => Task.FromResult(false), logger);

        await plugin.ExecuteMenuCommandAsync("webbrowser.open", new MenuCommandContext
        {
            Properties = new Dictionary<string, string> { ["url"] = "https://skycd.example/" },
            HostApi = hostApi
        });

        Assert.Single(hostApi.Notifications);
        Assert.Contains("Failed to open URL", hostApi.Notifications[0]);
        Assert.Equal((LogLevel.Warning, "The browser window could not open."), Assert.Single(logger.Events));
    }

    [Fact]
    public async Task BrowserFailureUsesLocalizedMessageAndKeepsTheUrl()
    {
        const string url = "https://skycd.example/";
        var hostApi = new RecordingHostCommandApi();
        var plugin = new WebBrowserMenuPlugin((_, _) => Task.FromResult(false),
            translations: new LithuanianTranslations());

        await plugin.ExecuteMenuCommandAsync("webbrowser.open", new MenuCommandContext
        {
            Properties = new Dictionary<string, string> { ["url"] = url },
            HostApi = hostApi
        });

        Assert.Equal($"Nepavyko atverti URL „{url}“.", Assert.Single(hostApi.Notifications));
    }

    private sealed class LithuanianTranslations : ITranslationService
    {
        public IReadOnlyDictionary<string, string> GetTranslations() => new Dictionary<string, string>();

        public string Format(string key, params object[] arguments) => key == "errors.open_failed"
            ? string.Format(CultureInfo.InvariantCulture, "Nepavyko atverti URL „{0}“.", arguments)
            : key;

        public void RegisterCatalog(SkyCD.SDK.Localization.EmbeddedTranslationCatalog catalog) { }

        public System.Collections.Generic.IReadOnlyList<SkyCD.SDK.Capabilities.AutoTranslation.ConfiguredAutomaticTranslator>
            ConfiguredAutomaticTranslators => [];

        public System.Threading.Tasks.Task<string> DoAutomaticTranslatationAsync(string serviceId, string text,
            string? langFrom, string langTo, System.Threading.CancellationToken cancellationToken = default)
            => throw new System.NotSupportedException();
    }

    private sealed class RecordingLogger : ILogger
    {
        public List<(LogLevel Level, string Message)> Events { get; } = [];

        public bool IsEnabled(LogLevel level) => level == LogLevel.Warning;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public void Log<TState>(LogLevel level, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(level))
            {
                Events.Add((level, formatter(state, exception)));
            }
        }
    }
}

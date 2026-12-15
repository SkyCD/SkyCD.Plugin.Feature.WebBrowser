using SkyCD.SDK.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Menu;
using SkyCD.SDK.Capabilities.Logging;
using SkyCD.SDK.Localization;
using SkyCD.Plugin.Feature.WebBrowser.Views;

namespace SkyCD.Plugin.Feature.WebBrowser;

public sealed class WebBrowserMenuPlugin : IMenuPluginCapability
{
    private const string CommandId = "webbrowser.open";
    private static readonly Uri DefaultUrl = new("about:blank", UriKind.Absolute);
    private readonly Func<Uri, CancellationToken, Task<bool>> _launchAsync;
    private readonly ILogger? logger;
    private readonly ITranslationService? translations;

    public WebBrowserMenuPlugin(ILogger logger, ITranslationService? translations = null)
        : this(DefaultLaunchAsync, logger, translations)
    {
    }

    internal WebBrowserMenuPlugin(Func<Uri, CancellationToken, Task<bool>> launchAsync, ILogger? logger = null,
        ITranslationService? translations = null)
    {
        this.logger = logger;
        this.translations = translations;
        _launchAsync = launchAsync ?? throw new ArgumentNullException(nameof(launchAsync));
    }

    public IReadOnlyCollection<MenuContribution> GetMenuContributions() =>
    [
        new(CommandId, "Web Browser", "Tools", Order: 120)
    ];

    public async Task ExecuteMenuCommandAsync(string commandId, MenuCommandContext context,
        CancellationToken cancellationToken = default)
    {
        if (!commandId.Equals(CommandId, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var (isValid, targetUrl, validationError) = ResolveTargetUrl(context);
        if (!isValid)
        {
            await NotifyAsync(context.HostApi, validationError, cancellationToken);
            return;
        }

        var launchSucceeded = await _launchAsync(targetUrl, cancellationToken);
        if (!launchSucceeded)
        {
            logger?.Log(PluginLogLevel.Warning, "The browser window could not open.");
            await NotifyAsync(context.HostApi, FormatError("errors.open_failed", "Failed to open URL '{0}'.", targetUrl), cancellationToken);
        }
    }

    private (bool IsValid, Uri TargetUrl, string ValidationError) ResolveTargetUrl(MenuCommandContext context)
    {
        var candidate = ResolveContextUrl(context.Properties);
        if (string.IsNullOrWhiteSpace(candidate))
        {
            return (true, DefaultUrl, string.Empty);
        }

        if (!Uri.TryCreate(candidate, UriKind.Absolute, out var parsedUrl))
        {
            return (false, DefaultUrl, FormatError("errors.invalid_url", "Invalid URL '{0}'.", candidate));
        }

        if (!IsAllowedScheme(parsedUrl.Scheme))
        {
            return (false, DefaultUrl,
                FormatError("errors.unsupported_scheme",
                    "Unsupported URL scheme '{0}'. Allowed schemes: http, https, about.", parsedUrl.Scheme));
        }

        return (true, parsedUrl, string.Empty);
    }

    private string FormatError(string key, string fallback, object argument) =>
        translations?.Format(key, argument) is { } localized && localized != key
            ? localized
            : string.Format(CultureInfo.InvariantCulture, fallback, argument);

    private static string? ResolveContextUrl(IReadOnlyDictionary<string, string>? properties)
    {
        if (properties is null || properties.Count == 0)
        {
            return null;
        }

        foreach (var (key, value) in properties)
        {
            if (key.Equals("url", StringComparison.OrdinalIgnoreCase))
            {
                return value;
            }
        }

        return null;
    }

    private static bool IsAllowedScheme(string scheme) =>
        scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
        || scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
        || scheme.Equals("about", StringComparison.OrdinalIgnoreCase);

    private static async Task<bool> DefaultLaunchAsync(Uri targetUrl, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            WebBrowserWindow.ShowFor(targetUrl);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static Task NotifyAsync(IHostCommandApi? hostApi, string message, CancellationToken cancellationToken)
    {
        if (hostApi is null)
        {
            return Task.CompletedTask;
        }

        return hostApi.NotifyAsync(message, cancellationToken);
    }
}

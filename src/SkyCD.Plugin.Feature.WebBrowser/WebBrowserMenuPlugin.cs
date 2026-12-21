using SkyCD.SDK.UI;
using System.Linq;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.Plugin.Feature.WebBrowser.Models;
using SkyCD.SDK.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.UI.Menu;
using Microsoft.Extensions.Logging;
using SkyCD.Plugin.Feature.WebBrowser.Views;

namespace SkyCD.Plugin.Feature.WebBrowser;

public sealed class WebBrowserMenuPlugin : IMenuPluginCapability
{
    private const string CommandId = "webbrowser.open";
    private static readonly Uri DefaultUrl = new("about:blank", UriKind.Absolute);
    private readonly Func<Uri, CancellationToken, Task<bool>> _launchAsync;
    private readonly ILogger? logger;
    private readonly ITranslationService? translations;
    private readonly IUserInterfaceService? hostApi;

    public WebBrowserMenuPlugin(ILogger logger, ITranslationService? translations = null, IUserInterfaceService? hostApi = null)
        : this(DefaultLaunchAsync, logger, translations, hostApi)
    {
    }

    internal WebBrowserMenuPlugin(Func<Uri, CancellationToken, Task<bool>> launchAsync, ILogger? logger = null,
        ITranslationService? translations = null, IUserInterfaceService? hostApi = null)
    {
        this.logger = logger;
        this.translations = translations;
        this.hostApi = hostApi;
        _launchAsync = launchAsync ?? throw new ArgumentNullException(nameof(launchAsync));
    }

    public IReadOnlyCollection<IPositionedMenuItem> MenuContributions =>
    [
        new PluginMenuItem(CommandId, "Web Browser", "Tools", Order: 120) { Run = ExecuteAsync }
    ];

    private async Task ExecuteAsync(ICatalog catalog, IReadOnlyCollection<CatalogItem> selection, CancellationToken cancellationToken)
    {
        var (isValid, targetUrl, validationError) = ResolveTargetUrl(catalog, selection);
        if (!isValid)
        {
            await NotifyAsync(hostApi, validationError, cancellationToken);
            return;
        }

        var launchSucceeded = await _launchAsync(targetUrl, cancellationToken);
        if (!launchSucceeded)
        {
            logger?.LogWarning("The browser window could not open.");
            await NotifyAsync(hostApi, FormatError("errors.open_failed", "Failed to open URL '{0}'.", targetUrl), cancellationToken);
        }
    }

    private (bool IsValid, Uri TargetUrl, string ValidationError) ResolveTargetUrl(ICatalog catalog, IReadOnlyCollection<CatalogItem> selection)
    {
        var candidate = (selection.Count == 1 ? ResolveContextUrl(selection.Single().Properties) : null) ?? ResolveContextUrl(catalog.Properties);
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

    private static string? ResolveContextUrl(IReadOnlyDictionary<string, object?>? properties)
    {
        if (properties is null || properties.Count == 0)
        {
            return null;
        }

        foreach (var (key, value) in properties)
        {
            if (key.Equals("url", StringComparison.OrdinalIgnoreCase))
            {
                return value?.ToString();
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

    private static Task NotifyAsync(IUserInterfaceService? hostApi, string message, CancellationToken cancellationToken)
    {
        if (hostApi is null)
        {
            return Task.CompletedTask;
        }

        return hostApi.NotifyAsync(message, cancellationToken);
    }
}

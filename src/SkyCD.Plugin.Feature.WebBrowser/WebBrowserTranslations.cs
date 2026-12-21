using SkyCD.SDK.Localization;
using System;
using SkyCD.SDK.Plugins;

namespace SkyCD.Plugin.Feature.WebBrowser;

public sealed class WebBrowserTranslations : IPluginCapability
{
    public WebBrowserTranslations(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(WebBrowserTranslations).Assembly,
            "SkyCD.Plugin.Feature.WebBrowser.Translations."));
    }
}

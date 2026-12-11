using System;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.Feature.WebBrowser;

public sealed class WebBrowserTranslations : IPluginCapability
{
    public WebBrowserTranslations(ITranslationRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(WebBrowserTranslations).Assembly,
            "SkyCD.Plugin.Feature.WebBrowser.Translations."));
    }
}

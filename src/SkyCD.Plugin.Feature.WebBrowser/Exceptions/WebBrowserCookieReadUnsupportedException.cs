using System;

namespace SkyCD.Plugin.Feature.WebBrowser.Exceptions;

public sealed class WebBrowserCookieReadUnsupportedException()
    : NotSupportedException("The Web Browser runtime cannot read session cookies.");

using System;

namespace SkyCD.Plugin.Feature.WebBrowser.Exceptions;

public sealed class WebBrowserSignInPageLoadException()
    : InvalidOperationException("The Web Browser could not load the sign-in page.");

using System;

namespace SkyCD.Plugin.Feature.WebBrowser.Exceptions;

public sealed class WebBrowserSessionIsolationUnsupportedException()
    : NotSupportedException("The Web Browser runtime cannot isolate the sign-in session.");

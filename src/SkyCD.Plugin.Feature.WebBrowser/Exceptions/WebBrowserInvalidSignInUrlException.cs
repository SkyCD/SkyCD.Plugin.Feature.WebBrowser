using System;

namespace SkyCD.Plugin.Feature.WebBrowser.Exceptions;

public sealed class WebBrowserInvalidSignInUrlException(string parameterName)
    : ArgumentException("The sign-in URL must be an absolute HTTPS URL.", parameterName);

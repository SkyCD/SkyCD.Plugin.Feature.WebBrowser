using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Accounts;

namespace SkyCD.Plugin.Feature.WebBrowser;

public sealed class WebBrowserSignInCapability : IBrowserSignIn
{
    public Task<IReadOnlyList<Cookie>?> SignInAsync(Uri signInUrl,
        Func<IReadOnlyList<Cookie>, CancellationToken, Task<bool>> hasSignedIn, CancellationToken cancellationToken) =>
        WebBrowserCookieSession.SignInAsync(signInUrl, hasSignedIn, cancellationToken);
}

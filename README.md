[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Feature.WebBrowser?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Feature.WebBrowser?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Feature.WebBrowser/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Feature.WebBrowser/plugin-tests.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Feature.WebBrowser/actions/workflows/plugin-tests.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Feature.WebBrowser/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Feature.WebBrowser/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Web Browser

Opens web pages inside SkyCD, so you can look something up without switching to a separate
browser. A **Tools → Web Browser** entry opens a window with a location bar and a **Go** button,
and you type an address, press Enter and read the page. Only web addresses (`http`, `https`) and
SkyCD's own internal pages are accepted; anything else is refused with a short message.

![SkyCD Options dialog with the Web Browser plugin loaded](.github/images/SkyCD.Plugin.Feature.WebBrowser-options.png)

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Web Browser" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.Feature.WebBrowser.3.0.5.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.Feature.WebBrowser/releases).
2. Rename it to `.zip`, extract it, and copy the extracted plugin files into a new folder under
   your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

SkyCD also reads this repository's
[marketplace manifest](https://skycd.github.io/SkyCD.Plugin.Feature.WebBrowser/plugins.json) and
[NuGet service index](https://skycd.github.io/SkyCD.Plugin.Feature.WebBrowser/index.json)
directly, so published versions appear in the marketplace without manual steps.

## Usage

1. Choose **Tools → Web Browser**. The browser window opens on a short start page; the location
   bar shows the default target, `about:blank`.
2. Type an address into the location bar, for example
   `https://en.wikipedia.org/wiki/Main_Page`, and press **Enter** or click **Go**. The page loads
   in the window below the toolbar.
3. A bare host name works too: typing `example.com` opens `https://example.com`.
4. The window opens at 1024×700 and can be shrunk to 640×420. Close it to return to your catalog;
   SkyCD keeps your existing window arrangement.
5. Something else can open a specific page for you by handing the command a `url`, for example
   `https://www.skynews.com/story`. If the address is not absolute, or uses another scheme such as
   `ftp://files`, SkyCD shows `Unsupported URL scheme 'ftp'. Allowed schemes: http, https, about.`
   and the window does not open.

The plugin adds no settings of its own, so **Options → Plugins → Settings** stays as it is.

## API

Other plugins can reuse the plugin's private sign-in window instead of shipping their own browser:

```csharp
IReadOnlyList<Cookie>? cookies = await WebBrowserCookieSession.SignInAsync(
    new Uri("https://example.com/sign-in"),
    (captured, cancellationToken) => Task.FromResult(captured.Count > 0),
    cancellationToken);
```

`SignInAsync` opens the **Web Browser Sign-in** dialog in an isolated session and returns the
cookies scoped to the sign-in host once your callback reports the session as authenticated, or
`null` when the window is closed first. The URL must be absolute and use HTTPS.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Feature.WebBrowser/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: .NET 10; check out [SkyCD](https://github.com/SkyCD/SkyCD) at `main`
  under `.host/SkyCD` (or point the MSBuild property `SkyCDHostRoot` at that checkout);
  restore requires access to the SkyCD GitHub Packages feed.
- Build and test: `dotnet build src/SkyCD.Plugin.Feature.WebBrowser/SkyCD.Plugin.Feature.WebBrowser.csproj -c Release`
  and `dotnet test tests/SkyCD.Plugin.Feature.WebBrowser.Tests/SkyCD.Plugin.Feature.WebBrowser.Tests.csproj -c Release`.

The historical Visual Basic plugin and its MIT license are preserved on the
[legacy-v2 branch](../../tree/legacy-v2). The current plugin is licensed under BSD-2-Clause.
See [LICENSE](LICENSE).
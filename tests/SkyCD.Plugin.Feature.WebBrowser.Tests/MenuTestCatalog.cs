using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Properties;

namespace SkyCD.Plugin.Feature.WebBrowser.Tests;

internal sealed class MenuTestCatalog : ICatalog
{
    public string Id => "catalog";
    public PropertiesCollection Properties { get; } = new();
    public ICatalogItemsCollection Items => throw new NotSupportedException();
    public Task SaveAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    public void Dispose() { }
}

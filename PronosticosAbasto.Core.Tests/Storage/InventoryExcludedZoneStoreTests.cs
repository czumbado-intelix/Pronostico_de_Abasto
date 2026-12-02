using PronosticosAbasto.Core.Storage;

namespace PronosticosAbasto.Core.Tests.Storage;

public sealed class InventoryExcludedZoneStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "pa-tests-" + Guid.NewGuid().ToString("N"));

    [Fact]
    public void Load_respects_user_removed_default_zones()
    {
        var path = Path.Combine(_directory, "inventory-excluded-zones.json");
        Directory.CreateDirectory(_directory);
        File.WriteAllText(
            path,
            """
            {
              "EPA": [
                "ZA23-ZONA ALMACENAJE DE MUELLES EXPEDICION - CLIRO"
              ]
            }
            """);

        var store = new InventoryExcludedZoneStore(["EPA", "Cofersa"], path);

        Assert.Equal(
            ["ZA23-ZONA ALMACENAJE DE MUELLES EXPEDICION - CLIRO"],
            store.GetZonesFor("EPA"));
        Assert.Contains(
            store.GetZonesFor("Cofersa"),
            zone => zone.StartsWith("ZA55", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain("ZA55", File.ReadAllText(path), StringComparison.OrdinalIgnoreCase);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}

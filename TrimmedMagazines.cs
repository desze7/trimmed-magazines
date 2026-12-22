using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;

// hi! :3

namespace desze.TrimmedMagazines;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.desze.trimmedmags";
    public string Name { get; init; } = "desze ⁺ ₊ ˚.⋆ Trimmed Magazines";
    public string Author { get; init; } = "desze";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("2.0.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "CC BY-NC 4.0";
}

[Injectable(TypePriority = OnLoadOrder.PostLoad)]
public class TrimmedMagazines(
    ISptLogger<TrimmedMagazines> logger,
    TemplateTable templateTable) : IOnLoad
{
    private const int TargetHeight = 2;
    private const int MinMagCapacity = 10;
    private const int MaxMagCapacity = 50;

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var itemsChanged = 0;

        foreach (var item in templateTable.Items.Values)
        {
            if (TryTrimMagazine(item))
            {
                itemsChanged++;
            }
        }

        if (itemsChanged > 0)
        {
            logger.LogWithColor(
                $"⁺ ₊ ˚.⋆ Successfully trimmed {itemsChanged} magazines! ヾ(｡>﹏<｡)ﾉﾞ",
                Spectre.Console.Color.DarkSlateGray1);
        }
        else
        {
            logger.Info($"⁺ ₊ ˚.⋆ Trimmed Magazines loaded. No magazines needed trimming.");
        }

        return Task.CompletedTask;
    }

    private static bool TryTrimMagazine(TemplateItem item)
    {
        if (item.Parent != BaseClasses.MAGAZINE)
        {
            return false;
        }

        var properties = item.Properties;
        if (properties is null || properties.Width != 1 || properties.Height is not > TargetHeight)
        {
            return false;
        }

        var capacity = properties.Cartridges?
            .FirstOrDefault(cartridge => cartridge.MaxCount is not null)?
            .MaxCount;

        if (capacity is null ||
            capacity < MinMagCapacity ||
            capacity > MaxMagCapacity)
        {
            return false;
        }

        var heightDelta = properties.Height - TargetHeight;
        properties.Height = TargetHeight;

        if (properties.ExtraSizeDown is > 0)
        {
            properties.ExtraSizeDown = Math.Max(0, properties.ExtraSizeDown - heightDelta);
        }

        return true;
    }
}

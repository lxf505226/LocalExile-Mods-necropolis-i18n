using System.Reflection;
using LocalExile.Client.Sdk;
using LocalExile.Client.Sdk.Engine;

namespace LocalExile.Mods.ZhCnLocalization.Client;

/// <summary>
/// Enables the dedicated Simplified Chinese slot and, while that language is active,
/// replaces an allowlist of native tables with prebuilt Simplified Chinese tables.
/// Work happens once during Load; there is no frame hook.
/// </summary>
public sealed class ZhCnLocalizationClientMod : IClientMod
{
    private const string ResourcePrefix = "zhcn.tables.";
    private const string OverlayPrefix = "data/simplified chinese/";
    // 原版客户端对部分表直接读取 Data 根路径，不读语言目录；这些表还需要在根路径同步注册覆盖层。
    // 词名称表 Words 不在此列：根路径必须保留原生英文列，中文只放在语言目录。
    private static readonly Dictionary<string, string> RootPathTables = new(StringComparer.OrdinalIgnoreCase)
    {
        ["tags.datc64"] = "Data/Tags.datc64",
        ["gemtags.datc64"] = "Data/GemTags.datc64",
        ["leagueinfo.datc64"] = "Data/LeagueInfo.datc64",
        ["currencyitems.datc64"] = "Data/CurrencyItems.datc64",
        ["worldareas.datc64"] = "Data/WorldAreas.datc64",
        ["acts.datc64"] = "Data/Acts.datc64",
        ["atlasvoidstoneslots.datc64"] = "Data/AtlasVoidstoneSlots.datc64",
        ["craftingbenchoptions.datc64"] = "Data/CraftingBenchOptions.datc64",
        ["heistobjectives.datc64"] = "Data/HeistObjectives.datc64",
        ["heistobjectivevaluedescriptions.datc64"] = "Data/HeistObjectiveValueDescriptions.datc64",
        ["heistquestcontracts.datc64"] = "Data/HeistQuestContracts.datc64",
        ["battlepassrewards.datc64"] = "Data/BattlePassRewards.datc64",
    };
    private readonly List<IDisposable> _overlays = [];

    public void Load(IClientContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        Assembly assembly = typeof(ZhCnLocalizationClientMod).Assembly;
        using (Stream? languageStream = assembly.GetManifestResourceStream("zhcn.languages.dat"))
        {
            if (languageStream is null)
                throw new InvalidOperationException("Embedded language table is missing.");
            using var languageBytes = new MemoryStream();
            languageStream.CopyTo(languageBytes);
            _overlays.Add(context.Game.Files.RegisterVirtualFile(
                "data/languages.dat", languageBytes.ToArray(), priority: 100));
        }

        string language = context.Game.DatTables.ActiveLanguage ?? string.Empty;
        if (!IsSimplifiedChinese(language))
            return;

        foreach (string resource in assembly.GetManifestResourceNames())
        {
            if (!resource.StartsWith(ResourcePrefix, StringComparison.Ordinal)
                || !resource.EndsWith(".datc64", StringComparison.OrdinalIgnoreCase))
                continue;
            using Stream? stream = assembly.GetManifestResourceStream(resource);
            if (stream is null)
                continue;
            using var buffer = new MemoryStream();
            stream.CopyTo(buffer);
            if (buffer.Length == 0)
                continue;
            string file = resource[ResourcePrefix.Length..].ToLowerInvariant();
            byte[] tableBytes = buffer.ToArray();
            IDisposable registration = context.Game.Files.RegisterVirtualFile(
                OverlayPrefix + file, tableBytes, priority: 100);
            _overlays.Add(registration);
            // These tables are read from the root Data path by the native client;
            // also register them there so they take effect without a prebuilt cache.
            if (RootPathTables.TryGetValue(file, out string? rootPath))
            {
                _overlays.Add(context.Game.Files.RegisterVirtualFile(
                    rootPath, tableBytes, priority: 100));
            }
        }
    }

    public void Unload()
    {
        foreach (IDisposable registration in _overlays)
            registration.Dispose();
        _overlays.Clear();
    }

    private static bool IsSimplifiedChinese(string language)
    {
        string lang = language.Trim();
        return lang.Equals("zh-Hans", StringComparison.OrdinalIgnoreCase)
            || lang.StartsWith("zh-Hans-", StringComparison.OrdinalIgnoreCase)
            || lang.Equals("zh-CN", StringComparison.OrdinalIgnoreCase)
            || lang.Equals("zh-SG", StringComparison.OrdinalIgnoreCase);
    }
}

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
    private static readonly HashSet<string> RootPathTables = new(StringComparer.OrdinalIgnoreCase)
    {
        "words.datc64",
        "tags.datc64",
        "gemtags.datc64",
        "leagueinfo.datc64",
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
            if (RootPathTables.Contains(file))
            {
                _overlays.Add(context.Game.Files.RegisterVirtualFile(
                    "data/" + file, tableBytes, priority: 100));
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

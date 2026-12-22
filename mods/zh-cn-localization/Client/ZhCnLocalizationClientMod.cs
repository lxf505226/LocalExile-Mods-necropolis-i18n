using System.Reflection;
using LocalExile.Client.Sdk;
using LocalExile.Client.Sdk.Engine;

namespace LocalExile.Mods.ZhCnLocalization.Client;

/// <summary>
/// Replaces a small allowlist of Traditional Chinese native tables with prebuilt
/// Simplified Chinese tables. Work happens once during Load; there is no frame hook.
/// </summary>
public sealed class ZhCnLocalizationClientMod : IClientMod
{
    private const string ResourcePrefix = "zhcn.tables.";
    private const string OverlayPrefix = "data/traditional chinese/";
    private readonly List<IDisposable> _overlays = [];

    public void Load(IClientContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        string language = context.Game.DatTables.ActiveLanguage ?? string.Empty;
        if (!IsSimplifiedChinese(language))
            return;

        Assembly assembly = typeof(ZhCnLocalizationClientMod).Assembly;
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
            string file = resource[ResourcePrefix.Length..];
            IDisposable registration = context.Game.Files.RegisterVirtualFile(
                OverlayPrefix + file.ToLowerInvariant(), buffer.ToArray(), priority: 100);
            _overlays.Add(registration);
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

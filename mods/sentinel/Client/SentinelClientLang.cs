using LocalExile.Client.Sdk;
using LocalExile.Client.Sdk.Engine;

// 双语助手（sentinel 客户端）：优先 ActiveLanguage；社区汉化覆盖英文表时回退扫货币名 CJK（排除假名/谚文）；表未就绪不缓存阴性。
// 客户端本地化表放在 Data/<语言目录>/ 下，目录名是显示名（如 Simplified Chinese）而不是 ActiveLanguage 里的 zh-Hans；
// 传 zh-Hans 会静默回落到英文根表，所以取表时按「实际存在本地化目录」逐个探，并用 IDatTable.Language 反证没落到 English。
namespace LocalExile.Mods.Sentinel.Client;

internal static class SentinelClientLang
{
    static IClientContext? _context;
    static bool _decided, _zh;

    internal static void Init(IClientContext context) => _context = context;

    internal static bool IsZh()
    {
        if (_decided) return _zh;
        try
        {
            var tables = _context?.Game.DatTables;
            if (tables is null) return false;
            string lang = tables.ActiveLanguage ?? "";
            if (lang.Contains("Chinese", StringComparison.OrdinalIgnoreCase) || lang.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
            { _decided = true; return _zh = true; }
            if (!(lang.Length == 0 || lang.Equals("English", StringComparison.OrdinalIgnoreCase) || lang.StartsWith("en", StringComparison.OrdinalIgnoreCase)))
            { _decided = true; return _zh = false; }
            var baseTypes = tables.GetTable("BaseItemTypes");
            if (baseTypes is null) return false;
            bool any = false, sawCjk = false;
            foreach (IDatRow row in baseTypes.Rows)
            {
                any = true;
                string? id = row.GetString("Id");
                if (id is null || !id.StartsWith("Metadata/Items/Currency/", StringComparison.OrdinalIgnoreCase)
                    || id.StartsWith("Metadata/Items/Currency/Mods/", StringComparison.OrdinalIgnoreCase)) continue;
                string? name = row.GetString("Name");
                if (name is null) continue;
                foreach (char ch in name)
                {
                    if ((ch >= '\u3040' && ch <= '\u30FF') || (ch >= '\uAC00' && ch <= '\uD7AF') || (ch >= '\u1100' && ch <= '\u11FF'))
                    { _decided = true; return _zh = false; }
                }
                foreach (char ch in name) if (ch >= '\u4E00' && ch <= '\u9FFF') { sawCjk = true; break; }
            }
            if (!any) return false;
            _decided = true;
            return _zh = sawCjk;
        }
        catch { return false; }
    }

    internal static string T(string en, string zh) => IsZh() ? zh : en;

    static string? _language;                                  // the Data/<folder> this client really has Chinese tables in
    static Dictionary<string, string>? _coreDescriptions;      // base Id -> that core's CurrencyItems Description
    static readonly HashSet<string> Reported = new(StringComparer.Ordinal);

    static void Report(string message)
    {
        if (_context?.Logger is { } logger && Reported.Add(message)) logger.Warn($"[sentinel] {message}");
    }

    /// <summary>The language folder the client actually has localized tables in. ActiveLanguage is the client's internal
    /// name (zh-Hans), but the tables sit in Data/Simplified Chinese/, so a wrong name falls back to English silently.</summary>
    static string? ChineseLanguage()
    {
        if (_language is not null) return _language;
        var tables = _context?.Game.DatTables;
        if (tables is null) return null;
        foreach (string candidate in new[] { "Simplified Chinese", "Traditional Chinese", tables.ActiveLanguage })
        {
            if (string.IsNullOrWhiteSpace(candidate)) continue;
            try
            {
                IDatTable? table = tables.GetTable("BaseItemTypes", candidate);
                if (table is not null && !table.Language.Equals("English", StringComparison.OrdinalIgnoreCase))
                {
                    _language = candidate;
                    return _language;
                }
            }
            catch (Exception ex)
            {
                Report($"'{candidate}' tables could not be opened: {ex.GetType().Name}: {ex.Message}");
            }
        }
        Report($"this client has no Chinese BaseItemTypes folder (active language '{tables.ActiveLanguage}')");
        return null;
    }

    /// <summary>Indexes each currency core's description once, from the same language folder the names come from.</summary>
    static void EnsureDescriptions(string language)
    {
        if (_coreDescriptions is not null) return;
        var tables = _context?.Game.DatTables;
        if (tables is null) return;
        try
        {
            if (tables.GetTable("CurrencyItems", language) is not { } currency) return;
            if (tables.GetTable("BaseItemTypes", language) is not { } baseTypes) return;
            var descriptions = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (IDatRow row in currency.Rows)
            {
                if (row.GetForeignRow("BaseItemTypesKey") is not { } reference || reference > int.MaxValue) continue;
                int index = (int)reference;
                if (index >= baseTypes.RowCount) continue;
                string id = baseTypes.GetRow(index).GetString("Id");
                if (id.Length == 0) continue;
                string text = row.GetString("Description");
                if (text.Length > 0) descriptions[id] = text;
            }
            _coreDescriptions = descriptions;
        }
        catch (Exception ex)
        {
            Report($"core descriptions could not be indexed: {ex.GetType().Name}: {ex.Message}");
        }
    }

    /// <summary>The base item's name in this client's language, or <paramref name="fallback"/> when the table has none.</summary>
    internal static string ItemName(string baseId, string fallback)
    {
        if (!IsZh() || string.IsNullOrEmpty(baseId)) return fallback;
        string? language = ChineseLanguage();
        if (language is null) return fallback;
        try
        {
            if (_context?.Game.DatTables?.FindRowById("BaseItemTypes", baseId, language) is not { } row)
            {
                Report($"BaseItemTypes has no row for '{baseId}' in '{language}'");
                return fallback;
            }
            string name = row.GetString("Name");
            if (name.Length > 0) return name;
            Report($"BaseItemTypes row '{baseId}' has no name in '{language}'");
        }
        catch (Exception ex)
        {
            Report($"the name of '{baseId}' could not be read: {ex.GetType().Name}: {ex.Message}");
        }
        return fallback;
    }

    /// <summary>The core's description in this client's language, or <paramref name="fallback"/> when the table has none.</summary>
    internal static string ItemDescription(string baseId, string fallback)
    {
        if (!IsZh() || string.IsNullOrEmpty(baseId)) return fallback;
        string? language = ChineseLanguage();
        if (language is null) return fallback;
        EnsureDescriptions(language);
        if (_coreDescriptions is { } descriptions && descriptions.TryGetValue(baseId, out string? text) && text.Length > 0)
            return text;
        Report($"CurrencyItems has no description for '{baseId}' in '{language}'");
        return fallback;
    }
}

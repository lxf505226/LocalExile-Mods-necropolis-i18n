using System;
using System.Collections.Generic;

namespace Necropolis;

/// <summary>
/// Shared granular tag and sub-tag filter definitions and matching logic for
/// <c>Coffin Auto-Delete Filter</c> and <c>Delete Coffins by Tags / Sub-tags</c>.
/// Compiled into both <c>necropolis.dll</c> and <c>necropolis.Client.dll</c>.
/// </summary>
public static class NecropolisCoffinFilter
{
    public sealed record SubTagOption(string RuleKey, string Label);

    public sealed record TagGroup(string GroupName, IReadOnlyList<SubTagOption> Options, string? WholeTagKey = null);

    public static readonly IReadOnlyList<TagGroup> Groups = BuildGroups();

    static IReadOnlyList<TagGroup> BuildGroups()
    {
        var list = new List<TagGroup>();

        string[] fullSubTags =
        [
            "Fire", "Cold", "Lightning", "Chaos", "Physical",
            "Life", "Mana", "Defences", "Speed", "Critical",
            "Caster", "Attack", "Gem", "Attribute", "Resistance", "Elemental"
        ];

        foreach (string tag in fullSubTags)
        {
            list.Add(new TagGroup(
                GroupName: tag,
                WholeTagKey: $"tag:{tag}",
                Options:
                [
                    new SubTagOption($"sub:{tag}:Weight", $"{tag} 权重（更多）"),
                    new SubTagOption($"sub:{tag}:Tier", $"{tag} 阶级评级"),
                    new SubTagOption($"sub:{tag}:Scarcer", $"{tag} 更稀有"),
                ]));
        }

        // Minion has Weight and Scarcer in PoE 3.24 (no RarerMinionModWeighting)
        list.Add(new TagGroup(
            GroupName: "召唤物",
            WholeTagKey: "tag:Minion",
            Options:
            [
                new SubTagOption("sub:Minion:Weight", "召唤物权重（更多）"),
                new SubTagOption("sub:Minion:Scarcer", "召唤物更稀有"),
            ]));

        list.Add(new TagGroup(
            GroupName: "前缀/后缀与全局",
            Options:
            [
                new SubTagOption("sub:Global:Tier", "全局词缀阶级评级"),
                new SubTagOption("sub:Global:Prefix", "前缀权重"),
                new SubTagOption("sub:Global:Suffix", "后缀权重"),
                new SubTagOption("sub:Global:Explicit", "+/− 显式词缀"),
                new SubTagOption("sub:Global:iLvl", "+1 物品等级"),
                new SubTagOption("sub:Global:Quality", "品质加成"),
                new SubTagOption("sub:Global:Exclusive", "专属/萦缠词缀"),
                new SubTagOption("sub:Global:Replace", "替换为随机词缀"),
            ]));

        list.Add(new TagGroup(
            GroupName: "重掷",
            Options:
            [
                new SubTagOption("sub:Rerolls:Explicit", "重掷显式数值（保留最佳）"),
                new SubTagOption("sub:Rerolls:Defences", "重掷基底防御"),
                new SubTagOption("sub:Rerolls:Implicits", "重掷隐式词缀"),
                new SubTagOption("sub:Rerolls:HigherBase", "掷出更高等级基底"),
            ]));

        list.Add(new TagGroup(
            GroupName: "插槽与连接",
            Options:
            [
                new SubTagOption("sub:Sockets:Sockets", "重掷插槽"),
                new SubTagOption("sub:Sockets:Links", "重掷连接"),
                new SubTagOption("sub:Sockets:MinLinks", "最少连接插槽"),
            ]));

        list.Add(new TagGroup(
            GroupName: "特殊结果",
            Options:
            [
                new SubTagOption("sub:Outcomes:Fracture", "Fracture"),
                new SubTagOption("sub:Outcomes:Split", "Split"),
                new SubTagOption("sub:Outcomes:Mirror", "Mirror"),
                new SubTagOption("sub:Outcomes:Copy", "额外复制"),
                new SubTagOption("sub:Outcomes:Corrupt", "Corrupt"),
                new SubTagOption("sub:Outcomes:Influence", "塑者/尊者/征服者影响"),
            ]));

        list.Add(new TagGroup(
            GroupName: "Unique",
            WholeTagKey: "tag:Unique",
            Options:
            [
                new SubTagOption("sub:Unique:Perandus", "Perandus"),
                new SubTagOption("sub:Unique:Veruso", "Veruso"),
                new SubTagOption("sub:Unique:Phrecia", "Phrecia"),
                new SubTagOption("sub:Unique:Nevalius", "Nevalius"),
                new SubTagOption("sub:Unique:Grattus", "Grattus"),
            ]));

        list.Add(new TagGroup(
            GroupName: "特殊基底与需求",
            Options:
            [
                new SubTagOption("sub:Bases:Rings", "特殊戒指（裂隙/骸骨/匹配）"),
                new SubTagOption("sub:Bases:Armour", "特殊护甲（攫取/仪式/护盾）"),
                new SubTagOption("sub:Bases:Weapons", "特殊武器（召唤物法杖/劫掠）"),
                new SubTagOption("sub:Bases:Other", "冥河腰带/护符/售价"),
                new SubTagOption("sub:Bases:AttrReq", "属性需求（力量/敏捷/智慧）"),
            ]));

        list.Add(new TagGroup(
            GroupName: "相邻与元数据",
            Options:
            [
                new SubTagOption("sub:Adjacency:RowCol", "行/列效果"),
                new SubTagOption("sub:Adjacency:CorpseEffect", "相邻尸体效果"),
                new SubTagOption("sub:Adjacency:NotConsumed", "尸体不被消耗"),
            ]));

        return list;
    }

    public static string NormalizeRule(string rule)
    {
        if (string.IsNullOrWhiteSpace(rule))
            return string.Empty;

        string trimmed = rule.Trim();
        if (trimmed.Equals("Rarer", StringComparison.OrdinalIgnoreCase) ||
            trimmed.Equals("Tier", StringComparison.OrdinalIgnoreCase) ||
            trimmed.Equals("tag:Rarer", StringComparison.OrdinalIgnoreCase) ||
            trimmed.Equals("tag:Tier", StringComparison.OrdinalIgnoreCase))
        {
            return "Tier Rating";
        }
        if (trimmed.Equals("Cond", StringComparison.OrdinalIgnoreCase) ||
            trimmed.Equals("tag:Cond", StringComparison.OrdinalIgnoreCase))
        {
            return "Scarcer";
        }
        if (trimmed.StartsWith("sub:", StringComparison.OrdinalIgnoreCase))
        {
            if (trimmed.EndsWith(":Rarer", StringComparison.OrdinalIgnoreCase))
                return trimmed[..^":Rarer".Length] + ":Tier";
            if (trimmed.EndsWith(":Cond", StringComparison.OrdinalIgnoreCase))
                return trimmed[..^":Cond".Length] + ":Scarcer";
        }
        return trimmed;
    }

    public static bool MatchesAnyRule(string modId, string modText, IReadOnlyCollection<string>? rules)
    {
        if (rules is null || rules.Count == 0)
            return false;

        foreach (string rule in rules)
        {
            if (MatchesRule(modId, modText, rule))
                return true;
        }
        return false;
    }

    public static bool MatchesRule(string modId, string modText, string rule)
    {
        if (string.IsNullOrWhiteSpace(rule))
            return false;

        ReadOnlySpan<char> ruleSpan = rule.AsSpan();
        if (ruleSpan.StartsWith("tag:", StringComparison.OrdinalIgnoreCase))
        {
            ReadOnlySpan<char> tag = ruleSpan["tag:".Length..];
            if (tag.Equals("Unique", StringComparison.OrdinalIgnoreCase))
            {
                return Has(modId, "Perandus") || Has(modId, "Veruso") || Has(modId, "Phrecia") ||
                       Has(modId, "Nevalius") || Has(modId, "Grattus") || Has(modText, "Unique");
            }
            return MatchesTagName(modId, modText, tag);
        }

        if (!ruleSpan.StartsWith("sub:", StringComparison.OrdinalIgnoreCase))
        {
            if (ruleSpan.Equals("Tier Rating", StringComparison.OrdinalIgnoreCase) ||
                ruleSpan.Equals("Rarer", StringComparison.OrdinalIgnoreCase) ||
                ruleSpan.Equals("Tier", StringComparison.OrdinalIgnoreCase))
            {
                return modId.Equals("ModCondensing", StringComparison.OrdinalIgnoreCase) ||
                       Has(modId, "Rarer") ||
                       Has(modText, "Tier Rating");
            }
            if (ruleSpan.Equals("Scarcer", StringComparison.OrdinalIgnoreCase) ||
                ruleSpan.Equals("Cond", StringComparison.OrdinalIgnoreCase))
            {
                return Has(modText, "Scarcer") ||
                       (Has(modId, "ModCondensing") && !modId.Equals("ModCondensing", StringComparison.OrdinalIgnoreCase));
            }
            return Has(modId, ruleSpan) || Has(modText, ruleSpan);
        }

        ReadOnlySpan<char> rest = ruleSpan["sub:".Length..];
        int colon = rest.IndexOf(':');
        if (colon <= 0 || colon >= rest.Length - 1)
            return false;

        ReadOnlySpan<char> category = rest[..colon];
        ReadOnlySpan<char> sub = rest[(colon + 1)..];

        if (category.Equals("Global", StringComparison.Ordinal))
        {
            if (sub.Equals("Tier", StringComparison.Ordinal))
                return modId.Equals("ModCondensing", StringComparison.OrdinalIgnoreCase) ||
                       (Has(modText, "to Modifier Tier Rating") && !Has(modText, "Fire ") && !Has(modText, "Cold "));
            if (sub.Equals("Prefix", StringComparison.Ordinal)) return Has(modId, "PrefixWeighting");
            if (sub.Equals("Suffix", StringComparison.Ordinal)) return Has(modId, "SuffixWeighting");
            if (sub.Equals("Explicit", StringComparison.Ordinal)) return Has(modId, "AdditionalExplicit") || Has(modId, "MinusExplicit");
            if (sub.Equals("iLvl", StringComparison.Ordinal)) return Has(modId, "ItemLevelPlus");
            if (sub.Equals("Quality", StringComparison.Ordinal)) return Has(modId, "Quality");
            if (sub.Equals("Exclusive", StringComparison.Ordinal)) return Has(modId, "ExclusiveMods");
            if (sub.Equals("Replace", StringComparison.Ordinal)) return Has(modId, "ReplaceWithRandomMod");
            return false;
        }
        if (category.Equals("Rerolls", StringComparison.Ordinal))
        {
            if (sub.Equals("Explicit", StringComparison.Ordinal)) return Has(modId, "RerollExplicitValues");
            if (sub.Equals("Defences", StringComparison.Ordinal)) return Has(modId, "RerollBaseDefences");
            if (sub.Equals("Implicits", StringComparison.Ordinal)) return Has(modId, "RerollImplicits");
            if (sub.Equals("HigherBase", StringComparison.Ordinal)) return Has(modId, "RollBaseTypeHigherLevel");
            return false;
        }
        if (category.Equals("Sockets", StringComparison.Ordinal))
        {
            if (sub.Equals("Sockets", StringComparison.Ordinal)) return Has(modId, "RerollSockets");
            if (sub.Equals("Links", StringComparison.Ordinal)) return Has(modId, "RerollLinks");
            if (sub.Equals("MinLinks", StringComparison.Ordinal)) return Has(modId, "MinSocketsUpTo");
            return false;
        }
        if (category.Equals("Outcomes", StringComparison.Ordinal))
        {
            if (sub.Equals("Fracture", StringComparison.Ordinal)) return Has(modId, "Fracture");
            if (sub.Equals("Split", StringComparison.Ordinal)) return Has(modId, "Split");
            if (sub.Equals("Mirror", StringComparison.Ordinal)) return Has(modId, "Mirror");
            if (sub.Equals("Copy", StringComparison.Ordinal)) return Has(modId, "AdditionalItemChance");
            if (sub.Equals("Corrupt", StringComparison.Ordinal)) return Has(modId, "Corrupt");
            if (sub.Equals("Influence", StringComparison.Ordinal)) return Has(modId, "Influence");
            return false;
        }
        if (category.Equals("Unique", StringComparison.Ordinal))
            return Has(modId, sub);
        if (category.Equals("Bases", StringComparison.Ordinal))
        {
            if (sub.Equals("Rings", StringComparison.Ordinal))
                return Has(modId, "BreachRing") || Has(modId, "BoneRing") || Has(modId, "RingIfMatchingMonster");
            if (sub.Equals("Armour", StringComparison.Ordinal))
                return Has(modId, "GraspingMail") || Has(modId, "SacrificialGarb") ||
                       Has(modId, "RitualArmour") || Has(modId, "WardArmour");
            if (sub.Equals("Weapons", StringComparison.Ordinal))
                return Has(modId, "MinionWand") || Has(modId, "HeistWeapon");
            if (sub.Equals("Other", StringComparison.Ordinal))
                return Has(modId, "StygianVise") || Has(modId, "Talisman") || Has(modId, "SellPriceImplicit");
            if (sub.Equals("AttrReq", StringComparison.Ordinal))
                return Has(modId, "RequiresStr") || Has(modId, "DoesntRequireStr") ||
                       Has(modId, "RequiresDex") || Has(modId, "DoesntRequireDex") ||
                       Has(modId, "RequiresInt") || Has(modId, "DoesntRequireInt");
            return false;
        }
        if (category.Equals("Adjacency", StringComparison.Ordinal))
        {
            if (sub.Equals("RowCol", StringComparison.Ordinal)) return Has(modId, "RowEffect") || Has(modId, "ColumnEffect");
            if (sub.Equals("CorpseEffect", StringComparison.Ordinal)) return Has(modId, "CorpseEffect");
            if (sub.Equals("NotConsumed", StringComparison.Ordinal)) return Has(modId, "CorpsesNotConsumed");
            return false;
        }

        return MatchesSubTagForElemental(modId, modText, category, sub);
    }

    static bool MatchesSubTagForElemental(string modId, string modText, ReadOnlySpan<char> tag, ReadOnlySpan<char> sub)
    {
        if (!MatchesTagName(modId, modText, tag))
            return false;

        if (sub.Equals("Weight", StringComparison.Ordinal))
            return modId.StartsWith("More", StringComparison.OrdinalIgnoreCase) && Has(modId, "ModWeighting");
        if (sub.Equals("Tier", StringComparison.Ordinal))
            return modId.StartsWith("Rarer", StringComparison.OrdinalIgnoreCase) && Has(modId, "ModWeighting");
        if (sub.Equals("Scarcer", StringComparison.Ordinal))
            return Has(modId, "ModCondensing");
        return true;
    }

    static bool MatchesTagName(string modId, string modText, ReadOnlySpan<char> tag)
    {
        // Avoid matching "MinionWand" as elemental Minion tag
        if (tag.Equals("Minion", StringComparison.OrdinalIgnoreCase) && Has(modId, "MinionWand"))
            return false;
        return Has(modId, tag) || Has(modText, tag);
    }

    static bool Has(string source, ReadOnlySpan<char> value) =>
        !string.IsNullOrEmpty(source) && source.AsSpan().Contains(value, StringComparison.OrdinalIgnoreCase);
}

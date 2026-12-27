# -*- coding: utf-8 -*-
"""Regenerate the Simplified Chinese item name table shipped by the server mods.

Source of truth is the client's own `Simplified Chinese/baseitemtypes.datc64`, read with the
layout the server itself uses (src/GameServer.Data/Dat/DatFile.cs): u32 rowCount, rowCount *
rowLength fixed bytes, 8 x 0xBB marker, then the variable-data section whose strings are
UTF-16LE and end in a 4-byte zero.  BaseItemTypes has a 4-byte header, 374-byte rows, and its
Name column sits at offset 32; rows pair one-to-one with Data/client.db (both have 5461 rows).

Usage:  python tools/extract-item-names-zh.py [client.db path] [-o out.cs]

The output is a C# `const string` table (key<TAB>name lines) because the mods are script mods:
they are compiled at run time, so a data file next to the sources is not reliably locatable.
Keys are both the Metadata path and the English display name, so a caller can look up by either.
"""
import json, os, sqlite3, struct, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TABLE = os.path.join(ROOT, "mods", "zh-cn-localization", "client-assets", "data", "Simplified Chinese", "baseitemtypes.datc64")
DEFAULT_DB = os.path.join(ROOT, "..", "Release", "LocalExile-v1.0.0-20852bc-win-x64", "Data", "client.db")
DEFAULT_OUT = os.path.join(ROOT, "mods", "gm-commands", "Server", "ItemNamesZh.cs")

def pairs(db_path):
    data = open(TABLE, "rb").read()
    rows = struct.unpack("<I", data[:4])[0]
    marker = data.find(b"\xbb" * 8)
    row_length = (marker - 4) // rows
    block = data[marker:]

    def text(offset):
        end = block.find(b"\x00\x00\x00\x00", offset)
        if end < 0:
            end = len(block)
        return block[offset:end].decode("utf-16le", "replace")

    out = {}
    connection = sqlite3.connect("file:%s?mode=ro" % db_path.replace("\\", "/"), uri=True)
    for row, ident, name in connection.execute('select _row,"Id","Name" from BaseItemTypes order by _row'):
        at = 4 + row * row_length + 32
        zh = text(struct.unpack("<I", data[at:at + 4])[0])
        if not zh:
            continue
        out[ident] = zh
        if name and name not in out:
            out[name] = zh
    return out

def main():
    args = [a for a in sys.argv[1:] if not a.startswith("-")]
    out_path = DEFAULT_OUT
    if "-o" in sys.argv:
        out_path = sys.argv[sys.argv.index("-o") + 1]
    db_path = args[0] if args else DEFAULT_DB
    table = pairs(db_path)
    # A name or a key with a line break or a tab would break the one-line-per-entry encoding,
    # so those few rows are dropped rather than escaped.
    def clean(s):
        # A tab or a line break would break the one-line-per-entry encoding, and a replacement
        # character means the UTF-16 read of that string was truncated: those rows are dropped so
        # the caller keeps its own (English) name instead of showing a broken one.
        return not any(c in s for c in "\t\r\n\ufffd")

    lines = ["%s\t%s" % (k, v) for k, v in sorted(table.items()) if clean(k) and clean(v)]
    body = "\n".join(lines)
    source = "\n".join([
        "// Simplified Chinese item names, taken from the client's own Simplified Chinese",
        "// BaseItemTypes table and paired row by row with Data/client.db, so every name is the",
        "// official one and none is invented. Regenerate with tools/extract-item-names-zh.py.",
        "// Keys are both the Metadata path and the English display name.",
        "",
        "/// <summary>Official Simplified Chinese item names, for replies that print an item name.</summary>",
        "internal static class ItemNamesZh",
        "{",
        '    const string Raw = @"',
        body.replace('"', '""'),
        '";',
        "",
        "    static Dictionary<string, string>? _map;",
        "",
        "    /// <summary>The Chinese name of <paramref name=\"key\"/> (a Metadata path or an English",
        "    /// display name), or null when the table has none - the caller keeps its own name then.</summary>",
        "    internal static string? Of(string key)",
        "    {",
        "        if (_map is null)",
        "        {",
        "            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);",
        "            foreach (string line in Raw.Split('\\n'))",
        "            {",
        "                int tab = line.IndexOf('\\t');",
        "                if (tab <= 0) continue;",
        "                map[line[..tab]] = line[(tab + 1)..];",
        "            }",
        "            _map = map;",
        "        }",
        "        return _map.TryGetValue(key, out string? name) ? name : null;",
        "    }",
        "}",
        "",
    ])
    open(out_path, "w", encoding="utf-8", newline="\n").write(source)
    print("entries %d -> %s (%d B)" % (len(lines), out_path, os.path.getsize(out_path)))

main()



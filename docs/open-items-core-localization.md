# 待办 · 核心侧汉化（2026-12-27 立项，暂不做）

用户裁定：这两项**先立项、以后再做**，目的是别忘了。两项都不是模组侧漏翻，而是**服务端核心没有语言通道**。

判据基准：模组的 `language` 开关只影响模组自己发的回执；服务端核心（`Path-of-Exile/Modules/**`）
全核心 grep `SimplifiedChinese` / `Language` 均为 **0 命中**，因此核心自己发出的文案恒为英文。

---

## 一、服务端核心英文散文（38 条）

### 现状（2026-12-27 实测）

扫 `Path-of-Exile/Modules/**` 里 `Reply("…")` 且不含中文的散文，共 **38 条**：

| 文件:行 | 原文 |
|---|---|
| `Core/Vendors/VendorsFeature.cs:384` | `Unable to buy: check the price, inventory space and available stock.` |
| `Core/Game/World/Travel.cs:1329` | `You cannot travel to your Hideout from here.` |
| `Core/Game/World/Travel.cs:1374` | `Player not found.` |
| `Core/Game/World/HideoutEditing.cs:41` | `You must be in your own hideout to save its layout.` |
| `Core/Game/Item/ExpandedInventory.cs:50` | `Extra backpack is in recovery mode: …` |
| `Core/Content/Settlers/Operations/VillageShippingService.cs:470` | `Cannot reroll port quotas while a shipment is being finalized.` |

完整 38 条可用脚本复跑（正则：`Reply\(\s*"([^"]{12,})"` 且不含 CJK）。

### 腾讯侧有没有整句

**没有。** 查过：

- `I:\LocalExile\zhcn-localization\tm_simple.json`（**85,348 条**腾讯译料）：`unable to buy` **0 命中**；
- 客户端表 `zh-cn-localization/client-assets/data/Simplified Chinese/clientstrings.datc64`（2.1 MB）：无整句。

真实客户端报"买不了"用的是 `ItemError` 码 / `ClientStrings` 行，不是散文。

### 按腾讯词条拼译（已定稿，等落地）

| 英文原文（腾讯译料里真实存在） | 腾讯简中 |
|---|---|
| `your inventory is full. please stash or discard items to make room` | 你的背包已满，请堆叠或丢弃物品来获得更多空间。 |
| `not enough space to accept this trade` | 没有足够的空间来完成交易 |
| `insufficient currency type` | 没有足够的通货 |
| `not enough portals for entry.` | 时空之门不足，无法进入。 |

`Unable to buy` 拼译为：**`无法购买：请检查价格、背包空间与商人库存。`**

### 两条落地路线（未决）

| 路线 | 做法 | 代价 |
|---|---|---|
| **A** | 给核心新增语言判断（账号/模组设置里读），把 38 条改中文 | 改动落在 `Path-of-Exile` 核心，与上游分叉，每次更新上游要重打补丁 |
| **B** | 能对上客户端 `ClientStrings` / `ItemError` 行的，改发**客户端自带文案**（与 `crucible` 的 Magmatic Ore 修复同一手法：设 `ctx.ErrorCode`） | 不用核心语言机制，玩家看到腾讯官方中文；对不上行的句子只能退回 A |

建议：**B 优先、A 兜底**；先做高频的 `Unable to buy`。

---

## 二、stat / 词缀显示串仍英文

### 实机证据（2026-12-27，`测试Idols`，`zh-Hans`）

```
/idols status -> [神像] 生效词缀：2% increased Maps found in your Maps
```

中文句子里夹着一条**英文 stat 串**，玩家可见。

### 原因（已取证到一半）

服务端把 stat 串按内部 id 拼出来，**没有中文来源**：

| 检索面 | 结果 |
|---|---|
| `zhcn-localization/datc64/` 目录 | 有 `mods.datc64`（35 MB）、`characterpanelstats.datc64`，**没有 `stats.datc64`** |
| 简中客户端包（173 张表） | 有 `mods.datc64`（33 MB），**没有 `stats.datc64`** |

### 还差一步取证（下次开工第一件事）

确认这条串到底来自哪张表 —— `Stats`（stat 名模板）还是 `Mods`（词缀说明），
再决定能不能照 `BaseItemTypes` 那套办法（`datc64` 与 `Data/client.db` 逐行配对）回填。

判据：拿 `Metadata/Mods` 里这条 stat 的 id，去 `mods.datc64` 与候选表里各查一次，
命中即定为来源表；两侧行数与 `rowLength` 一致才允许按行回填（见 `docs/localization-glossary.md`）。

---

## 共同前置条件

两项都卡在同一件事：**服务端/核心侧没有语言通道**。所以谁先做，都要先决定"语言信号从哪来"：

- 模组侧已有现成做法：`data/mods/<id>.json` 的 `language`（`zh-Hans` / `en`），每个模组自己读；
- 核心侧若要走 A，最省事的是复用同一个配置文件，而不是新造一套。

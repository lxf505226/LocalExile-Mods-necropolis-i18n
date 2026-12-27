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

**用户裁定（2026-12-27）：B 优先，B 不适用的走 A。**

B 的判据（已核实）：能表达成 `ItemError` 码、经 `ctx.ErrorCode` 让客户端自己查行的，走 B；
聊天散文（`InstanceChat.ChatLine(string)`，发不了行号）一律走 A。
先做高频的 `Unable to buy`。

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

---

## 订正（2026-12-27，用户追问后重查）

### 原判断 X 错，实为 Y，错在哪

原判断：「有些句子（如"必须在自己藏身处"）没有对应客户端行」—— **错**。
错在查法：只查了 `tm_simple.json`（译料库）与 `clientstrings.datc64` 的**文本 grep**，
没查 `Data/client.db` 的 `ClientStrings` 表（**8,497 行**）并与简中表**逐行配对**。

重查结果 —— 客户端**有**相近行，且简中表逐行对得上：

| 行号 | 英文（`client.db`） | 腾讯简中（`clientstrings.datc64`） |
|---|---|---|
| 4117 | `Your inventory is full. Please stash or discard items to make space.` | 你的背包已满，请堆叠或丢弃物品来获得更多空间。 |
| 4349 | `You must be in your own Hideout to import Hideout templates.` | 必须位于你自己的藏身处才能导入藏身处模板。 |
| 1274 | `This item can only be used in your Hideout.` | 这个商品只能在你的藏身处使用。 |
| 1593 | `Your Hideout` | 你的藏身处 |
| 892 | `Right-click this item then left-click the Map Device in your Hideout to attach the Maven's Beacon.` | 右键点击该物品，再左键点击你藏身处里的地图装置，添加贤主信标。 |

### 简中 ClientStrings 表的规格（可复用的配对法）

| 项 | 读数 |
|---|---|
| `Simplified Chinese/clientstrings.datc64` | rows **8,497**，rowLength **52** |
| `Data/client.db` 的 `ClientStrings` | **8,497** 行，**与简中表行数一致** |
| 文本列起始偏移 | **8**（按候选偏移对 4 个已知行打分，8 命中全部） |
| 结构 | `u32 rowCount` + `rowCount × rowLength` + `8 × 0xBB` + 变长串区（UTF-16LE，4 字节 0 结尾） |

⇒ 与 `BaseItemTypes` 同一套配对法，可以直接按行号回填/核对任何 `ClientStrings` 文案。
⚠ **行数必须保持 8,497**：新增行会让两侧错位，所以只能「改写现有行」，不能插入新行。

### 真正的限制：聊天通道只能发文本，发不了行号

| 通道 | 签名 | 能否发 ClientStrings 行号 |
|---|---|---|
| 聊天 | `InstanceChat.ChatLine(string text)`（全仓 `0x0017` 发送点均如此） | **不能** |
| 物品错误 | `ctx.ErrorCode` → 客户端自己查行（如 `0x0018` 注释里的 `ClientStrings row 1265`） | **能** |

⇒ **B 路线的适用范围要收窄**：只有**能表达成 `ItemError` 码**的拒绝（如 `crucible` 的 Magmatic Ore）
才走得了 B；**纯聊天散文**（`Unable to buy: …` 这类）既不能发行号，客户端补行也没用，
只能走 **A**（给核心加语言判断，把散文改成中文）。

### 结论（更新）

- 立项第一项（38 条核心英文散文）→ **只能走 A**，B 不适用；文案已按腾讯词条定稿。
- 客户端**可以补/改** `ClientStrings` 行，但只对**能按行号显示的通道**（ItemError 等）有意义。

### B 路线已实机验证（2026-12-27，crucible 1.4.3）

`crucible` 的熔岩矿材拒绝就是 B 路线的活样本：模组设 `ctx.Refusal` + `ctx.ErrorCode = 0x1902`，
宿主（`Items.cs:3348-3352`）见 `ErrorCode` 非空即 `SendItemError`，客户端用**自己的字符串**渲染：

```
20:45:46.066 <= 0x0071 use Magmatic Ore on item 826: refused, 无法对此物品使用熔岩矿材。
20:45:46.068 => 0x0018 Failed to apply item: Target is unmodifiable.: 00180096FFFF...
20:45:46.068 => 0x0263 item 2 refused (0x1902): 02638A237E3D...
```

要点：`0x0018` 的文案由**客户端**决定，`zh-Hans` 下显示官方中文，没有臆造；`0x0263` 回显 `0x1902` 让客户端画错误框。
修复前同一动作只有 `refused, ...` 日志、屏幕无提示。

**测试前提**（踩过一次）：`crucible` 是 `"leagues": "listed"`，`GameEvents.Subscribers(player)` 按
`Program.LeagueFor(player)` 过滤（`GameEvents.cs:213-226`）。在**非 Crucible 联盟**的角色上测，会得到
`not handled`（处理器根本没跑），看起来像修复失效。

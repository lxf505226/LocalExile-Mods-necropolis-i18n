# 本地化术语表（中英对照）

> 用途：本交付里所有**玩家可见中文**的唯一用词来源——`mod.json` 的名称与简介、
> `settings.json` 的设置项与下拉项、模组聊天回执、面板与提示文案。
> 改任何一处中文之前先查本表；新增词条必须同时写清来源，禁止同一术语两种译法。

## 来源分级

| 级别 | 含义 | 判定方式 |
|---|---|---|
| **① 客户端简中表** | 游戏自带权威中文 | 在 `Client/Mods/zh-cn-localization/data/Simplified Chinese/*.datc64` 中按 UTF-16LE 命中 |
| **② 模组回执** | 本项目模组自己的中文输出里已在用的词 | 给出 `文件:行号` |
| **③ 新拟** | 无权威源，按语义新译 | 标 ⚠，待日后有官方中文时对齐 |

## 通用 UI

| 英文 | 中文 | 来源 |
|---|---|---|
| Language | 语言 | ③ ⚠ |
| Enabled / Enable | 启用 / 启用状态 | ② `vaalgemmaxmod.cs:90` |
| Drop rate | 掉落率 | ③ ⚠ |
| Usage | 用法 | ② `TopTierOnly.cs:78` |

## 物品与通货

| 英文 | 中文 | 来源 |
|---|---|---|
| Vaal Orb | 瓦尔宝珠 | ① `baseitemtypes.datc64` |
| Skill Gem | 技能宝石 | ① `baseitemtypes.datc64` |
| Item Level | 物品等级 | ① |
| Atlas map | 异界地图 | ① |
| Sacred Orb | 圣洁宝珠 | ③ ⚠（简中表 0 命中） |
| Unique body armour | 传奇胸甲 | ② `Mercenaries326Mod.cs:391` |

## 3.26 佣兵（mercenaries326）

| 英文 | 中文 | 来源 |
|---|---|---|
| Mercenary | 佣兵 | ② 全模组回执 |
| Luminary | 光耀 | ② `Mercenaries326Mod.cs:395`（`光耀小点`） |
| Noble Blood | 贵族之血 | ② `Mercenaries326Mod.cs:392` |
| Oath of Fealty | 效忠誓言 | ② 同上 |
| Golden Glory | 金色荣光 | ② `Mercenaries326Mod.cs:393` |
| Loyal Bodyguard | 忠诚保镖 | ② 同上 |
| Bestowed Knighthood | 受封骑士 | ② `Mercenaries326Mod.cs:394` |
| Legendary Arms | 传奇之兵 | ② 同上 |
| Exile (verb) | 放逐 | ② `Mercenaries326Mod.cs:404` |
| Warrant | 悬赏 | ③ ⚠ |

## 熔炉（crucible）

| 英文 | 中文 | 来源 |
|---|---|---|
| Crucible | 熔炉 | ② 模组名与回执 |
| Crucible Forge | 泰坦熔炉 | ② `CrucibleRemnants.cs:333` |
| Primeval Remnant | 原始遗迹 | ② `CrucibleRemnants.cs:332` |
| Originator Remnant | 起源遗迹 | ② 同上 |
| Geode | 晶簇 | ③ ⚠（README 在用，无官方表） |
| Magmatic Ore | 熔岩矿石 | ③ ⚠ |
| Weapon Passive Tree | 武器天赋树 | ③ ⚠ |

## 神像（idols）

| 英文 | 中文 | 来源 |
|---|---|---|
| Idol | 神像 | ② 模组名 |
| Idol board | 神像板 | ② 回执 |
| Atlas passive tree | 异界天赋树 | ③ ⚠ |
| Legacy of Phrecia | 弗蕾西亚的遗赠 | ③ ⚠ |

## 哨兵（sentinel）

| 英文 | 中文 | 来源 |
|---|---|---|
| Sentinel | 哨兵 | ② 模组名 |
| Sentinel Controller | 哨兵控制器 | ② 回执 |
| Sentinel Assembly | 哨兵装配 | ② 回执 |
| Empowerment | 赋能 | ③ ⚠ |
| Filament | 纤维 | ③ ⚠ |

## 转生（prestige）

| 英文 | 中文 | 来源 |
|---|---|---|
| Prestige | 转生 | ② 模组名 |
| Rank | 阶位 | ③ ⚠ |
| Heirloom | 传家宝 | ③ ⚠ |
| Kitava | 奇塔弗 | ② 回执（`请在本次周目中击败第十章的首领奇塔弗。`） |

## 其他模组

| 英文 | 中文 | 来源 |
|---|---|---|
| Death Recap / Death Summary | 死亡回顾 / 死亡摘要 | ② 模组名与面板标题 |
| Survivors | 沙海幻境 | ② 模组名 |
| Overlay | 覆盖层 | ② 模组名（游戏内覆盖层） |
| Top Tier Only | 仅顶级 | ② 模组名 |
| Vaal Gem Max | 瓦尔宝石满配 | ② 模组名 |
| Zoom | 缩放 | ② `ZoomMod.cs:196` |


## 仅顶级（toptieronly）

| 英文 | 中文 | 来源 |
|---|---|---|
| Status | 启用状态 | ② `TopTierOnly.cs:96` |
| Currency tiers | 通货等阶 | ② `TopTierOnly.cs:98` |
| Ground tiers | 掉落等阶 | ② `TopTierOnly.cs:100` |
| Currency rolls | 通货词缀数值 | ② `TopTierOnly.cs:102` |
| Ground rolls | 掉落词缀数值 | ② `TopTierOnly.cs:104` |
| Crafting bench | 工艺台 | ② `TopTierOnly.cs:106` |
| Uniques | 传奇 | ② `TopTierOnly.cs:108` |
| Implicits | 固定词缀 | ② `TopTierOnly.cs:110` |
| Base percentile | 基底防御百分位 | ② `TopTierOnly.cs:112` |
| Exclude maps | 排除地图 | ② `TopTierOnly.cs:114` |
| Mod Base / Max Rolls / Exclude | 词缀来源 / 满数值 / 排除 | ③ ⚠（分组标题） |


## 第三方模组设置项（仅交付目录，不在本仓库）

这些模组的上游代码不随本仓库维护，中文只落在交付目录的 `settings.json`；
**启动器重装/更新模组会把英文铺回**，需要重跑同步。术语全部为 ③ 新拟，待有官方中文时对齐。

| 模组 | 英文 | 中文 |
|---|---|---|
| petloot | Pickup enabled / radius / Item overrides | 启用拾取 / 拾取半径 / 物品覆盖规则 |
| petloot | Pet gold pickup / movement speed | 宠物拾取金币 / 宠物移动速度 |
| petloot | Common currency preset / Character profiles | 常用通货预设 / 角色配置 |
| mirage | Captive Djinn / Wish / Mirage | 被囚灵怪 / 愿望 / 幻境 |
| mirage | Zarokh / Afarud / Ridan / Rotheld Wardens | 扎洛克 / 阿法鲁德 / 里丹 / 罗瑟德守望者 |
| mirage | Djinn's Cache / Coin of Restoration / Coin of Desecration | 灵怪宝匣 / 复原硬币 / 亵渎硬币 |
| mirage | Astral Chain / Anomaly | 星界锁链 / 异常 |
| liveeconomy | Order slots / Spread / Share of the market | 订单上限 / 价差 / 市场份额 |
| liveeconomy | Patient orders / Trading while away / Oldest rates | 耐心订单 / 离线交易 / 最旧汇率 |
| liveeconomy | Faustus | 浮士德 |
| lootweights | Item quantity / rarity / Item kinds | 物品数量 / 物品稀有度 / 物品类型 |
| playerbots | Bots / Town visitors / Character lifecycle | 机器人 / 城镇访客 / 角色生命周期 |
| necropolis | Coffin / Filled Coffin / Coffin Locker | 灵柩 / 已填充灵柩 / 灵柩储物柜 |
| necropolis | Graveyard adjacency bonus | 墓园相邻加成 |
| afflictionrelics | That Which Was Taken / Wildwood charm | 被取走之物 / Wildwood 护符 |
| currencyaura | Auto-loot / Fragments and keys | 自动拾取 / 碎片与钥匙 |
| skip-campaign | Skip Campaign / Ascendancy Trials | 跳过剧情 / 升华试炼 |
| passivemultiplier | Genesis Tree / Wildwood ascendancy | 起源树 / Wildwood 升华 |
| stashqol | Vendor All / Stash Affinity | 全部出售 / 仓库亲和 |
| loottools | Loot Magnet / Loot Merger | 磁吸 / 地面合并 |
| sockets | Socket mode / Link mode / Largest link group | 插槽模式 / 连接模式 / 最大连接组 |

## 维护流程

1. 新增或修改玩家可见中文：先在**本表**找到对应词条；没有就补一行并写明来源级别。
2. ③ 级词条在有官方中文（客户端表 / 国服数据）后逐条对齐，改完把该行来源升级为 ①。
3. 改完必须重跑审计脚本，判定标准是「余留英文 = 0」：
   - `mod.json` 的 `name` / `description` 含中文；
   - `settings.json` 的每个 `label` / `description` / `options[].label` 含中文。
4. **复发提醒**：启动器里「重新安装 / 更新模组」会把上游英文元数据重新铺回，
   届时需要再跑一遍同步脚本。

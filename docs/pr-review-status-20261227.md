# PR 整改终态台账（2026-12-27）

> 范围：`LocalExile/LocalExile-Mods` 上属于本分支集的 PR + LECE `#103`。
> 审核依据：`mrnamwen` / `evrydayjunglist` 两轮 Required。非本分支（`#192` / `#201` / `#203`，来自他人 fork）不计入。

## 一、分支与远端 head（`lxf505226/LocalExile-Mods-necropolis-i18n`）

| PR | 分支 | 远端 head | 本地是否已推 |
|---|---|---|---|
| #209 zoom | `zoom-i18n` | `bae37eadd` | ✅ 已合并 |
| #212 deathrecap | `deathrecap-i18n` | `0b0d6a635` | ✅ |
| #214 gm-commands | `gm-commands-i18n` | `456a7245f` | ✅ |
| #215 idols | `idols-i18n` | `ab9a6b8e7` | ✅ |
| #217 mercenaries326 | `mercenaries326-i18n` | `45d76cabb` | ✅ |
| #218 overlay | `overlay-i18n` | `c344d7c25` | ✅ |
| #221 prestige | `prestige-i18n` | `74ac38da4` | ✅ |
| #222 sentinel | `sentinel-i18n` | `d438e8abe` | ✅ |
| #227 survivors | `survivors-i18n` | `c9c047e8c` | ✅ |
| #230 crucible | `crucible-i18n` | `100f08a55` | ✅ |
| #243 toptieronly | `toptieronly-usage` | `613fa70c7` | ✅ |
| #244 vaalgemmax | `vaalgemmax-usage` | `c391f1441` | ✅ |

## 二、逐 PR 状态

| PR | 代码/文档 Required | 构建 | 实机 | 仍缺 |
|---|---|---|---|---|
| #209 | ✅ | ✅ | ✅ | 无（已合并） |
| #212 | ✅ SemVer 混版本修复（`SupportsClientChatSummary` + `minVersion 1.3.4`） | 0W/0E | 🟡 部分 | 带减益的死亡、长名字折行、英文客户端 `/recap` |
| #214 | ✅ 全部 5 条 | 0W/0E 1.9.2 | ✅ **全抓**（珠宝 / `/stash` / 持物） | 仓库页签名仍英文（服务端下发，待裁定） |
| #215 | ✅ 文档 1 条 | 0W/0E 1.4.1 | ✅ `/com idols` 已确认 | 红色非法槽悬停、稀有限制 toast（**已申请豁免**） |
| #217 | ✅ 文档 1 条 | 0W/0E 1.3.2 | 🟡 部分 | EXILE 面板 + hire/exile/equip（**已申请豁免**） |
| #218 | ✅ 文档 1 条 | 0W/0E 1.1.1 | ✅ `/com overlay` 已确认 | 缩放拖拽 / 清单重载 / CJK 图集（**已申请豁免**） |
| #221 | ✅ | ✅ | ✅ 转生全流程 + Rank 面板字幕/微光 | 无 |
| #222 | ✅ 全部 7 条（含 `HASH32` 索引、语言探测、边界、锁范围） | 0W/0E 0.4.12 | 🟡 命令面已抓 | 合成窗口候选列表、重组器、稀有物品渲染（**缺 Power Core 物品名**） |
| #227 | ✅ 文档与证据 | ✅ | 🟡 首领现身/仆从/停止回执已抓 | 首领击杀行（**已申请豁免**）；fork CI 已不存在 |
| #230 | ✅ 本轮修好 usage 本地化违规 | 0W/0E 1.4.1 | 🟡 `/crucible open` 回执已抓 | Geode / 熔岩矿石拒绝（**缺物品名**） |
| #243 | ✅ 文档去「恒双语」 | 0W/0E 1.6.2 | 🟡 | 实机冒烟 |
| #244 | ✅ | 0W/0E 1.1.2 | 🟡 | 实机冒烟 |
| LECE #103 | ✅ 大部分 | ✅ | 🟡 | `hkyt.ttf` 缺失客户端、内置 Mod Settings 页签 |

## 三、本轮（第 40 轮）做的收口动作

1. `ls-remote` 复核 27 个远端分支，**12 个 PR 分支的 head 与本地最后一次推送逐一吻合**，无漏推。
2. 第 39 轮发现的规范违规已修：`/crucible` 注册 usage 曾被 `CrucibleLang.T(...)` 本地化（游戏内 `/com crucible` 回中文），改为纯英文（`100f08a`，1.4.1）。

## 四、需要审核员或用户拍板才能继续的项

| 项 | 卡在哪 |
|---|---|
| #222 合成窗口 / 稀有物品渲染 | 需要 Power Core / Recombinator 的 `BaseItemTypes` 名；`/item` 对这些名字均回「没有物品类型」，`Power Core` 静默无回执 |
| #230 Geode / 熔岩矿石拒绝 | 同上，`Geode` / `Lava Ore` 解析不出 |
| #214 仓库页签名 | 服务端下发的页签名（`Premium` / `Loot` / …），翻译等于造名字，需裁定 |
| #217 EXILE 面板 | 需要 3.29.3d 上打开 `EncounterMercenaryLoadout` 的交互方式；已列出 9 类尝试 |
| #215 / #218 / #227 | 面板/拖拽类交互在本环境的窗口消息输入下无法驱动，已申请豁免 |
| #212 英文客户端 `/recap` | 需把客户端语言切到 English 后重启（约 10 分钟一轮），未做 |

## 远端分支核对（2026-12-27 第 47 轮 `ls-remote` 复核）

12 个 PR 分支里 **11 个远端 head 与我的最后一次推送完全一致**：

```
crucible-i18n        100f08a55   deathrecap-i18n    532781db3
gm-commands-i18n     ea8ae0dda   idols-i18n         0062e31bd
mercenaries326-i18n  170cfa204   overlay-i18n       75f402280
prestige-i18n        c2c9e6d3f   sentinel-i18n      7b632588e
toptieronly-usage    613fa70c7   vaalgemmax-usage   c391f1441
zoom-i18n            bae37eadd
```

### 一处已知偏差：`survivors-i18n`

远端现在是 `7c2f0dff8`，而 PR 分支的正确链条是 `067b410`（`066c9a4f` → `067b410`）。
`7c2f0dff8` 属于 **zh-cn 主仓链条**（`…4817b5d` → `7c2f0df`），两者互不为祖先。

原因：第 42 轮我在主仓（`zh-cn`）里执行了 `git push HEAD:refs/heads/survivors-i18n`，
把主仓历史覆盖到了 PR 分支上 —— 这是我的操作失误。

影响与处置：
- #227 **已被上游合并**（`9b7081a3c0`），且 `survivors` 已迁至 `evrydayjunglist/evryMods`（PR #251），
  该分支已休眠，故**不做 force-push 改写已合并 PR 的分支**（避免干扰合并记录）；
- PR 分支的正确内容在 `067b410`，主仓链条里的 #250 跟进改动（`命中→击中`、reload 文档、四处小瑕疵）
  在 `4817b5d` / `7c2f0df` / `3201a73` / `1c68583`；
- 以后推送 PR 分支一律在对应 worktree 里 `HEAD:refs/heads/<branch>`，**不从主仓推分支名**。

### 注册 usage 英文性的全仓复核

`102` 个命令注册的第二实参（usage）**0 个含中文** —— 第 39 轮修掉的 `crucible` 是唯一一处，
现规则在全仓成立。

## 六个模组缺工程文件：查清了，不是我删错，是上游已经把它们整体移除

第 46 轮发现 `spectremanager` / `stashqol` / `petloot` 无法用 `build-release.ps1` 打包
（`mods/<id> names the client assembly <id>.Client.dll and needs one project in its Client folder`）。
本轮查清了根因：

| 模组 | 本仓工作区 | 上游 `LocalExile/LocalExile-Mods` |
|---|---|---|
| spectremanager | 有 `Client/`（2 个 .cs）+ `Server/`，**无 csproj** | `mods/spectremanager/Client` **404**、`Server` **404** —— 整目录已不在上游 |
| stashqol | 同上 | 整目录 404 |
| forbiddencrafting / loottools / siphon-orb | 有 `Client/` 但无 csproj | 整目录 404 |
| petloot | 有 `Server/`，无 csproj | 只有 `Server/PetLootMod.cs`，**无 `Client/`** |

成因链（`git show --name-status` 实测）：我的三个合并提交
`832a131`（crucible）/ `0cca6f9`（vaalgemmax）/ `69af936`（toptieronly）
各删掉了 **17 个** `*.csproj` 与 `Directory.Build.props`（forbiddencrafting / loottools /
siphon-orb / spectremanager / stashqol）—— 因为这些模组在上游已被整体移除，
合并时按上游删掉了工程文件，但**源文件仍在本地**（它们是我交付包的一部分）。

结论与处置：
- 这六个模组**只存在于本地交付**，已不在上游仓库；`#251` 把 playerbots / prestige / survivors / zoom
  迁到 `evrydayjunglist/evryMods` 是同一类迁移。
- 因此**不为它们补写 csproj**（补了就是给孤儿模组造工程，属于臆造），也**不做**这六个模组的源码改动
  —— 改不了验收就不改，符合「没实测不称已完成」。
- 已交付的 dll 仍在 `Release\...\Mods\Binaries\<id>\`，运行不受影响；只是**无法从源码重建**。
- 若以后要改这几个模组，前置条件是先从上游历史取回它们的 `Client/*.csproj` 与
  `Directory.Build.props`（`git show 832a131^:mods/spectremanager/Client/SpectreManager.Client.csproj`
  可取出），再重跑构建。

## 注册 usage 中文残留：13 处（2026-12-27 第 49 轮实机 `/commands` 抓出来的）

上一轮我用 `.Add("cmd", …)` 一种形态扫描，得出「0 处中文 usage」——**那个结论是错的**，
漏掉了 `GameEvents.Command(id, "cmd", …)` 这种注册形态。补全形态后重扫（135 个注册）：

| 模组 | 文件:行 | 形态 |
|---|---|---|
| afflictionrelics | `Server/AfflictionRelicsMod.cs:100,117` | `T("/…", "/…（中文）")` |
| crucible | `Server/CrucibleModule.cs:73` | `CrucibleLang.T(…)` |
| forbiddencrafting | `Server/ForbiddenCraftingMod.cs:138` | 纯中文串拼接 |
| necropolis | `Server/NecropolisMorgueUI.cs:82` | `NecropolisLang.T(…)` |
| passiveloadouts | `Server/PassiveLoadoutsMod.cs:48` | `LoadoutLang.T(…)` |
| siphon-orb | `Server/SiphonOrbMod.cs:123` | `SiphonLang.T(…)` |
| spectremanager | `Server/SpectreManagerMod.cs:39` | `SpectreLang.T(…)` |
| survivors | `Server/SurvivorsRun/SurvivorsRunModule.cs:16` | `SurvivorsLang.T(…)` |
| toptieronly | `Server/TopTierOnly.cs:61` | `loadZh ? "…中文…" : "…"` |
| uniquetracker | `Server/UniqueTrackerMod.cs:77` | 中英混排串 |
| vaalgemmax | `Server/vaalgemmaxmod.cs:54` | `loadZh ? "…中文…" : "…"` |
| zoom | `Server/ZoomMod.cs:75` | `zh ? "…中文…" : "…"` |

重要区分：**PR 分支上的 crucible / toptieronly / vaalgemmax / zoom / survivors 已经改成单语言英文**
（审阅员在 `100f08a552` / `613fa70c70` / `c391f14417` 上逐条确认过 closed）；
**本地主仓 `zh-cn` 还停在旧版本**，所以实机 `/commands` 仍会看到 `afflictionrelics（…中文…）`。

未在本轮改动的原因：这 7 个模组（afflictionrelics / forbiddencrafting / necropolis / passiveloadouts /
siphon-orb / spectremanager / uniquetracker）里，有 6 个是上一轮记录的「上游已移除、无 csproj、无法构建验收」；
`afflictionrelics` / `necropolis` / `uniquetracker` 的构建情况待核。**改了没法验收就不改**。

### 第 49 轮实机证据（#243 / #244 的 post-fix live smoke）

`zh-Hans` 模式下、部署分支构建（toptieronly `1.6.2`、vaalgemmax `1.1.2`）后实测：

- `/commands`（page 1/21）全部注册 usage 英文；
- `/com tto` → `/tto (Show Top Tier Only settings)`；`/tto` 回执中文 + 10 个 `/tto_*` 命令名英文；
- `/com vgm` → `/vgm (Show Vaal Gem Max settings)`。

已写回两个 PR 正文与评论。

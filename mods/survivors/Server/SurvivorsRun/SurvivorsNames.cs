// Official Simplified Chinese names for the area, monster and gem names a run prints. They come from the
// client's own Simplified Chinese WorldAreas / MonsterVarieties / BaseItemTypes tables, paired row by row with
// Data/client.db (same row counts), so every name is the client's and none is invented. Keys are the internal
// id and, for monsters, the English name the run holds.
// `Own` is the only hand-written part: names that exist only in this mod.

namespace GameServer.Modules.Survivors;

/// <summary>Official Chinese names for the strings a run prints, with an English fallback.</summary>
internal static class SurvivorsNames
{
    const string Areas = @"
1_1_1	绝望岩滩
1_1_11_1	怨忿之窟
1_1_11_2	怨忿之窟深处
1_1_2	暮光海滩
1_1_2a	海潮孤岛
1_1_3	炙热盐沼
1_1_3a	恶水池
1_1_4_0	水声之渊
1_1_4_1	海潮地穴
1_1_5	沉寂海崖
1_1_6	碎岩山坡
1_1_7_1	禁灵之狱下层
1_1_7_2	禁灵之狱上层
1_1_8	监狱大门
1_1_9	魅影船墓
1_1_9a	魅影船墓洞穴
1_1_town	狮眼守望
1_2_1	南部森林
1_2_10	织网者巢穴
1_2_11	瓦尔废墟
1_2_12	湿地
1_2_13	惊魂树洞
1_2_14_2	洞穴
1_2_14_3	古金字塔
1_2_15	堕道遗迹
1_2_2	前哨原野
1_2_2a	兽穴
1_2_3	危机叉路
1_2_4	河畔断桥
1_2_5_1	寂静陵墓 1 楼
1_2_5_2	寂静陵墓 2 楼
1_2_6_1	罪孽之殿 1 层
1_2_6_2	罪孽之殿 2 层
1_2_7	河道
1_2_8	北部密林
1_2_9	西部密林
1_2_town	森林营地
1_3_1	萨恩城废墟
1_3_10_1	下水道
1_3_13	乌旗守卫兵营
1_3_14_1	月影神殿 1 层
1_3_14_2	月影神殿 2 层
1_3_15	皇家花园
1_3_17_1	图书馆
1_3_17_2	档案室
1_3_18_1	神权之塔
1_3_18_2	上层神权之塔
1_3_2	贫民窟
1_3_3_1	火葬场
1_3_5	市集地带
1_3_6	黑石陵墓
1_3_7	激战广场
1_3_8_1	日耀神殿 1 层
1_3_8_2	日耀神殿 2 层
1_3_9	不朽海港
1_3_town	萨恩营地
1_4_1	水道遗迹
1_4_2	干涸湖岸
1_4_3_1	漆黑矿坑:第 1 层
1_4_3_2	漆黑矿坑:第 2 层
1_4_3_3	水晶矿脉
1_4_4_1	冈姆的幻境
1_4_4_3	冈姆的堡垒
1_4_5_1	德瑞索的幻境
1_4_5_2	大竞技场
1_4_6_1	巨兽沼泽 1 层
1_4_6_2	巨兽沼泽 2 层
1_4_6_3	育灵之室
1_4_7	奥瑞亚之道
1_4_town	统治者之殿
1_5_1	奴隶深坑
1_5_2	控制区
1_5_3	奥瑞亚广场
1_5_3b	广场遗迹
1_5_4	圣堂高庭
1_5_4b	化作火海的高庭
1_5_5	纯净圣殿
1_5_6	藏古堂
1_5_7	遗物圣所
1_5_8	教堂顶楼
1_5_town	狱卒之塔
1_Labyrinth_AirlockClean	试炼者广场
1_Labyrinth_C_branch	墓穴大厅
1_Labyrinth_C_branch_bottleneck_1	墓穴大厅
1_Labyrinth_C_branch_bottleneck_2	墓穴大厅
1_Labyrinth_C_branch_door	墓穴大厅
1_Labyrinth_C_end	墓穴耳室
1_Labyrinth_C_end_bottleneck	墓穴耳室
1_Labyrinth_C_quad	墓穴门廊
1_Labyrinth_C_quad_bottleneck	墓穴门廊
1_Labyrinth_C_quad_door	墓穴门廊
1_Labyrinth_C_straight	墓穴通道
1_Labyrinth_C_straight_bottleneck	墓穴通道
1_Labyrinth_DG_branch	领地步道
1_Labyrinth_DG_branch_bottleneck_1_#	领地步道
1_Labyrinth_DG_branch_bottleneck_2	领地步道
1_Labyrinth_DG_branch_door	领地步道
1_Labyrinth_DG_end	领地围栏
1_Labyrinth_DG_end_bottleneck_#	领地围栏
1_Labyrinth_DG_quad	领地岔路
1_Labyrinth_DG_quad_bottleneck	领地岔路
1_Labyrinth_DG_quad_door	领地岔路
1_Labyrinth_DG_straight	领地小径
1_Labyrinth_DG_straight_bottleneck	领地小径
1_Labyrinth_EH_block_branch	豪宅大厅
1_Labyrinth_EH_branch	豪宅大厅
1_Labyrinth_EH_branch_bottleneck_1	豪宅大厅
1_Labyrinth_EH_branch_bottleneck_2	豪宅大厅
1_Labyrinth_EH_branch_door	豪宅大厅
1_Labyrinth_EH_end	豪宅耳室
1_Labyrinth_EH_end_bottleneck	豪宅耳室
1_Labyrinth_EH_quad	豪宅门廊
1_Labyrinth_EH_quad_bottleneck	豪宅门廊
1_Labyrinth_EH_quad_door_#	豪宅门廊
1_Labyrinth_EH_straight_#	豪宅过道
1_Labyrinth_EH_straight_bottleneck	豪宅过道
1_Labyrinth_OH_branch	庄园步道
1_Labyrinth_OH_branch_bottleneck_1	庄园步道
1_Labyrinth_OH_branch_bottleneck_2	庄园步道
1_Labyrinth_OH_branch_door	庄园步道
1_Labyrinth_OH_end	庄园围栏
1_Labyrinth_OH_end_bottleneck	庄园围栏
1_Labyrinth_OH_quad_#	庄园岔路
1_Labyrinth_OH_quad_bottleneck	庄园岔路
1_Labyrinth_OH_quad_door_#	庄园岔路
1_Labyrinth_OH_straight	庄园小径
1_Labyrinth_OH_straight_bottleneck	庄园小径
1_Labyrinth_P_branch	病栋大厅
1_Labyrinth_P_branch_bottleneck_1	病栋大厅
1_Labyrinth_P_branch_bottleneck_2	病栋大厅
1_Labyrinth_P_branch_door	病栋大厅
1_Labyrinth_P_end	病栋耳室
1_Labyrinth_P_end_bottleneck	病栋耳室
1_Labyrinth_P_quad	病栋门廊
1_Labyrinth_P_quad_bottleneck	病栋门廊
1_Labyrinth_P_quad_door	病栋门廊
1_Labyrinth_P_straight	病栋过道
1_Labyrinth_P_straight_bottleneck	病栋过道
1_Labyrinth_RT_branch	教堂大厅
1_Labyrinth_RT_branch_bottleneck_1	教堂大厅
1_Labyrinth_RT_branch_bottleneck_2	教堂大厅
1_Labyrinth_RT_branch_door	教堂大厅
1_Labyrinth_RT_end	教堂耳室
1_Labyrinth_RT_end_bottleneck	教堂耳室
1_Labyrinth_RT_quad_#	教堂门廊
1_Labyrinth_RT_quad_bottleneck	教堂门廊
1_Labyrinth_RT_quad_door	教堂门廊
1_Labyrinth_RT_straight	教堂过道
1_Labyrinth_RT_straight_bottleneck	教堂过道
1_Labyrinth_boss_1	升华试炼
1_Labyrinth_boss_1_end	升华试炼
1_Labyrinth_boss_2	升华试炼
1_Labyrinth_boss_2_end	升华试炼
1_Labyrinth_boss_3	升华试炼
1_Labyrinth_boss_3_end_#	升华试炼
1_SideArea10_3	火葬档案室
1_SideArea1_1	奇异洞窟
1_SideArea1_2	隐蔽洞穴
1_SideArea1_3	岩滩凹穴
1_SideArea1_4_	雾岭
1_SideArea1_5	遗忘地牢
1_SideArea1_6	远方谷地
1_SideArea2_1	狭窄溪谷
1_SideArea2_2	秘语之地
1_SideArea2_3	异能树洞
1_SideArea2_4	隐密小径
1_SideArea2_5	隐蔽密室
1_SideArea2_6	秘密实验室
1_SideArea2_7	幽寂矮林
1_SideArea2_8	禁灵之间
1_SideArea3_1	放逐密所
1_SideArea3_10	血咒之园
1_SideArea3_11	尘封长廊
1_SideArea3_12	血迹书廊
1_SideArea3_2	废旧窑炉
1_SideArea3_3	幽闭暗巷
1_SideArea3_4	隐蔽密窖
1_SideArea3_5	圣地秘室
1_SideArea3_6	沉寂船道
1_SideArea3_7	水道密室
1_SideArea3_8	遗落地窖
1_SideArea3_9_	奇术秘所
1_SideArea4_1	遗忘水道
1_SideArea4_2	远古陵墓
1_SideArea4_3	狩猎坑道
1_SideArea4_4	废弃水坝
1_SideArea4_7	苍凉小道
1_SideArea5_2	老旧兵营
1_SideArea5_3_1	封闭地库
1_SideArea5_3_2	幽寂船道
1_SideArea5_4	禁阅档案
1_SideArea5_4b	火化档案
1_SideArea5_5	扭曲审判所
1_SideArea5_6	致命密室
1_SideArea5_7	受限收藏
1_SideArea5_8	小礼拜堂
1_SideArea6_4	光耀池塘
1_SideArea6_6	乌云海崖
1_SideArea7_10	淹水建筑
1_SideArea7_12	禁地神龛
1_SideArea7_4	被封印的贮藏室
1_SideArea8_3	疏散区
1_SideArea8_5	隐蔽高温浴室
1_SideArea8_7	月耀幽室
1_SideArea9_3	流沙之地
1_SideArea9_5	遗忘隔路
1_SideArea9_6	荒芜小岛
1_SideArea9_9	扬尘之崖
2_10_1	教堂顶楼
2_10_2	广场遗迹
2_10_3	化作火海的高庭
2_10_4	亵渎之间
2_10_5	藏骸运河
2_10_6	饲槽
2_10_7	控制区
2_10_8	遗物圣所
2_10_9	藏古堂
2_10_town	奥瑞亚港
2_11_1	堕影庭院
2_11_1_courts	堕影庭院
2_11_2	闹鬼的遗物厅
2_11_atlas	异界图鉴
2_11_endgame_town	卡鲁海滩
2_11_lab	圣堂教团实验室
2_11_lab_trailer	圣堂教团实验室
2_11_reliquary	闹鬼的遗物厅
2_11_town	奥瑞亚
2_6_1	绝望岩滩
2_6_10	河道
2_6_11	湿地
2_6_12	南部森林
2_6_13	怨忿之窟深处
2_6_14	孤岛灯塔
2_6_15	惊海之王的海礁
2_6_2	暮光海滩
2_6_3	海潮孤岛
2_6_4	炙热盐沼
2_6_5	卡鲁要塞
2_6_6	寂默山岭
2_6_7_1	禁灵之狱下层
2_6_7_2	薛朗之塔
2_6_8	监狱大门
2_6_9	西部密林
2_6_town	狮眼守望
2_7_1	河畔断桥
2_7_10	堤道
2_7_11	瓦尔古城
2_7_12_1	坠欲之殿 1 层
2_7_12_2	坠欲之殿 2 层
2_7_2	危机叉路
2_7_3	堕道遗迹
2_7_4	寂静陵墓
2_7_5_1	罪孽之殿 1 层
2_7_5_2	罪孽之殿 2 层
2_7_5_map	马雷格罗的藏身处
2_7_6	兽穴
2_7_7	灰原
2_7_8	北部密林
2_7_9	惊魂树洞
2_7_town	断桥营地
2_8_1	奇迹之墙
2_8_10	帝国平原
2_8_11	日耀广场
2_8_12_1	日耀神殿 1 层
2_8_12_2	日耀神殿 2 层
2_8_13	港湾大桥
2_8_14	隐藏的薄弱之地
2_8_2_1	剧毒管道
2_8_2_2	德瑞的污水坑
2_8_3	月色回廊
2_8_4	贵族花园
2_8_5	古兵工厂
2_8_6	月影广场
2_8_7_1_	月影神殿 1 层
2_8_7_2	月影神殿 2 层
2_8_8	中转码头
2_8_9	稻穗之门
2_8_town	萨恩营地
2_9_1	赤红通道
2_9_10_1	巨兽沼泽
2_9_10_2	育灵之室
2_9_2	斜坡
2_9_3	贫瘠之地
2_9_4	绿洲
2_9_5	巨石丘陵
2_9_6	沸水湖泊
2_9_7	隧道
2_9_8	采石场
2_9_9	精炼厂
2_9_SubareaRefinery	精炼厂隧道
2_9_town	统治者之殿
2_Labyrinth_C_branch	墓穴大厅
2_Labyrinth_C_branch_bottleneck_1	墓穴大厅
2_Labyrinth_C_branch_bottleneck_2	墓穴大厅
2_Labyrinth_C_branch_door	墓穴大厅
2_Labyrinth_C_end	墓穴耳室
2_Labyrinth_C_end_bottleneck	墓穴耳室
2_Labyrinth_C_quad	墓穴门廊
2_Labyrinth_C_quad_bottleneck	墓穴门廊
2_Labyrinth_C_quad_door	墓穴门廊
2_Labyrinth_C_straight	墓穴通道
2_Labyrinth_C_straight_bottleneck	墓穴通道
2_Labyrinth_DG_branch	领地步道
2_Labyrinth_DG_branch_bottleneck_1_#	领地步道
2_Labyrinth_DG_branch_bottleneck_2	领地步道
2_Labyrinth_DG_branch_door	领地步道
2_Labyrinth_DG_end	领地围栏
2_Labyrinth_DG_end_bottleneck_#	领地围栏
2_Labyrinth_DG_quad	领地岔路
2_Labyrinth_DG_quad_bottleneck	领地岔路
2_Labyrinth_DG_quad_door	领地岔路
2_Labyrinth_DG_straight	领地小径
2_Labyrinth_DG_straight_bottleneck	领地小径
2_Labyrinth_EH_branch	豪宅大厅
2_Labyrinth_EH_branch_bottleneck_1	豪宅大厅
2_Labyrinth_EH_branch_bottleneck_2	豪宅大厅
2_Labyrinth_EH_branch_door	豪宅大厅
2_Labyrinth_EH_end	豪宅耳室
2_Labyrinth_EH_end_bottleneck	豪宅耳室
2_Labyrinth_EH_quad	豪宅门廊
2_Labyrinth_EH_quad_bottleneck	豪宅门廊
2_Labyrinth_EH_quad_door_#	豪宅门廊
2_Labyrinth_EH_straight_#	豪宅过道
2_Labyrinth_EH_straight_bottleneck	豪宅过道
2_Labyrinth_OH_branch	庄园步道
2_Labyrinth_OH_branch_bottleneck_1	庄园步道
2_Labyrinth_OH_branch_bottleneck_2	庄园步道
2_Labyrinth_OH_branch_door	庄园步道
2_Labyrinth_OH_end	庄园围栏
2_Labyrinth_OH_end_bottleneck	庄园围栏
2_Labyrinth_OH_quad_#	庄园岔路
2_Labyrinth_OH_quad_bottleneck	庄园岔路
2_Labyrinth_OH_quad_door_#	庄园岔路
2_Labyrinth_OH_straight	庄园小径
2_Labyrinth_OH_straight_bottleneck	庄园小径
2_Labyrinth_P_branch	病栋大厅
2_Labyrinth_P_branch_bottleneck_1	病栋大厅
2_Labyrinth_P_branch_bottleneck_2	病栋大厅
2_Labyrinth_P_branch_door	病栋大厅
2_Labyrinth_P_end	病栋耳室
2_Labyrinth_P_end_bottleneck	病栋耳室
2_Labyrinth_P_quad	病栋门廊
2_Labyrinth_P_quad_bottleneck	病栋门廊
2_Labyrinth_P_quad_door	病栋门廊
2_Labyrinth_P_straight	病栋过道
2_Labyrinth_P_straight_bottleneck	病栋过道
2_Labyrinth_RT_branch	教堂大厅
2_Labyrinth_RT_branch_bottleneck_1	教堂大厅
2_Labyrinth_RT_branch_bottleneck_2	教堂大厅
2_Labyrinth_RT_branch_door	教堂大厅
2_Labyrinth_RT_end	教堂耳室
2_Labyrinth_RT_end_bottleneck	教堂耳室
2_Labyrinth_RT_quad_#	教堂门廊
2_Labyrinth_RT_quad_bottleneck	教堂门廊
2_Labyrinth_RT_quad_door	教堂门廊
2_Labyrinth_RT_straight	教堂过道
2_Labyrinth_RT_straight_bottleneck	教堂过道
2_Labyrinth_boss_1	升华试炼
2_Labyrinth_boss_1_end	升华试炼
2_Labyrinth_boss_2	升华试炼
2_Labyrinth_boss_2_end	升华试炼
2_Labyrinth_boss_3	升华试炼
2_Labyrinth_boss_3_end_#	升华试炼
3_3_8_4	永恒的实验室
3_ClassicTreasury	古藏宝库
3_Labyrinth_C_branch	墓穴大厅
3_Labyrinth_C_branch_bottleneck_1	墓穴大厅
3_Labyrinth_C_branch_bottleneck_2	墓穴大厅
3_Labyrinth_C_branch_door	墓穴大厅
3_Labyrinth_C_end	墓穴耳室
3_Labyrinth_C_end_bottleneck	墓穴耳室
3_Labyrinth_C_quad	墓穴门廊
3_Labyrinth_C_quad_bottleneck	墓穴门廊
3_Labyrinth_C_quad_door	墓穴门廊
3_Labyrinth_C_straight	墓穴通道
3_Labyrinth_C_straight_bottleneck	墓穴通道
3_Labyrinth_DG_branch	领地步道
3_Labyrinth_DG_branch_bottleneck_1_#	领地步道
3_Labyrinth_DG_branch_bottleneck_2	领地步道
3_Labyrinth_DG_branch_door	领地步道
3_Labyrinth_DG_end	领地围栏
3_Labyrinth_DG_end_bottleneck_#	领地围栏
3_Labyrinth_DG_quad	领地岔路
3_Labyrinth_DG_quad_bottleneck	领地岔路
3_Labyrinth_DG_quad_door	领地岔路
3_Labyrinth_DG_straight	领地小径
3_Labyrinth_DG_straight_bottleneck	领地小径
3_Labyrinth_EH_branch	豪宅大厅
3_Labyrinth_EH_branch_bottleneck_1	豪宅大厅
3_Labyrinth_EH_branch_bottleneck_2	豪宅大厅
3_Labyrinth_EH_branch_door	豪宅大厅
3_Labyrinth_EH_end	豪宅耳室
3_Labyrinth_EH_end_bottleneck	豪宅耳室
3_Labyrinth_EH_quad	豪宅门廊
3_Labyrinth_EH_quad_bottleneck	豪宅门廊
3_Labyrinth_EH_quad_door_#	豪宅门廊
3_Labyrinth_EH_straight_#	豪宅过道
3_Labyrinth_EH_straight_bottleneck	豪宅过道
3_Labyrinth_OH_branch	庄园步道
3_Labyrinth_OH_branch_bottleneck_1	庄园步道
3_Labyrinth_OH_branch_bottleneck_2	庄园步道
3_Labyrinth_OH_branch_door	庄园步道
3_Labyrinth_OH_end	庄园围栏
3_Labyrinth_OH_end_bottleneck	庄园围栏
3_Labyrinth_OH_quad_#	庄园岔路
3_Labyrinth_OH_quad_bottleneck	庄园岔路
3_Labyrinth_OH_quad_door_#	庄园岔路
3_Labyrinth_OH_straight	庄园小径
3_Labyrinth_OH_straight_bottleneck	庄园小径
3_Labyrinth_P_branch	病栋大厅
3_Labyrinth_P_branch_bottleneck_1	病栋大厅
3_Labyrinth_P_branch_bottleneck_2	病栋大厅
3_Labyrinth_P_branch_door	病栋大厅
3_Labyrinth_P_end	病栋耳室
3_Labyrinth_P_end_bottleneck	病栋耳室
3_Labyrinth_P_quad	病栋门廊
3_Labyrinth_P_quad_bottleneck	病栋门廊
3_Labyrinth_P_quad_door	病栋门廊
3_Labyrinth_P_straight	病栋小径
3_Labyrinth_P_straight_bottleneck	病栋小径
3_Labyrinth_RT_branch	教堂大厅
3_Labyrinth_RT_branch_bottleneck_1	教堂大厅
3_Labyrinth_RT_branch_bottleneck_2	教堂大厅
3_Labyrinth_RT_branch_door	教堂大厅
3_Labyrinth_RT_end	教堂耳室
3_Labyrinth_RT_end_bottleneck	教堂耳室
3_Labyrinth_RT_quad_#	教堂门廊
3_Labyrinth_RT_quad_bottleneck	教堂门廊
3_Labyrinth_RT_quad_door	教堂门廊
3_Labyrinth_RT_straight	教堂过道
3_Labyrinth_RT_straight_bottleneck	教堂过道
3_Labyrinth_boss_1	升华试炼
3_Labyrinth_boss_1_end	升华试炼
3_Labyrinth_boss_2	升华试炼
3_Labyrinth_boss_2_end_#	升华试炼
3_Labyrinth_boss_3	升华试炼
3_Labyrinth_boss_3_end	升华试炼
3_ProphecyBoss	苍白议会
3_TalismanBoss	狼王巢穴
Abandoned Citadel	遗弃的城堡
Abandoned Dam	废弃水坝
Abandoned Port	废弃海港
Abomination	憎恨之地
Absence of Mercy and Empathy	断情绝境
Absence of Patience and Wisdom	无耐亦无智
Absence of Symmetry and Harmony	无和亦无谐
Absence of Value and Meaning	缥缈幻境
AbyssLeague	绝望深渊
AbyssLeague2	绝望深渊
AbyssLeagueBoss	绝望深渊
AbyssLeagueBoss2	绝望深渊
AbyssLeagueBoss3	暗光深坑
Abyssal Chamber	深渊密室
Abyssal Depths	无尽黑渊
Abyssal Sanctum	深渊圣地
Abyssal Span	深渊之城
Academy	恶灵学院
Acid Caverns	强酸洞穴
Acton's Nightmare	轮回的梦魇
AfflictionTown10	妄想奥瑞亚
AfflictionTown4	歇斯底之门
AfflictionTown6	疯眼守望
AfflictionTown7	狂喜之桥
AfflictionTown8	癔症营地
Al-Hezmin, The Hunter	猎人阿尔赫兹敏
All at Sea Hideout	藏身处：无垠之海
Alleyways	危城巷弄
Alluring Pool	诱人之池
Alpine Hideout	实验藏身处
Alpine Plateau Hideout	藏身处：高山高原
Altered Distant Memory	改变的遥远回忆
Ancestral Hideout	藏身处：先祖
Ancient Catacomb	远古陵墓
Ancient City	远古之城
Ancient Reliquary	古藏宝库
AnyAfflictionEndgameArea	梦魇拟像
Apex of Divinity Hideout	藏身处：神圣巅峰
Arachnid Nest	异蛛巢穴
Arachnid Tomb	灵虫墓穴
Arboreal Hideout	树栖藏身处
Arcade	崩坏长廊
Arcane Chambers	奇术秘所
Arcane Isle Hideout	藏身处：秘法岛
Archive Reliquary	档案圣物厅
Arena	竞技场
Arid Lake	荒芜湖域
Arkhon's Vault	首席院士宝库
Armoury	装备库
Arsenal	古兵工厂
Ashen Wood	旱木林地
Aspirant's Trial	升华试炼
Aspirants' Plaza	试炼者广场（难度较大，建议高于当前地图等级5级后尝试）
Atlas Hideout	藏身处：异界图鉴
AtlasExilesBoss1	圣战者殿堂
AtlasExilesBoss1Uber	圣战者殿堂
AtlasExilesBoss2	救赎者之鹰巢
AtlasExilesBoss2Uber	救赎者之鹰巢
AtlasExilesBoss3	猎人的伏击
AtlasExilesBoss3Uber	猎人的伏击
AtlasExilesBoss4	督军之护
AtlasExilesBoss4Uber	督军之护
AtlasExilesBoss5	风暴之眼
AtlasExilesZana	遗弃的城堡
Atoll	滨海山丘
Augmented Distant Memory	增强的遥远回忆
AzmeriLeagueArea	维里迪安荒林
AzmeriLeagueBoss	虚无症结
AzmeriLeagueIntroTunnel	扭曲地穴
Azurite Cavern Hideout	藏身处：蓝晶洞穴
Azurite Mine	蓝晶矿坑
Azurite Mine Encampment	蓝晶矿坑营地
Backstreet Hideout	暗巷藏身处
Baleful Hideout	罪孽藏身处
Baran, The Crusader	圣战者巴兰
Barrows	山林秘穴
Basilica	神圣大教堂
Basilica Annex	教堂耳室
Basilica Atrium	教堂门廊
Basilica Halls	教堂大厅
Basilica Passage	教堂过道
Battle-scarred Hideout	战痕藏身处
Battleground Graves	战地坟茔
Bazaar	远古市集
Beach	危岩海滩
Beach Landing	裂隙登陆点
Beacon of Salvation Hideout	藏身处：救赎灯塔
Belfry	钟楼
BestiaryLeague_BirdBoss	萨奇沃之所
BestiaryLeague_CrabBoss	克林斯昂之峡
BestiaryLeague_ScorpBoss	费努姆斯之巢
BestiaryLeague_TigerBoss	法瑞尔之穴
BetrayalLaboratory1	辛迪加实验室
BetrayalLaboratory10	辛迪加实验室
BetrayalLaboratory2	辛迪加实验室
BetrayalLaboratory3	辛迪加实验室
BetrayalLaboratory4	辛迪加实验室
BetrayalLaboratory5	辛迪加实验室
BetrayalLaboratory6	辛迪加实验室
BetrayalLaboratory7	辛迪加实验室
BetrayalLaboratory8	辛迪加实验室
BetrayalLaboratory9	辛迪加实验室
BetrayalMastermindFight	主脑之巢
BetrayalSafeHouseAssassins	辛迪加秘巢
BetrayalSafeHouseCaravan	辛迪加秘巢
BetrayalSafeHouseFortress	辛迪加秘巢
BetrayalSafeHouseLaboratory	辛迪加秘巢
BetrayalStoryVault	隐秘宝库
Beyond	超越
Black Void Hideout	藏身处：漆黑虚空
Blackguard Salute	乌旗守卫的致敬
Blind Alley	幽闭暗巷
Bloodreaver Manor Hideout	藏身处：血劫者庄园
Bloodsoaked Hideout	藏身处 - 月影神殿（大）
Bluffs	峭壁
Bog	瘴气泥沼
Bone Crypt	古石陵墓
Boundless Skies Hideout	藏身处：无顶之空
Bramble Valley	黑棘谷地
BreachBossChaos	夏乌拉领域
BreachBossChaos2	夏乌拉之域
BreachBossChaos3	夏乌拉之域
BreachBossChaos4	夏乌拉之域
BreachBossChaos5	夏乌拉之域
BreachBossCold	托沃领域
BreachBossCold2_	托沃之域
BreachBossCold3	托沃之域
BreachBossCold4	托沃之域
BreachBossCold5	托沃之域
BreachBossFire	索伏领域
BreachBossFire2	索伏之域
BreachBossFire3	索伏之域
BreachBossFire4	索伏之域
BreachBossFire5	索伏之域
BreachBossLightning	艾许领域
BreachBossLightning2	艾许之域
BreachBossLightning3	艾许之域
BreachBossLightning4	艾许之域
BreachBossLightning5	艾许之域
BreachBossPhysical	乌尔尼多领域
BreachBossPhysical2	乌尔尼多之域
BreachBossPhysical3	乌尔尼多之域
BreachBossPhysical4	乌尔尼多之域
BreachBossPhysical5	乌尔尼多之域
Brutal Hideout	野蛮藏身处
Bunker	堡垒
Burial Chambers	幽闭墓领
Caer Blaidd, Wolfpack's Den	塞尔.布雷德狼穴
Cage	恶念牢笼
Caldera	寂灵之渊
Canyon	炙阳峡谷
Carcass	恶臭死域
Cartographer's Hideout	制图师藏身处
Castle Ruins	幽影遗址
Cataclysmic Hideout	藏身处：天灾余生
Cavernous Hideout	藏身处 - 洞窟（大）
Celestial Hideout	众星藏身处
Celestial Nebula Hideout	藏身处：众星之云
Cells	幽魂监牢
Cemetery	晨曦墓地
Chambers of Impurity	不净之殿
Champion's Hideout	勇士藏身处
Channel	秘密通道
Character Select	角色选择
CharacterSelect	角色选择
Chateau	古堡
Chayula's Domain	夏乌拉领域
ChayulaLeague	守护者修道院
ChayulaLeagueTower	裂隙巢穴堡垒
ChayulaLeagueTowerBoss	裂隙巢穴群落
Chittering Chamber	极寒密室
Chiyou Hideout	兵主蚩尤藏身处
Citadel	幽闭城塞
City Square	城中广场
Civic Square Hideout	藏身处：市民广场
ClassicTreasury_2	尘封圣物厅
ClassicTreasury_Cosmic	虚空血脉圣物厅
ClassicTreasury_Vaal	瓦尔遗物厅
Clouded Ledge	乌云海崖
Clouded Ridge	雾岭
Coastal Hideout	海岸藏身处
Cold River	寒霜之河
Colonnade	激战柱廊
Colosseum	大决斗场
Combat Capacity Test Chamber	战斗能力测试所
Concealed Caldarium	隐蔽高温浴室
Concealed Cavity	隐蔽洞穴
Conservatory	古塔内堂
Convent of the Twins' Flame	双炎修道院
Coral Forest	珊瑚密林
Coral Hideout	珊瑚藏身处
Coral Reef	珊瑚暗礁
Coral Ruins	珊瑚遗迹
Core	核心
Corrupted Hideout	腐化藏身处
Cortex	脑层
Cosmic Reliquary	宇宙圣物厅
Cosmic Turtle Hideout	藏身处：星界神龟
Courthouse	失序教院
Courtyard	奇术之庭
Courtyard of Wasting	荒废之庭
Covered-up Hollow	异能树洞
Coves	疾风峡湾
Craiceann's Cove	克林斯昂之峡
Crater	陨坑
Cremated Archives	火化档案
Crimson Temple	玫红神殿
Crimson Township	绯红小镇
Crucible Hideout	藏身处：贤主
Crucible of Spirit	灵魂坩埚
CrucibleLeagueArea	泰坦熔炉
CrucibleLeagueAreaUber	泰坦熔炉
Crusader's Sanctum	圣战者殿堂
Crux of Nothingness	虚无症结
Crystal Ore	冰冷通道
Cursed Crypt	咒怨陵墓
DGRMulti	多元试炼
Darbel's Promise	达贝尔的诺言
Daresso's Dream	德瑞索的幻境
Dark Forest	夜语幽林
Darnaw's Landing	达诺的登陆点
Death and Taxes	亡者之财
Deathly Chambers	致命密室
Decaying Reliquary	腐烂圣物厅
DeepwaterCoralForest	珊瑚密林
DeepwaterCoralReef	珊瑚暗礁
DeepwaterEncounter	无底深渊
DeepwaterEncounterVoyage	无底深渊
DeepwaterHub	君临号
DeepwaterSandy	金沙海床
DeepwaterThermalVents	热泉裂口
Defiled Cathedral	不洁教堂
DelveBossLich	深渊圣地
DelveBossProtoVaal	原始城堡
DelveBossVaal	瓦尔枢纽
DelveChamberAbyss	深渊密室
DelveChamberProtoVaal	原始密室
DelveChamberVaal	瓦尔废墟密室
Delve_AbyssalCity	深渊之城
Delve_AbyssalCity2	深渊之城
Delve_AbyssalCity3	深渊之城
Delve_AbyssalCity4	深渊之城
Delve_AbyssalCity5	深渊之城
Delve_AbyssalCity6	深渊之城
Delve_AbyssalCity7	深渊之城
Delve_AbyssalCity8	深渊之城
Delve_AbyssalDepths	无尽黑渊
Delve_AbyssalDepths2	无尽黑渊
Delve_AbyssalDepths3	无尽黑渊
Delve_AbyssalDepths4	无尽黑渊
Delve_AbyssalDepths5	无尽黑渊
Delve_AbyssalDepths6	无尽黑渊
Delve_AbyssalDepths7	无尽黑渊
Delve_AbyssalDepths8	无尽黑渊
Delve_Caverns	孢子洞穴
Delve_Caverns2	孢子洞穴
Delve_Caverns3	孢子洞穴
Delve_Caverns4	孢子洞穴
Delve_Caverns5	孢子洞穴
Delve_Caverns6	孢子洞穴
Delve_Caverns7	孢子洞穴
Delve_Caverns8	孢子洞穴
Delve_Empty	蓝晶矿坑
Delve_Endless	蓝晶矿坑营地
Delve_Hub	蓝晶矿坑营地
Delve_IceCaves	冰封空谷
Delve_IceCaves2	冰封空谷
Delve_IceCaves3	冰封空谷
Delve_IceCaves4	冰封空谷
Delve_IceCaves5	冰封空谷
Delve_IceCaves6	冰封空谷
Delve_IceCaves7	冰封空谷
Delve_IceCaves8	冰封空谷
Delve_Main	蓝晶矿坑
Delve_Mantle	熔岩裂隙
Delve_Mantle2	熔岩裂隙
Delve_Mantle3	熔岩裂隙
Delve_Mantle4	熔岩裂隙
Delve_Mantle5	熔岩裂隙
Delve_Mantle6	熔岩裂隙
Delve_Mantle7	熔岩裂隙
Delve_Mantle8	熔岩裂隙
Delve_Mines	蓝晶矿坑
Delve_Mines2	蓝晶矿坑
Delve_Mines3	蓝晶矿坑
Delve_Mines4	蓝晶矿坑
Delve_Mines5	蓝晶矿坑
Delve_Mines6	蓝晶矿坑
Delve_Mines7	蓝晶矿坑
Delve_Mines8	蓝晶矿坑
Delve_PetrifiedForest	石化森林
Delve_PetrifiedForest2	石化森林
Delve_PetrifiedForest3	石化森林
Delve_PetrifiedForest4	石化森林
Delve_PetrifiedForest5	石化森林
Delve_PetrifiedForest6	石化森林
Delve_PetrifiedForest7	石化森林
Delve_PetrifiedForest8	石化森林
Delve_ProtoVaalRuins	原始要塞
Delve_ProtoVaalRuins2	原始要塞
Delve_ProtoVaalRuins3	原始要塞
Delve_ProtoVaalRuins4	原始要塞
Delve_ProtoVaalRuins5	原始要塞
Delve_ProtoVaalRuins6	原始要塞
Delve_ProtoVaalRuins7	原始要塞
Delve_ProtoVaalRuins8	原始要塞
Delve_SubmergedPassage	硫磺蚀岸
Delve_SubmergedPassage2	硫磺蚀岸
Delve_SubmergedPassage3	硫磺蚀岸
Delve_SubmergedPassage4	硫磺蚀岸
Delve_SubmergedPassage5	硫磺蚀岸
Delve_SubmergedPassage6	硫磺蚀岸
Delve_SubmergedPassage7	硫磺蚀岸
Delve_SubmergedPassage8	硫磺蚀岸
Delve_VaalRuins	瓦尔哨站
Delve_VaalRuins2	瓦尔哨站
Delve_VaalRuins3	瓦尔哨站
Delve_VaalRuins4	瓦尔哨站
Delve_VaalRuins5	瓦尔哨站
Delve_VaalRuins6	瓦尔哨站
Delve_VaalRuins7	瓦尔哨站
Delve_VaalRuins8	瓦尔哨站
Descent1	费西亚郊区
Descent10	废弃遗址
Descent11	守护者的避难所
Descent12	英雄大厅
Descent13	亵渎神龛
Descent14	恶魔神龛
Descent15	地狱火神龛
Descent2	费西亚之心
Descent2_1	入口大厅
Descent2_10	内部大厅 1 楼
Descent2_11	内部大厅 2 楼
Descent2_12	内部大厅 3 楼
Descent2_12_boss	核心
Descent2_2_1	呢喃大厅
Descent2_2_2	嘶哑大厅
Descent2_3	刺耳大厅
Descent2_3_boss	异教神坛
Descent2_3_side1	冰冻大厅
Descent2_4	混乱地牢
Descent2_5_1	死灵地牢
Descent2_5_2	空心洞穴
Descent2_6_1	闹鬼的地牢
Descent2_6_1_side1	信仰方尖碑
Descent2_6_2	燃烧的洞穴
Descent2_6_2_side1	贪婪大厅
Descent2_6_boss	牢笼
Descent2_7	死灵地穴
Descent2_8_1	恶魔地穴
Descent2_8_2	迷蒙的地穴
Descent2_9_1	灰烬地穴
Descent2_9_2	风暴山脊
Descent2_9_3	冰封洞穴
Descent2_9_boss1	闪亮地穴
Descent2_9_boss2	闪亮洞窟
Descent3	失落大教堂
Descent4	凡人的坟墓
Descent5	蜘蛛坟墓
Descent6	雕像的坟墓
Descent7	冷冻的深渊
Descent8	猴子洞窟
Descent9	魔侍洞穴
Desert	贫瘠之地
Desert Hideout	荒漠藏身处
Desert Ruins	沙漠废墟
Desert Spring	荒漠绿洲
Desert of Dementia	愚昧沙漠
Design	钓鱼测试
Desolate Isle	荒芜小岛
Desolate Track	苍凉小道
Dig	掘地之牢
Distant Memory	遥远回忆
Disused Furnace	废旧窑炉
Divided Hideout	分割藏身处
Doedre's Cesspool	德瑞的污水坑
Domain Crossing	领地岔路
Domain Enclosure	领地围栏
Domain Path	领地小径
Domain Walkways	领地步道
Domain of Timeless Conflict	永战之域
Doomguard Hideout	末日骑士藏身处
Doryani's Machinarium	多里亚尼的迷城
Downtown Hideout	藏身处 - 市场（大）
Dried Riverbed	干枯河床
Drox, The Warlord	督军狄洛克斯
Dry Sea	干枯之海
Dunes	暮色沙丘
Dungeon	禁魂炎狱
Dusty Bluff	扬尘之崖
Eclipsed Hideout	日蚀藏身处
EndGame_Labyrinth_C_branch	墓穴大厅
EndGame_Labyrinth_C_branch_bottleneck_1	墓穴大厅
EndGame_Labyrinth_C_branch_bottleneck_2	墓穴大厅
EndGame_Labyrinth_C_branch_door	墓穴大厅
EndGame_Labyrinth_C_end	墓穴耳室
EndGame_Labyrinth_C_end_bottleneck	墓穴耳室
EndGame_Labyrinth_C_quad	墓穴门廊
EndGame_Labyrinth_C_quad_bottleneck	墓穴门廊
EndGame_Labyrinth_C_quad_door	墓穴门廊
EndGame_Labyrinth_C_straight	墓穴通道
EndGame_Labyrinth_C_straight_bottleneck	墓穴通道
EndGame_Labyrinth_DG_branch	领地步道
EndGame_Labyrinth_DG_branch_bottleneck_1_#	领地步道
EndGame_Labyrinth_DG_branch_bottleneck_2	领地步道
EndGame_Labyrinth_DG_branch_door	领地步道
EndGame_Labyrinth_DG_end	领地围栏
EndGame_Labyrinth_DG_end_bottleneck_#	领地围栏
EndGame_Labyrinth_DG_quad	领地岔路
EndGame_Labyrinth_DG_quad_bottleneck	领地岔路
EndGame_Labyrinth_DG_quad_door	领地岔路
EndGame_Labyrinth_DG_straight	领地小径
EndGame_Labyrinth_DG_straight_bottleneck	领地小径
EndGame_Labyrinth_EH_branch	豪宅大厅
EndGame_Labyrinth_EH_branch_bottleneck_1	豪宅大厅
EndGame_Labyrinth_EH_branch_bottleneck_2	豪宅大厅
EndGame_Labyrinth_EH_branch_door	豪宅大厅
EndGame_Labyrinth_EH_end	豪宅耳室
EndGame_Labyrinth_EH_end_bottleneck	豪宅耳室
EndGame_Labyrinth_EH_quad	豪宅门廊
EndGame_Labyrinth_EH_quad_bottleneck	豪宅门廊
EndGame_Labyrinth_EH_quad_door_#	豪宅门廊
EndGame_Labyrinth_EH_straight_#	豪宅过道
EndGame_Labyrinth_EH_straight_bottleneck	豪宅过道
EndGame_Labyrinth_OH_branch	庄园步道
EndGame_Labyrinth_OH_branch_bottleneck_1	庄园步道
EndGame_Labyrinth_OH_branch_bottleneck_2	庄园步道
EndGame_Labyrinth_OH_branch_door	庄园步道
EndGame_Labyrinth_OH_end	庄园围栏
EndGame_Labyrinth_OH_end_bottleneck	庄园围栏
EndGame_Labyrinth_OH_quad_#	庄园岔路
EndGame_Labyrinth_OH_quad_bottleneck	庄园岔路
EndGame_Labyrinth_OH_quad_door_#	庄园岔路
EndGame_Labyrinth_OH_straight	庄园小径
EndGame_Labyrinth_OH_straight_bottleneck	庄园小径
EndGame_Labyrinth_P_branch	病栋大厅
EndGame_Labyrinth_P_branch_bottleneck_1	病栋大厅
EndGame_Labyrinth_P_branch_bottleneck_2	病栋大厅
EndGame_Labyrinth_P_branch_door	病栋大厅
EndGame_Labyrinth_P_end	病栋耳室
EndGame_Labyrinth_P_end_bottleneck	病栋耳室
EndGame_Labyrinth_P_quad	病栋门廊
EndGame_Labyrinth_P_quad_bottleneck	病栋门廊
EndGame_Labyrinth_P_quad_door	病栋门廊
EndGame_Labyrinth_P_straight	病栋过道
EndGame_Labyrinth_P_straight_bottleneck	病栋过道
EndGame_Labyrinth_RT_branch	教堂大厅
EndGame_Labyrinth_RT_branch_bottleneck_1	教堂大厅
EndGame_Labyrinth_RT_branch_bottleneck_2	教堂大厅
EndGame_Labyrinth_RT_branch_door	教堂大厅
EndGame_Labyrinth_RT_end	教堂耳室
EndGame_Labyrinth_RT_end_bottleneck	教堂耳室
EndGame_Labyrinth_RT_quad_#	教堂门廊
EndGame_Labyrinth_RT_quad_bottleneck	教堂门廊
EndGame_Labyrinth_RT_quad_door	教堂门廊
EndGame_Labyrinth_RT_straight	教堂过道
EndGame_Labyrinth_RT_straight_bottleneck	教堂过道
EndGame_Labyrinth_boss_1	升华试炼
EndGame_Labyrinth_boss_1_end	升华试炼
EndGame_Labyrinth_boss_2	升华试炼
EndGame_Labyrinth_boss_2_end	升华试炼
EndGame_Labyrinth_boss_3	升华试炼
EndGame_Labyrinth_boss_3_end	升华试炼
EndGame_Labyrinth_trials_arrows	犹疑试炼
EndGame_Labyrinth_trials_lava_#	暴怒试炼
EndGame_Labyrinth_trials_roombas	怨痛试炼
EndGame_Labyrinth_trials_sawblades_#	哀痛试炼
EndGame_Labyrinth_trials_spikes	真实试炼
EndGame_Labyrinth_trials_spinners	极惧试炼
Endless Sands Hideout	藏身处：无限流沙
EndlessLedge1	无尽山脊
EndlessLedge2	无尽山脊
EndlessLedge3	无尽山脊
Enigma Hideout	藏身处：迷阵
Enlightened Hideout	启迪藏身处
Entombed Alcove	隐蔽密室
Entombed Chamber	隐蔽密窖
Entombed Hideout	藏身处：埋葬
Esh's Domain	艾许领域
Estate Crossing	庄园岔路
Estate Enclosure	庄园围栏
Estate Path	庄园小径
Estate Walkways	庄园步道
Estuary	赤寒河岸
Eternal Wasteland Hideout	藏身处：无终废土
Evacuated Quarter	疏散区
Excavated Hideout	考古藏身处
Excavation	挖掘场
ExileRoyale	绝地求生
ExpeditionArenaOlroth	符纹要塞
ExpeditionArenaUhtred	先驱神龛
ExpeditionBait	诱人之池
ExpeditionBattlegroundGraves	战地坟茔
ExpeditionBluffs	峭壁
ExpeditionCemetery	晨曦墓地
ExpeditionCryptArchers	森严要地
ExpeditionCryptSarcophagi	英勇之陵
ExpeditionDesertRuins	沙漠废墟
ExpeditionDriedRiverbed	干枯河床
ExpeditionForestRuins	森林废墟
ExpeditionForgottenGrotto	被遗忘的地穴
ExpeditionKaruiWargraves	卡鲁荒坟
ExpeditionMountainside	山坡
ExpeditionPirateCave	幽魂空谷
ExpeditionRottingTemple	腐坏神殿
ExpeditionSarnSlums	贫民窟
ExpeditionScrublands	灌木之地
ExpeditionSealedVault	失落圣殿
ExpeditionShipwreckReef	船骸礁岩
ExpeditionSubareaFungiDungeon	蘑菇丛林
ExpeditionSubareaSewers	剧毒沟壑
ExpeditionSubareaSpiderNest	极寒密室
ExpeditionUndergroundSand	狂沙遗迹
ExpeditionUtzaalOutskirts	乌扎尔郊野
ExpeditionVaalTemple	瓦尔秘殿
ExpeditionVolcano	火山岛
Eye of the Storm	风暴之眼
Factory	工厂遗迹
FaridunLeagueBoss	漆黑巴雅
Farrul's Den	法瑞尔之穴
Fenumus' Lair	费努姆斯之巢
Fields	无边原野
Flooded Complex	淹水建筑
Flooded Mine	积水矿坑
Forbidden Archives	禁阅档案
Forbidden Chamber	禁灵之间
Forbidden Shrine	禁地神龛
Forbidden Woods	禁断之林
Forest Ruins	森林废墟
Forge of the Phoenix	不死鸟锻台
Forge of the Titans	泰坦熔炉
Forge of the Titans Hideout	藏身处：泰坦洪炉
Forgotten Conduit	遗忘水道
Forgotten Grotto	被遗忘的地穴
Forgotten Gulch	遗忘隔路
Forgotten Oubliette	遗忘地牢
Forgotten Reliquary	遗忘之圣物
Forgotten Shrine	遗忘神龛
Forking River	分叉之河
Forsaken Hideout	藏身处 - 地下墓穴（大）
Fortified Redoubt	森严要地
Fortress	上古堡垒
Foundry	锻晶车间
Fractured Laboratory	分裂的实验室
Fragmented Memory	回忆碎片
Frozen Cabins	冻结之舱
Frozen Hollow	冰封空谷
Frozen Lake Hideout	藏身处：冰湖
Frozen Springs	冻结之泉
Fungal Caverns	孢子洞穴
Fungal Hollow	奇术之泉
Furious Hideout	狂怒藏身处
Gambling District	赌徒之域
Gardens	花园迷宫
Geode	水晶洞穴
Ghetto	赤贫居所
Ghost-lit Graveyard Hideout	藏身处：幽光墓地
Glacial Expanse Hideout	藏身处：无尽冰川
Glacial Hideout	冰川藏身处
Glacier	冰川
Glimmerwood Hideout	藏身处：幽暗森林
Gone Fishing	钓鱼测试
Grave Trough	荒坟凹地
Graveyard	堕影墓场
Grotto	幽暗地穴
GuildHideout__	你的公会藏身处
Hallowed Ground	魔诅之域
Halls of Delirium	谵妄圣殿
HallsOfTheDead_League	亡者之境
Harbinger Prison	先驱者监狱
Harbinger's Isle	先驱者之屿
HarvestLeague	古灵庄园
HarvestLeagueBoss	古灵庄园
HarvestLeagueMemoryLine	蔓生庄园
Haunted Hideout	鬼语藏身处
Haunted Mansion	幽魂宅邸
Haunted Mineshaft	狩猎坑道
HeistBoss_AdmiralDarnaw	达诺的登陆点
HeistBoss_FreidrichTarollo	血汗深坑
HeistBoss_Jamanra	放逐之墓
HeistBoss_Nashta	遭劫营地
HeistBoss_TheUnbreakable	战斗能力测试所
HeistBoss_Twins	兽穴
HeistBunker1	堡垒
HeistBunker2	堡垒
HeistBunker3	堡垒
HeistBunker4	堡垒
HeistBunker5	堡垒
HeistBunker6	堡垒
HeistBunker7	堡垒
HeistBunker8	堡垒
HeistBunker9	堡垒
HeistCourts1	档案处
HeistCourts2	档案处
HeistCourts3	档案处
HeistCourts4	档案处
HeistCourts5	档案处
HeistCourts6	档案处
HeistCourts7	档案处
HeistCourts8	档案处
HeistCourts9_	档案处
HeistDungeon1	实验室
HeistDungeon2	实验室
HeistDungeon3	实验室
HeistDungeon4	实验室
HeistDungeon5	实验室
HeistDungeon6	实验室
HeistDungeon7	实验室
HeistDungeon8	实验室
HeistDungeon9	实验室
HeistHub	黄金港
HeistHubEndless	黄金湾
HeistLibrary1	禁断书库
HeistLibrary2	禁断书库
HeistLibrary3	禁断书库
HeistLibrary4_	禁断书库
HeistLibrary5	禁断书库
HeistLibrary6	禁断书库
HeistLibrary7	禁断书库
HeistLibrary8_	禁断书库
HeistLibrary9	禁断书库
HeistMansion1	豪宅
HeistMansion2	豪宅
HeistMansion3	豪宅
HeistMansion4	豪宅
HeistMansion5	豪宅
HeistMansion6	豪宅
HeistMansion7	豪宅
HeistMansion8	豪宅
HeistMansion9	豪宅
HeistMines1	珍宝之地
HeistMines2	珍宝之地
HeistMines3	珍宝之地
HeistMines4	珍宝之地
HeistMines5	珍宝之地
HeistMines6	珍宝之地
HeistMines7	珍宝之地
HeistMines8	珍宝之地
HeistMines9	珍宝之地
HeistReliquary1	储藏库
HeistReliquary2	储藏库
HeistReliquary3	储藏库
HeistReliquary4	储藏库
HeistReliquary5	储藏库
HeistReliquary6	储藏库
HeistReliquary7	储藏库
HeistReliquary8	储藏库
HeistReliquary9	储藏库
HeistRobotTunnels1	隧道
HeistRobotTunnels2	隧道
HeistRobotTunnels3	隧道
HeistRobotTunnels4	隧道
HeistRobotTunnels5	隧道
HeistRobotTunnels6	隧道
HeistRobotTunnels7	隧道
HeistRobotTunnels8	隧道
HeistRobotTunnels9	隧道
HeistSewers1	薄弱之地
HeistSewers2	薄弱之地
HeistSewers3	薄弱之地
HeistSewers4	薄弱之地
HeistSewers5	薄弱之地
HeistSewers6	薄弱之地
HeistSewers7	薄弱之地
HeistSewers8	薄弱之地
HeistSewers9	薄弱之地
Heroic Tomb	英勇之陵
Hidden Patch	隐密小径
Hideout11_3	藏身处 - 月影神殿（大）
Hideout12_3	藏身处 - 市场（大）
Hideout13_3	藏身处 - 神权之塔（大）
Hideout16_3	藏身处 - 仓库（大）
Hideout17_3	藏身处 - 码头（大）
Hideout24_1	藏身处 - 船
Hideout4_3	藏身处 - 洞窟（大）
Hideout5_3	藏身处 - 地下墓穴（大）
Hideout61_3	狂风码头
HideoutAncestralTrial	藏身处：命运试炼
HideoutArcaneIsle	藏身处：秘法岛
HideoutArch	劫匪的沟渠藏身处
HideoutArchClaim	劫匪的沟渠藏身处
HideoutArenaBlackStar_	极波藏身处
HideoutArenaEaterOfWorlds	纠缠藏身处
HideoutArenaElder	虚空藏身处
HideoutArenaGraveyardTrio	藏身处：埋葬
HideoutArenaIncursion	藏身处：红女王殿堂
HideoutArenaInfiniteHunger	沸腾藏身处
HideoutArenaMaven	藏身处：贤主
HideoutArenaSearingExarch	灼热藏身处
HideoutAtziriArena	腐化藏身处
HideoutAzuriteCave	藏身处：蓝晶洞穴
HideoutBaths	奢华藏身处
HideoutBaths_Claim	奢华藏身处
HideoutBattleground	战痕藏身处
HideoutBattleground_Claim	战痕藏身处
HideoutBeach	海岸藏身处
HideoutBeach_Claim	海岸藏身处
HideoutBeaconOfSalvation	藏身处：救赎灯塔
HideoutBlankAbyss	藏身处：无底深渊
HideoutBlankBlack	藏身处：漆黑虚空
HideoutBlankCity	藏身处：无边蔓延
HideoutBlankClouds	藏身处：无顶之空
HideoutBlankCrypt	藏身处：王陵
HideoutBlankDesert	藏身处：无限流沙
HideoutBlankDesert2	藏身处：瓦斯提里平原
HideoutBlankDirt	藏身处：无终废土
HideoutBlankFire	藏身处：野火空地
HideoutBlankGrass	藏身处：无际平原
HideoutBlankIce	藏身处：冰湖
HideoutBlankJungle	藏身处：丛林空地
HideoutBlankMountain	藏身处：高山高原
HideoutBlankSea	藏身处：无垠之海
HideoutBlankSnow	藏身处：无尽冰川
HideoutBlankUrban	藏身处：市民广场
HideoutBlankVolcanicCave	藏身处：火山洞穴
HideoutCauseway_Claim	沉陷藏身处
HideoutCave	地下藏身处
HideoutChiyouSpring	兵主蚩尤藏身处
HideoutColossalTitan	藏身处：泰坦之巅
HideoutCoral	珊瑚藏身处
HideoutCoralClaim	珊瑚藏身处
HideoutCosmicAtlas	藏身处：异界图鉴
HideoutCourts	宏伟藏身处
HideoutCourts_Claim	宏伟藏身处
HideoutCrimsonTemple	血色藏身处
HideoutCrimsonTemple_Claim	血色藏身处
HideoutCrucible	藏身处：泰坦洪炉
HideoutDaressoArena	勇士藏身处
HideoutDark	藏身处：幽光墓地
HideoutDarkwood	藏身处：幽暗森林
HideoutDivine	藏身处：神圣巅峰
HideoutDominusArena	不屈藏身处
HideoutDoomguard	末日骑士藏身处
HideoutDreadnought	藏身处：无畏战车
HideoutEnigma	藏身处：迷阵
HideoutFellshrine	墓穴藏身处
HideoutFellshrine_Claim	墓穴藏身处
HideoutForest	苍翠藏身处
HideoutForest_Claim	苍翠藏身处
HideoutGardens	密草藏身处
HideoutGardens_Claim_	密草藏身处
HideoutHasina	藏身处：客栈
HideoutHauntedMansion	鬼语藏身处
HideoutHaunted_Claim	鬼语藏身处
HideoutHighGarden_Claim	树栖藏身处
HideoutHighGardens	树栖藏身处
HideoutHumanoidPet	藏身处：灵台蝶舞轩
HideoutIceberg	冰川藏身处
HideoutIceberg_Claim	冰河藏身处
HideoutInnocenceArena	纯净藏身处
HideoutKaomArena	狂怒藏身处
HideoutKitavaArenaAct10	贪婪藏身处
HideoutLibrary	启迪藏身处
HideoutLibrary_Claim	启迪藏身处
HideoutLight	藏身处：时间守护者
HideoutLunarisSolarisArena	日蚀藏身处
HideoutMaze_	藏身处：迷宫
HideoutMine	考古藏身处
HideoutMine_Claim	考古藏身处
HideoutMistWood	藏身处：荒林
HideoutMoonTemple	藏身处：夜间
HideoutMoonTemple_Claim	藏身处：夜间
HideoutMountain	实验藏身处
HideoutMountain_Claim	实验藏身处
HideoutOasis	荒漠藏身处
HideoutOasis_Claim	荒漠藏身处
HideoutOlrothArena	藏身处：先祖
HideoutOssuary	钢骨藏身处
HideoutOssuary_Claim	钢骨藏身处
HideoutPietyArena	灾病藏身处
HideoutPillarsOfArun	塔楼藏身处
HideoutPrimevalRuins	藏身处：原始
HideoutPrimevalRuins_Claim	藏身处：原始
HideoutPrisonTower	野蛮藏身处
HideoutPrisonTower_Claim	野蛮藏身处
HideoutRacetrack	藏身处：瓦斯提里赛道
HideoutRemidusMonastery_	藏身处：圣徒终点修道院
HideoutRitualLeague	藏身处：驱灵仪式信徒
HideoutRuinedTemple	罪孽藏身处
HideoutRuinedTemple_Claim	罪孽藏身处
HideoutSacrifice	藏身处：献祭之巅
HideoutSewer	地下城藏身处
HideoutSewer_Claim	地下城藏身处
HideoutShaperArena	塑界藏身处
HideoutShapersRealm	众星藏身处
HideoutShip	藏身处：君临号
HideoutShip1	藏身处 - 船
HideoutShipgraveyard	船骸藏身处
HideoutShipwreck	藏身处：海怪之湾
HideoutSlum	暗巷藏身处
HideoutSlum_Claim	暗巷藏身处
HideoutSolaris	洁净藏身处
HideoutSolaris_Claim	洁净藏身处
HideoutSpace	藏身处：众星之云
HideoutSummit	藏身处：众神高原
HideoutSunken	沉陷藏身处
HideoutSunkenPalace	藏身处：沉没宫殿
HideoutSunspire	烈日之焰藏身处
HideoutSynthesisHub	藏身处：虚空忆境
HideoutTemplarLab	制图师藏身处
HideoutTencentApocalypse	藏身处：天灾余生
HideoutThaumaturgy	藏身处：奇术
HideoutTwilightTemple	分割藏身处
HideoutTwilightTemple_Claim	分割藏身处
HideoutVampireManor	藏身处：血劫者庄园
HideoutVerdant	藏身处：蔓生之巅
HideoutVeritaniaArena	藏身处：救赎者
HideoutWorldTurtle	藏身处：星界神龟
HideoutYaochi	藏身处：西灵王母窟
Highgate	统治者之殿
Hive Colony	裂隙巢穴群落
Hive Fortress	裂隙巢穴堡垒
Humanoid Pet Hideout	藏身处：灵台蝶舞轩
Hunter's Ambush	猎人的伏击
Hysteriagate	歇斯底之门
Iceberg	极寒冰原
Immaculate Hideout	洁净藏身处
Incursion Room	穿越之间
Incursion_Room1	穿越之间
Incursion_Room10	穿越之间
Incursion_Room2	穿越之间
Incursion_Room3	穿越之间
Incursion_Room4	穿越之间
Incursion_Room5	穿越之间
Incursion_Room6	穿越之间
Incursion_Room7	穿越之间
Incursion_Room8	穿越之间
Incursion_Room9	穿越之间
Incursion_Temple1	阿佐亚特神庙
Incursion_Temple10	阿佐亚特神庙
Incursion_Temple2	阿佐亚特神庙
Incursion_Temple3	阿佐亚特神庙
Incursion_Temple4	阿佐亚特神庙
Incursion_Temple5	阿佐亚特神庙
Incursion_Temple6	阿佐亚特神庙
Incursion_Temple7_	阿佐亚特神庙
Incursion_Temple8	阿佐亚特神庙
Incursion_Temple9	阿佐亚特神庙
Indomitable Hideout	不屈藏身处
Industrial Hideout	藏身处 - 码头（大）
Infested Valley	疫源林谷
Infinite Abyss Hideout	藏身处：无底深渊
Infused Beachhead	灌注的降临之地
Inner Grounds	血咒之园
Innocent Hideout	纯净藏身处
Islands of Devastation	破灭岛屿
Isolated Sound	孤立之音
Ivory Temple	白玉神庙
Jungle Clearing Hideout	藏身处：丛林空地
Jungle Valley	剧毒林谷
KalguuranSettlersLeague	君锋镇
Kaom's Dream	冈姆的幻境
Kaom's Stronghold	冈姆的堡垒
Karui Shores	卡鲁海滩
Karui Wargraves	卡鲁荒坟
Kingsmarch	君锋镇
Kraken's Cove Hideout	藏身处：海怪之湾
Laboratory	实验密室
Labyrinth Hideout	藏身处：迷宫
Labyrinth_Airlock	试炼者广场（难度较大，建议高于当前地图等级5级后尝试）
Lair	巢穴
Lair of the Hydra	九头蛇巢穴
Lair of the Wolven King	狼王巢穴
Lake Islet	湖心小洲
LakeChaosParasites	卡兰德之湖
LakeChaosSewers	卡兰德之湖
LakeChaosSnakes	卡兰德之湖
LakeChaosSpiders	卡兰德之湖
LakeChaosVaal	卡兰德之湖
LakeColdBrine	卡兰德之湖
LakeColdCrabs	卡兰德之湖
LakeColdGoatmen	卡兰德之湖
LakeColdLunaris	卡兰德之湖
LakeColdSeaWitches	卡兰德之湖
LakeColdUndead	卡兰德之湖
LakeDelve1	卡兰德之湖
LakeDelve2	卡兰德之湖
LakeDelve3	卡兰德之湖
LakeExpeditionBlackScythe	卡兰德之湖
LakeExpeditionBrokenCircle	卡兰德之湖
LakeExpeditionChalice	卡兰德之湖
LakeExpeditionKnightsOfSun	卡兰德之湖
LakeFireBandits	卡兰德之湖
LakeFireCannibals	卡兰德之湖
LakeFireDemons	卡兰德之湖
LakeFireHolyElementals	卡兰德之湖
LakeFireKaom	卡兰德之湖
LakeFireVaal	卡兰德之湖
LakeLightningGhosts	卡兰德之湖
LakeLightningGrapplers	卡兰德之湖
LakeLightningSandLeapers	卡兰德之湖
LakeLightningShavronne	卡兰德之湖
LakeLightningTemplars	卡兰德之湖
LakeLightningUndead	卡兰德之湖
LakePhysicalBeasts	卡兰德之湖
LakePhysicalBellyOfTheBeast	卡兰德之湖
LakePhysicalDesert	卡兰德之湖
LakePhysicalMilitary	卡兰德之湖
LakePhysicalMonkeys	卡兰德之湖
LakePhysicalSkeletons	卡兰德之湖
LakePrototype	卡兰德之湖
LakeScourge	卡兰德之湖
LakeUntainted	卡兰德之湖
Lava Chamber	熔岩之殿
Lava Lake	熔岩之湖
LegionLeague	永战之域
LegionLeague2	永战之域
LegionLeague3	永战之域
LegionLeague4	永战之域
Leyline	荒凉原野
Lighthouse	孤岛灯塔
Lioneye's Watch	狮眼守望
Lofty Hideout	藏身处 - 神权之塔（大）
Lonely Reliquary	孤寂圣物厅
Lookout	危墙之地
Lost Sanctum	失落圣殿
Lunacy's Watch	疯眼守望
Lush Hideout	苍翠藏身处
Luxurious Hideout	奢华藏身处
Machinist's Vault	机关使宝库
Maelström of Chaos	混沌之渊
Magma Fissure	熔岩裂隙
Malformation	畸形亡域
Maligaro's Sanctum	马雷格罗的藏身处
Manor of Madness	癫狂庄园
Mansion	豪宅
Mansion Annex	豪宅耳室
Mansion Atrium	豪宅门廊
Mansion Halls	豪宅大厅
Mansion Passage	豪宅过道
Mao Kun	贼窝
Map2Tier10_1	魔影墓场
Map2Tier10_1Unique	亡者之财
Map2Tier10_2	海风高原
Map2Tier10_3	远古市集
Map2Tier10_4	火山炎域
Map2Tier10_5	古堡
Map2Tier10_5Unique	普兰德斯庄园
Map2Tier11_1	熔岩之殿
Map2Tier11_2	苦行之域
Map2Tier11_3	恶灵学院
Map2Tier11_4	孢子空谷
Map2Tier12_1	炽炎船坞
Map2Tier12_2	长草遗迹
Map2Tier12_3	幽影遗址
Map2Tier12_4	古兵工厂
Map2Tier13_1	荒地
Map2Tier13_2	奇术之庭
Map2Tier13_2Unique	维克塔广场
Map2Tier13_3	挖掘场
Map2Tier13_4	危机水道
Map2Tier14_1	神域之殿
Map2Tier14_2	奇术秘殿
Map2Tier14_2Unique	瓦尔克拉斯神殿
Map2Tier14_3	冥神之域
Map2Tier14_4	瓦尔密殿
Map2Tier14_5	广场
Map2Tier15_1	核心
Map2Tier15_2	寂灵之渊
Map2Tier15_3	大决斗场
Map2Tier1_1	咒怨陵墓
Map2Tier1_1Unique	懦者的试验
Map2Tier1_2	禁魂炎狱
Map2Tier1_3	幽暗地穴
Map2Tier1_4	暮色沙丘
Map2Tier1_5	巨坑
Map2Tier1_6	晴空幽岛
Map2Tier1_6Unique	纯净乐园
Map2Tier1_7	贫瘠之地
Map2Tier2_1	剧毒水道
Map2Tier2_2	秘密通道
Map2Tier2_3	惊惧树丛
Map2Tier2_4	滨海山丘
Map2Tier2_4Unique	混沌之渊
Map2Tier2_5	晨曦墓地
Map2Tier2_6	崩坏长廊
Map2Tier2_7	毒牙海港
Map2Tier3_1	赤贫居所
Map2Tier3_2	巨蛛巢穴
Map2Tier3_3	瓦尔金字塔
Map2Tier3_3Unique	阿兹里的秘宝库
Map2Tier3_4	危机海礁
Map2Tier3_4Unique	贼窝
Map2Tier3_5	水晶洞穴
Map2Tier3_6	阴晦泥滩
Map2Tier3_7	古博物馆
Map2Tier4_1	竞技场
Map2Tier4_2	密草神殿
Map2Tier4_2Unique	轮回的梦魇
Map2Tier4_3	冰冷通道
Map2Tier4_4	暮光海滩
Map2Tier4_5	巨蛛之林
Map2Tier4_6	月色回廊
Map2Tier4_6Unique	元帅殿堂
Map2Tier4_7	魔灵幻狱
Map2Tier5_1	地底之河
Map2Tier5_1Unique	塞尔.布雷德狼穴
Map2Tier5_2	怒浪之港
Map2Tier5_3	瘴气泥沼
Map2Tier5_4	堕影墓场
Map2Tier5_5	疾风峡湾
Map2Tier5_6	魅影别墅
Map2Tier6_1	夺魂之殿
Map2Tier6_1Unique	沉沦之间
Map2Tier6_2	异蛛巢穴
Map2Tier6_3	致命岩滩
Map2Tier6_3Unique	禁闭祭坛
Map2Tier6_4_	旱木林地
Map2Tier6_5	激战柱廊
Map2Tier6_5Unique	乌旗守卫的致敬
Map2Tier6_6	古石陵墓
Map2Tier6_6Unique	远古之印
Map2Tier7_1	远古街区
Map2Tier7_1Unique	欧霸的咒怨宝库
Map2Tier7_2	死寂泥沟
Map2Tier7_3	积水矿坑
Map2Tier7_4	剧毒林谷
Map2Tier7_5	花园迷宫
Map2Tier8_1	幽魂监牢
Map2Tier8_2	炙阳峡谷
Map2Tier8_3	夜语幽林
Map2Tier8_4	干潮林地
Map2Tier8_5	密林果园
Map2Tier9_1	滨海幽穴
Map2Tier9_2	荒芜湖域
Map2Tier9_3	冰川
Map2Tier9_4	神主居所
Map2Tier9_5	畸形亡域
MapAtlasAbyss	寂灵之渊
MapAtlasAcademy	恶灵学院
MapAtlasAcidLakes	强酸洞穴
MapAtlasArachnidNest	异蛛巢穴
MapAtlasArachnidTomb	灵虫墓穴
MapAtlasArcade	崩坏长廊
MapAtlasArena	竞技场
MapAtlasAridLake	荒芜湖域
MapAtlasArmory	装备库
MapAtlasArsenal	古兵工厂
MapAtlasAshenWood	旱木林地
MapAtlasAtoll	滨海山丘
MapAtlasAtollUnique	混沌之渊
MapAtlasBarrows	山林秘穴
MapAtlasBazaar	远古市集
MapAtlasBeach	危岩海滩
MapAtlasBeacon	孤岛灯塔
MapAtlasBog	瘴气泥沼
MapAtlasBurialChambers	幽闭墓领
MapAtlasCanyon	炙阳峡谷
MapAtlasCastleRuins	旧城废墟
MapAtlasCatacombUnique	远古之印
MapAtlasCatacomb_	古石陵墓
MapAtlasCavern	积水矿坑
MapAtlasCells	幽魂监牢
MapAtlasCemetery	晨曦墓地
MapAtlasChannel	秘密通道
MapAtlasChateau	古堡
MapAtlasChateauUnique	普兰德斯庄园
MapAtlasChimera	奇美拉领域
MapAtlasColonnade	激战柱廊
MapAtlasColosseum	大决斗场
MapAtlasCore	核心
MapAtlasCourtyard	奇术之庭
MapAtlasCourtyardUnique	维克塔广场
MapAtlasCoves	疾风峡湾
MapAtlasCrematorium	熔岩之殿
MapAtlasCrypt	咒怨陵墓
MapAtlasCryptUnique	懦者的试验
MapAtlasCrystalOre	冰冷通道
MapAtlasDarkForest	夜语幽林
MapAtlasDesert	贫瘠之地
MapAtlasDryPeninsula	干潮林地
MapAtlasDunes	暮色沙丘
MapAtlasDungeon	禁魂炎狱
MapAtlasEncounter_NamelessSeer	江河尽头
MapAtlasEncounter_Perandus	庄园前厅
MapAtlasEncounter_ReflectingMist	湖心小洲
MapAtlasEncounter_VaalTrader	遗忘神龛
MapAtlasEncounter_VaalUniqueSacrifice	混沌法庭
MapAtlasEncounter_VentorsStrongbox	赌徒之域
MapAtlasEstuary	赤寒河岸
MapAtlasExcavation	挖掘场
MapAtlasFactory	工厂遗迹
MapAtlasGhetto	赤贫居所
MapAtlasGorge	冰川
MapAtlasGraveyard	堕影墓场
MapAtlasGraveyardUnique	魔诅之域
MapAtlasGrotto	幽暗地穴
MapAtlasHarbinger	先驱者之屿
MapAtlasHarbingerHigh	降临之地
MapAtlasHarbingerLow	降临之地
MapAtlasHarbingerMid	降临之地
MapAtlasHighGardens	海滨台地
MapAtlasHydra	九头蛇巢穴
MapAtlasIvoryTemple	白玉神庙
MapAtlasJungleValley	剧毒林谷
MapAtlasLair	巢穴
MapAtlasMalformation	畸形亡域
MapAtlasMarshes	绝望沼泽
MapAtlasMaze	冥神之域
MapAtlasMesa	赤红山地
MapAtlasMineralPools	废弃矿山
MapAtlasMinotaur	牛头人迷宫
MapAtlasMudGeyser	阴晦泥滩
MapAtlasMuseum	古博物馆
MapAtlasMuseumUnique	幽秘博物馆
MapAtlasNecropolis	魔影墓场
MapAtlasNecropolisUnique	亡者之财
MapAtlasOasis	荒漠绿洲
MapAtlasOrchard	密林果园
MapAtlasOvergrownRuin	长草遗迹
MapAtlasOvergrownShrine	密草神殿
MapAtlasOvergrownShrineUnique	轮回的梦魇
MapAtlasPalace	神域之殿
MapAtlasPhantasmagoria	魔灵幻狱
MapAtlasPhoenix	不死鸟锻台
MapAtlasPier	怒浪之港
MapAtlasPit	巨坑
MapAtlasPitUnique	达贝尔的诺言
MapAtlasPlateau	海风高原
MapAtlasPlaza	广场
MapAtlasPrecinct	苦行之域
MapAtlasPrimordialPool	起源之池
MapAtlasPromenade	月色回廊
MapAtlasPromenadeUnique	元帅之殿
MapAtlasQuarry	水晶洞穴
MapAtlasQuay	中转码头
MapAtlasRacecourse	巨型竞技场
MapAtlasRamparts	奇迹之墙
MapAtlasReef	危机海礁
MapAtlasReefUnique	贼窝
MapAtlasResidence	神主居所
MapAtlasScriptorium	破旧书库
MapAtlasSewer	剧毒水道
MapAtlasShapersRealm	创世之境
MapAtlasShipyard	炽炎船坞
MapAtlasShore	暮光海滩
MapAtlasShrine	奇术秘殿
MapAtlasSpiderForest	巨蛛之林
MapAtlasSpiderLair_	巨蛛巢穴
MapAtlasSprings	孢子空谷
MapAtlasStrand	致命岩滩
MapAtlasStrandUnique	禁闭祭坛
MapAtlasSulphurWastes	荒凉原野
MapAtlasTemple	夺魂之殿
MapAtlasTempleUnique	沉沦之间
MapAtlasTerrace	花园迷宫
MapAtlasThicket	惊惧树丛
MapAtlasTortureChamber	远古街区
MapAtlasTortureChamberUnique	欧霸的咒怨宝库
MapAtlasTower	高塔
MapAtlasTropicalIsland	晴空幽岛
MapAtlasTropicalIslandUnique	纯净乐园
MapAtlasUndergroundRiver	地底之河
MapAtlasUndergroundRiverUnique	塞尔.布雷德狼穴
MapAtlasUndergroundSea	滨海幽穴
MapAtlasVaalCity	远古之城
MapAtlasVaalPyramid	瓦尔金字塔
MapAtlasVaalPyramidUnique_	阿兹里的秘宝库
MapAtlasVaalTemple	瓦尔密殿
MapAtlasVault	机关宝库
MapAtlasVilla	魅影别墅
MapAtlasVolcano	火山炎域
MapAtlasWastePool	死寂泥沟
MapAtlasWasteland	荒地
MapAtlasWaterways	危机水道
MapAtlasWharf	毒牙海港
MapAtziri1	生贽之尖
MapAtziri2	诱人的深渊
MapEndlessLedge10	无尽山脊
MapEndlessLedge100	无尽山脊
MapEndlessLedge11	无尽山脊
MapEndlessLedge12	无尽山脊
MapEndlessLedge13	无尽山脊
MapEndlessLedge14	无尽山脊
MapEndlessLedge15	无尽山脊
MapEndlessLedge16	无尽山脊
MapEndlessLedge17	无尽山脊
MapEndlessLedge18	无尽山脊
MapEndlessLedge19	无尽山脊
MapEndlessLedge20	无尽山脊
MapEndlessLedge21	无尽山脊
MapEndlessLedge22	无尽山脊
MapEndlessLedge23	无尽山脊
MapEndlessLedge24	无尽山脊
MapEndlessLedge25	无尽山脊
MapEndlessLedge26	无尽山脊
MapEndlessLedge27	无尽山脊
MapEndlessLedge28	无尽山脊
MapEndlessLedge29	无尽山脊
MapEndlessLedge2_01	求生之路
MapEndlessLedge2_02	求生之路
MapEndlessLedge2_03	求生之路
MapEndlessLedge2_04	求生之路
MapEndlessLedge2_05	求生之路
MapEndlessLedge2_06	求生之路
MapEndlessLedge2_07	求生之路
MapEndlessLedge2_08	求生之路
MapEndlessLedge2_09	求生之路
MapEndlessLedge2_10	求生之路
MapEndlessLedge2_11	求生之路
MapEndlessLedge2_12_	求生之路
MapEndlessLedge2_13	求生之路
MapEndlessLedge2_14	求生之路
MapEndlessLedge2_15	求生之路
MapEndlessLedge2_16	求生之路
MapEndlessLedge2_17	求生之路
MapEndlessLedge2_18	求生之路
MapEndlessLedge2_19	求生之路
MapEndlessLedge2_20	求生之路
MapEndlessLedge2_21_	求生之路
MapEndlessLedge2_22	求生之路
MapEndlessLedge2_23	求生之路
MapEndlessLedge2_24	求生之路
MapEndlessLedge2_25	求生之路
MapEndlessLedge2_26	求生之路
MapEndlessLedge2_27	求生之路
MapEndlessLedge2_28	求生之路
MapEndlessLedge2_29	求生之路
MapEndlessLedge2_30	求生之路
MapEndlessLedge30	无尽山脊
MapEndlessLedge31	无尽山脊
MapEndlessLedge32	无尽山脊
MapEndlessLedge33	无尽山脊
MapEndlessLedge34	无尽山脊
MapEndlessLedge35	无尽山脊
MapEndlessLedge36	无尽山脊
MapEndlessLedge37	无尽山脊
MapEndlessLedge38	无尽山脊
MapEndlessLedge39	无尽山脊
MapEndlessLedge4	无尽山脊
MapEndlessLedge40	无尽山脊
MapEndlessLedge41	无尽山脊
MapEndlessLedge42	无尽山脊
MapEndlessLedge43	无尽山脊
MapEndlessLedge44	无尽山脊
MapEndlessLedge45	无尽山脊
MapEndlessLedge46	无尽山脊
MapEndlessLedge47	无尽山脊
MapEndlessLedge48	无尽山脊
MapEndlessLedge49	无尽山脊
MapEndlessLedge5	无尽山脊
MapEndlessLedge50	无尽山脊
MapEndlessLedge51	无尽山脊
MapEndlessLedge52	无尽山脊
MapEndlessLedge53	无尽山脊
MapEndlessLedge54	无尽山脊
MapEndlessLedge55	无尽山脊
MapEndlessLedge56	无尽山脊
MapEndlessLedge57	无尽山脊
MapEndlessLedge58	无尽山脊
MapEndlessLedge59	无尽山脊
MapEndlessLedge6	无尽山脊
MapEndlessLedge60	无尽山脊
MapEndlessLedge61	无尽山脊
MapEndlessLedge62	无尽山脊
MapEndlessLedge63	无尽山脊
MapEndlessLedge64	无尽山脊
MapEndlessLedge65	无尽山脊
MapEndlessLedge66	无尽山脊
MapEndlessLedge67	无尽山脊
MapEndlessLedge68	无尽山脊
MapEndlessLedge69	无尽山脊
MapEndlessLedge7	无尽山脊
MapEndlessLedge70	无尽山脊
MapEndlessLedge71	无尽山脊
MapEndlessLedge72	无尽山脊
MapEndlessLedge73	无尽山脊
MapEndlessLedge74	无尽山脊
MapEndlessLedge75	无尽山脊
MapEndlessLedge76	无尽山脊
MapEndlessLedge77	无尽山脊
MapEndlessLedge78	无尽山脊
MapEndlessLedge79	无尽山脊
MapEndlessLedge8	无尽山脊
MapEndlessLedge80	无尽山脊
MapEndlessLedge81	无尽山脊
MapEndlessLedge82	无尽山脊
MapEndlessLedge83	无尽山脊
MapEndlessLedge84	无尽山脊
MapEndlessLedge85	无尽山脊
MapEndlessLedge86	无尽山脊
MapEndlessLedge87	无尽山脊
MapEndlessLedge88	无尽山脊
MapEndlessLedge89	无尽山脊
MapEndlessLedge9	无尽山脊
MapEndlessLedge90	无尽山脊
MapEndlessLedge91	无尽山脊
MapEndlessLedge92	无尽山脊
MapEndlessLedge93	无尽山脊
MapEndlessLedge94	无尽山脊
MapEndlessLedge95	无尽山脊
MapEndlessLedge96	无尽山脊
MapEndlessLedge97	无尽山脊
MapEndlessLedge98	无尽山脊
MapEndlessLedge99	无尽山脊
MapSideArea10_3	焚烬书库
MapSideArea1_1	奇异洞窟
MapSideArea1_2	隐蔽洞穴
MapSideArea1_3	岩滩凹穴
MapSideArea1_4	雾岭
MapSideArea1_5	遗忘地牢
MapSideArea1_6	远方谷地
MapSideArea2_1	狭窄溪谷
MapSideArea2_2	秘语之地
MapSideArea2_3	异能树洞
MapSideArea2_4	隐密小径
MapSideArea2_5	隐蔽密室
MapSideArea2_6	秘密实验室
MapSideArea2_7	幽寂矮林
MapSideArea2_8	禁灵之间
MapSideArea3_1	放逐密所
MapSideArea3_10	血咒之园
MapSideArea3_11	尘封长廊
MapSideArea3_12	血迹书廊
MapSideArea3_2	废旧窑炉
MapSideArea3_3	幽闭暗巷
MapSideArea3_4	隐蔽密窖
MapSideArea3_5	圣地秘室
MapSideArea3_6	沉寂船道
MapSideArea3_7	水道密室
MapSideArea3_8	遗落地窖
MapSideArea3_9	奇术秘所
MapSideArea4_1	遗忘水道
MapSideArea4_2	远古陵墓
MapSideArea4_3	闹鬼矿井
MapSideArea4_4	废弃水坝
MapSideArea4_7	苍凉小道
MapSideArea5_2	老旧兵营
MapSideArea5_3_1	封闭地库
MapSideArea5_3_2	幽寂船道
MapSideArea5_4	禁断书库
MapSideArea5_4b	焚烬书库
MapSideArea5_5	扭曲审判所
MapSideArea5_6	致命密室
MapSideArea5_7	受限收藏所
MapSideArea5_8	小礼拜堂
MapSideArea6_4	光耀池塘
MapSideArea6_6	乌云海崖
MapSideArea7_10	淹水建筑
MapSideArea7_12	禁地神龛
MapSideArea7_4	被封印的贮藏室
MapSideArea8_3	疏散区
MapSideArea8_5	隐蔽浴场
MapSideArea8_7	月耀幽室
MapSideArea9_3	流沙之地
MapSideArea9_5	遗忘隔路
MapSideArea9_6	荒芜小岛
MapSideArea9_9	扬尘之崖
MapSideAreaIceForest	冻结之泉
MapSideAreaIceValley	孤立之音
MapSideAreaLavaTunnel	窒息裂缝
MapTier10_1	魔影墓场
MapTier10_1Unique	亡者之财
MapTier10_2	海风高原
MapTier10_3	远古市集
MapTier11_1	熔岩之殿
MapTier11_2	苦行之域
MapTier11_3	恶灵学院
MapTier12_1	炽炎船坞
MapTier12_2	奇术秘殿
MapTier12_2Unique	瓦尔克拉斯神殿
MapTier13_1	神域之殿
MapTier13_2	奇术之庭
MapTier14_1	瓦尔密殿
MapTier1_1	咒怨陵墓
MapTier1_1Unique	懦者的试验
MapTier1_2	禁魂炎狱
MapTier1_3	幽暗地穴
MapTier1_4	长草遗迹
MapTier1_5	暮色沙丘
MapTier1_6	荒芜湖域
MapTier1_7	晴空幽岛
MapTier1_7Unique	纯净乐园
MapTier1_8	密林果园
MapTier2_1	毒牙海港
MapTier2_2	古兵工厂
MapTier2_3	惊惧树丛
MapTier2_4	滨海山丘
MapTier2_4Unique	混沌之渊
MapTier2_5	晨曦墓地
MapTier2_6	剧毒水道
MapTier2_7	崩坏长廊
MapTier3_1	赤贫居所
MapTier3_2	巨蛛巢穴
MapTier3_3	瓦尔金字塔
MapTier3_3Unique	阿兹里的秘宝库
MapTier3_4	危机海礁
MapTier3_4Unique	贼窝
MapTier3_5	奇术之泉
MapTier3_6	阴晦泥滩
MapTier3_7	古博物馆
MapTier4_1	古石陵墓
MapTier4_1Unique	双炎修道院
MapTier4_2	密草神殿
MapTier4_2Unique	轮回的梦魇
MapTier4_3	冰冷通道
MapTier4_4	暮光海滩
MapTier4_5	巨蛛之林
MapTier4_6	月色回廊
MapTier4_6Unique	元帅殿堂
MapTier5_1	地底之河
MapTier5_2	怒浪之港
MapTier5_3	瘴气泥沼
MapTier5_4	堕影墓场
MapTier5_5	疾风峡湾
MapTier5_6	魅影别墅
MapTier6_1	夺魂之殿
MapTier6_1Unique	沉沦之间
MapTier6_2	异蛛巢穴
MapTier6_3	致命岩滩
MapTier6_3Unique	禁闭祭坛
MapTier6_4	旱木林地
MapTier6_5	激战柱廊
MapTier6_5Unique	乌旗守卫的致敬
MapTier7_1	远古街区
MapTier7_1Unique	欧霸的咒怨宝库
MapTier7_2	死寂泥沟
MapTier7_3	积水矿坑
MapTier7_4	剧毒林谷
MapTier7_5	花园迷宫
MapTier8_1	幽魂监牢
MapTier8_2	炙阳峡谷
MapTier8_3	夜语幽林
MapTier8_4	干潮林地
MapTier9_1	滨海幽穴
MapTier9_2	冥神之域
MapTier9_2Unique	远古之印
MapTier9_3	冰川
MapTier9_4	神主居所
MapWorldsAbomination	憎恨之地
MapWorldsAcademy	恶灵学院
MapWorldsAcidLakes	强酸洞穴
MapWorldsAlleyways	危城巷弄
MapWorldsAncientCity	远古之城
MapWorldsArachnidNest	异蛛巢穴
MapWorldsArachnidTomb	灵虫墓穴
MapWorldsArcade	崩坏长廊
MapWorldsArena	竞技场
MapWorldsAridLake	荒芜湖域
MapWorldsArmoury	装备库
MapWorldsArsenal	古兵工厂
MapWorldsAshenWood	旱木林地
MapWorldsAtoll	滨海山丘
MapWorldsAtollUnique	混沌之渊
MapWorldsBarrows	山林秘穴
MapWorldsBasilica	神圣大教堂
MapWorldsBazaar	远古市集
MapWorldsBeach	危岩海滩
MapWorldsBeachLanding	裂隙登陆点
MapWorldsBelfry	钟楼
MapWorldsBog	瘴气泥沼
MapWorldsBoneCrypt	古石陵墓
MapWorldsBoneCryptUnique	远古之印
MapWorldsBrambleValley	黑棘谷地
MapWorldsBurialChambers	幽闭墓领
MapWorldsCage	恶念牢笼
MapWorldsCaldera	寂灵之渊
MapWorldsCanyon	炙阳峡谷
MapWorldsCarcass	恶臭死域
MapWorldsCastleRuins	幽影遗址
MapWorldsCells	幽魂监牢
MapWorldsCemetery	晨曦墓地
MapWorldsCemeteryUnique	魔诅之域
MapWorldsChambersOfImpurity	不净之殿
MapWorldsChannel	秘密通道
MapWorldsChateau	古堡
MapWorldsChateauUnique	普兰德斯庄园
MapWorldsChimera	奇美拉领域
MapWorldsCitadel	幽闭城塞
MapWorldsCitySquare	城中广场
MapWorldsColdRiver_	寒霜之河
MapWorldsColonnade	激战柱廊
MapWorldsColosseum	大决斗场
MapWorldsConservatory	古塔内堂
MapWorldsCoralRuins	珊瑚遗迹
MapWorldsCore	核心
MapWorldsCourthouse	失序教院
MapWorldsCourtyard	奇术之庭
MapWorldsCourtyardOfWasting	荒废之庭
MapWorldsCourtyardUnique	维克塔广场
MapWorldsCoves	疾风峡湾
MapWorldsCrimsonTemple	玫红神殿
MapWorldsCrimsonTownship	绯红小镇
MapWorldsCrystalOre	冰冷通道
MapWorldsCursedCrypt	咒怨陵墓
MapWorldsCursedCryptUnique	懦者的试验
MapWorldsDarkForest	夜语幽林
MapWorldsDefiledCathedral	不洁教堂
MapWorldsDesert	贫瘠之地
MapWorldsDesertSpring	荒漠绿洲
MapWorldsDig	掘地之牢
MapWorldsDrySea	干枯之海
MapWorldsDunes	暮色沙丘
MapWorldsDunesUnique	阿尔伦神柱
MapWorldsDungeon	禁魂炎狱
MapWorldsElderArena	缥缈幻境
MapWorldsElderArenaUber	创世之境
MapWorldsElder_Desert	愚昧沙漠
MapWorldsElder_Elegant	谵妄圣殿
MapWorldsElder_Garden	绝望遗墟
MapWorldsElder_Reef	遗忘之海
MapWorldsElder_Refinery	愚昧之堂
MapWorldsElder_Reliquary	悲伤坑道
MapWorldsElder_River	破灭岛屿
MapWorldsElder_Sceptre	癫狂庄园
MapWorldsElder_Sulphur	失疯废墟
MapWorldsElder_Temple	错乱宝库
MapWorldsElder_Tower	妄想尖塔
MapWorldsElder_Volcano	狂热之河
MapWorldsEstuary	赤寒河岸
MapWorldsExcavation	挖掘场
MapWorldsFactory	工厂遗迹
MapWorldsFields	无边原野
MapWorldsFloodedMine	积水矿坑
MapWorldsForbiddenWoods	禁断之林
MapWorldsForkingRiver	分叉之河
MapWorldsFortress	上古堡垒
MapWorldsFoundry	锻晶车间
MapWorldsFrozenCabins	冻结之舱
MapWorldsGardens	花园迷宫
MapWorldsGeode	水晶洞穴
MapWorldsGhetto	赤贫居所
MapWorldsGorge	冰川
MapWorldsGraveTrough	荒坟凹地
MapWorldsGraveyard	堕影墓场
MapWorldsGrotto	幽暗地穴
MapWorldsHarbinger	先驱者之屿
MapWorldsHarbingerHigh	降临之地
MapWorldsHarbingerLow	降临之地
MapWorldsHarbingerMid	降临之地
MapWorldsHarbingerPrison	先驱者监狱
MapWorldsHarbingerUber	灌注的降临之地
MapWorldsHauntedMansion	幽魂宅邸
MapWorldsHydra	九头蛇巢穴
MapWorldsIceberg	极寒冰原
MapWorldsInfestedValley	疫源林谷
MapWorldsIvoryTemple	白玉神庙
MapWorldsJungleValley	剧毒林谷
MapWorldsLaboratory	实验密室
MapWorldsLair	巢穴
MapWorldsLavaChamber	熔岩之殿
MapWorldsLavaLake	熔岩之湖
MapWorldsLeyline	荒凉原野
MapWorldsLighthouse	孤岛灯塔
MapWorldsLookout	危墙之地
MapWorldsMalformation	畸形亡域
MapWorldsMarshes	绝望沼泽
MapWorldsMausoleum	王陵
MapWorldsMaze	冥神之域
MapWorldsMazeUnique	多里亚尼的迷城
MapWorldsMemoryBoss1	创伤之时
MapWorldsMemoryBoss1_Uber	创伤之时
MapWorldsMemoryBoss2	孤寂之时
MapWorldsMemoryBoss2_Uber	孤寂之时
MapWorldsMemoryBoss3	敬仰之时
MapWorldsMemoryBoss3_Uber	敬仰之时
MapWorldsMemoryTear	回忆裂口
MapWorldsMemoryVault1	机关使宝库
MapWorldsMemoryVault2	狂热者宝库
MapWorldsMemoryVault3	首席院士宝库
MapWorldsMemoryVault4	学者宝库
MapWorldsMesa	赤红山地
MapWorldsMineralPools	废弃矿山
MapWorldsMinotaur	牛头人迷宫
MapWorldsMoonTemple	月影神殿
MapWorldsMoonTempleUnique	暮光古庙
MapWorldsMudGeyser	阴晦泥滩
MapWorldsMuseum	古博物馆
MapWorldsMuseumUnique	幽秘博物馆
MapWorldsNecropolis	魔影墓场
MapWorldsNecropolisUnique	亡者之财
MapWorldsOrchard	密林果园
MapWorldsOvergrownRuin	长草遗迹
MapWorldsOvergrownShrine	密草神殿
MapWorldsOvergrownShrineUnique	轮回的梦魇
MapWorldsPalace	神域之殿
MapWorldsPark	 寂夜林苑
MapWorldsPen	隐晦牢狱
MapWorldsPeninsula	干潮林地
MapWorldsPhantasmagoria	魔灵幻狱
MapWorldsPhoenix	不死鸟锻台
MapWorldsPier	怒浪之港
MapWorldsPit	巨坑
MapWorldsPitUnique	达贝尔的诺言
MapWorldsPlateau	海风高原
MapWorldsPlaza	广场
MapWorldsPort	中转码头
MapWorldsPrecinct	苦行之域
MapWorldsPrimordialBoss1	沸腾之糜
MapWorldsPrimordialBoss2	虹光虚空
MapWorldsPrimordialBoss3	无耐亦无智
MapWorldsPrimordialBoss4	无和亦无谐
MapWorldsPrimordialPool	起源之池
MapWorldsPromenade	月色回廊
MapWorldsPromenadeUnique	元帅殿堂
MapWorldsRacecourse_	巨型竞技场
MapWorldsRamparts	奇迹之墙
MapWorldsReef	危机海礁
MapWorldsRelicChambers	古藏密室
MapWorldsResidence	神主居所
MapWorldsSanctuary	没落圣所
MapWorldsScriptorium	破旧书库
MapWorldsSepulchre	阴暗墓冢
MapWorldsShapersRealm	创世之境
MapWorldsShipyard	炽炎船坞
MapWorldsShore	暮光海滩
MapWorldsShoreUnique	贼窝
MapWorldsShrine	奇术秘殿
MapWorldsSiege	围城
MapWorldsSilo	圆形秘窖
MapWorldsSpiderForest	巨蛛之林
MapWorldsSpiderLair	巨蛛巢穴
MapWorldsSprings	孢子空谷
MapWorldsStagnation	停滞区
MapWorldsSteppes	干燥草原
MapWorldsStrand	致命岩滩
MapWorldsStrandUnique	禁闭祭坛
MapWorldsSulphurVents	硫磺蚀岸
MapWorldsSummit	寒顶之巅
MapWorldsSunkenCity	沉沦之城
MapWorldsSynthesisedWorld	塑合世界
MapWorldsTemple	夺魂之殿
MapWorldsTempleUnique	沉沦之间
MapWorldsTerrace	海滨台地
MapWorldsTheatreOfLies	谎言剧院
MapWorldsThicket	惊惧树丛
MapWorldsTortureChamber	远古街区
MapWorldsTortureChamberUnique	欧霸的咒怨宝库
MapWorldsTower	高塔
MapWorldsToxicSewer	剧毒水道
MapWorldsTribunal	陨坑
MapWorldsTropicalIsland	晴空幽岛
MapWorldsTropicalIslandUnique	纯净乐园
MapWorldsUltimatumBossArena	折磨之塔
MapWorldsUndergroundRiver	地底之河
MapWorldsUndergroundRiverUnique	塞尔.布雷德狼穴
MapWorldsUndergroundSea	滨海幽穴
MapWorldsVaalPyramid	瓦尔金字塔
MapWorldsVaalPyramidUnique	阿兹里的秘宝库
MapWorldsVaalTemple	瓦尔密殿
MapWorldsVault	机关宝库
MapWorldsVilla	魅影别墅
MapWorldsVolcano	火山炎域
MapWorldsWastePool	死寂泥沟
MapWorldsWasteland	荒地
MapWorldsWaterways	危机水道
MapWorldsWharf	毒牙海港
MapWorldsZiggurat	灵祭塔庙
Marshes	绝望沼泽
Master_SP_Volcano	灵魂坩埚
Master_TH_Shipgraveyard	幽寂湾谷
Mastermind's Lair	主脑之巢
Mausoleum	王陵
Mausoleum Hideout	藏身处：王陵
MavenAtlasExile1	圣战者巴兰
MavenAtlasExile2	救赎者维利塔妮娅
MavenAtlasExile3	猎人阿尔赫兹敏
MavenAtlasExile4	督军狄洛克斯
MavenBoss	断情绝境
MavenElderGuardian1	裂界守卫：奴役
MavenElderGuardian2	裂界守卫：寂灭
MavenElderGuardian3	裂界守卫：绞杀
MavenElderGuardian4	裂界守卫：净世
MavenHub	贤主熔炉
Maze	冥神之域
Maze of the Minotaur	牛头人迷宫
Memory Nexus	回忆枢纽
Memory Tear	回忆裂口
Memory Void	回忆虚空
Menagerie Caverns	魔物园洞穴
Menagerie Depths	魔物园水渊
Menagerie Sands	魔物园沙漠
Menagerie Wilds	魔物园荒野
Menagerie_BirdsReptiles	魔物园沙漠
Menagerie_Hub	魔物园
Menagerie_InsectsArachnids	魔物园洞穴
Menagerie_Mammals	魔物园荒野
Menagerie_WaterCreatures	魔物园水渊
Mesa	赤红山地
Metamorphosis_Hub	丹恩的实验室
Mineral Pools	废弃矿山
Moment of Loneliness	孤寂之时
Moment of Reverence	敬仰之时
Moment of Trauma	创伤之时
Monastery of the Keepers	守护者修道院
Moon Temple	月影神殿
Moonlit Chambers	月耀幽室
Morbid Hideout	灾病藏身处
Mountainside	山坡
Mud Geyser	阴晦泥滩
Multi Test	多元试炼
Museum	古博物馆
Mushroom Thicket	蘑菇丛林
Mystical Clearing	秘语之地
NULL	起点
Narrow Ravine	狭窄溪谷
Necropolis	魔影墓场
NecropolisLeague	死寂亡城
Neglected Cellar	遗落地窖
Nocturnal Hideout	藏身处：夜间
Noxious Gutter	剧毒沟壑
Oba's Cursed Trove	欧霸的咒怨宝库
Olmec's Sanctum	远古之印
Orchard	密林果园
Oriath	奥瑞亚
Oriath Delusion	妄想奥瑞亚
Oriath Docks	奥瑞亚港
Oriath Square	奥瑞亚广场
Oubliette Reliquary	地牢圣物厅
Overgrown Apex Hideout	藏身处：蔓生之巅
Overgrown Grove	蔓生庄园
Overgrown Hideout	密草藏身处
Overgrown Ruin	长草遗迹
Overgrown Shrine	密草神殿
Overseer's Tower	狱卒之塔
Palace	神域之殿
Park	 寂夜林苑
Path of Endurance	求生之路
Path of Exile Royale	绝地求生
Pen	隐晦牢狱
Peninsula	干潮林地
Perandus Manor	普兰德斯庄园
PersonalHideout	你的藏身处
PetFlats	宠物区
Petrified Forest	石化森林
Phantasmagoria	魔灵幻狱
Pier	怒浪之港
Pillaged Camp	遭劫营地
Pillars of Arun	阿尔伦神柱
Pit	巨坑
Pit of the Chimera	奇美拉领域
Pits of Sorrow	悲伤坑道
Plateau	海风高原
Plateau of the Gods Hideout	藏身处：众神高原
Plaza	广场
Polaric Hideout	极波藏身处
Polaric Void	虹光虚空
Poorjoy's Asylum	沉沦之间
Port	中转码头
Precinct	苦行之域
Precursor Shrine	先驱神龛
Primeval Chamber	原始密室
Primeval Citadel	原始城堡
Primeval Fortress	原始要塞
Primeval Hideout	藏身处：原始
Primordial Blocks	远古街区
Primordial Pool	起源之池
Prisoner's Gate	监狱大门
Programming	程序世界地图
Programming World	程序世界地图
Prohibited Library	禁断书库
Promenade	月色回廊
PvP Arena	玩家对玩家 小型竞技场
PvP Blitz Arena	玩家对玩家 闪击竞技场
PvP Capture the Flag	玩家对玩家夺旗模式
Quarantined Quarters	放逐密所
Racecourse	巨型竞技场
Radiant Pools	光耀池塘
Ramparts	奇迹之墙
Ravenous Hideout	贪婪藏身处
Reclaimed Barracks	老旧兵营
Records Office	档案处
Red Queen's Chambers Hideout	藏身处：红女王殿堂
Redeemer's Eyrie	救赎者之鹰巢
Redeemer's Hideout	藏身处：救赎者
Reef	危机海礁
Refinery Tunnels	精炼厂隧道
Relic Chambers	古藏密室
Remote Gulch	远方谷地
Repository	储藏库
Repository of Derision	愚昧之堂
Residence	神主居所
Restricted Collection	受限收藏
Restricted Gallery	血迹书廊
Reverent Reliquary	虔敬圣物厅
Rewritten Distant Memory	重著的遥远回忆
Ritualist's Hideout	藏身处：驱灵仪式信徒
River of Hysteria	狂热之河
River's End	江河尽头
Robber's Trench Hideout	劫匪的沟渠藏身处
Rotting Temple	腐坏神殿
Ruins of Despair	绝望遗墟
Runic Stronghold	符纹要塞
Sacred Chambers	圣地秘室
Sacrificial Apex Hideout	藏身处：献祭之巅
Sailor's Folly	水手之愚
Saints End Monastery Hideout	藏身处：圣徒终点修道院
Sanctuary	没落圣所
Sanctum Archives	圣所档案室
Sanctum Cathedral	圣所教堂
Sanctum Mausoleum	圣所王陵
Sanctum Necropolis	禁域墓场
Sanctum Vaults	圣所宝库
SanctumCellar	圣所档案室
SanctumCrypt	禁域墓场
SanctumFoyerChain_1_1	禁域档案室
SanctumFoyerChain_1_2	禁域档案室
SanctumFoyerChain_1_3	禁域档案室
SanctumFoyerChain_2_1	禁域宝库
SanctumFoyerChain_2_2	禁域宝库
SanctumFoyerChain_2_3	禁域宝库
SanctumFoyerChain_3_1	禁域教堂
SanctumFoyerChain_3_2	禁域教堂
SanctumFoyerChain_3_3	禁域教堂
SanctumFoyerChain_4_1	禁域王陵
SanctumFoyerChain_4_2	禁域王陵
SanctumFoyerChain_4_3	禁域王陵
SanctumFoyer_1_1	圣所档案室
SanctumFoyer_1_2	圣所档案室
SanctumFoyer_1_3	圣所档案室
SanctumFoyer_2_1	圣所宝库
SanctumFoyer_2_2	圣所宝库
SanctumFoyer_2_3	圣所宝库
SanctumFoyer_3_1	圣所教堂
SanctumFoyer_3_2	圣所教堂
SanctumFoyer_3_3	圣所教堂
SanctumFoyer_4_1	圣所王陵
SanctumFoyer_4_2	圣所王陵
SanctumFoyer_4_3	圣所王陵
SanctumFoyer_Fellshrine	禁忌圣所
SanctumFoyer_Fellshrine_Deal	禁忌禁域
SanctumFoyer_Start	禁忌圣所
SanctumLycia2	超越
SanctumNave	圣所教堂
SanctumVaults	圣所宝库
Sandy Seabed	金沙海床
Sandy Vestige	狂沙遗迹
Sanguine Hideout	血色藏身处
Sanitorium Annex	病栋耳室
Sanitorium Atrium	病栋门廊
Sanitorium Halls	病栋大厅
Sanitorium Passage	病栋过道
Saqawal's Roost	萨奇沃之所
Sarn Arena	萨恩竞技场
Sarn Arena Staging Area	萨恩竞技场 - 准备区域
Sarn Slums	贫民窟
Scholar's Vault	学者宝库
Scriptorium	破旧书库
Scrublands	灌木之地
Sea of Isolation	遗忘之海
Sealed Basement	封闭地库
Sealed Corridors	尘封长廊
Sealed Repository	被封印的贮藏室
Searing Hideout	灼热藏身处
Secluded Canal	幽寂船道
Secluded Copse	幽寂矮林
Secluded Cove	幽寂湾谷
Secret Laboratory	秘密实验室
Seething Chyme	沸腾之糜
Seething Hideout	沸腾藏身处
Sepulchre	阴暗墓冢
Sepulchre Annex	墓穴耳室
Sepulchre Atrium	墓穴门廊
Sepulchre Halls	墓穴大厅
Sepulchre Passage	墓穴通道
SettlersBossAlleyway	废弃海港
SettlersBossFallenStar	星陨巨坑
SettlersBossPirateCove	水手之愚
Shaped Hideout	塑界藏身处
Shattered Memory	破碎的回忆
Shavronne's Tower	薛朗之塔
Shifting Sands	流沙之地
Shiny Reliquary	闪亮圣物厅
Shipwreck Hideout	船骸藏身处
Shipwreck Reef	船骸礁岩
Shipyard	炽炎船坞
Shore	暮光海滩
Shrine	奇术秘殿
Side Chapel	小礼拜堂
Siege	围城
Silo	圆形秘窖
Simulacrum	梦魇拟像
Skeletal Hideout	钢骨藏身处
Smuggler's Den	珍宝之地
Spectral Hollow	幽魂空谷
Spider Forest	巨蛛之林
Spider Lair	巨蛛巢穴
Spires of Delusion	妄想尖塔
Stagnant Canal	沉寂船道
Stagnation	停滞区
Starfall Crater	星陨巨坑
Stately Hideout	宏伟藏身处
Steppes	干燥草原
Stockroom Hideout	藏身处 - 仓库（大）
Strand	致命岩滩
Strange Sinkhole	奇异洞窟
Submerged Hideout	地下藏身处
Suffocating Fissure	窒息裂缝
Sulphur Vents	硫磺蚀岸
Summit	寒顶之巅
Sunken City	沉沦之城
Sunken Hideout	沉陷藏身处
Sunken Palace Hideout	藏身处：沉没宫殿
Sunken Shingle	岩滩凹穴
Sunspire Hideout	烈日之焰藏身处
Syndicate Hideout	辛迪加秘巢
Syndicate Laboratory	辛迪加实验室
Synthesis Hideout	藏身处：虚空忆境
Synthesis_Boss	分裂的实验室
Synthesis_Guardian1	遥远回忆
Synthesis_Guardian2	遥远回忆
Synthesis_Guardian3	遥远回忆
Synthesis_Guardian4	遥远回忆
Synthesis_Hub	回忆枢纽
Synthesis_Main	回忆虚空
Synthesis_Main10	回忆虚空
Synthesis_Main11	回忆虚空
Synthesis_Main12	回忆虚空
Synthesis_Main2	回忆虚空
Synthesis_Main3	回忆虚空
Synthesis_Main4	回忆虚空
Synthesis_Main5	回忆虚空
Synthesis_Main6	回忆虚空
Synthesis_Main7_	回忆虚空
Synthesis_Main8	回忆虚空
Synthesis_Main9	回忆虚空
Synthesis_MapBoss	脑层
Synthesis_MapGuardian1	改变的遥远回忆
Synthesis_MapGuardian2	增强的遥远回忆
Synthesis_MapGuardian3	扭曲的遥远回忆
Synthesis_MapGuardian4	重著的遥远回忆
Synthesis_Single	回忆碎片
Synthesis_Single10	回忆碎片
Synthesis_Single11	回忆碎片
Synthesis_Single12	回忆碎片
Synthesis_Single2	回忆碎片
Synthesis_Single3	回忆碎片
Synthesis_Single4	回忆碎片
Synthesis_Single5	回忆碎片
Synthesis_Single6	回忆碎片
Synthesis_Single7	回忆碎片
Synthesis_Single8	回忆碎片
Synthesis_Single9	回忆碎片
Synthesis_TippingPoint	破碎的回忆
Synthesised World	塑合世界
TGRMulti	多元试炼
Tane's Laboratory	丹恩的实验室
Tangled Hideout	纠缠藏身处
Tavern Hideout	藏身处：客栈
Temple	夺魂之殿
Terrace	海滨台地
Thaumaturgical Hideout	藏身处：奇术
The Alluring Abyss	诱人的深渊
The Ancient Pyramid	古金字塔
The Apex of Sacrifice	生贽之尖
The Aqueduct	水道遗迹
The Arachnid Tomb	蜘蛛坟墓
The Archives	档案室
The Ascent	奥瑞亚之道
The Ashen Fields	灰原
The Atlas of Worlds	异界图鉴
The Bath House	古兵工厂
The Battlefront	激战广场
The Beachhead	降临之地
The Beacon	孤岛灯塔
The Belly of the Beast	巨兽沼泽
The Belly of the Beast Level 1	巨兽沼泽 1 层
The Belly of the Beast Level 2	巨兽沼泽 2 层
The Black Barya	漆黑巴雅
The Blood Aqueduct	赤红通道
The Body Pit	血汗深坑
The Boiling Lake	沸水湖泊
The Bridge Encampment	断桥营地
The Bridge Enraptured	狂喜之桥
The Brig	禁闭室
The Brine King's Reef	惊海之王的海礁
The Broken Bridge	河畔断桥
The Burning Cave	燃烧的洞穴
The Cage	牢笼
The Canals	藏骸运河
The Catacombs	黑石陵墓
The Cathedral Rooftop	教堂顶楼
The Causeway	堤道
The Cavern of Anger	怨忿之窟深处
The Cavern of Wrath	怨忿之窟
The Caverns	洞穴
The Chamber of Greed	贪婪大厅
The Chamber of Innocence	纯净圣殿
The Chamber of Sins Level 1	罪孽之殿 1 层
The Chamber of Sins Level 2	罪孽之殿 2 层
The Chattering Halls	呢喃大厅
The City of Sarn	萨恩城废墟
The Climb	碎岩山坡
The Coast	暮光海滩
The Constrictor	裂界守卫：绞杀
The Control Blocks	控制区
The Court of Chaos	混沌法庭
The Coward's Trial	懦者的试验
The Crematorium	火葬场
The Croaking Halls	嘶哑大厅
The Crossroads	危机叉路
The Crypt	寂静陵墓
The Crypt Level 1	寂静陵墓 1 楼
The Crypt Level 2	寂静陵墓 2 楼
The Crystal Veins	水晶矿脉
The Demonic Shrine	恶魔神龛
The Den	兽穴
The Descent	斜坡
The Desecrated Chambers	亵渎之间
The Desecrated Shrine	亵渎神龛
The Diabolic Crypt	恶魔地穴
The Docks	不朽海港
The Dread Thicket	惊魂树洞
The Dreadnought Hideout	藏身处：无畏战车
The Dried Lake	干涸湖岸
The Dungeon of Anarchy	混乱地牢
The Dungeon of Necromancy	死灵地牢
The Ebony Barracks	乌旗守卫兵营
The Ember Crypt	灰烬地穴
The Endless Ledge	无尽山脊
The Enslaver	裂界守卫：奴役
The Entrance Hall	入口大厅
The Eradicator	裂界守卫：寂灭
The Eternal Laboratory	永恒的实验室
The Fallen Courts	堕影庭院
The Fathomless Depths	无底深渊
The Feeding Trough	饲槽
The Fellshrine Ruins	堕道遗迹
The Fetid Pool	恶水池
The Flooded Depths	水声之渊
The Foothills	巨石丘陵
The Forbidden Ruins	废弃遗址
The Forbidden Sanctum	禁忌圣所
The Forbidden Vault	隐秘宝库
The Forest Encampment	森林营地
The Freezing Chamber	冰冻大厅
The Frozen Abyss	冷冻的深渊
The Frozen Cave	冰封洞穴
The Glittering Cave	闪亮洞窟
The Glittering Crypt	闪亮地穴
The Grain Gate	稻穗之门
The Grand Arena	大竞技场
The Grand Promenade	月色回廊
The Hall of Grandmasters	元帅殿堂
The Hall of Heroes	英雄大厅
The Halls of the Dead	亡者之境
The Harbour Bridge	港湾大桥
The Harvest	育灵之室
The Haunted Dungeon	闹鬼的地牢
The Haunted Reliquary	闹鬼的遗物厅
The Heart of Phrecia	费西亚之心
The Hidden Underbelly	隐藏的薄弱之地
The High Gardens	贵族花园
The Hollow Cave	空心洞穴
The Imperial Fields	帝国平原
The Imperial Gardens	皇家花园
The Infernal Shrine	地狱火神龛
The Inner Halls Level 1	内部大厅 1 楼
The Inner Halls Level 2	内部大厅 2 楼
The Inner Halls Level 3	内部大厅 3 楼
The Karui Fortress	卡鲁要塞
The Lake of Kalandra	卡兰德之湖
The Ledge	沉寂海崖
The Library	图书馆
The Lightless Hollow	暗光深坑
The Lost Cathedral	失落大教堂
The Lower Prison	禁灵之狱下层
The Lunaris Concourse	月影广场
The Lunaris Temple Level 1	月影神殿 1 层
The Lunaris Temple Level 2	月影神殿 2 层
The Manor Foyer	庄园前厅
The Marketplace	市集地带
The Maven's Crucible	贤主熔炉
The Menagerie	魔物园
The Mines Level 1	漆黑矿坑:第 1 层
The Mines Level 2	漆黑矿坑:第 2 层
The Misty Cave	迷蒙的地穴
The Mortal Tomb	凡人的坟墓
The Mud Flats	炙热盐沼
The Necromantic Crypt	死灵地穴
The Necropolis	死寂亡城
The Nexus	核心
The Northern Forest	北部密林
The Oasis	绿洲
The Obelisks of Faith	信仰方尖碑
The Old Fields	前哨原野
The Ossuary	藏古堂
The Pale Court	苍白议会
The Phrecia Outskirts	费西亚郊区
The Purifier	裂界守卫：净世
The Putrid Cloister	幽秘博物馆
The Quarry	采石场
The Quay	中转码头
The Rasping Halls	刺耳大厅
The Ravaged Square	广场遗迹
The Refinery	精炼厂
The Reliquary	遗物圣所
The Ridge	寂默山岭
The Riverways	河道
The Rogue Harbour	黄金港
The Rotting Core	育灵之室
The Ruined Square	广场遗迹
The Sacred Grove	古灵庄园
The Sarn Encampment	萨恩营地
The Sarn Ramparts	奇迹之墙
The Sceptre of God	神权之塔
The Sewers	下水道
The Shaper's Realm	创世之境
The Ship Graveyard	魅影船墓
The Ship Graveyard Cave	魅影船墓洞穴
The Shrine of the Pagan God	异教神坛
The Simian Cave	猴子洞窟
The Skeletal Caverns	魔侍洞穴
The Slave Pens	奴隶深坑
The Slums	贫民窟
The Solaris Concourse	日耀广场
The Solaris Temple Level 1	日耀神殿 1 层
The Solaris Temple Level 2	日耀神殿 2 层
The Southern Forest	南部森林
The Sovereign	君临号
The Sovereign Hideout	藏身处：君临号
The Stormy Ledge	风暴山脊
The Submerged Passage	海潮地穴
The Syndrome Encampment	癔症营地
The Templar Courts	圣堂高庭
The Templar Laboratory	圣堂教团实验室
The Temple of Atzoatl	阿佐亚特神庙
The Temple of Decay Level 1	坠欲之殿 1 层
The Temple of Decay Level 2	坠欲之殿 2 层
The Tidal Island	海潮孤岛
The Tomb of Statues	雕像的坟墓
The Torched Courts	化作火海的高庭
The Tower of Ordeals	折磨之塔
The Toxic Conduits	剧毒管道
The Tunnel	隧道
The Twilight Strand	绝望岩滩
The Twilight Temple	暮光古庙
The Upper Prison	禁灵之狱上层
The Upper Sceptre of God	上层神权之塔
The Utzaal Arena	乌扎尔竞技场
The Vaal City	瓦尔古城
The Vaal Ruins	瓦尔废墟
The Vastiri Desert	贫瘠之地
The Vault of the Guardians	守护者的避难所
The Vinktar Square	维克塔广场
The Viridian Wildwood	维里迪安荒林
The Weaver's Chambers	织网者巢穴
The Western Forest	西部密林
The Wetlands	湿地
Theatre of Lies	谎言剧院
Thermal Vents	热泉裂口
Thicket	惊惧树丛
Timekeeper's Hideout	藏身处：时间守护者
Timeworn Reliquary	尘封圣物厅
Titan Apex Hideout	藏身处：泰坦之巅
Tomb of the Banished	放逐之墓
Tower	高塔
Towering Hideout	塔楼藏身处
Toxic Sewer	剧毒水道
Traumatic Reliquary	创痛圣物厅
Trial of Burning Rage	暴怒试炼
Trial of Crippling Grief	哀痛试炼
Trial of Lingering Pain	怨痛试炼
Trial of Piercing Truth	真实试炼
Trial of Stinging Doubt	犹疑试炼
Trial of Swirling Fear	极惧试炼
Trial of the Ancestors Hideout	藏身处：命运试炼
Tropical Island	晴空幽岛
Tul's Domain	托沃领域
Tunnels	隧道
Twisted Burrow	扭曲地穴
Twisted Distant Memory	扭曲的遥远回忆
Twisted Inquisitorium	扭曲审判所
UberBenevolenceVault_	虔敬圣物厅
UberEaterOfWorldsVault	内脏残骸
UberIgnoranceVault	创痛圣物厅
UberMavenVault	闪亮圣物厅
UberNeglectVault	孤寂圣物厅
UberSearingExarchVault	档案圣物厅
UberShaperVault	宇宙圣物厅
UberSirusVault	地牢圣物厅
UberUberElderVault	腐烂圣物厅
UberVenariusVault	遗忘之圣物
UltimatumArena	乌扎尔竞技场
UltimatumArenaEndgame	乌扎尔竞技场
UltimatumBossArena	折磨之塔
Underbelly	薄弱之地
Undercity Hideout	地下城藏身处
Underground River	地底之河
Underground Sea	滨海幽穴
Unearthed Hideout	墓穴藏身处
Untainted Paradise	纯净乐园
Urban Sprawl Hideout	藏身处：无边蔓延
Utzaal Outskirts	乌扎尔郊野
Uul-Netol's Domain	乌尔尼多领域
Vaal Nexus	瓦尔枢纽
Vaal Outpost	瓦尔哨站
Vaal Pyramid	瓦尔金字塔
Vaal Reliquary	瓦尔遗物厅
Vaal Ruined Chamber	瓦尔废墟密室
Vaal Temple	瓦尔密殿
Vast Plains Hideout	藏身处：无际平原
Vastiri Plains Hideout	藏身处：瓦斯提里平原
Vastiri Racecourse Hideout	藏身处：瓦斯提里赛道
Vault	机关宝库
Vaults of Atziri	阿兹里的秘宝库
Vaults of Insanity	错乱宝库
Veritania, The Redeemer	救赎者维利塔妮娅
Villa	魅影别墅
Visceral Reliquary	内脏残骸
Void Hideout	虚空藏身处
Voidborn Reliquary	虚空血脉圣物厅
Volcanic Cave Hideout	藏身处：火山洞穴
Volcanic Island	火山岛
Volcano	火山炎域
Walled-off Ducts	水道密室
Warlord's Keep	督军之护
Waste Pool	死寂泥沟
Wasteland	荒地
Wastes of Lunacy	失疯废墟
Waterways	危机水道
Whakawairua Tuahu	禁闭祭坛
Wharf	毒牙海港
Wildfire Clearing Hideout	藏身处：野火空地
Wildwood Hideout	藏身处：荒林
Winding Pier	狂风码头
Wraeclast Pantheon	瓦尔克拉斯神殿
Xoph's Domain	索伏领域
Yaochi Hideout	藏身处：西灵王母窟
Your Guild Hideout	你的公会藏身处
Your Hideout	你的藏身处
Zealot's Vault	狂热者宝库
Ziggurat	灵祭塔庙
brig	禁闭室
ctf1	玩家对玩家夺旗模式
ctf2	玩家对玩家夺旗模式
ctf3	玩家对玩家夺旗模式
ctf3open	玩家对玩家夺旗模式
ctf4	玩家对玩家夺旗模式
ctf4open	玩家对玩家夺旗模式
ctf5	玩家对玩家夺旗模式
ctf6	玩家对玩家夺旗模式
ctf7	玩家对玩家夺旗模式
ctf8	玩家对玩家夺旗模式
ffa1_1	萨恩竞技场
ffa2_1	萨恩竞技场
ffa3_1	萨恩竞技场
pvp1	玩家对玩家 小型竞技场
pvp1Cruel	玩家对玩家 小型竞技场
pvp1Open	玩家对玩家 小型竞技场
pvp2	玩家对玩家 中型竞技场
pvp2Open	玩家对玩家 中型竞技场
pvp3	玩家对玩家 大型竞技场
pvp3Cruel	玩家对玩家 大型竞技场
pvp3Open	玩家对玩家 大型竞技场
pvpBlitz	玩家对玩家 闪击竞技场
pvpTown	萨恩竞技场 - 准备区域
";

    const string Monsters = @"
A'alai	艾亚莱
Abaxoth, the End of All That Is	终焉之末阿巴萨斯
Abberath's Elite	艾贝拉斯的精英
Abberath, the Cloven One	艾贝拉斯
Abhorred Elitist	不朽精锐
Aboriginal Chieftain	元灵酋长
Abstract of Judgement	深奥的审判
Abyssal Crystal	深渊水晶
Abyssal Spire	深渊尖塔
Abyssal Strangler	深渊绞杀者
Abyssal Walker	深渊行者
Accursed Deceiver	受诅咒的诈欺者
Accursed Monolith	禁锢石像
Achioc, the Glacier	沉冰之兆阿希奥克
Acid Slitherer	嗜血滑行者
Adherent of Zarokh	扎洛卡
Adiyah, the Wayfinder	寻路者艾蒂娅
Admiral Darnaw	海军上将达诺
Admiral Valerius	瓦勒留斯提督
Adolescent Arachnid	未熟蜘蛛
Adolescent Rhex	青春凶鸟
Adolescent Rhoa	怒啄恐喙鸟
Adolescent Saqawine Rhoa	苍空恐喙鸟幼崽
Adolescent Wolf	幼狼
Afarud Bladedancer	阿法鲁德刃舞者
Afarud Chest	阿法鲁德宝箱
Afarud Shieldbearer	阿法鲁德擎盾者
Afarud Stolen Treasure	阿法鲁德失窃宝藏
Affliction Totem	折磨图腾
Agent of the Void	虚空魅影
Aggravated Wound	恶化伤口
Aggressive Saqawine Rhoa	冲动苍空恐喙鸟
Agnerax	阿格拉斯
Agnerix	阿格莉斯
Agnosia, Arbiter of the Hollow	虚空仲裁者阿格诺西亚
Agony Crawler	苦痛爬行者
Ahuana	阿华纳
Ahuana, Architect of Ceremonies	仪式建筑师阿华娜
Ahuatotli, the Blind	盲目者亚华托提利
Aidan the Frenzied	迅捷之影艾丹
Ailentia Rac	艾伦迪亚
Ailith	艾利丝
Ainsley Varrich	安斯雷·瓦里希
Aisling Laffrey	爱斯林·拉佛瑞
Akaveesh	阿卡比思
Akoya	阿寇亚
Al-Hezmin, The Hunter	猎人阿尔赫兹敏
Alal the Terrifying	恐怖的阿拉尔
Albino Rhoa	白毛恐喙鸟
Alira	阿莉亚
Alira Darktongue	禁忌祭者阿莉亚
Alira's Archer	阿莉拉的弓手
Alira's Bandit	阿莉拉的土匪
Alira's Blood Guard	阿莉亚的赤血守卫
Alira's Blood Hand	阿莉亚的赤血杀手
Alira's Deadeye	阿莉亚的穿心之弓
Alira's Dearest	阿莉亚的宠物
Alira's Martyr	阿莉亚的狂信者
Alira's Souleye	阿莉亚的断魂弓手
Aloris, the First Light	曙光阿罗瑞斯
Alpha Paradisae	圣域元灵
Alpine Devil	尖角羊人
Alpine Shaman	羊人萨满
Also Hailrake	严寒之使
Altered Synthete	变化的融合体
Alva, Master Explorer	阿尔瓦，探索大师
Amalgam of Nightmares	噩梦水银
Amanamu, Liege of the Lightless	暗光领主阿曼娜姆
Amarissa, Daughter of Merveil	莫薇儿之女埃玛莉莎
Ambrius, Legion Slayer	千人斩安布里奥斯
Ambrosia, Daughter of Merveil	莫薇儿之女艾布萝西雅
Amplifier Defender	增幅器守护者
Anacuacotli, Death's Worship	绿齿加洛德
Ancestral Spirit	先祖之灵
Ancient Archer	远古骨弓手
Ancient Architect	古代建筑师
Ancient Bonestalker	远古遗骸
Ancient Combatant	古代斗士
Ancient Construct	远古创造物
Ancient Contender	古代挑战者
Ancient Convict	远古囚徒
Ancient Dead	远古幽灵
Ancient Devourer	远古吞噬者
Ancient Hero	远古英雄
Ancient Phantasm	远古幻灵
Ancient Sculptor	古代雕塑家
Ancient Sentry Apparatus	远古安保装置
Ancient Spearman	上古锋矛
Ancient Suffering	远古冤魂
Ancient Worker	远古工人
Ancient Wraith	远古恶灵
Angered Ancestor	愤怒的祖先
Angered Remains	愤怒骨灵
Angler Maw	垂钓巨口
Animated Axe	幻灵之斧
Animated Glacier	幻化冰川
Animated Guardian	幻灵守卫
Animated Reef	幻化珊瑚
Animated Staff	幻灵之杖
Animated Stone	幻化魔像
Animated Sword	幻灵之剑
Animated Weapon	幻灵武器
AnimatedWeapon	幻化武器
Ankhona, Runner of the Hollow	虚空行者安阔纳
Anomaly	奇异者
Antalie Napora	安塔莉
Antonio Bravadi	安东尼奥
Apex Monstrosity	至尊魔怪
Apex Sentinel	巅峰近卫
Ara, Sister of Light	光明姐妹娥拉
Arachnid Familiar	蛛形御灵
Arachnoxia	黑寡妇
Arakaali's Acolyte	阿拉卡力的侍僧
Arakaali's Creation	阿拉卡力的幼崽
Arakaali's Daughter	阿拉卡力的女儿
Arakaali's Gift	阿拉卡力的礼物
Arakaali's Horror	阿拉卡力的恐怖
Arakaali's Monstrosity	阿拉卡力的畸形
Arakaali, Spinner of Shadows	暗影织网者阿拉卡力
Arc Tower	电弧之塔
Arcane Anchor	奥术之锚
Arch-Druid of the Broken Circle	裂环大祭司
Archaic Construct	远古之遗
Archbishop Geofri the Abashed	造谣者大主教吉尔菲
Archer Statue	弦影岩灵
Arctic Breath Skull	极地吐息之颅
Arctic Golem	极寒魔像
Arctic Wolf	冰霜巨狼
Arduk, Spreader of Rot	腐化传播者亚达克
Arena Champion	竞技场勇士
Arena Master	竞技场大师
Argient	亚吉恩特
Argus	阿格斯
Aria Vindicia	审魂者艾莉亚
Armala, the Widow	寡妇制造者阿玛拉
Armios Bell	阿密欧斯
Armour Cruncher	毁甲巨兽
Arranged Anatomy	裂脏骨刃
Arsonist	纵火狂
Arteth, Selenia's Herald	赛琳娜的信徒阿特斯
Artless Assassin	拙劣刺客
Arwyn, the Houndmaster	兽猎大师阿尔文
Ascended Sentinel of Absolution	飞升赦罪哨卫
Ascended Sentinel of Dominance	飞升统御哨卫
Ash Harvester	镰刀尸骨
Ash Lessard	灰烬莱萨德
Ash Prophet	烈火咒师
Ashblessed Warden	灰祝守卫
Ashen Buccaneer	冥语海盗
Aspect of Annihilation	湮灭之回响
Aspect of Destruction	覆灭之回响
Aspect of Fury	狂乱之回响
Aspect of Glory	荣耀化身
Aspect of Grace	优雅化身
Aspect of Might	力量化身
Aspect of Rage	愤怒之回响
Aspect of Ruination	毁灭之回响
Aspect of Simi	希密的幻象
Aspect of Violence	力量之回响
Asphyxia	海礁之主
Assault Ribbon	突袭者缎带
Astral Instrument	星界器具
Astral Lich	星界巫妖
Astral Warden	星界守卫
Ataxia, Forged in the Fissure	裂隙之铸阿塔西亚
Atlas Militia	异界兵勇
Atmohua, Architect of Iron	阿特莫瓦，钢铁建筑师
Atziri's Chosen	阿兹里的爱将
Atziri's Devoted	阿兹里的信徒
Atziri's Pride	阿兹里之傲
Atziri, Queen of the Vaal	瓦尔女王阿兹里
Augmented Bloodworm	强能血虫
Augmented Dead	强化死者
Augmented Grappler	强化捕捉者
Augmented Hatchling	强核幼蛛
Augmented Synthete	强化的融合体
Augustina Solaria	迎阳者奥古丝汀娜
Aukuna, the Black Sekhema	奥库娜，漆黑丝克玛
Aul, the Crystal King	水晶之王奥尔
Aulen Greychain	巨力奥伦
Aurate Archer	光耀之弦
Aurate Warrior	光耀斗士
Aureate Gargoyle	金光石像鬼
Aureate Guardian	金光守卫
Aurelio Voidsinger	哈根缇奥
Auric Champion	圣洁斗士
Auric Colossus	圣洁巨神兵
Auric Lion	华丽狮像
Aurid Synthete	酸试融合体
Auriot	奥利欧特
Auto-Enforcer	自动执行者
Autonomir, Reaver of Drones	傀儡掠夺者奥托诺米尔
Autumnal Archer	迟暮射手
Avalanche Golem	雪崩魔像
Avalanche Rider	雪崩骑士
Avarius, Reassembled	重塑之阿瓦留斯
Avatar of Apocalypse	启示之象
Avatar of Ash	余烬之象
Avatar of Pain	苦痛之象
Avatar of Rot	腐朽之灵
Avatar of Silence	沉默之象
Avatar of Thunder	雷之化身
Avatar of Undoing	无用之角
Avatar of Winter	寒冬之象
Avatar of the Forge	造物之象
Avatar of the Goat	圣羊化身
Avatar of the Hellion	地狱犬传奇
Avatar of the Huntress	女猎手化身
Avatar of the Skies	天空之象
Avatar of the Snake	巨蛇传奇
Avatar of the Tempest	暴风之征兆
Avian Clot	丛林黏喉鸟
Avian Retch	丛林反刍鸟
Awakened	觉醒腐尸
Awoken Giant	觉醒巨人
Axehorn, Earth Flattener	锤地者亚科斯霍恩
Axiom Frostguard	冰霜狱卫
Axiom Thunderguard	雷电狱卫
Azcapa, Architect of the Guild	阿兹卡帕，公会建筑师
Azmeri Ancestor	阿兹莫里先人
Azure Ape	苍蓝之猿
Azure Assassin	碧蓝刺客
Azure Shrieker	碧蓝尖啸者
Azure Wraith	碧蓝恶灵
Azurite Ant	蓝晶矿蚁
Azurite Tower	蓝晶之塔
Azurite Turret	蓝晶炮塔
Azurite Widow	蓝晶寡妇蛛
Backbreaker	背摔力士
Balah, Duke	公爵巴拉哈
Ball Lightning Trap	天雷之珠陷阱
Balus Stoneskull	石颅贝卢斯
Bameth Cultist	巴曼斯信徒
Bameth, Shifting Darkness	黑暗深渊巴曼斯
Banisher of the Cleansed	净化放逐者
Banner of Action	行动之兆
Banner of Hatred	憎恨旗帜
Banner of Knowledge	知识之兆
Banner of Passion	激情之兆
Baracus Phraxisanct	巴拉库斯·菲拉夏桑特
Baran, The Crusader	圣战者巴兰
Baranite Cleric	追随巴兰的牧师
Baranite Inquisitor	追随巴兰的审判官
Baranite Preacher	追随巴兰的教士
Baranite Purge Knight	追随巴兰的净化骑士
Baranite Sister	追随巴兰的修女
Baranite Templar	追随巴兰的圣堂武僧
Baranite Thaumaturge	追随巴兰的奇术师
Barb Serpent	棘刺巨蛇
Barkhul	巴尔克霍
Barrow Ape	遗冢狂猿
Barthol, the Corruptor	巴索尔, 腐化之光
Barthol, the Pure	巴索尔, 纯净之光
Batoor, of the Afarud	巴图尔，阿法鲁德一族
Battlecharger	狂战者
Bazur	巴萨罗斯
Beacon of Inevitability	必胜的灯塔
Bear Acolyte	熊心盗贼
Bearded Bolter	长须电术士
Bearded Devil	长须羊人
Bearded Shaman	长须术师
Bearded Skycaller	羊人唤空者
Beast of the Pits	地底巨兽
Beheader Ataguchu	刽子手阿塔古楚
Beidat, Archangel of Death	死亡天使贝达特
Belcer, the Pirate Lord	海盗之主贝尔瑟
Berrots, The Breaker	破坏者贝罗特斯
Bestial Maw	狂野裂齿兽
Bestial Spirit	虎之灵
Billowing Totem	巨浪图腾
Bin'aia, Crimson Rain	绯红之雨宾妮雅
Birthed Ursa	分娩之爪
Bitter Deceiver	苦寒诈欺者
Black Death	灾疫之兆
Black Death, Pain Unending	痛苦征服者莫德雷
Black Mórrigan	黑羽之莫丽根
Black Scorpion	黑蝎
Black Scythe Arbalist	黑镰劲弩
Black Scythe Mercenary	黑镰佣兵
Blackbark Demolisher	黑皮破坏者
Blackblooded Blisterboil	黑血脓疱兽
Blackblooded Cretin	黑血蠢物
Blackblooded Proboscite	黑血长吻兽
Blackblooded Tarhulk	黑血焦油巨兽
Blackguard Arcmage	乌旗守卫雷使
Blackguard Avenger	乌旗守卫复仇者
Blackguard Chaplain	乌旗守卫牧师
Blackguard Elite	乌旗守卫精英
Blackguard Enforcer	暴怒乌旗守卫
Blackguard Firemage	乌旗守卫炎使
Blackguard Interrogator	酷刑乌旗守卫
Blackguard Jaeger	乌旗守卫猎手
Blackguard Mage	乌旗守卫法师
Blackguard Scout	乌旗守卫哨兵
Blackguard Scout Commander	乌旗守卫哨兵指挥官
Blackguard Soldier	乌旗守卫士兵
Blackguard Spectre	幽灵乌旗守卫
Blackguard Stalker	秘卫
Blackguard Stormmage	乌旗守卫风暴使
Blackguard Tempest	乌旗守卫之雷
Blackguard of Hatred	憎恨乌旗守卫
Blackguard of Wrath	愤怒乌旗守卫
Blackhowl, Prime Stalker	黑吼，至尊潜踪者
Blackwater	暗水
Blade Blossom	飞刃盛开
Bladeback Guardian	锋背
Bladetooth	刃牙
Blasphemer	亵渎者
Blast Rain Trap	爆裂箭雨陷阱
Bleached Coconut Crab	苍白椰子蟹
Bleached Crawler	白化巨蟹
Bleached Crustacean	苍白巨蟹
Bleached Horror	苍白恐惧
Bleached Kelp Crab	苍白海蟹
Bleached Spider Crab	苍白蜘蛛蟹
Bleached Spray Crab	苍白喷蟹
Bleak Aspirant	苍白斗士
Bleak Vicar	苍白教士
Blessed Sister	神佑之女
Blight Herald	菌潮信使
Blight Lurcher	菌潮潜行者
Blightblade	瘟疫之刃
Blighted Afarud Bladedancer	菌潮阿法鲁德刃舞者
Blighted Afarud Commander	菌潮阿法鲁德指挥官
Blighted Afarud Shieldbearer	菌潮阿法鲁德擎盾者
Blighted Ancient Archer	菌潮远古骨弓手
Blighted Arachnid	菌潮异蛛
Blighted Arcmage	菌潮大法师
Blighted Assemblage	菌潮会众
Blighted Beast	菌潮魔物
Blighted Blood Ape	菌潮血面狂猿
Blighted Bone Rhoa	菌潮枯骨恐喙鸟
Blighted Bonestalker	菌潮猎骨者
Blighted Bramble Cobra	菌潮荆棘眼镜蛇
Blighted Brine	菌潮惊海
Blighted Brute	菌潮巨兽
Blighted Bullock	菌潮惊牛
Blighted Burned Hellion	菌潮燃烧地狱犬
Blighted Cannibal	菌潮食人族
Blighted Carnage Ape	菌潮冷血狂猿
Blighted Cave Arach	菌潮洞穴蛛灵
Blighted Chieftain	菌潮酋长
Blighted Cinder Elemental	菌潮炽炎魔像
Blighted Colossal	菌潮巨像
Blighted Condemned	菌潮定罪者
Blighted Corpse-Knit Beetle	菌潮缝尸甲虫
Blighted Cultist	菌潮信徒
Blighted Dead	菌潮腐尸
Blighted Deadeye	菌潮锐眼
Blighted Devil	菌潮恶魔
Blighted Devotee	菌潮皈依者
Blighted Dreadwheel	菌潮惊惧之轮
Blighted Egg Sac	菌潮卵袋
Blighted Elite	菌潮精英
Blighted Evangelist	菌潮布道者
Blighted Experimenter	菌潮实验者
Blighted Fiend	菌潮邪魔
Blighted Fire	菌潮之火
Blighted Fire-eater	菌潮吞火者
Blighted Fire-raiser	菌潮炎咒师
Blighted Fowl	菌潮飞禽
Blighted Freak	菌潮怪胎
Blighted Frenzyhound	菌潮狂怒犬
Blighted Frostwing	菌潮冰霜之翼
Blighted Frozen Titan	菌潮冰霜泰坦
Blighted Gladiator	菌潮角斗士
Blighted Goatman	菌潮羊人
Blighted Goliath	菌潮巨人
Blighted Great Rhoa	菌潮巨型恐喙鸟
Blighted Guardian	菌潮守卫者
Blighted Hatchling	菌潮幼蛛
Blighted Hellion	菌潮地狱犬
Blighted Highwayman	菌潮壮硕路霸
Blighted Hound	菌潮猎犬
Blighted Icy Manifestation	菌潮冰霜元素
Blighted Impaler	菌潮穿刺者
Blighted Incinerator	菌潮焚化者
Blighted Initiate	菌潮新兵
Blighted Ink Spinner	菌潮喷墨巨蛛
Blighted Justicar	菌潮执法官
Blighted Lanternbearer	菌潮持灯者
Blighted Larva	菌潮孵化者
Blighted Leaping Spider	菌潮跃影巨蛛
Blighted Madman	菌潮狂人
Blighted Maelström	菌潮魔暴
Blighted Mage	菌潮法师
Blighted Martyr	菌潮殉道者
Blighted Miner	菌潮矿工
Blighted Miscreation	菌潮古灵实验者
Blighted Murk Runner	菌潮阴暗恐喙鸟
Blighted Necromancer	菌潮死灵法师
Blighted Outcast	菌潮放逐者
Blighted Pelter	菌潮投掷者
Blighted Pest	菌潮害虫
Blighted Petrel	菌潮海燕
Blighted Pitbull	菌潮斗士
Blighted Punisher	菌潮惩戒者
Blighted Rattler	菌潮骨灵
Blighted Regurgitator	菌潮反刍者
Blighted Relic	菌潮圣物
Blighted Rhoa Scavenger	菌潮食尸恐喙鸟
Blighted Risen	菌潮复生者
Blighted Rumbler	菌潮震裂魔像
Blighted Scout	菌潮斥候
Blighted Serpent	菌潮巨蛇
Blighted Shaman	菌潮萨满
Blighted Shard	菌潮碎片
Blighted Shield Crab	菌潮护盾蟹
Blighted Shrieker	菌潮尖啸者
Blighted Sister	菌潮雪吟者
Blighted Sniper	菌潮狙击手
Blighted Spawn	菌潮幼体
Blighted Spider Crab	菌潮蜘蛛蟹
Blighted Spine Construct	菌潮刺针创造物
Blighted Spore	菌潮孢子
Blighted Spray Crab	菌潮喷水蟹
Blighted Stalker	菌潮潜踪者
Blighted Stone Crab	菌潮石肌蟹
Blighted Swarmer	菌潮集群
Blighted Tangle	菌潮纠缠
Blighted Tarantula	菌潮毛蛛
Blighted Thug	菌潮恶徒
Blighted Thundercaller	菌潮唤雷者
Blighted Tidal Crab	菌潮汐声蟹
Blighted Undying	菌潮不朽者
Blighted Viper	菌潮蝰蛇
Blighted Virulent Spider	菌潮致命巨蛛
Blighted Ward	菌潮典狱长
Blighted Wolf Alpha	菌潮头狼
Blighted Zealot	菌潮狂热者
Blighted Zombie Rhoa	菌潮腐败恐喙
Blightraise	坏灭
Blind Watcher	盲眼守望者
Blinkflame	海滨之炎
Blistered Arach	火囊蜘蛛
Bloated Crewman	浮肿船员
Bloated Meatsack	肿胀肉囊
Bloated Monstrosity	浮肿巨兽
Blood Advocate	鲜血拥护者
Blood Ape	血面狂猿
Blood Apex	鲜血金字塔
Blood Chieftain	血面酋长
Blood Construct	鲜血构造体
Blood Demon	血魔
Blood Elemental	血灵
Blood Morpher	化血之灵
Blood Priest	鲜血骨牧
Blood Progenitor	巨猿血祖
Blood Raven	血乌鸦
Blood Sister	血溅公主
Blood Stasis 	冷血之灵
Blood Swarm	嗜血虫群
Blood Vortex	红之灵旋
Blood Worm	血虫
Blood Zealot	鲜血狂热者
Blood of Bameth	巴曼斯之血
Blood of Haast	哈斯特之血
Bloodback Hatchling	血背幼蛛
Bloodblessed Conqueror	血祝征服者
Bloodbound Warrior	血缚勇士
Blooddrinker	饮血之灵
Bloodsoaked Executioner	沐血处刑者
Bloodsoaked Fallen	红之堕灵
Bloodsoaked Vanguard	红之先锋
Bloodstained Archer	染血弓手
Bloodstained Conjuror	红痕咒师
Bloodstained Fallen	红痕堕灵
Bloodstained Vanguard	红痕先锋
Bloodstained Warrior	染血战士
Bloodstorm	血风暴
Bloodtainter Arachnid	血秽异蛛
Bloodwing's Raven	血翼瑞雯
Bloodworm	血虫
Bloody Burrower	血腥腐虫
Blue Frog	蓝蛙
Bluntslag	熔炎徽记
Boar Acolyte	豪猪盗贼
Boiled Dead	沸者遗骨
Boiling Ambusher	烈火伏击者
Boiling Strider	沸腾之灵
Boka	波卡
Bolt Brownfur	棕背博尔特
Bolt Brownfur, Earth Churner	大地流放者棕胡子
Bone Archer	骨弓手
Bone Bird	骸骨恐喙鸟
Bone Chewer	啄骨者
Bone Cruncher	碎骨兽
Bone Feeder	食骨者
Bone Husk	骨壳
Bone Rhoa	枯骨恐喙鸟
Bone Scavenger	食腐骨喙
Bone Stalker	骨之史杜克
Bone Warden	灵骸守卫
Bonechomp	碎骨者
Bonestilts	崩骨之王
Bonewarped Archer	骨覆射手
Bonewarped Warrior	骨覆战士
Borboss the Bruiser	重拳波波斯
Boring	谋聊
Boss Daemon	恶魔首领
Boulderback	巨石牛魔像
Bound Flame	无界之炎
Bound Ice	无界之冰
Bound Phantasm	束缚幻灵
Bound Reaver	跃夺者
Bound Seeker	跃寻者
Bound Storm	无界之风
Bramble Burrower	荆棘腐虫
Bramble Cobra	丛林眼镜蛇
Bramblemist	迷踪之牙
Braom, the First Experiment	一号实验品布隆
Bravalo	布拉瓦罗
Breaker Toruul	破裂者托雷尔
Brin Barius	布林·拜琉斯
Brine Princess	惊海公主
Brine Vassal	章鱼哥
Brinecrack	海王侍从奇汀克拉克
Brinerot Corsair	布琳洛特海盗
Brinerot Harpooner	布琳洛特鱼叉手
Brinerot Raider	布琳洛特扫荡者
Brinerot Soothsayer	布琳洛特慰言者
Brinerot Stormhand	布琳洛特风暴手
Brinerot Whaler	布琳洛特捕鲸人
Brinesoul Crustacean	海魂巨蟹
Brinespawn	王卫
Bringer of Blood	饮血者
Bringer of Souls	葬魂者
Brittle Archer	脆弱的骨弓
Brittle Arsonist	枯骨之炎
Brittle Bandit	脆弱的土匪
Brittle Bleeder	嗜血枯骨
Brittle Born-again	易碎骨弓
Brittle Chillcaller	碎裂唤霜者
Brittle Cleric	圣徒遗骨
Brittle Cogwork	脆弱神机
Brittle Corsair	海盗遗骨
Brittle Farmer	脆弱的农夫
Brittle Fencer	岩灵斗者
Brittle Flametosser	碎裂喷炎者
Brittle Gladiator	角斗士残骨
Brittle Ice	寒冰残骨
Brittle Longshoreman	搬运工遗骨
Brittle Lookout	魔侍射手
Brittle Mage	脆弱的骨术师
Brittle Maul Statue	重锤岩灵
Brittle Miner	暴躁的矿工
Brittle Poacher	盗猎者残骨
Brittle Shard	冰结残骨
Brittle Stormtouched	碎裂风暴使者
Brittle Thief	盗贼残骨
Brood Child	初生海妖
Brood Larva	邪口之子
Brood Princess	海虫之母
Brood Pup	海虫幼崽
Brooding Tarantula	毛蛛之母
Broodling	邪口幼体
Broodspawn Parasite	体外伏寄虫
Brush Viper	迅影之牙
Brutal Incarcerator	残虐看守者
Brutus Displaced	流离失所的布鲁特斯
Brutus, Lord Incarcerator	典狱长布鲁特斯
Bubbling Gold	冒泡黄金
Bubbling Wave	起泡白浪
Bulbous Growth	茁壮球根
Bundle of Woe	灾祸骨怪
Buried Tarantula	葬魂之母
Burned Miscreation	古灵实验者:烈火
Burning Bowman	烈焰骨弓手
Burning Ember	燃烧余烬
Burning Essence	燃烧精华
Burning Faith	燃烧信仰
Burning Follower	燃烧追随者
Burning Portal	烈炎之门
Burning Totem	图腾:暴炎
Burnt Claimant	烧毁告发者
Burrower	地穴掘者
Burtok, Conjurer of Bones	骨法师伯托克
Cairn Annihilator	灭灵创造物
Calaf, Headstaver	裂颅者卡拉夫
Caldera Ravager	火山肆虐者
Calderus	卡拉德瑞斯
Caliga, Imperatrix	大将卡莉嘉
Callow Sniper	丧心狙击手
Callow Thug	丧心恶徒
Calxipher	卡尔赛佛
Cameria the Coldblooded	冷血的卡美利亚
Camouflaged Tuatara	变色巨蜥
Cannibal	食人族
Cannibal Fire-breather	食人族喷火者
Cannibal Fire-eater	食人族拥护者
Cannibal's Devoted	食人族的信徒
Captain Arteri	阿特力队长
Captain Aurelianus	奥瑞莱恩斯队长
Captain Clayborne, The Accursed	被诅咒的克莱奔船长
Captain Fairgraves	费尔船长
Captain Pollution	腐朽之灵
Captain Tanner Lightfoot	幽足坦纳尔队长
Captain of the Damned	受诅队长
Captainsbane	船长灾星
Captive Agent	俘虏
Captive Devourer	战俘吞噬者
Cardinal Sanctus Vox	圣沃克斯大主教
Carius, the Unnatural	超群的卡瑞斯
Carnage	血祸
Carnage Ape	冷血狂猿
Carnage Chieftain	冷血酋长
Carnage Pillar	杀戮之柱
Carrion Burrower	大食腐虫
Carrion Golem	腐化魔像
Carrion Minion	食腐仔虫
Carrion Queen	食腐虫后
Carrion Raider	迅捷食腐虫
Carrion Swarmer	食腐虫
Carrion Wasp	腐化黄蜂
Catarina, Master of Undeath	亡灵大师卡塔莉娜
Cato, Defiler of Light	卡托, 亵渎之光
Cato, Scholar of Light	卡托, 理性之光
Cauldron	大锅汤
Cauldron Zombie	大块头魔卫
Caustic Demon	腐化魔
Caustic Snake	腐蚀毒蛇
Cava, Artist of Pain	苦痛艺者卡瓦
Cave Arach	洞穴蛛灵
Cave Beast	洞穴兽
Cave Crab	洞穴蟹
Cave Crustacean	洞穴甲蟹
Cave Skitterer	洞穴沙蛛
Cave Weta	洞穴沙螽
Cavern Drifter	洞穴之流
Cavern Strider	洞穴疾行者
Cavestalker	墓穴行者
Ceaseless Flesh	无尽血肉
Cell Crawler	牢房爬行者
Cemetery Creeper	墓地爬行者
Ch'aska, Maker of Rain	雨季之主查斯卡
Champion of Frost	冰霜霸主
Champion of the Feast	盛宴斗士
Champion of the Hollows	空洞勇士
Changeling	变化灵
Chaos Caller	混沌呼唤者
Chaos Disciple	混沌使徒
Chaos Fanatic	混沌虔信者
Chaos Fragment	混沌碎片
Chaos Golem	混沌魔像
Chaos Guardian	混沌战士
Chaos Sentinel	混沌守卫
Chaotic Rollem	混沌之岩
Charged Engineer	充能工程师
Charged Shrieker	充能尖啸者
Charging Bull	斗牛
Charging Corsair	冲锋怨灵
Charging Totem	充能图腾
Charmed Buccaneer	着魔的海盗
Charmed Charger	魅惑恐喙鸟
Charmed Cobra	魅惑眼镜蛇
Charmed Spitter	魅惑沙蟹
Charred Beast	焦痕兽
Charred Skeleton	焦炎骸骨
Charred Totem	焦土图腾
Chatters	寒霜之语
Chayula's Ideal	夏乌拉的理想
Chayula's Perfected	夏乌拉的完美
Chayula, Who Dreamt	逐梦者‧夏乌拉
Chest	箱子
Child of Lunaris	月影之子
Chilling Hellion	寒风地狱犬
Chilling Portal	冰霜之门
Chilling Skitterbot	冰冷的飞掠者
Chilling Totem	图腾:寒霜
Chilling Tower Mk I	冰霜之塔 I 型
Chilling Tower Mk II	冰霜之塔 II 型
Chilling Tower Mk III	冰霜之塔 III 型
Chimeric Croaker	妄想宝石蛙
Cholotl, Architect of the War	查罗特，战争建筑师
Chosen Loyal	亲选死士
Chromatic Gargoyle	幻色石像鬼
Chrome-infused Chimeral	融铬龙蜥
Chrome-infused Croaker	融铬宝石蛙
Chrome-infused Goliath	触铬巨人
Chrome-touched Chimeral	触铬龙蜥
Chrome-touched Croaker	触铬宝石蛙
Chrome-touched Goliath	触铬巨人
Chrometouched Gargoyle	异色石像鬼
Churning Titan	翻滚石像
Ciergan, Shadow Alchemist	暗影炼金师赛尔甘
Cinder Bones	焚烬枯骨
Cinder Claimant	煤渣告发者
Cinder Elemental	炽炎魔像
Cinder Servant	煤渣服侍
Cintiq, the Inescapable	索命者辛提库
Citaqualotl, Architect of the Swarm	奇塔夸雷特，虫群建筑师
Clattering Bones	叮当枯骨
Clattering Experiment	锵锵实验体
Cleansing Guardian	净化守卫
Clearwater Strider	净水元素
Cleric of the Broken Circle	裂环祭司
Clobberclaw	猛爪
Clockwork Crawler	机械爬行者
Clockwork Sentry	机械哨兵
Clone	复制之体
Cloud Retch	毒云
Clutch Queen	龙蜥之后
Coagulated Elemental	凝结血灵
Coconut Crab	椰子蟹
Cogwork Projection	投掷神机
Cold Relic	冰霜遗物
Collector	收集者
Colossal Automaton	巨神兵
Colossal Blood Fallen	巨型鲜血堕灵
Colossal Bonestalker	巨型骸骨斗士
Colossal Lithomancer	巨型石卜师
Colossal Spitter	巨型吐沙蟹
Colossal Vaal Fallen	巨型瓦尔堕灵
Colossus Crusher	巨大羊魔
Commander of Flesh	尸肉指挥官
Common Frog	一般的蛙
Compulsor Octavia Sparkfist	威吓者雷拳奥克塔维亚
Confession Extractor	供认拷问者
Congealed Blood	凝结之血
Congealed Mud	凝结之泥
Coniraya, Shadow of Malice	凶恶之影科尼拉亚
Conjuror of Rot	腐化咒师
Consort of the Depths	深渊配偶
Consuming Arthropod	破灭甲虫
Consuming Bearer	破灭寄养者
Consuming Infester	破灭滋生者
Consuming Kunekune	饕餮硕豕
Consuming Parasite	破灭寄生者
Consuming Phantasm	破灭幽影
Consuming Thrall	破灭奴役
Corpse Stitcher	拼接灵柩
Corpse Thief	盗灵贼
Corpse-Grown Beetle	食尸甲虫
Corpse-Grown Pest	食尸害虫
Corpse-Grown Worm	食尸巨蛆
Corpse-Knit Beetle	缝尸甲虫
Corpsestitch	尸匠
Corrector Draconides	修灵者龙魂
Corrupted Arach	堕魂巨蛛
Corrupted Ashweaver	腐化的烬织者
Corrupted Beast	腐化兽
Corrupted Blackguard	腐化的乌旗守卫
Corrupted Bone Lord	腐化的骸骨领主
Corrupted Bonereaver	腐化的骸骨掠夺者
Corrupted Bonestalker	腐化遗骸
Corrupted Brood Nurse	腐化的育雏者
Corrupted Crawler	腐化的爬虫
Corrupted Daughter	腐化之女
Corrupted Deadeye	腐化的剧毒之矢
Corrupted Elite	腐化精英
Corrupted Experimenter	腐化的实验者
Corrupted Extractor	腐化萃取器
Corrupted Fire Thrower	腐化的火焰投掷者
Corrupted Fireshot	腐化的灼炎之矢
Corrupted Furyfoot Devil	腐化的狂足恶魔
Corrupted Growth	腐化增生
Corrupted Guard	腐化的守卫
Corrupted Guardian of Eternity	腐化的永恒帝国守卫
Corrupted Gull	腐化的反刍鸟
Corrupted Horde	腐化的部族
Corrupted Hound	腐化之牙
Corrupted Iceweaver	腐化的霜织者
Corrupted Incinerator	腐化的永生者
Corrupted Invader	腐化的侵略者
Corrupted Larva	腐化的孵化者
Corrupted Martyr	腐化的狂信者
Corrupted Miscreation	腐化的古灵实验者
Corrupted Python	腐化的毒蛇
Corrupted Rhoa	腐化的恐喙鸟
Corrupted Settler	腐化的居民
Corrupted Skullbearer	腐化虚骸
Corrupted Spawn	腐化的海虫
Corrupted Spider	腐化的巨蛛
Corrupted Spitter	腐化魔蛛
Corrupted Swarmer	腐化的蜂群
Corrupted Tarantula	腐化的毛蛛
Corrupted Thug	腐化的狂徒
Corrupted Undying	腐化的不朽者
Corrupted Undying Worshipper	腐化的不朽信徒
Corrupted Wretch	腐化的卑贱者
Corruptor Eedaiak	腐化者艾达尔克
Crab Champion	螃蟹老大
Crackling Acolyte	荒骨信徒
Crackling Bones	雷霆枯骨
Crackling Essence	电极精华
Crackling Vicar	荒骨教士
Craiceann, First of the Deep	深海初子 克林斯昂
Craicic Bodythief	深海偷尸者
Craicic Cephalis	深海菌群
Craicic Croaker	深海鸣蛙
Craicic Crustacean	深海甲蟹
Craicic Drifter	深海漂流者
Craicic Graveleater	深海食砾兽
Craicic Horror	深海恐惧兽
Craicic Hunter	深海猎手
Craicic Inkskin	深海墨皮者
Craicic Maw	深海裂齿兽
Craicic Predator	深海捕食者
Craicic Reaver	深海收割者
Craicic Rockchewer	深海食盐兽
Craicic Sand Spitter	深海喷砂爪蟹
Craicic Sandspitter	深海喷沙兽
Craicic Sandstrider	深海沙行者
Craicic Savage Crab	深海野蛮巨蟹
Craicic Shelter Crab	深海穴居蟹
Craicic Shield Crab	深海附壳巨蟹
Craicic Spider Crab	深海蜘蛛蟹
Craicic Spiked Crab	深海刺蟹
Craicic Squid	深海墨鱼
Craicic Stilted Crab	深海坚蟹
Craicic Stomper	深海践踏者
Craicic Strangler	深海扼杀者
Craicic Strider Crab	深海潮汐兽
Craicic Swarmer	深海蜂群
Craicic Vassal	深海寄生者
Craicic Watcher	深海守望者
Crashing Brine	溅水之灵
Crashing Wave	溅水白浪
Crawler	地道探路者
Crawling Infestation	匐行者
Crazed Chieftain	疯狂的酋长
Crazed Driver	疯狂驱刑者
Crazed Flamebeast	疯狂的炎兽
Crazed Martyr	狂信者
Crazed Pukeko	癫狂紫水鸡
Creeping Fire	潜伏之炎
Creeping Tangle	恐怖绿影
Cressie, Tamed Behemoth	克雷西，驯服巨兽
Crimson Archbishop	绯红大主教
Crimson Archmage	绯红魔导士
Crimson Ichor	绯红蚀骨者
Crimson Priest	绯红祭司
Crimson Scholar	绯红学者
Crow Keeper	饲鸟人
Cruel Arsonist	残酷纵火狂
Crusher of Gladiators	狂战者
Crushing Mass	巨物
Crustacean Pelter	狙影掷蟹
Crustacean Sniper	狙影沙蟹
Crypt Ambusher	水晶巨蛛
Crypt Arachnid	地穴巨蛛
Crypt Spinner	地雪缠蛛
Crypt Stalker	墓穴之影
Crypt Weaver	深穴巨蛛
Crystal Ice Spires	冰晶之尖
Crystal Phylactery	水晶命匣
Crystal Spire	水晶尖塔
Crystalline Brawler	晶体好斗者
Crystallised Fallen	紫晶堕灵
Crystallised Sentry	紫晶侦察者
Cultist Archer	密教射手
Cultist Brute	密教蛮兵
Cultist Daggerdancer	密教刃舞者
Cultist Warrior	密教战士
Cultist Witch	密教女巫
Curator Miem	馆长密姆
Cursed Captain	诅咒船长
Cursed Fire	诅咒之焰
Cursed Mariner	水手咒灵
Cursed Spawn	诅咒海虫
Daemon	恶魔
Daluatti, Stoneraiser	奥拉乌娜
Damoi Tui	达莫伊
Dancing Dervish	狂舞德尔维希
Dancing Sword	舞动之剑
Dannig	丹宁
Darbel LePage	达贝尔
Daresso, King of Swords	斗剑之王德瑞索
Dario, the Living Void	达瑞尔, 虚空之灵
Dark Marionette	黑暗木偶
Dark Reaper	黑暗死神
Dark Stalker	幽暗潜踪者
Darktongue Risen	禁忌祭者苏醒
Darktongue Servant	禁忌祭者随从
Darktongue Slave	禁忌祭者奴隶
Darktongue Thrall	禁忌祭者跟随者
Daughter of Valako	瓦拉克之女
Dav'nalleous	达夫纳里厄斯
Dawn, Harbinger of Solaris	日耀守卫者-黎明
Deadly Bladedancer	致命剑舞者
Deadly Buccaneer	追魂海盗
Deadly Tarantula	致命毛蛛
Death Bishop	死亡咒师
Death Blossom	死亡绽放
Death Raven	绝望之鸦
Death from Above	致命之蹄
Death's Guide	死亡导师
Deathflutter	覆灭之记
Deathless Buccaneer	丧魂海盗
Deathly Archmage	亡命魔导士
Deathly Vision	亡命之眼
Decayed Skeleton	腐朽魔侍
Decaying Lithomancer	腐烂石卜师
Deep Crustacean	水渊甲蟹
Deep Lunger	幽暗结核怪
Deep Shambler	幽暗蹒跚者
Deep Stalker	深沉之影
Deepcrush Ancient	地心古代种
Defence Construct	防御构造体
Defiled Extractor	污垢抽取者
Defiled Proclamation	巨大的石魔像
Defiler	玷污咒师
Definitely Oak	欧克
Deformed Slave	变形奴隶
Demon Beast	兽魔
Demon Ghast	恐魔
Demon Harpy	鸟魔
Demon Herder	牧魔
Demon Imp	劣魔
Demon of the Drowned	淹溺之魔
Demonic Hellion	魔灵地狱犬
Demonic Martyr	恶魔殉道者
Dena Lorenni	迪娜·洛尼
Depraved Enforcer	堕落执行官
Depraved Justicar	堕落判官
Depraved Monstrosity	堕落巨兽
Depraved Slaver	堕落奴隶
Deranged Slaver	疯狂奴隶
Desecrated Bonestalker	渎灵遗骸
Desecrated Sage	渎灵贤者
Desecrated Saint	漆黑吟唱者
Desecrated Thrall	渎灵奴隶
Desiccated Zombie	干瘪僵尸
Despair Remnant	绝望残骸
Desperate Soul	绝望之魂
Dessicated Maraketh	马拉克斯干尸
Detonation Totem	图腾:爆裂
Devoted Bandit	虔诚盗贼
Devourer	吞噬者
Devout Dead	虔诚逝者
Diabolic Whisperer	恶魔密语者
Diabolist	恶魔咒师
Dialla's Anger	达拉的怒火
Dialla's Hatred	达拉的憎恨
Dialla's Wrath	达拉的怨怼
Diamond Totem	图腾:耀光
Digested Bones	邪秽之骨
Dimachaeri Cassius	双手剑士凯席尔斯
Dire Wolf	恐惧之狼
Dirt Scrabbler	尘垢者
Disabled Spectre	失能幽魂
Disbanded Dead	被遣的逝者
Disciple of Haast	哈斯特狂信者
Disciple of the Sun	烈日门徒
Diseased Arachnid	染病巨蛛
Disgust	恶心
Displaced Loyal	移位之仆
Displaced Scale	移位之鳞
Disruptor	忤逆者
Disturbed Azurite	噬魂蓝晶
Disturbed Fragment	噬魂碎片
Disturbed Geodite	噬魂晶像
Disturbed Magmite	噬魂岩浆体
Disturbed Rock	噬魂岩石
Disturbed Sulphite	噬魂亚硫酸体
Disturbed Vaalite	噬魂瓦尔魔像
Disturbed Voidite	噬魂虚空魔像
Divergent Reflection	分歧反射
Divinia	圣神
Divinitus Oracular	玄妙的命运
Divinitus Profundus	深奥的命运
Docere Incarnatis	唤生之主多瑟雷
Dockhand Wraith	船坞怨灵
Doedre Daemon	恶魔德瑞
Doedre Darktongue	暗语者德瑞
Doedre the Defiler	污浊者德瑞
Doedre the Vile	恶毒者德瑞
Doedre's Animator	德瑞的傀儡
Doedre's Effigy	德瑞的雕像
Doedre's Fanatic	德瑞的盲信者
Doedre's Hatred	德瑞的憎恨
Doedre's Ichor	德瑞的脓水
Doedre's Loyal	德瑞的拥簇者
Doedre's Monolith	德瑞的作品
Doedre's Sight	德瑞之视
Doedre's Suffering	德瑞之苦
Doedre's Torment	德瑞之罪
Doedre's Vitriol	德瑞的刻薄
Doedre, Darksoul	德瑞, 暗灵者
Dominus, Apparition	飞升者多米纳斯
Dominus, Ascendant	奇术之灵神主
Dominus, High Templar	圣宗神主
Doomed Hibernator	灭世眠兽
Double	复生体
Doven Falsetongue	谎言之舌多文
DrTestopus	测试之灵
Draconarius Wilhelm Flamebrand	赤龙之炎威尔翰
Drakhaina, Sentinel of the Sands	沙漠哨卫德拉凯娜
Dread Primate	恐惧狂猿
Dreadmore	惧魔
Dreadwheel	惊惧之轮
Drek, Apex Hunter	权利猎人德里克
Drenched Miscreation	古灵实验者:冰霜
Drifting Eye	不祥之眼
Dripping Dead	浸水腐尸
Droolmaw	垂涎裂齿兽
Droolscar	无穷之痕
Drought-Maddened Rhoa	旱地恐喙鸟
Drowned	浮灵
Drowned Champion	浮灵拥护者
Drowned Crawler	溺亡爬行者
Drowned Crew	肿胀船员
Drowned Crewman	溺亡船员
Drox, The Warlord	督军狄洛克斯
Druid of the Broken Circle	裂环祭司
Druidic Alchemist	德鲁伊炼金师
Druidic Dire Familiar	掘出的老鼠
Druidic Familiar	掘出的幼鼠
Dune Hellion	沙丘地狱犬
Dune Titan	沙丘泰坦
Dune Warrior	沙丘战士
Dusk Horror	暮色尤惧
Dusk, Harbinger of Lunaris	月影守卫者-暮色
Dust Scrabbler	拨尘者
Eater of Souls	食魂者
Eber's Colossus	余烬巨像
Eber, the Plaguemaw	疫病大嘴兽希伯
Echo of Daresso	德瑞索之回音
Echo of Doedre	德瑞之回音
Echo of Maligaro	马雷格罗之回音
Echo of Shavronne	薛朗之回音
Echo of the Vaal	瓦尔之回音
Echo of the Verdant	自然之回音
Eden, Blightspeaker	菌潮之音伊登
Edryd, the Second Seer	第二先知埃德睿德
Effigy of Artifice	巧匠塑像
Effigy of Barbarism	野蛮塑像
Effigy of Bitter Cold	苦寒塑像
Effigy of Constriction	压迫塑像
Effigy of Death	死亡塑像
Effigy of Effluent	毒液塑像
Effigy of Ensnarement	诱捕塑像
Effigy of Fear	恐惧塑像
Effigy of Fiery Undeath	浴火不死塑像
Effigy of Grit	砂砾塑像
Effigy of Ire	愤怒塑像
Effigy of Iridescence	炫彩塑像
Effigy of Menace	威胁塑像
Effigy of Peril	危险塑像
Effigy of Revulsion	憎恶塑像
Effigy of Venom	烈毒塑像
Effigy of Virulent Undeath	剧毒不死塑像
Effigy of Vulcanism	火山塑像
Effigy of Whirling Undeath	回旋不死塑像
Effigy of Wintry Undeath	凛冽不死塑像
Effigy of the Buccaneer	海盗塑像
Effigy of the Chieftain	酋长塑像
Effigy of the Depths	黑渊塑像
Effigy of the Devourer	吞噬者塑像
Effigy of the Imperium	主宰塑像
Effigy of the Lunar Warrior	月之战士塑像
Effigy of the Slavemaster	奴隶主塑像
Effigy of the Storm	风暴塑像
Effigy of the Wilderness	荒野塑像
Effigy of the Wretched	悲运塑像
Egg Sac	卵袋
Einhar, Beastmaster	伊恩哈尔，魔兽大师
Einhar, Exilehunter	伊恩哈尔，流放者猎手
El'Abin, Bloodeater	嗜血者伊兰雅本
Elder Devourer	巨灵吞噬者
Elder-Blessed Abberation	裂界之仆 畸变者
Elder-Blessed Acolyte	裂界之仆  侍僧
Elder-Blessed Arcmage	裂界之仆 雷使
Elder-Blessed Brute	裂界之仆 布鲁特
Elder-Blessed Cobra	裂界之仆 眼镜蛇
Elder-Blessed Goatman	裂界之仆 羊人
Elder-Blessed Hellion	裂界之仆 地狱犬
Elder-Blessed Highwayman	裂界之仆 守路者
Elder-Blessed Miscreation	裂界之仆 古灵实验者
Elder-Blessed Retch	裂界之仆 反刍鸟
Elder-Blessed Rhoa	裂界之仆 恐喙鸟
Elder-Blessed Scout	裂界之仆 哨兵
Elder-Blessed Torturer	裂界之仆 刑罚者
Eldritch Eye	古灵之目
Eldritch Spawn	裂界之口
EleReflectopus	元素反弹之灵
Electric Executor	电刑刽子手
Elida Blisterclaw	利爪艾利达
Elite Bodyguard	精锐保镖
Elite Mercenary	雇佣精英
Elreon	艾尔雷恩
Elusive Twin	双生伊露斯弗
Ember Auto-Scout	灰烬斥候
Ember Claimant	余烬告发者
Embers of the Past	岁月余烬
Embezzler's Offer	盗者之赐
Embezzler's Own	盗者之拥
Emperor Radiant	帝王之兆
Empowering Tower Mk I	赋能之塔 I 型
Empowering Tower Mk II	赋能之塔 II 型
Empowering Tower Mk III	赋能之塔 III 型
Endless Drought	无尽之旱
Endless Hazard	无尽之危
Endless Pain	无尽之伤
Endless Sting	无尽之刺
Endurance Totem	图腾:聚力
Energised Phantasm	源能幽魂
Energy Aberration	能量腐尸
Energy Locus	精华核心
Engorged Plague Rat	狼吞虎咽的瘟疫鼠
Enhanced Vaal Automaton	强化的瓦尔神兵
Enhanced Vaal Fallen	强大的瓦尔堕灵
Enlightened Vicar	灵迹教士
Enraged Kunekune	暴怒硕豕
Enraptured Arachnid	激进巨蛛
Enraptured Beast	狂野巨兽
Enraptured Crab	狂暴巨蟹
Enraptured Hellion	狂野地狱犬
Enslaved Geist	囚灵
Enslaved Hellion	被奴役的地狱犬
Enslaved Spirit	囚魂
Enterprising Bandit	激进的盗贼
Enthralled Dire Wolf	被奴役的恐惧之狼
Enthralled Enforcer	严酷执行官
Enticer of Rot	冥缶之女
Entity of the Void	虚空具象
Entombing Warden	埋葬守卫
Eoin Greyfur	灰发艾欧恩
Ephij, Crackling Sky	破碎虚空艾菲吉
Ephrexis, Blight Strider	菌潮行者艾菲克西斯
Erebix, Light's Bane	光明克星阿尔碧斯
Erosive Rubble	碎砾之岩
Ersi, Mother of Thorns	荆棘之母厄稀
Erythrophagia	嗜血猩红
Escaped Prototype	逃逸的原型
Escaped Revenant	苟活遗民
Escaped Rhex	苟活凶鸟
Esh, Forked Thought	异念‧艾许
Essence Spirit	精华之灵
Essence Tarantula	精华蛛母
Estazunti, Architect of the Vault	埃斯塔祖提，宝库建筑师
Eternal Chest	永恒宝箱
Eternal Empire Banner	永恒帝国旗帜
Eternal Reanimator	永恒再生师
Eternal Regret	永恒悔恨
Eternal Servant	永恒服侍
Eternal War Hoard	永恒战争秘术箱
Eternal Woe	永恒魔侍
Ethereal Captain	虚空队长
Ethereal Knives Trap	虚空匕首陷阱
Ethereal Legionnaire	虚空军团士兵
Ethereal Officer	虚空长官
Ethereal Soldier	虚空士兵
Evocata Apocalyptica	启示之雷依芙坎妲
Exartze, the Woven Stone	交织巨岩艾克萨兹
Excellis Aurafix	雷霆之使
Executioner Bloodwing	血翼处刑者
Exodos, the Lich Hunter	巫妖猎人艾克索多斯
Exotic Chimeral	异域奇美拉
Expanding Explodable Death Zone	正在膨胀的易爆死亡区
Experimented Dead	实验之体
Explosive Abberath's Elite	易爆的艾贝拉斯的精英
Explosive Crawler	爆破食腐虫
Explosive Goatman	易爆的羊人
Explosive Horror	爆破恐腐虫
Explosive Toad	邪爆蟾蜍
Eye Hatchery	生眼者
Eye of Bameth	恶眼巴麦思
Eye of Tzteosh	提耶须之眼
Eyeless Watcher	无目守望者
Eyepecker	扎眼者
Fairgraves' Corsair	费尔的手下
Fairgraves' Crewman	费尔的船员
Fairgraves' Purser	费尔的掠夺者
Fairgraves, Never Dying	超越死亡的费尔
Fallen Azmeri	阿兹莫里堕灵
Fallen Horror	堕落之灵
Fanatic of Ephij	艾菲吉崇信者
Fanatic of the Broken Circle	裂环狂徒
Farric Ape	大地巨猿
Farric Attack Hound	大地侵略猎犬
Farric Beast	大地野生兽
Farric Bleeter	大地之须
Farric Brute	大地残灵
Farric Bull	大地之牛
Farric Cerberon	大地赛博猎犬
Farric Charger	大地冲击者
Farric Chieftain	大地酋长
Farric Devil	大地恶魔
Farric Dismemberer	大地肢解者
Farric Ember Hellion	大地珀光地狱犬
Farric Ember Hound	大地余烬猎犬
Farric Flame Hellion	大地烈炎地狱犬
Farric Flame Hellion Alpha	大地烈炎地狱巨犬
Farric Flamespitting Hellion	大地喷炎地狱犬
Farric Fleshrender	大地食肉兽
Farric Follower	大地追随者
Farric Frost Hellion	大地冰霜地狱犬
Farric Frost Hellion Alpha	大地冰霜地狱巨犬
Farric Frostspewing Hellion	大地吐霜地狱犬
Farric Fury	大地狂怒兽
Farric Gargantuan	大地野兽
Farric Goatman	大地羊人
Farric Goliath	大地针背兽
Farric Hound Alpha	大地巨型猎犬
Farric Howler	大地哮灵
Farric Lumberer	大地栖木兽
Farric Lynx	大地猞猁
Farric Lynx Alpha	大地巨型猞猁
Farric Magma Hound	大地熔岩猎犬
Farric Monkey	大地之猴
Farric Packhound	大地群居猎犬
Farric Pit Hound	大地深邃猎犬
Farric Pouncer	大地强袭虎
Farric Reaver	大地掠夺者
Farric Satyr	大地萨特
Farric Shredder	大地破坏者
Farric Simian	大地猿猴
Farric Spikeback	大地刺背兽
Farric Taurus	大地石肌牛
Farric Thornback	大地强刺兽
Farric Tiger	大地之虎
Farric Tiger Alpha	大地巨虎
Farric Tracker	大地追迹猎犬
Farric Ursa	大地巨熊
Farric Wolf	大地之狼
Farric Wolf Alpha	大地巨狼
Farrul's Devoted	大地信徒
Farrul's Pack	大地兽群
Farrul, First of the Plains	大地初子 法瑞尔
Fated Archer	宿命弓手
Fated Coagulate	宿凝血灵
Fated Miscreation	宿命扫荡者
Fated Necromancer	宿命死灵法师
Fated Siren	宿命海妖
Fathom Screamer	绝域尖啸者
Faustus	浮士德
Feast Attendant	奇塔弗的祭品
Fencer Statue	石灵斗者
Fenumal Abomination	暗夜憎恨魔蛛
Fenumal Ambusher	暗夜伏击者
Fenumal Burrower	暗夜腐虫
Fenumal Devourer	暗夜吞噬者
Fenumal Drone	暗夜雄峰
Fenumal Eartheater	暗夜食地者
Fenumal Hybrid Arachnid	暗夜混毒魔蛛
Fenumal Leaper	暗夜之灵
Fenumal Monstrosity	暗夜巨兽
Fenumal Mother	暗夜之母
Fenumal Plaguecrawler	暗夜瘟疫行者
Fenumal Plagued Arachnid	暗夜异蛛
Fenumal Pouncer	暗夜强袭者
Fenumal Pus Arachnid	暗夜脓创魔蛛
Fenumal Queen	暗夜女王
Fenumal Sandwhipper	暗夜沙蝎
Fenumal Scorpion	暗夜毒蝎
Fenumal Scrabbler	暗夜收割者
Fenumal Spinner	暗夜盘旋者
Fenumal Stinger	暗夜灵蝎
Fenumal Strider	暗夜元素
Fenumal Striker	暗夜针蝎
Fenumal Virulent Arachnid	暗夜致命魔蛛
Fenumal Webweaver	暗夜编织者
Fenumal Widow	暗夜黑寡妇
Fenumus' Devoted	暗夜信徒
Fenumus, First of the Night	暗夜初子 费努姆斯
Feral Chimeral	凶猛龙蜥
Feral Fowl	战斗公鸡
Feral Memory	野性回忆
Ferocious Otter	凶暴水獭
Fetid Maw	恶臭裂齿兽
Fetid Shambler	沥青跛尸
Fevered Clot	恶感之灵
Fickle Totem	图腾:充能
Fidelitas, Loyalty Undying	忠诚不死者费德利塔斯
Fidelitas, the Mourning	悼灵者费德利塔斯
Fieldmaster	战地主宰
Fiend Archon	邪灵执者
Fiery Attendant	炽炎侍从
Fiery Cannibal	炽焰食人族
Fiery Crystal	火焰之晶
Fiery Locustcaller	烈焰蝗虫
Fiery Rollem	炽炎之岩
Fiery Rubble	易燃之岩
Fighting Bull	战斗公牛
Figment of Destruction	创造物:毁灭
Figment of Swords	创造物:剑
Figment of Winds	创造物:风
Filimite	晶球飞螨
Filth Maw	净水掠食者
Filthscrabble	秽物攀行者
Fire Frenzy	怒炎狂使
Fire Fury	怒炎之使
Fire Golem	烈焰魔像
Fire Relic	火焰遗物
Fire Trap	火焰陷阱
Fire and Fury	炽怒之灵
Fireball Tower Mk I	火球之塔 I 型
Fireball Tower Mk II	火球之塔 II 型
Fireball Tower Mk III	火球之塔 III 型
Firebreather	喷火者
Firebuzz	火蜂
Firespout	火焰喷射者
First Mate Crastus	大盗头目
Flame Archmage	火炎骨法
Flame Beast	火炎兽
Flame Bishop	火炎教士
Flame Champion	火炎斗者
Flame Creator	燃焰者
Flame Golem	烈焰魔像
Flame Guardian	火炎祭骨
Flame Harbinger	火炎先锋
Flame Hellion	烈炎地狱犬
Flame Idol	烈焰魔偶
Flame Mother	火焰之女
Flame Preacher	火焰吟唱者
Flame Priest	火炎骨牧
Flame Rattler	火炎响尾蛇
Flame Relicguard	火炎卫者
Flame Salvager	火焰拾荒者
Flame Scuttler	火焰献祭者
Flame Sentinel	火炎哨带
Flame Walker	烈焰行者
Flame of Truth	真火之魂
Flamethrower Tower	掷火之塔
Flameweeper	炎泣
Flaric Synthete	纤威融合体
Flarus	佛烈斯
Flayed Archer	悲语之弦
Flayed Lookout	无皮哨探
Flayed Vanguard	无皮先锋
Flayed Warrior	悲语骸骨
Fleetfreak	转轮僵尸
Flesh Bell	血肉丧钟
Flesh Eater	尸骸清除者
Flesh Larva	血肉幼虫
Flesh Louse	血肉虫虱
Flesh Manipulator	血肉操纵者
Flesh Puppet	新鲜傀儡
Flesh Sculptor	躯体雕塑者
Flesh of Bameth	巴曼斯之体
Fleshmelter	熔肉者
Fleshmonster	闪烁怪
Fleshrend, Grand Inquisitor	崇高审判者塑灵之主
Flickershade	摇拽之影
Flood Orb	洪水之灵
Flood Strider	海啸之灵
Font of Elements	元素要害水晶
Font of Fragility	脆弱水晶
Font of Lethargy	时空锁炼水晶
Foreman	工头
Foreseen Spawn	先知虫卵
Forest Beast	森林野兽
Forest Critter	林间生物
Forest Tiger	森林猛虎
Forest Warrior	森林战士
Forest of Flames	烈焰之森
Forge Crawler	锻炉爬行者
Forged Ape	铸炼之猿
Forged Axebearer	铸炼斧手
Forged Bat	铸炼之蝠
Forged Beast	铸炼之兽
Forged Berserker Beast	铸炼狂战兽
Forged Cage Mauler	铸炼笼锤
Forged Crab	铸炼之蟹
Forged Crowned Demon	铸炼冠魔
Forged Deepspawn	铸炼渊兽
Forged Demon Herder	铸炼牧魔
Forged Devourer	铸炼吞噬者
Forged Drifting Eye	铸炼不祥之眼
Forged Elemental	铸炼元素
Forged Eye	铸炼之眼
Forged Frostbearer	铸炼冰霜使徒
Forged Grappler	铸炼格斗者
Forged Hatchling	铸炼幼崽
Forged Herald	铸炼先驱
Forged Lumbering Crab	铸炼缓行蟹
Forged Maw Beast	铸炼裂齿兽
Forged Monkey	铸炼之猴
Forged Necromancer	铸炼死灵法师
Forged Orb Elemental	铸炼元素之球
Forged Piercer Demon	铸炼刺魔
Forged Rage Demon	铸炼怒焰魔
Forged Razorleg	铸炼刃肢
Forged Shard Elemental	铸炼碎片元素
Forged Skeletal Bear	铸炼枯骨熊
Forged Skeleton	铸炼魔侍
Forged Slithering Snake	铸炼滑蛇
Forged Snake	铸炼之蛇
Forged Spider	铸炼蜘蛛
Forged Spitting Snake	铸炼毒蛇
Forged Stalker	铸炼猎手
Forged Static Witch	铸炼静电妖
Forged Tentacle Demon	铸炼触手魔
Forged Titan Snake	铸炼巨蛇
Forged Vendigo	铸炼温迪戈
Forged Void Crawler	铸炼虚空爬行者
Forged Warrior	铸炼战士
Forged Whip Demon	铸炼鞭魔
Forged Whipleg	铸炼鞭肢
Forgotten Afarud Commander	忘却阿法鲁德指挥官
Forgotten Buccaneer	遗忘海盗
Forgotten Emperor	遗世帝王
Forgotten Marksman	遗世神射手
Forgotten Phantasm	忘却的幻灵
Forgotten Rattler	忘却的骨灵
Forgotten Sinner	忘却的罪灵
Forgotten Warrior	被人忘却的战士
Forgotten Wraith	忘却的恶灵
Formless Witness	无形见证者
Fortress Totem	要塞图腾
Fortress Wall	要塞围墙
Fossil Eater	食骸蟹
Foul Thug	恶臭暴徒
Fractal Gargantuan	碎形巨像
Fractal Giant	碎形巨人
Fractal Golem	碎形魔像
Fractal Pelter	碎形投掷者
Fractal Perforator	碎形穿刺者
Fractal Suppressor	碎形压迫者
Fractal Titan	碎形泰坦
Fractal Watcher	碎形守望者
Fragment Boss	裂空之主
Fragment of Winter	冬之碎片
Freezebolt Tower	冰箭之塔
Freezing Essence	冰冻精华
Freezing Wolf	冰雪巨狼
Frenzy Totem	图腾:聚魂
Frenzymonger	狂乱散播者
Friedrich Tarollo, Slave Merchant	奴隶商人弗雷德里希·塔罗洛
Friendly Jellyfish	友善水母
Frightened Citizen	惊恐平民
Frigid Attendant	霜冻侍从
Frog	青蛙
Frosal Synthete	冰双融合体
Frosis	佛冷斯
Frost Archmage	冰霜骨法
Frost Auto-Scout	冰霜斥候
Frost Bishop	冰霜教士
Frost Champion	冰霜斗者
Frost Claimant	寒冰告发者
Frost Guardian	冰霜祭骨
Frost Harbinger	冰霜先锋
Frost Idol	冰霜魔偶
Frost Keeper	冰霜守护者
Frost Preacher	冰霜吟唱者
Frost Priest	冰霜骨牧
Frost Rattler	冰霜响尾蛇
Frost Relicguard	冰霜卫者
Frost Salvager	冰霜拾荒者
Frost Scuttler	冰霜献祭者
Frost Sentinel	寒霜哨带
Frosted Cogwork	冰霜神机
Frostspout	冰霜喷射者
Frozen Builder	冰冻建筑师
Frozen Cannibal	冰封食人族
Frozen Locustcaller	寒冰蝗虫
Frozen Supplicant	冰雪祭者
Frozen Titan	冰霜泰坦
Fulminating Deceiver	放电诈欺者
Fuming Totem	愤怒图腾
Fungal Bloom	真菌绽放
Fungal Reaver	真菌收割者
Fungal Shaman	真菌萨满
Fungoid of the Pit	深坑真菌
Fury	愤恨
Fury Hound	熔岩猎犬
Fused Crawler	融合食腐虫
GDB0-Y	Y 型保镖
Galvanic Ribbon	雷电之带
Gangrel, the Mangled	碾压者冈格瑞尔
Gangrenous Mass	坏疽巨块
Garukhan, Queen of the Winds	风暴女神格鲁坎
Gavuum Goldhoof	金蹄葛姆
Gazuul, Droughtspawn	旱魃格扎尔
Gehennix	葛海尼克斯
Gemling Artillery	古灵轰炮手
Gemling Berserker	古灵狂战士
Gemling Brawler	古灵搏击者
Gemling Captain	古灵斗士长
Gemling Corpsemage	古灵驱灵者
Gemling Frostmage	古灵霜法师
Gemling Legionnaire	古灵使徒斗士
General Adus	阿杜斯将军
General Gravicius	格拉维奇将军
General Marceus Lioneye	穆希尔斯·狮眼将军
Genesis Paradisae	创世圣灵
Ghastly Phantasm	幽暗幻灵
Ghorr, the Grasping Maw	贪婪巨喉咕尔
Ghostly Steel	幻魅钢铁
Ghostram	冥府雷霆
Ghoul	食尸徒
Ghroth, Sporebreath Corruptor	孢囊之吸格拉什
Gianna	吉安娜
Gianna's Illusion	吉安娜的幻象
Giant Gladiator Statue	巨型斗者之像
Giant Statue	巨型石灵
Giant Tentacle	巨型触手
Giant Ugly Toad	憎面巨蟾
Gilded Arach	金色蜘蛛
Gilded Smith	镀金匠师
Gilded Soldier	镀金士兵
Gisale, Thought Thief	思想窃贼吉塞尔
Glace	冻灵
Glacial Cage Tower	冰笼之塔
Glade Mamba	原野毒吻
Glassmaul	亡灵之锤
Gleaming Saint	金色吟唱者
Glistening Totem	闪光图腾
Gloomglut	怒脊裂齿兽
Gluttonous Gull	狂食反刍鸟
Gnar, Eater of Carrion	食腐者葛纳
Gneiss	白岩
Goatman	羊人
Goatman Fire-raiser	羊人炎咒师
Goatman Magus	羊人魔导师
Goatman Shaman	羊人术师
Goatman Stomper	羊人践踏者
God's Chosen	神宗之体
Goddess of Justice	正义女神
Goliath of Night	夜幕巨人
Gorgol	穷奇
Gorgol Alpha	穷奇首领
Gorgol Terror	穷奇恐兽
Gorulis' Nest	罗格斯的老巢
Gorulis, Will-Thief	传奇神盗罗格斯
Graceful Kelp Crab	优雅海蟹
Grand Necromancer	大操灵者
Grandmaster	元帅
Granite Eater	食岩爪蟹
Granite-Imbued Gargoyle	冈岩石像
Granitecrush	崩岩
Grath	葛拉斯
Grave Corsair	墓地海盗
Grave Spirit	悲墓之灵
Graveblood	丧神者
Gravel Eater	食砾爪蟹
Gravicius	格拉维奇
Gravicius Elite Guard	格拉维奇精锐守卫
Grazing Taurus	石肌公牛
Great Maw	巨大裂齿兽
Great Rhoa	巨型恐喙鸟
Great Webmother	蛛网之母
Greater Wraith	高阶恶灵
Greatly Disturbed Sulphite	巨型噬魂亚硫酸体
Green Frog	青蛙
Greust's Archer	古斯特的弓手
Greust's Bandit	古斯特的土匪
Greust's Tusk	古斯特的弯牙
Greust, Lord of the Forest	受拉克斯操纵的古斯特
Grinning Totem	邪面图腾
Grizzled Bear	灰色巨熊
Grizzly Beast	灰鬃兽
Grotesque Cavedweller	怪异穴居者
Grotesque Mangler	怪异撕裂者
Grotesque Mauler	怪异重锤
Grotesque Maw	怪异巨喉
Groveguard Vine	护林蔓藤
Gruthkul, Mother of Despair	格鲁丝克
Guard	军卫
Guard Archer	弓箭守卫
Guard Captain	军卫队长
Guard Fowl	护卫巨禽
Guard Stalwart	高大守卫
Guardian Golem	守卫魔像
Guardian Turtle	守卫巨龟
Guardian of Eternity	永恒帝国守卫
Guardian of the Chimera	奇美拉守卫
Guardian of the East	东方守卫
Guardian of the Feast	盛宴卫士
Guardian of the Goddess	女神守护者
Guardian of the Hydra	九头蛇守卫
Guardian of the Minotaur	牛头人守卫
Guardian of the Mound	圣丘之灵
Guardian of the North	北方守卫
Guardian of the Phoenix	凤凰守卫
Guardian of the South	南方守卫
Guardian of the Vault	宝藏守护者
Guardian of the West	西方守卫
Guardian's Goatman	羊人守卫
Guardian's Hellion	狱犬化身
Guardian's Reflection	精华守卫
Guardian's Snake	巨蛇守卫
Guatelitzi, Architect of Flesh	古铁雷兹，血肉建筑师
Guff ""Tiny"" Grenn	古夫·“小个子”·格伦
Guraq, Daylight's Blade	光剑奥瑞利欧
Gururu the Growler	咆哮咕噜
Gut Flayer	裂脏剥皮刃
Gut Spiker	裂脏锋刃
Gwennen	桂温妮
Haast, Unrelenting Frost	刺寒冰霜哈斯特
Hailrake	严寒之使
Hairy Bonecruncher	长毛碎骨兽
Haki Karukaru	哈奇·卡卢卡鲁
Haku	哈库
Half-remembered Goliath	遗世巨像
Hammerstorm	锤烈
Hand of Na'em	奈恩之手
Handmaiden	侍女
Harbinger	先驱者
Harbinger Fanatic	狂热先驱者
Harbinger Puppet	先驱者傀儡
Harbinger Worshipper	先驱者信徒
Harbinger of Disorder	尤希里斯莫凡特
Harbinger of Elements	元素智者
Harbinger's Panthera	先驱者之豹
Harmonised Locus	和谐之轨
Harrowed Soulbinder	破土缚魂者
Harrowed Wraith	破土恶灵
Hatchling	幼蛛
Hatebeat	憎恨之炎
Hateful Fire	愤恨火灵
Hatespitter	憎恨之念
Hatestorm	憎恶风暴
Haviri, Vaal Metalsmith	瓦尔金属匠哈维里
Hayoxi, Architect of Destruction	海幽夏，毁灭建筑师
Hazarat, the Propagator	播种者骇兹拉特
He of Many Pieces	碎片君主
Head Enforcer	执法头领
Headmistress Braeta	女强人卜丽拉
Healing Totem	治疗图腾
Heart Eater	吞心者
Heart of Corruption	腐化之心
Heart of the Beast	野兽之心
Heart of the Insatiable	黑暗之灵核心
Heartless Deserter	懦弱逃兵
Heavy Guard	重甲卫士
Hector Titucius, Eternal Servant	永恒仆从赫克特·提图瑟
Heir of Flame	怒焰之传承
Heir of Storm	迅雷之传承
Helial, the Day Unending	恒日之女贺莉娅
Hellion	地狱犬
Hephaeus, The Hammer	赫菲斯·圣锤
Herald of Ash	地炎之兆
Herald of Ashes	地炎之兆
Herald of Bameth	巴曼斯神使
Herald of Thunder	天雷之兆
Heretech	异端技师
Heretical Adjudicator	异端裁决者
Heretical Guardian	异教卫士
Heretical Ward	异教守卫
Hex Pole	魔蛊柱
High Lithomancer	高阶石卜师
High Templar Avarius	神主阿瓦留斯
Highland Hellion	高原地狱犬
Highwayman	壮硕路霸
Hill Devil	山岭恶魔
Hill Fragment	山丘破裂魔像
Hill Remnant	山丘裂痕魔像
Hill Shard	山丘破碎魔像
Hillock	西拉克
Hillock, the Blacksmith	铁匠西拉克
Hinekora's Horn	辛格拉之角
Hired Ruffian	雇佣恶棍
Hired Thug	雇佣狂徒
Hollowskull, the Willing Host	自愿宿主空颅
Holy Armament	神圣武装
Holy Relic	圣物
Holy Water	圣水之灵
Honoured Sage	尊贵贤者
Honoured Warrior	尊贵勇士
Hooked Tuatara	钩住的巨蜥
Horror Archon	惊惧执者
Host Adder	宿主辐射
Host Chieftain	宿主酋长
Host Cobra	宿主眼镜蛇
Hound of Tzteosh	提耶须猎犬
Hound of the Pit	深坑猎犬
Howler	咆哮之灵
Huck	哈克
Huitepa the Blind	艾伦迪亚
Hulking Miscreation	笨重畸怪
Hulking Titan	沉重石像
Humming Totem	哼鸣图腾
Hungry Corpse	饥饿腐尸
Hungry Maw	饥渴巨口
Hungry Saqawine Rhex	饥饿的苍空凶鸟
Hungry Saqawine Vulture	饥饿的苍空秃鹰
Hunter Asp	猎人幼蛇
Hunter Scorpion	猎人沙蝎
Hunting Party	狩猎队
Hybrid Arachnid	混血异蛛
Hybrid Widow	黑寡妇
Hydra	九头蛇
Hyrri's Ambusher	卡鲁族女箭手
Hyrri's Sister	西里的姐妹
Hyrri's Watch	西里的守望
Ice Elemental	冰霜元素
Ice Golem	寒冰魔像
Ice Storm Trap	冰风暴陷阱
Ice Totem	图腾:冻结
Icey Rollem	寒冰之岩
Ichorous Pest	脓血害虫
Icy Bones	冰霜枯骨
Icy Crystal	冰晶
Icy Manifestation	冰霜元素
Idolised Saint	偶像化圣人
Igna Phoenix	火凤伊格娜
Igneous Gargoyle	火山岩石像鬼
Ikhnos, Crusher of Abysses	深渊碾压者伊克诺斯
Ikiaho	伊基阿霍
Imbuing Tower	灌注之塔
Immolator	屠宰者
Impaling Abomination	贯穿畸变兽
Imperator Stantinus Bitterblade 	荣耀之刃史丹提努斯
Imperfect Adherent of Zarokh	残次扎洛卡信徒
Imperfect Astral Lich	残次星界巫妖
Imperfect Blasphemer	残次亵渎者
Imperfect Blood Demon	残次血魔
Imperfect Conjuror of Rot	残次腐化咒师
Imperfect Dancing Sword	残次舞动之剑
Imperfect Dark Marionette	残次黑暗木偶
Imperfect Dark Reaper	残次黑暗死神
Imperfect Druidic Alchemist	残次德鲁伊炼金师
Imperfect Eldritch Eye	残次古灵之目
Imperfect Escaped Prototype	残次逃逸的原型
Imperfect Fiery Cannibal	残次炽焰食人族
Imperfect Forest Tiger	残次森林猛虎
Imperfect Forest Warrior	残次森林战士
Imperfect Frozen Cannibal	残次冰封食人族
Imperfect Guardian Turtle	残次守卫巨龟
Imperfect Half-remembered Goliath	残次遗世巨像
Imperfect Hulking Miscreation	残次笨重畸怪
Imperfect Hydra	残次九头蛇
Imperfect Judgemental Spirit	残次审判之魂
Imperfect Meatsack	残次血肉皮囊
Imperfect Naval Officer	残次海军军官
Imperfect Needle Horror	残次飞棘魔
Imperfect Pain Artist	残次苦痛尊师
Imperfect Primal Demiurge	残次原始匠神
Imperfect Primal Thunderbird	残次原始雷鸟
Imperfect Restless Knight	残次无宁骑士
Imperfect Riftcaster	残次裂隙术士
Imperfect Runic Skeleton	残次符文魔侍
Imperfect Sanguimancer Demon	残次血咒恶魔
Imperfect Sawblade Horror	残次锯刃魔
Imperfect Serpent Warrior	残次蠕蛇战士
Imperfect Shadow Berserker	残次暗影狂徒
Imperfect Shadow Construct	残次暗影构造体
Imperfect Slashing Horror	残次乱刃魔
Imperfect Spider Matriarch	残次蛛巢主母
Imperfect Spirit of Fortune	残次运势之魂
Imperfect Warlord	残次督军
Imperial Archer	纯净射手
Imperial Bannerman	帝国旗手
Imperial Legionaire	纯净剑卫
Imperial Legionnaire	帝国军团士兵
Imperial Vanguard	纯净守卫
Imperial Watchman	帝国守望者
Impure Archer	不洁射手
Impure Soldier	不洁士兵
Incarnation of Dread	惊怖化形
Incarnation of Fear	畏惧化形
Incarnation of Neglect	漠视化形
Incinerated Mage	狂炎术者
Indoctrinated Slave	教化奴隶
Infected Adder	受感染的毒蛇
Infected Ambusher	受感染的伏击者
Infected Beast	受感染的野兽
Infected Nest	感染的巢穴
Infected Rhoa	受感染的恐喙鸟
Infected Spiker	受感染刺针兽
Infected Watcher	染疫之眼
Infector of Dreams	玷梦者
Infernal Harpy	狱火鹰身女妖
Infernal Sentinel	地狱火炎
Infested Ape	感染狂猿
Infested Beast	受感染的野兽
Infested Corpse	感染亡魂
Infested Crab	受感染的蟹
Infested Crawler	感染食腐虫
Infested Crustacean	受疫甲蟹
Infested Horror	感染恐兽
Infested Maw	受疫裂齿兽
Infested Rhoa	被感染的恐喙鸟
Infested Serpent	受疫巨蛇
Infested Skitterer	感染掠蛛
Infested Sniper	受疫蜘蛛
Infested Tunnelfiend	受疫地下邪兽
Infested Ursa	受疫之爪
Infested Vulture	被腐化的秃鹰
Ink Spinner	喷墨巨蛛
Innocence	纯净
Innocence, God-Emperor of Eternity	纯净之神
Insatiable Gut Worm	贪食肠蛆
Inti of the Blood Moon	血月之灵印提
Inua Totem	伊努亚图腾
Invading Crustacean	入侵甲蟹
Invari, The Bloodshaper	朔血者伊伐利
Invisible	隐形
Invisible Fire	隐形之火
Inya, the Unbearable Whispers	尖刺耳语茵雅
Ion Darkshroud	暗雾者伊恩
Ion Darkshroud, the Hungering Blade	游弋之刃艾昂
Iorphia, Dream Eater	食梦者伊 尔菲亚
Ironclad Arsonist	武装焚烧者
Ironclad Decimator	武装吸取者
Ironclad Demolisher	武装毁灭者
Ironpoint the Forsaken	遗世铁锋
Isla	伊斯拉
It That Claws	爪袭之彼
It That Controls	掌控之彼
It That Crawls	爬行之彼
It That Creeps	潜行之彼
It That Fell	堕沉巨爪
It That Fled	逃逸怪
It That Grasps	攫取之彼
It That Guards	守卫之彼
It That Hates	憎恨之彼
It That Hunts	猎杀之彼
It That Is Displaced	移位怪
It That Lashes	鞭笞之彼
It That Reaches	远触之彼
It That Shreds	撕裂之彼
It That Stalks	追踪之彼
It That Suspects	猜忌之彼
It That Waits	等待之彼
It That Was Esh	秽生艾许
It That Was Tul	秽生托沃
It That Watches	注视之彼
It That Whispers	轻语之彼
It of Tul	托沃之彼
Ixtolatl, Artisan of Sacrifice	伊克多拉丢，献祭大师
Izaro	伊泽洛
Izaro Charges	伊泽洛电极
Izioc, the Abyss	深渊之兆伊吉欧克
Jade	小玉
Jade Hulk	青玉巨灵
Jade Shaman	青玉萨满
Jade Spirit	青玉之灵
Jadecrafter	青玉匠人
Jaesyn	加塞
Jamanra, The Great	伟人亚曼拉
Janaar, the Omen	凶兆贾纳尔
Janus Perandus	杨纳斯·普兰德斯
Jarek Irontrap	铁刃贾雷克
Jawchaw	猛颚
Jeinei Yuushu	珍涅优苏
Jik'shah	吉克萨
Jikeji	基克基
Jiquani's Creation	佳华尼的造物
Jiquani, Architect of Industry	佳华尼，工业建筑师
Jodin Dusk, Infected Advocate	感染拥护者约顿达斯克
Jonah Unchained	奔放者强纳
Jorus, Sky's Edge	空之边际乔瑞斯
Juatalotli, Architect of the Hoard	华塔洛蒂，窖藏建筑师
Judgement Apparatus	审灵之具
Judgemental Spirit	审判之魂
Jun, Veiled Master	影匿大师，琼
Junglemare	丛林梦魇
Justicar Casticus	审判长卡斯提克斯
K'Tash, the Hate Shepherd	憎恨牧者科塔席
K'aj A'alai	偏见之心
K'aj Q'ura	傲慢之心
K'aj Y'ara'az	嫉妒之心
Kadaka, the Goddess of Luck	幸运女神卡塔尔卡
Kadaris, Crimson Mayor	猩红镇长卡德利斯
Kadavrus the Defiler	腐化者·凯达弗斯
Kahuturoa	卡胡图罗阿
Kalandra	卡兰德
Kali the Crazed	疯狂的卡莉
Kall Foxfly	飞狐克尔
Kalria, The Fallen	堕落者卡利亚
Kalria, The Risen	崛起者卡里亚
Kamaq, Soilmaker	大地之神卡马克
Kaom	冈姆
Kaom's Chosen	卡鲁族勇士
Kaom's Heart	冈姆的壮志
Kaom's Primacy	冈姆的霸业
Kaom's Roots	冈姆的稳重之靴
Kaom's Sign	冈姆的远见
Karst	卡斯特
Kartarus	卡耳塔洛斯
Karui Backburner	卡鲁下人
Karui Chest	卡鲁宝箱
Karui Firespeaker	卡鲁火语者
Karui Rebel	卡鲁义军
Karui Sentry	卡鲁哨兵
Karui Spirit	卡鲁之灵
Karui War Hoard	卡鲁战争秘术箱
Kelp Crab	海草蟹
Khor, Sister of Shadows	暗影姐妹科尔
Khroma, Warden of the Vents	泉口守卫克罗玛
Killam Creary	吉拉姆·科里瑞
Kiln Crawler	烧窑爬行者
Kiln Mother	不死火焰
Kiloava	基洛瓦
King Kaom	卡鲁之王冈姆
King Rollem	君主之岩
Kinslayer's Axe	放逐者之斧
Kinslayer's Claw	放逐者之爪
Kinslayer's Dagger	放逐者匕首
Kinslayer's Rapier	放逐者之镰刀
Kinslayer's Sword	放逐者之剑
Kira, Servant of Garukhan	奇拉, 格鲁坎之仆
Kirmes Olli	吉尔米斯·奥利
Kitava Zealot	奇塔弗的信徒
Kitava's Heart	奇塔弗之源
Kitava's Herald	奇塔弗的信使
Kitava, The Destroyer	毁灭者奇塔弗
Kitava, the Insatiable	奇塔弗
Knepha, Crawler of the Caverns	洞穴爬行者科涅法
Knight of the Sun	烈日骑士
Knitted Horror	恐惧创造物
Knucklegnaw	烂指头
Kodaka	科达卡
Kodoka	科多卡
Kole	寇尔
Konley, the Unrepentant	不悔之人克罗伊
Konu, Maker of Wind	劲风之神寇努
Korell Goya	克雷尔·戈亚
Kosis, The Revelation	天启勇士卡西斯
Kraityn	克雷顿
Kraityn's Archer	克雷顿的弓手
Kraityn's Aspirant	克雷顿的志士
Kraityn's Bandit	克雷顿的土匪
Kraityn's High Guard	克雷顿的高阶护卫
Kraityn's Scout	克雷顿的哨兵
Kraityn's Sentry	克雷顿的侦查兵
Kraityn's Stalwart	克雷顿的暗影
Kraityn's Thrall	克雷顿的跟随者
Kraityn, Scarbearer	断魂之刃克雷顿
Kraityn, the Caged Rat	断魂之刃克雷顿
Kruug, the Frayed	战殇库鲁格
Kuduku, the False God	伪神库度古
Kul'gul Mortalbane	凡夫之灾柯谷尔
Kurai, the Administrator	大总管科莱
Kurgal's Obelisk	古加尔的黑曜石
Kurgal, the Blackblooded	墨血库高
Kutec, Vaal Fleshsmith	瓦尔塑灵师库特克
Lab Rat	实验室老鼠
Labora-dor	拉布拉多
Labourer Wraith	苦工凶灵
Labra-tomaton	拉布拉茄
Lady Stormflay	风暴之使
Lady of the Brood	海妖之母
Lael Furia	乐亚·索拉莉亚
Lakhos, Champion of the Fissure	裂隙勇士拉阔斯
Large Miner	巨矿工
Lasar, the Ambitious	野心者拉萨尔
Lathaniel, the Mindless	无脑者雷瑟尼尔
Lavianga's Acolyte	拉维安加的侍祭
LeapLeapLeap	跳跃者
Leaping Spider	跃影巨蛛
Left Weapon	左手武器
Legion of Lost Souls	失魄军团
Legius Garhall	雷吉加候
Leif, the Swift-Handed	快手宗师力弗
Leli Goya, Daughter of Ash	余烬之女勒丽莉果雅
Leo, Wolf of the Pits	深渊之狼，里奥
Lesser Flame Golem	小型烈焰魔像
Lesser Ice Golem	小型寒冰魔像
Levioc, the Volcano	地炎之兆勒维欧克
Liantra	雷萨丽
Lieutenant of Rage	怒火将军
Lieutenant of the Bow	狂弓将军
Lieutenant of the Mace	狂锤将军
Lightborne Apostle	圣堂裁决者
Lightborne Elite	圣堂裁决者
Lightborne Faithful	乌旗审判者
Lightless Abomination	暗光憎恶
Lightless Grub	暗光蠕虫
Lightless Nightmare	暗光梦魇
Lightless Serpent	暗光巨蛇
Lightless Terror	暗光之惧
Lightning Golem	闪电魔像
Lightning Orb	闪电之球
Lightning Protector	闪电守护者
Lightning Relic	闪电遗物
Lightning Storm Tower	雷暴之塔
Lightning Tamer	驯雷者
Lingering Aberration	唤灵尸王
Lion Guard	雄狮卫士
Lion of the Tunnels	坑道之狮
Litanius, the Black Prayer	漆黑祈者丽塔纽斯
Lithomancer	石卜师
Living Azurite	活体蓝晶
Living Coral	活体珊瑚
Living Crystal	活体水晶
Living Fury	愤怒之影
Living Lightning	活体闪电
Living Memorial	活纪念碑
Living Relic	活圣物
Llyr, Loyal Familiar	忠犬莱尔
Loathe	憎恶之兆
Locust Swarm	蝗虫群
Lokan, The Deceiver	狡徒洛肯
Lola, the Fierce	暴徒罗拉
Lora, the Contender	竞争者劳拉
Lord of the Ashen Arrow	灵箭之弦
Lord of the Bow	魂灵之弦
Lord of the Grey	苍灰君王
Lord of the Hollows	空洞之主
Lost Boatswain	迷失水手长
Lost Buccaneer	迷失的海贼
Lost Corsair	迷失的海盗
Lost Crewman	迷失的船员
Lost Mariner	迷失的水手
Lost Unknowable	失落迷惘之灵
Lost Unspeakable	失落秘语之灵
Lost Unthinkable	失落禁思之灵
Lowlands Hopper	低地跳虫
Loyal Militant	忠诚武士
Lunar Devotee	月亮信徒
Lunar Miscreation	月影实验者
Lunar Scout	月亮斥侯
Lunar Turtle	皎月巨龟
Lunaris Champion	月影斗士
Lunaris Concubine	月影妻妾
Lunaris Elite	月影精英
Lunaris Zealot	月影狂徒
Lunaris, Eternal Moon	月影女神
Lunarsworn Archmage	月卫魔导士
Lunarsworn Wintermage	月卫魔导士
Lurid Angel	阴森神侍
Lurking Venom	伏击毒蛛
Lussi ""Rotmother"" Roth	【腐母】露西萝丝
Lycia, Herald of the Scourge	天灾先驱利西亚
Lycia, Unholy Heretic	不洁异端利西亚
Lycius, Midnight's Howl	利希斯啸夜
Lynn Grey	林恩·格瑞
M'gaska, the Living Pyre	熔火之印姆加斯卡
M'uneh	莫娜
Maata	玛塔
Mad Gladiator	疯狂角斗士
Maddened Fanatic	疯癫的狂信徒
Madness Propagator	疯狂传播者
Maelström	魔暴
Mage Mercenary	雇佣法师
Magma Elemental	岩浆元素
Magma Golem	岩浆魔像
Magmatic Golem	实验魔像
Magnus Stonethorn	巨石之棘
Mahuatzi, Artisan of Desire	马胡兹，欲望大师
Maiden of the Black Crest	黑冠号的仆从
Majestic Statue	宏伟狮像
Maker of Mires	泥潭之主
Malachai's Enlightened	玛拉凯的启蒙
Malachai's Laureate	玛拉凯之冠
Malachai, The Nightmare	梦魇玛拉凯
Malice	怨毒
Malicious Bruiser	恶毒暴徒
Maligaro the Mutilator	切断者马雷格罗
Maligaro's Acolyte	马雷格罗的侍祭
Maligaro's Cruelty	马雷格罗的残暴
Maligaro's Inspiration	马雷格罗的灵感
Maligaro's Muse	马雷格罗的沉思
Maligaro's Passion	马雷格罗的热情
Maligaro, The Broken	马雷格罗, 破败者
Maligaro, The Inquisitor	审判者马雷格罗
Maligaro, the Artist	奇才马雷格罗
Mammothcage	枯骨巨兽
Man-Tracker	追迹猎犬
Mana Demiurge	魔力匠神
Mangled Sculpture	残破雕塑
Manifested Demon	具象恶魔
Maraketh Chest	马拉克斯宝箱
Maraketh War Hoard	马拉克斯战争秘术箱
Marceus the Defaced	沉沦者·穆希尔斯
Marceus the Hidden	隐秘者·穆希尔斯
Marchak's Annihilator	马尔札克的毁灭者
Marchak's Eviscerator	马尔札克的剔骨者
Marchak's Impaler	马尔札克的穿刺者
Marchak, The Betrayer	叛徒马尔札克
Marionette	木偶
Marrowcrush	噬髓巨兽
Martial Statue	石灵格斗家
Martyr's Devoted	烈士的信徒
Masked Combatant	蒙面斗士
Massier	麦西尔
Master of the Blade	白刃宗师
Matatl, Architect of Fortifications	马塔特尔，防御建筑师
Maternal Rhex	雌性凶鸟
Mature Arachnid	成熟蜘蛛
Maul Statue	重锤石灵
Maven's Orb	贤主宝珠
Maze Crusher	迷宫碾压者
Maze Hatchling	迷宫孵卵者
Maze Needleback	迷宫刺猬
Maze Slitherer	迷宫滑行者
Maze Webspinner	迷宫织网者
Meatsack	血肉皮囊
Mecharach	莫沙拉克
Medved, Feller of Heroes	英雄伙伴梅德维德
Megaera	炎灵密卡拉
Melted Goliath	熔融巨人
Melur Thornmaul	荆锤梅卢尔
Menacing Vision	暴虐之眼
Mephitic Maiden	恶臭女侍
Mephod's Elite	米福德的精英护卫
Mephod, the Earth Scorcher	撼地者米福德
Merciless Killer	冷血杀手
Meritarus	莫礼塔鲁斯
Merveil's Attendant	莫薇儿的侍女
Merveil's Blade	莫薇儿之剑
Merveil's Blessed	莫薇儿的宠儿
Merveil's Chosen	海妖爱女
Merveil's Daughter	海妖之女
Merveil's Favoured	莫薇儿的幼女
Merveil's Retainer	海妖家臣
Merveil, the Reflection	镜界之语莫薇儿
Merveil, the Returned	复生者莫薇儿
Merveil, the Siren	海妖莫薇儿
Merveil, the Twisted	魔语之灵莫薇儿
Messenger of the Hollows	空洞使者
Metallon, Banisher of Darkness	黑暗放逐者梅塔隆
Meteor Golem	陨石魔像
Meteor Tower	陨星之塔
Mevia	莫菲亚
Mevion	梅夫雅
Minara Anemina	米娜拉
Mindless Scavenger	傀儡骨喙
Mindless Thrall	傀儡奴隶
Mindweave Guardian	织心守卫
Mindweave Razor	织心剃刃
Mindweave Sentinel	织心哨兵
Mine Construct	矿坑构造体
Mirage	幻影
Mirage Chieftain	蜃影酋长
Mirage Saviour	蜃影救世者
Mirage Warrior	蜃影武士
Mirage of Bones	枯骨呼唤者
Mirageblast	冥河之语
Miscreation	古灵实验者
Miserly Poacher	吝啬偷猎者
Mishne, Stipecrawler	根茎爬行者弥希涅
Mistress Hyseria	海塞莉亚女士
Mistress of Flame	狱炎之使
Molten Chimeral	熔融龙蜥
Molten Golem	熔火魔像
Molten Imp	熔火小鬼
Molten Lion	熔岩狮像
Molten Minotaur	熔火牛头魔
Molten Phantasm	熔火幽影
Molten Shaker	熔岩摇荡者
Molten Skeleton	燃烬之骨
Molten Soul	熔融之魂
Molten Wretch	熔火卑贱者
Moon Dancer	皓月舞者
Moontouched Miscreation	触月实验者
Moontouched Zealot	触月狂徒
Morgrants, The Deafening	狮吼摩尔葛兰特斯
Mortality Experimenter	生灵实验者
Mortumus the Other One	温姆三世
Mortumus the Second	温姆二世
Mortumus the Third	温姆三世
Mother Phyia	海礁之母
Mother of Rot	溃烂主母
Mother of the Hive	蟹巢之母
Mother of the Swarm	腐败之源
Mountain Fragment	巨石碎片
Mountain Hellion	山王地狱犬
Mountain Hellion Alpha	山王地狱犬领袖 阿尔法
Mountain Lynx	林尼克斯
Mouth of Ephij	艾菲吉之口
Muck Elemental	泥沼元素
Muck Vortex	淤泥灵旋
Mummified Maraketh	马拉克斯木乃伊
Murgeth Bogsong	泽歌蒙戈斯
Murk Fiend	阴暗之兽
Murk Runner	阴暗恐喙鸟
Muruk the Awakened	觉醒者穆鲁克
Musky ""Two-Eyes"" Grenn	【双眼】异味格林
Mutant Arach	异变魔蛛
Mutated Adder	突变的毒蛇
Mutated Arachnid	突变的异蛛
Mutated Broodqueen	突变的育雏女王
Mutated Chieftain	突变的酋长
Mutated Croaker	突变的宝石蛙
Mutated Flamebeast	突变的炎兽
Mutated Maw	突变的裂齿兽
Mutated Rhoa	突变的恐喙鸟
Mutated Ursa	堕落幼爪
Mutated Watcher	突变的凝视者
Mutated Winterclaw	突变的霜爪
Mutewind Hexbinder	哑风魔缚者
Mutewind Lynx	哑风山猫
Mutewind Snow-singer	哑风雪歌者
Mutewind Wildrunner	哑风野奔者
Mutilator's Blade	肢解者之刃
Mutilator's Claw	肢解者之爪
Mutilator's Hatchet	肢解者之斧
Mutilator's Knife	肢解者短刀
Mutilator's Needle	肢解者之针
Mystic Devourer	秘术吞噬者
Mystic Fetish	神秘偶像
Mystic Prophet	神秘先知
Na'em, Bending Stone	扭曲之岩奈恩
Nadia the Soothing	寂静之梦娜迪雅
Nameless Ape	无名灵猿
Nameless Beast	无名猛兽
Nameless Burrower	无名腐虫
Nameless Horror	无名恐魔
Nameless Hound	无名猎犬
Nameless Puca	无名幽兽
Nameless Stalker	无名伏击者
Nameless Thing	无名之物
Namharim, Born of Night	夜生之子囊赫利姆
Nashta, The Usurper	谋逆者纳希塔
Nassar, Lion of the Seas	海之雄狮娜萨
Naval Officer	海军军官
Nebria, the Last Light	暮光尼比亚
Necribrae	尼卡布雷
Necromancer	死灵法师
Necromantic Totem	图腾:操灵
Necroscientist	死灵学者
Needle Arach	针腿魔蛛
Needle Horror	飞棘魔
Nemesis Daemon	仇恨之魔
Nenet	奈尼特
Nest Widow	结网寡妇蛛
Nestback Hatchling	巢背幼崽
Nesting Spider	狂炎之蛛
Nesting Venom	烈毒之蛛
Night Adder	夜色毒蛇
Night Horror	寂夜幽惧
Nightbearer	燃夜者
Nightbringer Lucius	暗夜先驱卢修斯
Nighteater	噬夜之灵
Nightmare Manifest	憎恨梦魇
Nightmare Steel	梦魇钢铁
Nightmare of Amanamu	阿曼娜姆的梦魇
Nightmare of Beidat	贝达特的梦魇
Nightmare of Catarina	卡塔莉娜的梦魇
Nightmare of Doedre	德瑞的梦魇
Nightmare of Kurgal	库高的梦魇
Nightmare of Lycia	莉西娅的梦魇
Nightmare of Maligaro	马雷格罗的梦魇
Nightmare of Medved	梅德维德的梦魇
Nightmare of Shavronne	薛朗的梦魇
Nightmare of Uhtred	乌崔德的梦魇
Nightmare of Ulaman	乌拉曼的梦魇
Nightmare of Vorana	沃拉娜的梦魇
Nightmare of the Depraved Trinity	不洁三巨头的梦魇
Nightmare of the Unbreakable	牢不可破装置的梦魇
Nightmare's Omen	梦魇之兆
Nightmarish Carrion	梦魇腐食者
Nightmarish Crawler	梦魇食腐虫
Nightmarish Farmer	梦魇之民
Nightmarish Twin	双生夜魅
Nightsight	静夜杀手
Nightwane	沉夜
Niles	奈尔斯
Nimble Spray Crab	灵活喷蟹
Noble Dead	贵族魔卫
Noisome Ophidian	审阅者
Noxious Crawler	剧毒爬行者
Noxious Maiden	恶毒女仆
Noxious Scavenger	剧毒骨喙
Noxious Tarantula	剧毒毛蛛
Nucleus of the Maven	贤主之核
Null Portal	恶魔时空之门
Oak	欧克
Oak the Mighty	巨力欧克
Oak's Archer	欧克的弓手
Oak's Bandit	欧克的土匪
Oak's Brute	欧克的拥护者
Oak's Burning Ballista	欧克的燃烧投石器
Oak's Crossbow	欧克的十字弓
Oak's Devoted	欧克的信徒
Oak's Fist	欧克之拳
Oak's Guardian	欧克的守护者
Oak's Sniper	奥克的狙击手
Oak, Skullbreaker	裂颅巨杵欧克
Oak, the Broken	裂颅巨杵欧克
Obelisk of Binding	附灵黑曜石
Observer Totem	观察图腾
Obsidian Eater	黑曜沙蟹
Obsidian Golem	黑耀魔像
Obsidian Sentinel	黑曜石哨兵
Officer Kirac	长官奇拉克
Ohne Trix	欧尼崔克斯
Olmec, the All Stone	亘古之灵
Olof, Son of the Headsman	猎头者欧拉夫
Olroth, Origin of the Fall	堕落之源欧罗什
Omniphobia, Fear Manifest	具象恐惧昂尼弗比亚
Omnitect's Guard	妖塔的守卫
Ondar, the Betrayer	叛徒恩德
Oozeback Bloom	腐生恐喙鸟
Oozing Dead	脓血腐尸
Opid, Helial's Herald	贺莉娅的信徒欧德
Opiloti, Architect of Strife	欧佩罗蒂，纷争缔造者
Opulent Volatile	富丽无常
Orcus the Reaver	残暴的欧库斯
Order Ostiary	教团侍者
Oriath Enforcer	奥瑞亚巨汉
Oriath's Vengeance	奥瑞亚的复仇
Oriath's Vigil	奥瑞亚的堡垒
Oriath's Virtue	奥瑞亚的美德
Ormud, Fiend of the Flood	洪水之魔厄玛德
Orolath, Slug Crusher	蛞蝓摧残者奥拉什
Orphaned Adjudicator	孤遗裁决者
Orphaned Guardian	幻灵守护者
Orphaned Ward	孤遗看护者
Orphaned Zealot	孤遗狂热者
Orra Greengate	青门欧拉
Orvi Acidbeak	酸吻奥尔万
Oscillotron	电子射线器
Oshabi	欧莱娜
Oshabi, Avatar of the Grove	庄园化身欧莱娜
Ossecati, Boneshaper	塑骨者欧西卡提
Ossified Gargoyle	枯骨石像鬼
Otesha, the Giantslayer	巨人克星欧提莎
Overgrown Colossus	超成长巨神兵
Overgrown Rat	硕鼠
Overseer Krow	监工头克劳
Oyra Ona	奥拉乌娜
Pagan Bishop of Agony	苦痛主教
Pain Artist	苦痛尊师
Pain Remnant	苦痛残骸
Pain Totem	痛苦图腾
Pain Witness	痛苦见证
Pale Angel	苍白神侍
Pale Blackguard	苍白的乌旗守卫
Pale Cherubim	苍白圣侍
Pale Commander	苍白的指挥官
Pale Husk	苍白腐尸
Pale Seraphim	苍白神使
Pale Servitor	苍白圣使
Pale Virtue	苍白圣徒
Pallias	帕里亚斯
Pallid Vision	苍白之眼
Pandemonium Sentinel	魔域近卫
Panicked Rubble	恐慌之岩
Paquate, Architect of Corruption	帕夸特，腐化建筑师
Paradisae Venenum	乐园珍蜥
Parasite	寄生虫
Peacekeeper	和平守护者
Penitentiary Incarcerator	监狱看守者
Penitentiary Incarcerator 	监狱看守者
Perfect Adherent of Zarokh	完美扎洛卡信徒
Perfect Astral Lich	完美星界巫妖
Perfect Blasphemer	完美亵渎者
Perfect Blood Demon	完美血魔
Perfect Conjuror of Rot	完美腐化咒师
Perfect Dancing Sword	完美舞动之剑
Perfect Dark Marionette	完美黑暗木偶
Perfect Dark Reaper	完美黑暗死神
Perfect Druidic Alchemist	完美德鲁伊炼金师
Perfect Eldritch Eye	完美古灵之目
Perfect Escaped Prototype	完美逃逸的原型
Perfect Fiery Cannibal	完美炽焰食人族
Perfect Forest Tiger	完美森林猛虎
Perfect Forest Warrior	完美森林战士
Perfect Frozen Cannibal	完美冰封食人族
Perfect Guardian Turtle	完美守卫巨龟
Perfect Half-remembered Goliath	完美遗世巨像
Perfect Hulking Miscreation	完美笨重畸怪
Perfect Hydra	完美九头蛇
Perfect Judgemental Spirit	完美审判之魂
Perfect Meatsack	完美血肉皮囊
Perfect Naval Officer	完美海军军官
Perfect Needle Horror	完美飞棘魔
Perfect Pain Artist	完美苦痛尊师
Perfect Primal Demiurge	完美原始匠神
Perfect Primal Thunderbird	完美原始雷鸟
Perfect Restless Knight	完美无宁骑士
Perfect Riftcaster	完美裂隙术士
Perfect Runic Skeleton	完美符文魔侍
Perfect Sanguimancer Demon	完美血咒恶魔
Perfect Sawblade Horror	完美锯刃魔
Perfect Serpent Warrior	完美蠕蛇战士
Perfect Shadow Berserker	完美暗影狂徒
Perfect Shadow Construct	完美暗影构造体
Perfect Slashing Horror	完美乱刃魔
Perfect Spider Matriarch	完美蛛巢主母
Perfect Spirit of Fortune	完美运势之魂
Perfect Warlord	完美督军
Perpetus	派柏图斯
Perquil the Lucky	幸运的珀奎尔
Pesquin, the Mad Baron	疯狂男爵帕斯科
Pestilent Vision	致命之眼
Petrification Statue	石化雕像
Pewterfang	迷雾刃牙
Phantasmal Beast	空灵野兽
Phantasmal Twin	双生幽灵
Phantom Occultist	秘影咒师
Phoenix	凤凰
PhysReflectopus	物理反弹之灵
Piety	派蒂
Piety the Empyrean	天雷之使派蒂
Piety's Miscreation	派蒂的古灵实验者
Piety, the Abomination	派蒂, 憎恨梦魇
Pikerivet	钉工
Pileah, Burning Corpse	焚灵者皮里亚
Pileah, Corpse Burner	焚灵者皮里亚
Pirate Lord's Crewman	海盗领主的船员
Pirate Treasure	海盗宝藏守护者
Pit Butcher	深穴屠夫
Pit Maw	地穴裂齿兽
Pitbull Demon	斗牛犬魔
Pitworm	地穴蠕虫
Plague Retch	播疫者
Plague Totem	鼠疫图腾
Plague Wasp	瘟疫黄蜂
Plaguebringer	疫病之源
Plagued Arachnid	瘟疫异蛛
Plagued Bowman	瘟疫弓手
Plagued Rat	灾疫鼠
Plaguewing	瘟疫之源
Planus, Hollow Soul	空腹之灵普纳斯
Plated Arachnid	装甲巨蛛
Plated Parasite	镀金寄生虫
Platinia	普拉提尼亚
Plumed Chimeral	彩羽龙蜥
Plummeting Ursa	堕落之爪
Pocked Behemoth	疮痕巴哈姆特
Pocked Flamebringer	疮痕持火者
Pocked Giant	疮痕巨兵
Pocked Goliath	疮痕巨人
Pocked Illuminator	疮痕照明者
Pocked Lanternbearer	疮痕持灯者
Pocked Mason	疮痕大矿工
Pocked Miner	疮痕矿工
Pocked Plunderer	疮痕掠夺者
Poisonous Parasite	幽毒寄生虫
Poisonous Rat	巨毒之鼠
Poporo, the Highest Spire	高塔波波弱
Porcupine Goliath	针背巨兽
Portentia, the Foul	纠缠之波坦迪亚
Power Totem	图腾:聚能
Powered Cogwork	充能神机
Praetorian Guard	禁卫军
Prayer Guard	祷告护卫
Predatory Scorpion	掠食天蝎
Preethi, Eye-Pecker	灼眼者普利斯
Priest of the Blood Covenant	血月之盟牧师
Priest of the Chalice	圣杯教士
Primal Beast	远古野兽
Primal Blisterlord	原始疱王
Primal Chimeral	原始奇美拉
Primal Cleaveling	原始劈兽
Primal Crab	原始螃蟹
Primal Crushclaw	原始利爪
Primal Cystcaller	原始囊行
Primal Demiurge	原始匠神
Primal Dustcrab	原始飞尘
Primal Dustspitter	原始扬尘
Primal Feasting Horror	原始惊怖
Primal Groveguard Vine	原始护林蔓藤
Primal Maw	原始深喉
Primal Reborn	原始重生
Primal Rhex	原始凶鸟
Primal Rhex Matriarch	原始鸟母
Primal Rhoa	原始恐喙
Primal Scrabbler	原始爬虫
Primal Thunderbird	原始雷鸟
Primal Viper	原始蝰蛇
Prime Ape	魔猿之首
Primeval Breaker	原始坏甲者
Primeval Hunter	史前猎者
Primeval Phantasm	原始幻灵
Primeval Watcher	史前守卫
Primitive Ape	灵猿之首
Primordial Beast	起源野兽
Primordial Creation	始祖创物
Primordial Rhoa	始祖恐喙鸟
Primordium of the Pit	深坑原核体
Primordius	普莫迪斯
Prized Croaker	赏金宝石蛙
Prodigy of Darkness	黑暗奇才
Prodigy of Hexes	诅咒奇才
Prodigy of Pain	苦痛奇才
Profane Acolyte	渎神侍僧
Profane Thrall	奇塔弗士兵
Prophecy Daemon	预言之魔
Protective Golem	防护魔像
Proto-Synthete	融合原型
Protoguard	源卫
Puhuarte, Architect of the Forge	普华特，熔炉建筑师
Pure Water	纯净之水
Purge Hound	恶颜巨犬
Purged Fluids	净化之水
Purity Restored	纯净回复
Puruna, the Challenger	挑战者普鲁纳
Pusbag	脓包
Putrefied Shaman	腐败的萨满
Putrescent Contender	腐败挑战者
Putrid Chimeral	腐烂的龙蜥
Putrid Corpse	腐臭亡魂
Putrid Serpent	腐烂的巨蛇
Putrid Weaver	腐烂的巨蛛
Q'ura	奇乌菈
Q'uru	库鲁
Queen Hyrri Ngamaku	西里·伽玛库女王
Queen of the Great Tangle	丛林皇蛛
Quetzerxi	奎特西
Quetzling	奎翼兽
Quicksilver-Imbued Gargoyle	快银石像
Quillshell	棘刺龟
Quipolatl, Architect of the Nexus	奎波拉特尔，枢纽建筑师
RENAME ME	未知名
ROCK OUT	墨菲特
Rabid Broodqueen	疯狂的育雏女王
Rabid Maw	疯狂的裂齿兽
Rabid Minion	疯狂的仆从
Rabid Rhoa	疯狂的恐喙鸟
Rage	狂怒
Raging Spirit	怒炎之灵
Raihara, Tukohama's Loyal	图克哈玛的鹰犬莱哈拉
Raised Zombie	再生腐尸
Rakango	拉康苟
Rakiata	拉其塔
Ralakesh's Claw	古斯特的爪影
Ralakesh's Horn	古斯特的战角
Ralakesh's Tusk	古斯特的弯牙
Rama, The Kinslayer	灭亲者拉玛
Rancor	冤仇者
Rania Skyborne	空生者拉尼亚
Rat Tornado	鼠群旋风
Rattleback, Hollow Matriarch	空囊女族长锐德芭珂
Rattling Bones	逝者枯骨
Rattling Condemned	罪孽蜘蛛
Rattling Experiment	咯吱实验体
Rattling Recruit	脆骨新兵
Rattling Slave	不安的奴隶
Ravager Maw	劫掠之喉
Raven	乌鸦
Ravenous Bloodshaper	饕餮塑血者
Ravenous Brute	饕餮暴徒
Ravenous Digester	饕餮凶徒
Ravenous Homunculus	饕餮劣灵
Ravenous Macerator	饕餮剥离者
Ravenous Misshapen	饕餮畸变者
Ravenous Parasite	饥饿寄生虫
Razor Halo	刀轮
Razorleaf	刃牙之鳞
Reanimated Skeleton	复苏密骸
Reanimator	复生师
Reaper	死神
Reassembled Brutus	重塑之布鲁特斯
Reassembled Dead	重组腐尸
Redblade Flamelord	红刃火之霸者
Redblade Skullbreaker	红刃裂颅
Redblade Warmonger	红刃狂战之魔
Redemption Knight	救赎骑士
Redemption Sentry	救赎哨兵
Reefclaimed Skeleton	珊瑚骷髅
Reefrend	碎礁者
Refinery Construct	精巧的钟表魔像
Refinery Shocker	精巧的震荡魔像
Reflection of Varhesh	法赫西之影
Reflection of Yugul	恐惧之源 尤格尔
Regenerative Golem	再生魔像
Regulus, Sun's Herald	太阳先知雷古勒斯
Reinforced Lithomancer	强固石卜师
Rek'tar, the Breaker	破壁者雷克塔
Relentless Rhoa	冷酷恐喙鸟
Relic	印记
Reliquarian	守藏者
Remembered Construct	回忆创造物
Renkarr, The Kiln Keeper	烧窑守卫伦卡尔
Repulsive Ophidian	冷漠审阅者
Resolute Guard	决意护卫
Resplendent Beetle	炫灿甲虫
Resplendent Construct	华丽塑像
Resplendent Tusked Beetle	炫灿獠牙甲虫
Restless Archer	不灭之弦
Restless Bone Rhoa	不息枯骨恐喙鸟
Restless Knight	无宁骑士
Restless Labourer	复生苦工
Restless Pauper	复生贫民
Restless Skeletal Archer	不息魔侍射手
Restless Skeletal Burning Bowman	不息魔侍烈焰骨弓手
Restless Skeletal Colossal	不息巨型魔侍
Restless Skeletal Fire Mage	不息魔侍火焰法师
Restless Skeletal Frost Mage	不息魔侍冰霜法师
Restless Skeletal Lightning Mage	不息魔侍闪电法师
Restless Skeletal Split Shooter	不息魔侍分裂射手
Restless Skeleton	不息魔侍
Restless Small Bone Rhoa	不息枯骨小恐喙鸟
Returned Voidwalker	复生的虚空行者
Revenant	亡魂
Revenant Purser 	幽冥掠夺者
Revived Guardian	复活的守卫
Rewritten Synthete	重著的融合体
Rheniot	瑞尼欧特
Rhexback Raider	马拉克斯掠夺者
Rhexback Spearman	马拉克斯枪兵
Rhoa Mare	恐喙鸟母
Rhoa Scavenger	食尸恐喙鸟
Rhodion	罗迪欧恩
Rhys of Abram	艾布拉姆的里斯
Ribrattle	响肋者
Ridan, Afarud Commander	里丹，阿法鲁德指挥官
Riftcaster	裂隙术士
Riftwalker	裂隙行者
Right Weapon	右手武器
Rigwald, the Wolven King	狼王瑞佛
Riker Maloney	莱克·马洛尼
Rima, Deep Temptress	深渊魅影莉玛
Rime Claimant	霜寒告发者
Rime Sentinel	冰霜之带
Rime Servant	霜寒服侍
Rin Yuushu	麟玉树
Riptide	魔卫女王
Risen Archer	崛起射手
Risen Battlemage	崛起战斗法师
Risen Gladiator	还魂角斗士
Risen Hunter	重塑猎者
Risen Infested Beast	复苏的受感染野兽
Risen Jaeger	还魂猎手
Risen Lackey	复生的弄臣
Risen Legionnaire	崛起军团
Risen Maw	重塑裂齿兽
Risen Saint	还魂圣人
Risen Stalker	重塑之影
Risen Thief	重塑灵贼
Risen Thresher	重塑撕裂人
Risen Vaal Advocate	复活的瓦尔拥护者
Risen Vaal Fanatic	复活的瓦尔虔信者
Risen Vaal Zealot	复活的瓦尔狂热者
Risen Watcher	重塑守卫
Ritemaster Decapitator	首席祭仪斩首者
Ritual Wisp	灵坛鬼灵
Roaming Embers	余烬巡兵
Roaming Gloom	昏暗巡兵
Roc Sentinel	洛克哨兵
Rocco, the Bloodthirsty	嗜斗者瑞克
Rock Spitter	岩石沙蟹
Rog	罗格
Rooster Demon	公鸡恶魔
Rooster Fiend	公鸡小恶魔
Root Wall	要塞围墙
Rosaria, Spore Siren	孢囊海妖罗瑟莉亚
Rose	玫瑰之影
Rotheld Warden	罗斯尔德守卫
Rotted Appendage	腐烂肢体
Rotten Gladiator	腐化角斗士
Rotten Veteran Gladiator	腐化老练角斗士
Rotting Claimant	腐烂告发者
Rotting Contender	腐烂挑战者
Rotting Corrupted	腐化阴尸
Rotting Damned	咒怨腐尸
Rotting Hulk	朽烂巨怪
Rotting Meatsack	腐臭肉囊
Rotting Mummy	坏灭木乃伊
Rotting Outcast	坏灭放逐者
Rotting Stalwart	腐朽的盗贼
Rotting Vulture	腐朽秃鹰
Rotting Weaver	坏灭巨蛛
Rotting Zombie	坏灭腐尸
Rua	鲁哈
Rubble Golem	碎石魔像
Rudiarius Felix	自由斗士费利克斯
Rugged Totem	坚韧图腾
Ruined Titan	废墟石像
Ruins Hellion	废墟地狱犬
Rukh, of the Afarud	鲁克，阿法鲁德一族
Rukuku, the Pagan God	邪神卢库库
Rumbling Mass	雷鸣石像
Runed Knight	璀璨骑士
Runic Skeleton	符文魔侍
Rusty Crusher	生锈的碾压者
Ryslatha's Brood Egg	瑞斯拉萨的卵
Ryslatha's Brute	瑞斯拉萨的拥护者
Ryslatha's Devoted	瑞斯拉萨的信徒
Ryslatha's Nest	瑞斯拉萨的巢穴
Ryslatha, the Puppet Mistress	食腐虫后
Sacred Wisp	圣洁鬼灵
Sacrificial Demon	祭仪之魔
Saintly Evangelist	圣徒传道者
Sallazzang	魔蜥
Salt Lurcher	浓盐潜行者
Sanctum Enforcer	圣所执法者
Sanctum Guardian	圣所守护者
Sand Goliath	沙之巨人
Sand Leaper	沙地跳虫
Sand Scorpion	沙蝎
Sand Serpent	沙蟒
Sand Skitterer	沙地沙蛛
Sand Spitter	喷砂爪蟹
Sand Strider	元素烽火
Sand Warrior	沙之战士
Sandstorm	沙风暴
Sandworn Chattel	恶魔奴隶
Sandworn Poacher	恶魔盗猎者
Sandworn Slaves	恶魔奴隶
Sandworn Watchman	恶魔守望者
Sandy Guardian	沙之守卫
Sandy Lookout	沙化骨弓手
Sanguimancer Demon	血咒恶魔
Sanguine Serpent	血色巨蟒
Sanguine Sister	血红修女
Sapling	树苗
Saqawal, First of the Sky	苍空初子 萨奇沃
Saqawine Adder	苍空毒蛇
Saqawine Asp	苍空灵蛇
Saqawine Blood Viper	苍空毒血蛇
Saqawine Chimeral	苍空奇美拉
Saqawine Chimeral Spirit	苍空奇美拉之灵
Saqawine Cobra	苍空眼镜蛇
Saqawine Cobra Spirit	苍空蛇灵
Saqawine Flamescale	苍空火鳞
Saqawine Plumespitter	苍空彩蜥
Saqawine Retch	苍空反刍鸟
Saqawine Retch Flockmate	苍空鸟群
Saqawine Retch Scavenger	苍空恐喙鸟
Saqawine Retch Spirit	苍空反刍鸟之灵
Saqawine Rhex	苍空凶鸟
Saqawine Rhoa	苍空恐喙鸟
Saqawine Rhoa Spirit	苍空恐喙鸟之魂
Saqawine Slitherer	苍空滑行者
Saqawine Stonescale	苍空石蜥
Saqawine Vulture	苍空秃鹰
Saresh, of the Weeping Black	萨瑞斯，漆黑鸣泣
Sarina Titucius	萨琳娜·泰图修斯
Sasan, the Bandit Lord	萨珊，匪首
Savage Crab	野蛮巨蟹
Savvy Mariner	海上智者
Sawblade Horror	锯刃魔
Sawbones	断骨师
Scalding Arachnid	灼热火蛛
Scalding Scorpion	灼热毒蝎
Scale of Esh	艾许之鳞
Scarecrow	稻草人
Scavenging Vulture	净食秃鹰
Scinteel Synthete	菲刃融合体
Scion of Corruption	腐化之初始
Scorched Guard	炽炎枯骨
Scorched Mage	炽炎术者
Scorching Skitterbot	烧灼飞掠者
Scorpion Sentinel	灵蝎哨兵
Scourge of the Wilds	荒野之灾
Scout Tower	斥候之塔
Scrabbling Menace	利爪沙蟹
Scrabbling Spitter	疾行吐沙蟹
Screaming Loneliness	咆哮孤寂
Scree, the Infected	感染者斯克瑞
Screecher	惊悚之灵
Scum Crawler	污泥食腐虫
Scuttler	掠行蟹
Sea Hag	海巫
Seaclaimed Skeleton	溺海骷髅
Seaclaimed Sniper	溺海狙击者
Seafloor Maiden	深海少女
Sebbert, Crescent's Point	新月之纪瑟伯特
Security Conjuror	执法护军
Security Enforcer	执法守卫
Security Ranger	执法护军
Security Specialist	安保专家
Seedling	种籽
Seething Blood	沸腾之血
Seething Brine	活水之灵
Seething Deceiver	沸腾诈欺者
Seismic Tower Mk I	震地之塔 I 型
Seismic Tower Mk II	震地之塔 II 型
Seismic Tower Mk III	震地之塔 III 型
Selenia, the Endless Night	永夜之女赛琳娜
Seleslatha	响尾
Senior Heretech	高级异端技师
Senior Necroscientist	高级死灵学者
Senior Scientist	高级科学家
Sentinel Tower	哨兵之塔
Sentinel of Absolution	赦罪哨卫
Sentinel of Dominance	统御哨兵
Sentinel of Purity	纯净哨兵
Sentinel of Radiance	光辉哨兵
Sentry Shard	哨兵碎片
Serpent Warrior	蠕蛇战士
Serpentine Construct	蛇影创造物
Servant of Haast	哈斯特使徒
Servant of Rukuku	卢库库的仆从
Sevet Tetherein	塞维特·特瑟伦
Sewage Cadaver	污秽死尸
Sewage Crawler	污秽食腐虫
Sewer Drifter	下水道漂流者
Sewer Goliath	下水道巨人
Shackled Hellion	受制地狱犬
Shackled Phantasm	披枷幽影
Shade of a Duelist	决斗者残影
Shade of a Marauder	野蛮人残影
Shade of a Ranger	游侠残影
Shade of a Scion	贵族残影
Shade of a Shadow	暗影残影
Shade of a Templar	圣堂武僧残影
Shade of a Witch	女巫残影
Shadestalker	影踪者
Shadow Ape	邪影魔猿
Shadow Archer	夜影弓箭手
Shadow Berserker	暗影狂徒
Shadow Construct	暗影构造体
Shadow Councillor	幽影议员
Shadow Lurker	阴影潜伏者
Shadow Minion	阴影卑灵
Shadow Priest	暗影祭司
Shadow Scholar	暗影学者
Shadow Stalker	夜影突击者
Shadow of Vengeance	复仇之影
Shadow of the Vaal	瓦尔之影
Shaggy Monstrosity	毒息巨兽
Shakari, Queen of the Sands	沙之女神 沙卡丽
Shaman of the Feast	盛宴萨满
Shamanic Vine	萨满藤蔓
Shambling Cadaver	噬灵腐尸
Shambling Goliath	噬灵巨人
Shaped Callow Thug	丧心恶徒（塑）
Shaped Deadly Tarantula	致命毛蛛（塑）
Shaped Highwayman	高昂剑士（塑）
Shaped Hyrri's Sister	西里的姐妹（塑）
Shaped Kaom's Chosen	卡鲁族勇士（塑）
Shaped Noxious Tarantula	剧毒毛蛛（塑）
Shaped Pitbull Demon	斗牛犬魔（塑）
Shaped Rooster Demon	公鸡恶魔（塑）
Shaped Shadow Stalker	夜影突击者（塑）
Shaped Undying Archivist	不朽管理者（塑）
Shaped Undying Grappler	不朽格斗者（塑）
Shaped Undying Worker	不朽工人（塑）
Shaped Vaal Recluse	瓦尔遗灵（塑）
Sharnath	夏纳什
Shavronne of Umbra	黑影薛朗
Shavronne the Returned	复生者薛朗
Shavronne the Sickening	沉重者薛朗
Shavronne's Admirer	薛朗的崇拜者
Shavronne's Envy	薛朗的嫉妒
Shavronne's Gemling	薛朗石像
Shavronne's Greed	薛朗的贪婪
Shavronne's Legacy	薛朗的遗留
Shavronne's Student	薛朗之徒
Shavronne's Vision	薛朗的远见
Shavronne, Unbound	薛朗, 无束者
Sheaq, Maker of Floods	巨潮之神谢克
Shield Crab	附壳巨蟹
Shivershell	颤壳兽
Shivrul Goatqueen	羊后诗茹
Shock Nova Tower Mk I	闪电之塔 I 型
Shock Nova Tower Mk II	闪电之塔 II 型
Shock Nova Tower Mk III	闪电之塔 III 型
Shock Spitter	疾电吐沙蟹
Shock and Horror	恐惧之雷
Shocked Miscreation	古灵实验者:雷电
Shocking Mistress	雷电夫人
Shocking Skitterbot	电震的飞掠者
Shocking Totem	图腾:震波
Shockwave Totem	图腾:震波
Shore Crab	海滩蟹
Shrapnel Totem	溅射图腾
Shrapnelbearer	利刃之灵
Shredder of Gladiators	魄罗斗剑士
Shrieker	尖啸者
Shrieker Eihal	虚空之吼
Shrieking Witch	尖啸女巫
Shrine Daemon	迷殿恶魔
Sickly Spinner	疫病腐蛛
Silva Fearsting	恐惧之锋席尔瓦
Silver Orb	银芒宝珠
Silver Pool	银芒炮台
Simi, the Nature Touched	自然之声希密
Sin	罪
Sin Archer	罪恶之弓
Sin Lord	恶咒之主
Sin Master	天罪咒师
Sin Purger	罪恶清除者
Singing Siren	冥曲海妖
Sire of the Falling Skies	空降之父
Siren's Spawn	海妖幼体
Sirus Storm	希鲁斯风暴
Sirus, Awakener of Worlds	诸界觉者希鲁斯
Sister Cassia	卡西娅修女
Skeletal Beast	枯骨野兽
Skeleton Engineer	魔侍工程师
Skeleton Spriggan	魔侍守卫
Sketh, Spore Amalgamation	孢囊融合者思格什
Skictis, Frostkeeper	霜卫斯克提斯
Skitterling	跳虫幼蛛
Skulking Dweller	狡猾巨蟹
Skulking Wretch	狡猾卑贱者
Skullbeak	冥喙
Skullslinger	掷颅者
Sky Sentry	天空哨兵
Slashed Miscreation	派蒂的古灵实验者
Slashing Horror	乱刃魔
Slave Catcher	奴仆捕手
Slave Driver	驱刑者
Sleepy Dead	沉睡腐尸
Slimy Bloodsucker	洞窟吸血怪
Slimy Nemesis	洞窟海虫
Slithering Servant	魔鳞
Slitherskin	谜影之兆
Slumbering Titan	昏睡泰坦
Smothering Tower	窒息之塔
Smouldering Embermage	灰烬炎魔
Smouldering Farmer	焚烬之民
Smouldering Infernomage	炼狱魔导士
Snow Cub	雪狼幼崽
Snow Hawk	雪游隼
Snow Rhex	雪凶鸟
Snow Wolf	风雪巨狼
Snowcaller	唤雪者
Soaring Death	翱翔死神
Solar Elemental	太阳元素
Solar Guard	太阳军卫
Solar Scout	太阳斥侯
Solarborn Golem	阳诞魔像
Solaris Champion	日耀斗士
Solaris Elite	日耀精英
Solaris, Eternal Sun	日耀女神
Solarsworn Archmage	阳卫魔导士
Solarsworn Infernomage	阳卫魔导士
Solus, Pack Alpha	独狼首领
Soul of Ambush	突击之魂
Soul of Anarchy	混乱之魂
Soul of Beyond	超越之魂
Soul of Bloodlines	血族之魂
Soul of Breach	裂痕之魂
Soul of Domination	支配之魂
Soul of Essence	精髓之魂
Soul of Invasion	侵略之魂
Soul of Nemesis	复仇之魂
Soul of Onslaught	猛袭之魂
Soul of Perandus	普兰德斯之魂
Soul of Prophecy	预言之魂
Soul of Rampage	暴怒之魂
Soul of Summer	夏季之灵
Soul of Talisman	魔符之魂
Soul of Tempest	风暴之魂
Soul of Torment	苦痛之魂
Soul of Warbands	军团之魂
Soul of Winter	东季之灵
Soulless Mariner	无灵海盗
Soulless Watcher	无灵之眼
Soulmourn	魂悼
Soulseeker	觅魂者
Sparking Bones	雷能枯骨
Sparking Mage	雷能枯灵
Spawn	邪口
Spawn Boss	邪口首领
Spear Dancer	战矛舞者
Spearfisher	鱼叉能手
Spectral Artisan	工匠幽魂
Spectral Bowman	怨灵弓手
Spectral Buccaneer	幽灵海盗
Spectral Captain	幽灵船长
Spectral Corsair	海盗怨灵
Spectral Leader	怨灵兵长
Spectral Legionnaire	战场英雄
Spectral Mage	幽灵法师
Spectral Officer	战场英雄
Spectral Ordnance	幽灵火炮
Spectral Scoundrel	恶棍怨灵
Spectral Soldier	战场英雄
Spectral Swashbuckler	怨灵剑客
Spectral Tactician	怨灵军师
Spectral Tiger Companion	幽虎同伴
Spectral Ursa	幽魂之爪
Spectral Viper	灵体蝰蛇
Spectral Warrior	怨灵战士
Spectral Wolf Companion	幽狼
Spider Crab	蜘蛛蟹
Spider Matriarch	蛛巢主母
Spider Minion	蜘蛛爪牙
Spiderling	幼蛛
Spindle Spider	长足巨蛛
Spine Construct	刺针创造物
Spine Serpent	脊刺巨蛇
Spinecrack	脊裂之影
Spined Goliath	针脊巨兽
Spinesnap	猎脊者
Spinesnatcher	攫脊者
Spinner of False Hope	幻象恐蛛
Spirit Weaver	灵魂编织者
Spirit of Ahuana	阿华纳之魂
Spirit of Aidan	艾丹之灵
Spirit of Akoya	阿寇亚之魂
Spirit of Fortune	运势之魂
Spirit of Ikiaho	伊基阿霍之魂
Spirit of Kahuturoa	卡胡图罗阿之魂
Spirit of Kaom	冈姆之魂
Spirit of Kiloava	基洛瓦之魂
Spirit of Maata	玛塔之魂
Spirit of Nadia	娜迪雅之灵
Spirit of Rakiata	拉其塔之魂
Spirit of Tawhanuku	陶哈努库之魂
Spirit of Utula	尤图拉之魂
Spiritflicker	跃灵者
Spite	怨恨
Spiteful Smuggler	恶毒走私犯
Spitting Parasite	分裂寄生虫
Spitting Serpent	毒涎巨蛇
Splinter Liege	碎骨君主
Sporeplume	孢子之翎
Stag Acolyte	鹿裘盗贼
Stalag Nightmare	梦魇石像
Stalker Sentinel	追猎近卫
Stalker of the Endless Dunes	无边沙丘潜行者
Stalking Geist	尾随之灵
Stalking Pustule	尾随之疮
Starved Plague Rat	饥饿的瘟疫鼠
Starving Rat	饥饿之鼠
Static Eye	静电之眼
Steel-Imbued Gargoyle	钢铁石像
Steelchaw	钢嚼
Steelpoint the Avenger	复仇者钢锋
Stenly, the Rot-Headed	腐烂之颅斯登利
Stinking Undying	恶臭不朽者
Stitched Brute	缝合巨兽
Stitched Reliquarian	缝合守藏者
Stone Gaze Tower	石化之塔
Stone Golem	年迈巨石
Stone of the Currents	泥石流
Stonebeak, Battle Fowl	石喙战禽
Stonefist	石拳
Stoneskin Dancer	石肤舞者
Stoneskin Elite	石肤精英
Stoneskin Flayer	石肤剥皮者
Stoneskin Warrior	石肤战士
Storm Call Trap	风暴呼唤陷阱
Storm Claimant	风暴告发者
Storm Conduit	风暴导体
Storm Elemental	风暴元素
Storm Eye	暴风之眼
Storm Guard	风暴守卫
Storm Idol	暴风魔偶
Storm Salvager	风暴拾荒者
Storm Scuttler	风暴献祭者
Stormcell	风暴图腾
Stormcharged Cogwork	风暴神机
Storming Supplicant	风暴祭者
Stormstruck Golem	暴风魔像
Strabismal Sentry	乱眼守卫
Strange Frog	畸异之蛙
Strange Rabbit	奇异野兔
Strangely Familiar Entity	似曾相识的存在
Stranglecharm	噬魂之音
Stranglecrawl	无尽之魂
Stranglecreep	邪语
Strangledrift	扼灵之眼
Strider of the Pit	深坑漫步者
Student of Brutality	野蛮都徒
Student of Pain	痛苦都徒
Student of Torture	酷刑都徒
Stygian Ape	冥渡狂猿
Stygian Heart	深渊之心
Stygian Revenant	幽灵亡魂
Stygian Silverback	冥界银背兽
Stygian Spire	深渊之尖
Sulphuric Scorpion	硫磺蝎
Sulphuric Strider	硫磺疾行者
Sulphurspawn	王卫精英
Summoned Arbalist	召唤的劲弩
Summoned Cobra	被召唤的眼镜蛇
Summoned Phantasm	异界凶灵
Summoned Rhoa	被召唤的恐喙鸟
Summoned Scout	召唤的斥候
Summoned Sentinel	召唤的哨兵
Summoned Skeleton	异灵魔侍
Summoned Skeleton Archer	异灵魔侍弓箭手
Summoned Skeleton Caster	异灵魔侍术者
Summoned Skeleton Colossus	巨型异灵魔侍
Summoned Skeleton Deathmage	异灵魔侍亡灵术者
Summoned Skeleton General	异灵魔侍将军
Summoned Skeleton Sniper	异灵魔侍狙击者
Summoned Skeleton Soldier	异灵魔侍兵
Summoned Soldier	召唤的士兵
Summoned Ursa	召唤之爪
Summoning Tower Mk I	召唤之塔 I 型
Summoning Tower Mk II	召唤之塔 II 型
Summoning Tower Mk III	召唤之塔 III 型
Sumter the Twisted	桑特
Sun Bleached Fallen	阳洁堕灵
Sun Bleached Vanguard	阳洁先锋
Suncaller Asha	唤阳者阿莎
Sunset Sage	日落贤者
Surgefiend	浪涌邪魔
Surgefiend Alpha	浪涌邪魔首领
Surging Adder	汹涌狂蛇
Susara, Siren of Pondium	海妖墩座苏萨拉
Sutured Aberration	缠丝腐尸
Swarming Rat	蜂拥之鼠
Swarthy Mollusc	黑溜溜的章鱼哥
Syndicate Agent	辛迪加干员
Syndicate Assassin	辛迪加刺客
Syndicate Banner	辛迪加旗帜
Syndicate Beheader	辛迪加刽子手
Syndicate Conduit	辛迪加科研人员
Syndicate Enforcer	辛迪加执法者
Syndicate Evidence	辛迪加的证据
Syndicate Fabricator	辛迪加装配员
Syndicate Marksman	辛迪加射手
Syndicate Muscle	辛迪加打手
Syndicate Operative	辛迪加侦探
Syndicate Silencer	辛迪加沉默者
Syndicate Vessel	辛迪加盾卫
Synthete Masterpiece	融合体大师
Synthete Nightmare	融合体梦魇
TEST	测试
TESTORATOR	特斯托雷特
THIS IS A BUG	测试虫
Tacati, Architect of Toxins	塔卡提，剧毒建筑师
Tahi	塔依
Tahsin's Suffering	塔辛的磨难
Tahsin, Warmaker	起乱者塔辛
Tailsinger	死刃之曲
Tainted Water	腐化恶水
Takatax Brittlethorn	脆荆塔克塔克斯
Talin, Faithbreaker	弃信者塔林
Talisman Daemon	魔符恶魔
Talon Archer	利爪射手
Talon Demon	利爪恶魔
Tamipin	沙卡丽之爪
Tamulus	沙卡丽之尾
Tangled Remains	混乱巨骷
Targa, Beast Poacher	狩猎者塔戈
Target Dummy	假人
Tasing Miscreation	古灵实验者：激电
Tattooed Tuatara	文身巨蜥
Taunting Contraption	嘲讽装置
Tawhanuku	陶哈努库
Tawhoa Shaman	塔赫亚萨满
Telvar, the Inebriated	酒醉者特尔瓦
Tempest Daemon	风暴恶魔
Templar Chest	圣堂宝箱
Templar Conscript	圣堂征召兵
Templar Marksman	圣堂射手
Templar Recruit	圣堂新兵
Templar Suppressor	圣堂压迫者
Templar Tactician	圣堂战术家
Templar War Hoard	圣堂武僧战争秘术箱
Templar War Maiden	圣堂战斗贞女
Temple Adjudicator	圣堂裁决者
Temple Guard	神寺守卫
Temple Guardian	神寺卫士
Temple Justicar	乌旗审判者
Temple Scholar	人间兵器
Temple Ward	神寺守护
Temporal Bladesoul	时空刃魂
Temporal Tower	时间之塔
Temporal Warlock	时空术士
Tentacle	触手
Tentacle Fiend	恶魔触手
Tentacle Miscreation	古灵实验者:扫荡者
Tercel Rhoa	雄健恐喙
Terese Napora	特莉丝·那波拉
Terror of the Infinite Drifts	漂泊畏灵
Test Subject	测试目标
Test Trap	测试陷阱
Testling	测试虫
Thane Jorgin	萨恩·尤尔金
Thaumaturgy Officer	奇术长官
The All-seeing Eye	全知之眼
The Alpha Beast	巨灵野兽
The Animal Pack	兽群
The Apex Assembly	巅峰魔机
The Arbiter of Knowledge	知识之力
The Basilisk	蛇怪
The Biting Bíle	刺痛之怒
The Bitter Bíle	苦涩之怒
The Black Knight	黑骑士
The Black Mórrigan	黑羽之莫丽根
The Black Star	漆黑之星
The Blacksmith	恶灵铁匠
The Bleak Bíle	荒芜之怒
The Bolt Juggler	不朽之雷鸣
The Bone Queen	骸骨皇后
The Bone Sculptor	雕骨师
The Book Burner	焚书者
The Brittle Emperor	枯骨皇帝
The Broken Prince	破道王子
The Brute	残酷之灵
The Burning Man	燃烧者
The Burning Menace	暴炎兽
The Cadaver Bull	狩心之喙
The Callous Mask	冷酷之面
The Capricious Mask	无信之面
The Cardinal of Fear	恐惧枢机
The Cleansing Light	洁净之光
The Conqueror Wurm	烈战之灵
The Constrictor	裂界守卫：绞杀
The Cursed King	诅咒之王
The Deceitful God	欺诈之神
The Depraved Trinity	不洁三巨头
The Destroyer's Heart	毁灭者之心
The Dishonoured Queen	卡鲁长者
The Dreadstone	恐惧之石
The Drunken Corsair	醉酒的海贼
The Duchess	海潮之音
The Dweller of the Deep	深渊巨蟹
The Eater of Worlds	灭界者
The Elder	裂界者
The Encephalophage	噬脑虫
The Enslaver	裂界守卫：奴役
The Eradicator	裂界守卫：寂灭
The Eroding One	腐化之体
The Fallen Queen	堕影女王
The Faun	农牧之神
The Firestarter	无尽之炎
The First Rhoa	原型恐喙鸟
The Forgotten Daughter	被遗忘的女儿
The Forgotten Soldier	被遗忘的士兵
The Furious Mask	愤怒之面
The Goddess	女神
The Goddess of Purity	净域之女
The Gorgon	葛尔贡
The Grand Antiquarian	大学者
The Greasy Duck	油腻鸭
The Great White Beast	白色巨兽
The Great White Bones	白色巨兽的骸骨
The Grey Plague	灰色瘟疫
The Hallowed Husk	超灵之体
The High Templar	神主之灵
The Hollow Lady	弃魂之女
The Hundred Foot Shadow	影百足
The Idol Beyond	绝域之偶
The Incarnation of Agony	苦痛化身
The Infernal King	狱炎之王
The Infernal Seal	狱火灵记
The Infinite Hunger	无限饥渴
The King in the Mists	迷雾之王
The Lord's Heart	君王之心
The Matriarch	火神母祖
The Maven	贤主
The Mother of Pus	脓液之母
The Neglected Flame	寂灭之焰
The Primal One	巨猿原祖
The Purifier	裂界守卫：净世
The Raging Mask	怒炎魔徽
The Reaver	戮灵
The Restless Shade	不息之影
The Revenant	暴炎火灵
The Revered Advisor	受人崇敬的顾问
The Risen Matriarch	升起的母祖
The Rotten Matriarch	腐朽的母祖
The Sanguine Siren	玫红女妖
The Sanguine Wave	腐血之息
The Searing Exarch	焚界者
The Shaper	塑界者
The Shipyard Terror	虚影亡魂
The Spiritless	夺灵之主
The Steel Soul	钢铁之魂
The Stockkeeper	不朽仓管
The Sunburst Queen	日炎虫后
The Teetering Mask	猜疑之面
The Trialmaster	试炼使者
The Triskelion Flame	三耀之火
The Unbreakable	牢不可破装置
The Uncreated	未完成体
The Unshaped	非完美体
The Vaal Omnitect	瓦尔妖塔
The Vindicated Queen	辩罪女王
The Voltaic Seal	雷霆灵记
The Vulture Queen	秃鹰女王
The Walking Waste	残灵
The Weaver	巨蛛之母
The White Death	白色死兆
The Wicked One	恶雷
The Winged Death	带翼死神
The Winter Orb	寒冬宝珠
Thena Moga	缇耶娜
Thena Moga, the Crimson Storm	玫红风暴缇耶娜
Therion, Beast of the Caverns	洞穴之兽塞里昂
They of Tul	托沃的它
Thicket Hulk	丛林巨兽
Thistleback Goliath	厚背巨兽
Thistlesage	蒺藜兽
Thom Imperial	雷霆卫士
Thorn	棘刺之影
Thornrunner	针鳞
Thrall of Lunaris	月影奴隶
Thraxia	瑟拉西亚
Thresher	撕裂人
Threshold of Anger	绝望时空之门
Threshold of Hatred	诈欺时空之门
Threshold of Wrath	毁灭时空之门
Thunder Archmage	雷电骨法
Thunder Bishop	雷电教士
Thunder Champion	雷电战骸
Thunder Guardian	雷鸣守护者
Thunder Harbinger	雷电先锋
Thunder Keeper	雷电守护者
Thunder Preacher	雷电吟唱者
Thunder Priest	雷电骨牧
Thunder Rattler	雷电响尾蛇
Thunder Relicguard	雷电卫者
Thunder Thrall	魔侍射手
Thunder Whisperer	雷霆灵法
Thunderbird	雷鸟
Thundering Locustcaller	暴风蝗虫
Thunderskull	雷鸣之骸
Thundrous Claimant	雷霆告发者
Tibbs	特卜斯
Ticaba, Architect of the Arena	提卡巴，角斗场建筑师
Tidal Wave	潮汐之力
Tide Strider	潮汐之灵
Tidecaller	唤潮者
Timeless Horror	永恒恐惧物
Timeless Hunter	永恒骨弓
Timeless Wanderer	永恒典狱长
Tinevin Highdove	缇娜雯
Tireless Sentry	不倦哨兵
Titan Totem	泰坦图腾
Titan of the Grove	丛林巨石
Titanic Shell	泰坦神龟
Toad	巨蟾
Tolman	托尔曼
Tolman, the Exhumer	觉醒者托尔曼
Tome of Thunder	雷霆之碑
Topotante, Architect of Storms	托钵塔特，风暴建筑师
Tora	托拉
Torchoak Grove	火柳
Tore, Towering Ancient	巨古托尔
Torment Daemon	苦痛恶魔
Tormented Alchemist	苦痛炼金术士
Tormented Arsonist	苦痛焚烧者
Tormented Aurora Cultist	苦痛暮光信徒
Tormented Betrayer	苦痛叛徒
Tormented Blasphemer	苦痛亵渎者
Tormented Bootlegger	苦痛山寨者
Tormented Buccaneer	苦痛海盗
Tormented Cannibal	苦痛食人魔
Tormented Charlatan	苦痛诈欺者
Tormented Cutthroat	苦痛割战者
Tormented Deserter	苦痛逃兵
Tormented Embezzler	苦痛盗用者
Tormented Forger	苦痛伪造者
Tormented Graverobber	苦痛盗墓者
Tormented Heretic	苦痛异教徒
Tormented Illegal Fisherman	苦痛不法渔者
Tormented Martyr	苦痛烈士
Tormented Miner	苦痛矿工
Tormented Mutilator	苦痛肢解者
Tormented Necromancer	苦痛亡灵
Tormented Rogue	苦痛盗贼
Tormented Seditionist	苦痛煽动者
Tormented Smuggler	苦痛走私犯
Tormented Spy	苦痛间谍
Tormented Storm Cultist	苦痛风暴信徒
Tormented Temptress	黑暗女巫
Tormented Thief	苦痛窃贼
Tormented Thug	苦痛狂徒
Tormented Vaal Cultist	苦痛瓦尔信徒
Tormented Warlord	苦痛督军
Tormentor	酷吏
Tornado	龙卷旋风
Torr Olgosso	托尔
Torrent of Fear	恐惧奔流
Toru	托鲁
Toryal, of the Afarud	托里尔，阿法鲁德一族
Totem	图腾
Tower Foundation	防御塔地基
Towering Aberration	巨塔尸王
Towering Figment	巨型创造物
Toxic Crawler	剧毒食腐虫
Traitor of the Order	教团叛徒
Traitorous Incinerator	背信焚化者
Traitorous Totem	背信图腾
Trap Daemon	陷阱之魔
Trawler	拖网渔夫
Treacherous Deserter	背叛逃兵
Treant	树精
Treant Dryad	树精妖灵
Treant Hookhorror	树精钩刃魔
Treant Splitbeast	树精分裂兽
Treant Spriggan	树精林鬼
Treant Tendrilmaster	树精缠藤大师
Tremorbones	颤骨者
Trial Ape	试炼之猿
Trial Champion	试炼勇士
Trial Chieftain	试炼酋长
Trial Embercaller	试炼余烬卫
Trial Flamechaser	试炼逐火卫
Trial Galecaller	试炼飓风卫
Trial Grunt	试炼喽啰
Trial Guard	试炼守卫
Trial Horror	试炼惊惧
Trial Invoker	试炼祈并卫
Trial Lurker	试炼猎头卫
Trial Machinist	试炼机关使
Trial Scalper	试炼猎头卫
Trial Sparkcaller	试炼唤雷卫
Trial Stormchaser	试炼风暴卫
Trial Titan	试炼巨灵卫
Trial Windchaser	试炼逐风卫
Tribal Queen	部族女王
Triggerbot	触发机器人
Trinian, Intellectus Prime	图书馆长特里尼安
Trio Daemon	恶魔三重奏
Triskeriaki	特里斯克里雅奇
Troll Shaman	食人魔萨满
Truth Extractor	真相抽取者
Tsoagoth, The Brine King	惊海之王索亚格斯
Tuatara	巨蜥
Tujen	图金
Tukohama's Frenzy	图克哈玛之暴
Tukohama's Loyal	图克哈玛的鹰犬
Tukohama's Protection	图克哈玛之守
Tukohama's Rage	图克哈玛之怒
Tukohama's Scout	西里的姐妹
Tukohama's Servant	图克哈玛之侍
Tukohama's Suffering	图克哈玛之苦
Tukohama's Vanguard	拉维安加的侍祭（图腾）
Tukohama's Warrior	卡鲁族勇士
Tukohama, Karui God of War	战争之父图克哈玛
Tul, Creeping Avalanche	崩雪‧托沃
Tullina	图林娜
Tumbling Corruption	翻滚腐化
Tumbling Opulence	翻滚丰裕
Tumbling Wealth	翻滚财富
Tunnel Asp	坑道蟒
Tunneler	隧道工人
Tunnelfiend	地下邪兽
Tunnelling Asp	地洞幼蛇
Tunnelling Cobra	地洞眼镜蛇
Tunnelling Viper	地洞蝰蛇
Tunneltrap	炽魂
Tunnelworm	钩虫
Turmoil	焦虑
Turong	梼杌
Turret	炮台
Twisted Chimeral	扭曲的龙蜥
Twisted Effigy	雕像法师
Twisted Firestarter	古怪焚烧者
Twisted Justicar	灾变审判者
Twisted Recollection	扭曲回忆
Twisted Synthete	扭曲的融合体
Typhoon	灵岚
Tyrannursus Maximus	巨兽霸主
Tyranny Archon	执法者
Tyrant	暴君
Tzamoto, Architect of Torments	提扎墨脱，恐惧建筑师
Tzteosh, Hungering Flame	饥渴狂焰提耶须
Uhtred's Disciple	乌崔德使徒
Uhtred, Covetous Traitor	贪婪叛徒乌崔德
Ulaman, Sovereign of the Well	弱言领主乌拉曼
Ultima Thule	奥提玛
Ululat, Maggot-Bearer	狂想者乌鲁拉特
Ulysses Morvant	莫文特
Unbound Arachnid	自由蜘蛛
Unbound Beast	自由之兽
Unbound Chimeral	自由奇美菈
Unbound Cobra	自由眼镜蛇
Unbound Gazer	自由凝视者
Unbound Hellion	自由氦核
Unbound Maelström	无尽涡灵
Unbound Primate	自由狂猿
Unbound Primate Chieftain	自由狂猿酋长
Unbound Razormaw	自由瑞泽摩
Unbound Retch	自由之呕
Unbound Rhoa	自由恐喙鸟
Unbound Ursa	自由之爪
Undead Engineer	不死工程师
Undead Guardian	不死守卫
Undead Vaal Archer	亡灵瓦尔弓手
Undead Vaal Bladedancer	亡灵瓦尔剑舞者
Undead Vaal Commander	亡灵瓦尔指挥官
Undead Vaal Guard	亡灵瓦尔军卫
Undying Acolyte	不朽侍僧
Undying Alchemist	不朽之毒
Undying Archivist	不朽管理者
Undying Archmage	不朽魔导士
Undying Aristocrat	不朽贵族
Undying Champion	不朽斗士
Undying Cultist	不朽侍者
Undying Degenerate	不朽堕落者
Undying Dreg	不朽贱民
Undying Engineer	不朽斗士
Undying Evangelist	不朽福音
Undying Grappler	不朽格斗者
Undying Impaler	不朽暗影
Undying Incinerator	不朽之炎
Undying Inductor	不朽授职者
Undying Initiate	不朽学徒
Undying Labourer	不朽劳工
Undying Operator	不朽操作者
Undying Outcast	不朽放逐者
Undying Patrician	不朽贵族
Undying Ravager	不朽破坏者
Undying Shade	不朽之影
Undying Shredder	不朽撕裂者
Undying Socialite	不死贵族
Undying Student	不朽学徒
Undying Subject	回复石像
Undying Untouchable	不朽戒士
Undying Worker	不朽工人
Undying Wretch	不朽卑贱者
Unearthed Berserker	掘出的狂战士
Unearthed Crawler	掘出的爬行者
Unearthed Icebearer	掘出的冰巫
Unearthed Rampager	掘出的莽夫
Unearthed Runecaster	掘出的宝石匠
Unearthed Skeletal Archer	掘出的骨弓手
Unearthed Skeletal Swordsman	掘出的骨剑士
Unearthed Skeletal Warrior	掘出的骨武士
Unearthed Soldier	掘出的士兵
Unearthed Urchin	掘出的顽童
Unearthed Zombie	掘出的灵柩
Unearthly Horror	异界幽惧
Unearthly Skeleton	异界之骨
Unending Fire	不灭烈焰
Unending Frost	不灭寒冰
Unending Lethargy	裂口魔像
Unending Storm	不灭风暴
Ungulath	羊人王恩格拉斯
Unholy Aberration	不洁毒尸
Unholy Relic	不洁圣物
Unholy Sentinel	邪恶哨兵
Unravelling Horror	崩骨
Unresting Bleeder	嗜血无宁枯骨
Unresting Bones	无宁枯骨
Unstable Aberration	爆裂腐尸
Unstable Clot	不稳定的血块
Unstable Devourer	不稳定吞噬者
Unstable Drowned	爆裂浮灵
Unstable Larva	邪口之炎
Unstable Risen	不稳定的复生者
Unstable Tentacle Fiend	不稳定的恶魔触手
Unstable Weta	不稳定的沙螽
Unthinking	无思者
Unwilling Thrall	强迫的奴仆
Uromoti, Architect of Expansion	武罗摩提，扩充建筑师
Uruk Baleh	厄罗克巴拉
Utula	尤图拉
Utula, Stone and Steel	坚若磐石尤图拉
Uul-Netol's Pet	乌尔尼多之宠
Uul-Netol's Trophy	乌尔尼多之珍藏
Uul-Netol, Unburdened Flesh	截载者‧乌尔尼多
Uzar, the Second Experiment	二号实验品乌扎尔
Vaal Advocate	瓦尔拥护者
Vaal Arsonist	瓦尔之炎
Vaal Automaton	瓦尔神兵
Vaal Bloodletter	瓦尔放血者
Vaal Bone Warden	瓦尔灵骸守卫
Vaal Chest	瓦尔宝箱
Vaal Construct	瓦尔创造物
Vaal Fallen	瓦尔堕灵
Vaal Fanatic	瓦尔虔信者
Vaal Flame Guardian	瓦尔火炎守护者
Vaal Flesh Merchant	瓦尔血肉商人
Vaal Frost Guardian	瓦尔冰霜守护者
Vaal Frostguard	瓦尔冰霜之卫
Vaal Gargantuan	瓦尔巨人
Vaal Manifestation	瓦尔复生体
Vaal Memory	瓦尔记忆
Vaal Oversoul	瓦尔超灵
Vaal Recluse	瓦尔遗灵
Vaal Saucer Turret	瓦尔碟型炮塔
Vaal Serpent	瓦尔巨蛇
Vaal Skinner	瓦尔剥皮者
Vaal Slayer	瓦尔穿魂之弦
Vaal Soul	瓦尔之灵
Vaal Thunderguard	瓦尔雷电之卫
Vaal Totem	瓦尔图腾
Vaal Unknowable	瓦尔迷惘之灵
Vaal Unspeakable	瓦尔秘语之灵
Vaal Unthinkable	瓦尔禁思之灵
Vaal War Hoard	瓦尔战争秘术箱
Vaal Wardog	瓦尔战犬
Vaal Zealot	瓦尔狂热者
Vaal-Infused Totem	瓦尔灌注图腾
Vagan	瓦甘
Vagan's Companion	瓦甘的盟友
Vakali Totem	瓦卡里图腾
Vanguard Archer	先锋弓箭手
Vanguard Footsoldier	先锋步兵
Vanth Agiel	逢斯·阿吉尔
Varakath, the Waxen	蜡像瓦拉卡斯
Varhesh, Shimmering Aberration	微光巨侍法赫西
Vassal of Inti	印提之奴
Vault Custodian	宝库看护者
Vault Guardian	宝库守护者
Vault Hunter	宝库猎者
Vault Protector	宝库守护者
Vaulting Croaker	跃影宝石蛙
Velka, the Tide Witch	维尔卡，潮汐女巫
Venarius	维纳留斯
Vendigo	温迪戈
Vengeful Blood	复仇之血
Vengeful Soul	复仇之魂
Venmur the Bloodgrin	血齿温姆
Venomous Spawn	剧毒海虫
Ventarus	泛塔鲁斯
Veritania, The Redeemer	救赎者维利塔妮娅
Vessel of the Vaal	瓦尔圣器
Vessider, The Unrivaled	蛮人凡瑟德
Vexillum Immortalis	不朽战旗
Vexing Archer	咒灵射手
Vibrant Chimeral	巨震龙蜥
Vibrant Gargoyle	醒目石像鬼
Vic Vox	维克·沃克斯
Vicious Hound	狠毒猎犬
Vicious Memory	狠毒回忆
Vicious Parasite	黏滞寄生虫
Vicious Serpent	恶毒巨蛇
Vicious Vine	恶毒蔓藤
Vickas Giantbone	巨骨维卡司
Vilenta	薇伦塔
Vilislatha	威利斯拉萨
Vinderi	温德利
Vine Hammer	蔓藤之锤
Vinny Vox	文森·沃克斯
Violator	违法者
Viper Napuatzi	蝰蛇娜帕齐
Virulent Spider	致命巨蛛
Visceris	瓦瑟瑞斯
Vision of Justice	正义之视
Vivid Abberarach	活性纺纱
Vivid Arachnid	活性利蛛
Vivid Devourer	活性吞噬
Vivid Leech	活性水蛭
Vivid Nestback	活性巢背
Vivid Parasite	活性寄生
Vivid Razorleg	活性刃肢
Vivid Sapsucker	活性浆虫
Vivid Scorpion	活性蝎子
Vivid Striketail	活性利尾
Vivid Thornweaver	活性荆蛛
Vivid Vulture	活性秃鹰
Vivid Watcher	活性哨兵
Vivid Weta	活性巨虫
Vivid Whipleg	活性鞭肢
Void Anomaly	虚空之异
Void Construct	虚空造物
Void Flayer	虚空剥皮者
Void Jaguar	虚空迅捷豹
Void Remnant	虚空余罪
Void Skulker	虚空潜伏者
Void Spawn	虚空造物
Void Sphere	虚空灵球
Voidbearer	虚影炎兽
Voidscream	虚空之吼
Volatile	无常
Volatile Anomaly	异动奇点
Volatile Awakened	觉醒之物
Volatile Core	熔岩核心
Volatile Fire	动荡之火
Volatile Ice	冰息
Volatile Orchard	无常果实
Volatile Phantasm	动荡幽魂
Volatile Poison	动荡之毒
Volatile Skeleton	爆炸白骨
Volatile Tome	不稳定之书
Volcanic Golem	火山魔像
Volcanus	无尽之炎
Volkuur's Flameguard	福克烈焰卫士
Volkuur's Frostguard	福克的冰霜卫士
Volkuur's Stormguard	福克风暴卫士
Volkuur, the Unbreathing Queen	无息女皇福库尔
Voll's Fallen	福尔堕灵
Voll's Vanguard	福尔的先锋
Voll, Emperor of Purity	帝王福尔
Voltaic Attendant	电涌侍从
Voodoo Pole	巫毒柱
Vorana Volatile	无常沃拉娜
Vorana, Last to Fall	坚持到底的沃拉娜
Vorici	瓦里西
Vortex	灵旋
Vruun, Marshal of Xesht	弗伦，薛斯的元帅
Wailing Widow	报丧女妖
Walking Forge	移动熔炉
Wall	墙壁
Wandering Eye	乱眼
War Fowl	战斗巨禽
War Hound	战争猎犬
War Rakango	战争拉康苟
Warcaller	战争司号
Warlord	督军
Warmonger	好战之灵
Warped Reflection	曲空反射
Warped Regurgitator	奥瑞亚的魔卫
Warping Totem	图腾:空间
Wart Arach	多瘤魔蛛
Wasp	黄蜂
Waste Lurcher	废水混种
Wasteland Guardian	废土守卫者
Wasteland Outrider	废土骑手
Wasteland Scout	废土斥候
Weathered Watchman	风化的守望者
Webbed Spider	织网巨蛛
Well Creeper	健硕爬行兽
Wellwing	魔翼
Wellwing Matriarch	魔翼女酋
Weta Hatchling	巨虫幼崽
Wha	画
Whipleg Arachnid	鞭足异蛛
Whipping Miscreation	古灵实验者:长鞭
Whisperer's Attendant	暗影女王侍从
Whispering Spiral	低语魔暴
Whispering Tome	轻语之卷
Whispering Totem	细语图腾
Wicker Man	诡异行者
Wide-eyed Assemblage	乱眼聚合物
Widow's Hatchling	带翅寡妇
Widow's Skitterer	迷你寡妇
Wild Ape	荒野猿猴
Wild Brambleback	荒野荆背
Wild Bristle Matron	荒野母兽
Wild Bristlebeast	荒野鬃兽
Wild Chieftain	荒野头领
Wild Chimeral	野生龙蜥
Wild Hatchling	荒野雏鸟
Wild Hellion	荒野幼狼
Wild Hellion Alpha	荒野头狼
Wild Homunculus	荒野幼猴
Wild Infestation Queen	荒野疫后
Wild Rhex	野性凶鸟
Wild Snap Hound	荒野灵犬
Wild Spikeback	荒野钉背
Wild Thornmaw	荒野荆喉
Wild Thornwolf	荒野荆狼
Wild Ursaling	荒野幼熊
Wildwood Abomination	荒林憎恶
Wildwood Wasp	荒林狂蜂
Wildwood Werewolf	荒林狼人
Wildwood Wolf	荒林凶狼
Wilorin Demontamer	恶魔驯服者维洛零
Window Shard	疾风残骨
Winged Synthete	展翼的融合体
Winged Viper	羽翼蝰蛇
Winterfang	霜牙
Wiraq, the Impaler	暗影维拉库
Wiraqucha, Ancient Guardian	远古守卫者维拉库查
Witch of the Cauldron	冥缶之巫
Wither Daemon	凋谢恶魔
Withered Husk	旱皮腐尸
Woad, Mockery of Man	模仿之人沃德
Wolf	狼
Wolf of the First Ones	先祖狼神
Wolfpack Guard	狼群守卫
Wolfpack Ranger	狼群游侠
Wonderwalker	奇迹修士
Woods Ursa	丛林之爪
World Shatterer	世界击碎者
Worshipper of Bameth	巴曼斯信徒
Wraith	凶灵
Wrapped Nobleman	贵族遗体
Wretched Defiler	扭曲渎神者
Wrigglechaw	残酷尖牙
Wriggling Horror	蠕行恐兽
Wriggling Toad	蠕动蟾蜍
Writhing Worm	蠕虫
Wrought Crawler	精良爬行者
Wrought Decapitator	锻造斩首者
Wrought Flamecore	锻生烈焰之核
Wrought Reaver	锻造锐锋者
Wrought Stormcore	锻生风暴之核
Wrought Strider	锻生缓行使者
Wrought Voidcore	锻生虚空之核
Wrought Wintercore	锻生寒冬之核
Xandro Blooddrinker	饮血者山卓
Xenathar, Templar Reaper	圣堂死神泽纳塔尔
Xesht-Ula, the Open Hand	开放之手薛乌勒
Xian Song	宋仙
Xipocado, Royal Architect	皇家建筑师夏波卡多
Xixic, High Necromancer	首席操灵者希西克
Xopec, Architect of Power	肖佩克，能量建筑师
Xoph's Favoured	索伏的青睐
Xoph's Loyal	索伏的忠诚
Xoph, Dark Embers	黑暗余烬‧索伏
Xuatl, Cutting Wind	棕背博尔特
Y'ara'az	伊亚拉兹
Yeena, Aspect of the Fox	狐面伊娜
Yorishi, Aurora-sage	暮光信徒悠利希
Young Needle Arach	幼年针腿魔蛛
Young Saqawine Rhex	稚嫩的苍空凶鸟
Young Saqawine Vulture	稚嫩的苍空秃鹰
Yriel, the Feral Lord	野兽之王伊瑞
Ystral, Winter Stalker	冬日潜行者伊斯特瑞
Yugul, Reflection of Terror	恐惧之源 尤格尔
Zacharie Desmarais	迪斯马雷斯
Zalatl, Architect of Thaumaturgy	扎拉迪，奇术建筑师
Zana, Master Cartographer	制图大师札娜
Zantipi, Architect of Concealment	赞提佩，洪流建筑师
Zealot of Tzteosh	提耶须狂徒
Zilquapa, Architect of the Breach	齐尔夸帕，裂隙建筑师
Zombie Rhoa	腐败恐喙
Zorath, Vile Assembled	佐拉斯，恶孽合体
Zorioc, the Storm	暴风之兆佐里欧克
placeholder boss	路霸
";

    const string Gems = @"
Absolution	赦罪
Added Chaos Damage Support	附加混沌伤害（辅）
Added Cold Damage Support	附加冰霜伤害（辅）
Added Fire Damage Support	附加火焰伤害（辅）
Added Lightning Damage Support	附加闪电伤害（辅）
Additional Accuracy Support	额外命中（辅）
Advanced Traps Support	陷阱冷却（辅）
Alchemist's Mark	炼金师印记
Ambush	伏击
Ancestral Blademaster	先祖大剑师
Ancestral Call Support	先祖召唤（辅）
Ancestral Cry	先祖战吼
Ancestral Protector	先祖卫士
Ancestral Warchief	先祖战士长
Anger	愤怒
Animate Guardian	幻化守卫
Animate Weapon	幻化武器
Annihilation Support	抹灭（辅）
Arc	电弧
Arcane Cloak	奥术斗篷
Arcane Surge Support	秘术增强（辅）
Arcanist Brand	奥法烙印
Archmage Support	大法师（辅）
Arctic Armour	极地装甲
Armageddon Brand	末日烙印
Arrogance Support	赤嚣（辅）
Arrow Nova Support	箭矢新星（辅）
Artillery Ballista	火力弩炮
Assassin's Mark	刺客印记
Autoexertion	自动增助
Automation	自动化
Awakened Added Chaos Damage Support	附加混沌伤害（强辅）
Awakened Added Cold Damage Support	附加冰霜伤害（强辅）
Awakened Added Fire Damage Support	附加火焰伤害（强辅）
Awakened Added Lightning Damage Support	附加闪电伤害（强辅）
Awakened Ancestral Call Support	先祖召唤（强辅）
Awakened Arrow Nova Support	箭矢新星（强辅）
Awakened Blasphemy Support	渎神（强辅）
Awakened Brutality Support	残暴（强辅）
Awakened Burning Damage Support	增加燃烧伤害（强辅）
Awakened Cast On Critical Strike Support	暴击时施放（强辅）
Awakened Cast While Channelling Support	吟唱时施放（强辅）
Awakened Chain Support	连锁（强辅）
Awakened Cold Penetration Support	冰霜穿透（强辅）
Awakened Controlled Destruction Support	精准破坏（强辅）
Awakened Deadly Ailments Support	致命异常状态（强辅）
Awakened Elemental Damage with Attacks Support	武器元素伤害（强辅）
Awakened Elemental Focus Support	元素集中（强辅）
Awakened Empower Support	赋予（强辅）
Awakened Enhance Support	增幅（强辅）
Awakened Enlighten Support	启蒙（强辅）
Awakened Fire Penetration Support	火焰穿透（强辅）
Awakened Fork Support	分裂（强辅）
Awakened Generosity Support	和善（强辅）
Awakened Greater Multiple Projectiles Support	高阶多重投射（强辅）
Awakened Hextouch Support	蛊咒（强辅）
Awakened Increased Area of Effect Support	增大范围（强辅）
Awakened Lightning Penetration Support	闪电穿透（强辅）
Awakened Melee Physical Damage Support	近战物理伤害（强辅）
Awakened Melee Splash Support	近战伤害扩散（强辅）
Awakened Minion Damage Support	召唤生物伤害（强辅）
Awakened Multistrike Support	多重打击（强辅）
Awakened Spell Cascade Support	多重范围施法（强辅）
Awakened Spell Echo Support	施法回响（强辅）
Awakened Swift Affliction Support	极速腐化（强辅）
Awakened Unbound Ailments Support	异常爆发（强辅）
Awakened Unleash Support	释出（强辅）
Awakened Vicious Projectiles Support	邪恶投掷（强辅）
Awakened Void Manipulation Support	虚空操纵（强辅）
Backstab	背刺
Ball Lightning	天雷之珠
Ballista Totem Support	弩炮图腾（辅）
Bane	混沌之毒
Barrage	弹幕
Barrage Support	弹幕（辅）
Battlemage's Cry	魔武战号
Bear Trap	捕熊陷阱
Behead Support	斩首（辅）
Berserk	盛怒
Blade Blast	乱剑穿心
Blade Flurry	刀刃乱舞
Blade Trap	剑刃陷阱
Blade Vortex	飞刃风暴
Bladefall	虚空刀雨
Bladestorm	剑刃风暴
Blasphemy Support	诅咒光环（辅）
Blast Rain	爆裂箭雨
Blastchain Mine Support	链爆地雷（辅）
Blazing Salvo	怒炎穿心
Blessed Call Support	祝福呼唤（辅）
Blight	枯萎
Blind Support	致盲（辅）
Blinding Aura	盲目光环
Blink Arrow	闪现射击
Block Chance Reduction Support	减少格挡几率（辅）
Blood Offering	生命奉献
Blood Rage	狂野怒火
Blood and Sand	血与沙
Bloodlust Support	血怒（辅）
Bloodsoaked Banner Support	血染旗帜（辅）
Bloodthirst Support	血气（辅）
Bodyswap	灵体转换
Bone Offering	装甲奉献
Bonechill Support	彻骨（辅）
Boneshatter	七伤破
Bonespire Support	白骨尖塔（辅）
Brand Recall	烙印召回
Brutality Support	残暴（辅）
Burning Arrow	燃烧箭矢
Burning Damage Support	增加燃烧伤害（辅）
Capture Monster	捕获魔物
Cast On Critical Strike Support	暴击时施放（辅）
Cast on Death Support	死亡时施放（辅）
Cast on Melee Kill Support	近战击败时施放（辅）
Cast on Ward Break Support	结界破碎时释放（辅）
Cast when Damage Taken Support	受伤时施放（辅）
Cast when Stunned Support	晕眩时施放（辅）
Cast while Channelling Support	吟唱时施放（辅）
Caustic Arrow	腐蚀箭矢
Chain Hook	钩链攻击
Chain Support	连锁（辅）
Chance to Bleed Support	几率流血（辅）
Chance to Flee Support	几率逃跑（辅）
Chance to Poison Support	低阶毒化（辅）
Charged Dash	蓄力疾风闪
Charged Mines Support	充能地雷（辅）
Charged Traps Support	充能陷阱（辅）
Clarity	清晰
Cleave	劈砍
Close Combat Support	近战（辅）
Cluster Traps Support	散弹陷阱（辅）
Cobra Lash	毒蛇鞭击
Cold Penetration Support	冰霜穿透（辅）
Cold Snap	霜暴
Cold to Fire Support	寒冰转烈焰（辅）
Combustion Support	几率点燃（辅）
Communion Support	神圣宗派（辅）
Companionship Support	忠诚伙伴（辅）
Concentrated Effect Support	集中效应（辅）
Conductivity	导电
Conflagration	燃火箭雨
Congregation Support	亡灵大军（辅）
Consecrated Path	奉献之路
Contagion	顽疾
Controlled Blaze Support	精准炽炎（辅）
Controlled Destruction Support	精准破坏（辅）
Conversion Trap	迷魅陷阱
Convocation	号召
Cooldown Recovery Support	冷却回复（辅）
Corrupting Cry Support	腐化战吼（辅）
Corrupting Fever	腐灼热瘟
Coursing Current Support	冰电奔涌（辅）
Crackling Lance	霹雳长枪
Creeping Frost	电光寒霜
Cremation	火葬
Critical Strike Affliction Support	毒化（辅）
Cruelty Support	凌厉（辅）
Crushing Fist	粉碎重拳
Crystalfall Support	水晶陨落（辅）
Cull the Weak Support	弱肉强食（辅）
Culling Strike Support	终结（辅）
Cursed Ground Support	诅咒之地（辅）
Cyclone	旋风斩
Damage Infusion	伤害灌注
Damage on Full Life Support	满血伤害（辅）
Dark Bargain	黑暗交易
Dash	冲刺
Deadly Ailments Support	致命异常状态（辅）
Death Aura	陨命光环
Decay Support	腐蚀（辅）
Decoy Totem	诱饵图腾
Defiance Banner	抗争之旗
Desecrate	亵渎
Despair	绝望
Destructive Link	毁灭羁绊
Determination	坚定
Detonate Dead	爆灵术
Detonate Mines	引爆地雷
Devour Support	吞噬（辅）
Devouring Totem	吞噬图腾
Discharge	解放
Discipline	纪律
Discorectangle Slam	魔方之击
Divine Blast	神圣冲击
Divine Blessing Support	神圣祝福（辅）
Divine Ire	圣怨
Divine Retribution	神圣报应
Divine Sentinel Support	神圣哨兵（辅）
Dominating Blow	霸气之击
Double Strike	双重打击
Dread Banner	恐怖之旗
Dual Strike	双持打击
Earthbreaker Support	裂地之灵（辅）
Earthquake	震地
Earthshatter	尖刺战吼
Eclipse Support	月蚀（辅）
Edify Support	启发（辅）
Efficacy Support	效能（辅）
Eldritch Blasphemy Support	古神亵渎（辅）
Elemental Army Support	元素大军（辅）
Elemental Damage with Attacks Support	武器元素伤害（辅）
Elemental Focus Support	元素集中（辅）
Elemental Hit	元素打击
Elemental Penetration Support	元素穿透（辅）
Elemental Projectiles	元素投掷物
Elemental Proliferation Support	元素扩散（辅）
Elemental Weakness	元素要害
Empower Support	赋予（辅）
Endurance Charge on Melee Stun Support	近战击晕获得耐力球（辅）
Enduring Cry	坚决战吼
Energy Blade	能量之刃
Energy Leech Support	能量偷取（辅）
Enfeeble	衰弱
Enhance Support	增幅（辅）
Enlighten Support	启蒙（辅）
Ensnaring Arrow	诱捕之箭
Envy	嫉妒
Essence Drain	精华吸取
Eternal Blessing Support	永恒祝福 （辅）
Ethereal Knives	虚空匕首
Eviscerate	剔骨
Excommunicate Support	神圣驱逐（辅）
Exemplar Support	英勇典范（辅）
Expert Retaliation Support	专擅反击（辅）
Explosive Arrow	爆炸箭矢
Explosive Concoction	爆破灵药
Explosive Trap	爆炸陷阱
Exsanguinate	赤炼魔光
Eye of Winter	凛冬之眼
Faster Attacks Support	快速攻击（辅）
Faster Casting Support	快速施法（辅）
Faster Projectiles Support	快速投射（辅）
Feeding Frenzy Support	狂噬（辅）
Fire Penetration Support	火焰穿透（辅）
Fire Trap	火焰陷阱
Fire Weapon	烈焰武器
Fireball	火球
Firestorm	烈炎风暴
Fissure Support	裂缝（辅）
Fist of War Support	战争铁拳（辅）
Flame Dash	烈焰冲刺
Flame Link	烈炎羁绊
Flame Surge	怒焰奔腾
Flame Wall	烈焰之墙
Flameblast	烈焰爆破
Flamethrower Trap	掷火陷阱
Flamewood Support	焚木烈火（辅）
Flammability	易燃
Flammable Shot	诱燃射击
Flesh Offering	血肉奉献
Flesh and Stone	血肉与岩石
Flicker Strike	闪现打击
Focused Ballista Support	弩炮集火（辅）
Focused Channelling Support	专注吟唱（辅）
Forbidden Rite	禁断典仪
Fork Support	分裂（辅）
Fortify Support	护体（辅）
Foulgrasp Support	邪秽之握（辅）
Freezing Pulse	冰霜脉冲
Frenzy	狂怒
Fresh Meat Support	鲜肉（辅）
Frigid Bond Support	冰冽连接（辅）
Frost Blades	冰霜之刃
Frost Bomb	寒霜爆
Frost Shield	冰霜护盾
Frost Wall	冰墙
Frostbite	冻伤
Frostblink	冰霜闪现
Frostbolt	寒冰弹
Frostmage Support	寒霜法师（辅）
Frozen Legion	冰封军团
Galvanic Arrow	电光箭
Galvanic Field	电流场
General's Cry	将军之吼
Generosity Support	和善（辅）
Glacial Cascade	冰川之刺
Glacial Hammer	冰霜之锤
Glacial Shield Swipe	冰川盾袭
Gluttony Support	暴食（辅）
Gluttony of Elements	元素饕餮
Grace	优雅
Greater Ancestral Call Support	高阶先祖召唤（辅）
Greater Chain Support	高阶连锁（辅）
Greater Devour Support	高阶吞噬（辅）
Greater Fork Support	高阶分裂（辅）
Greater Kinetic Instability Support	高阶念动失稳（辅）
Greater Multiple Projectiles Support	高阶多重投射（辅）
Greater Multistrike Support	高阶多重打击（辅）
Greater Spell Cascade Support	高阶多重范围施法（辅）
Greater Spell Echo Support	高阶施法回响（辅）
Greater Unleash Support	高阶释出（辅）
Greater Volley Support	高阶齐射（辅）
Ground Slam	裂地之击
Guardian's Blessing Support	守卫祝福（辅）
Hallow Support	圣化（辅）
Harrowing Throng Support	亡灵大军（辅）
Haste	迅捷
Hatred	憎恨
Heavy Strike	重击
Herald of Agony	苦痛之捷
Herald of Ash	灰烬之捷
Herald of Ice	寒冰之捷
Herald of Purity	纯净之捷
Herald of Thunder	闪电之捷
Hex Bloom Support	魔蛊绽放（辅）
Hexblast	魔蛊爆炸
Hexpass Support	魔蛊通道（辅）
Hextoad Support	魔蛊蟾蜍（辅）
Hextouch Support	蛊咒（辅）
High-Impact Mine Support	高爆地雷（辅）
Hiveborn Support	裂隙虫群（辅）
Holy Flame Totem	圣焰图腾
Holy Hammers	神圣之锤
Holy Strike	神圣打击
Holy Sweep	神圣横扫
Hydrosphere	水源法球
Hypothermia Support	急冻（辅）
Ice Bite Support	霜咬（辅）
Ice Crash	寒冰冲击
Ice Nova	冰霜新星
Ice Shot	冰霜射击
Ice Spear	冰矛
Ice Trap	冰冻陷阱
Icefire	霜火
Icicle Mine	冰锥地雷
Ignite	点燃
Ignite Proliferation Support	点燃扩散（辅）
Immolate Support	献祭（辅）
Immortal Call	不朽怒嚎
Impale Support	穿刺（辅）
Impending Doom Support	末日将至（辅）
Incinerate	烧毁
Increased Area of Effect Support	增大范围（辅）
Increased Critical Damage Support	提高暴击伤害（辅）
Increased Critical Strikes Support	提高暴击几率（辅）
Increased Duration Support	延长时间（辅）
Infernal Blow	炼狱之击
Infernal Cry	炼狱战吼
Infernal Legion Support	炎军（辅）
Infernal Sweep	炼狱裂击
Infused Channelling Support	灌能吟唱（辅）
Innervate Support	闪电支配（辅）
Inspiration Support	启迪（辅）
Intensify Support	法术凝聚（辅）
Intimidating Cry	威吓战吼
Intuitive Link	直觉羁绊
Invention Support	发明（辅）
Invert the Rules Support	逆转规则（辅）
Iron Grip Support	钢铁之握（辅）
Iron Will Support	钢铁意志（辅）
Item Quantity Support	物品数量增幅（辅）
Item Rarity Support	物品稀有度增幅（辅）
Kinetic Blast	力量爆破
Kinetic Bolt	念动飞箭
Kinetic Fusillade	念动齐射
Kinetic Instability Support	念动失稳（辅）
Kinetic Rain	念动之雨
Knockback Support	击退（辅）
Lacerate	破空斩
Lancing Steel	断金之刃
Leap Slam	跃击
Less Duration Support	持续时间总降（辅）
Lesser Reduced Mana Cost Support	低阶减小魔力消耗（辅）
Lethal Dose Support	致死剂量（辅）
Life Gain on Hit Support	击中生命回复（辅）
Life Leech Support	生命偷取（辅）
Lifetap Support	赤炼（辅）
Lightning Arrow	闪电箭矢
Lightning Channel	闪电链结
Lightning Circle	雷霆之环
Lightning Conduit	闪电通道
Lightning Penetration Support	闪电穿透（辅）
Lightning Spire Trap	电塔陷阱
Lightning Strike	闪电打击
Lightning Tendrils	电能释放
Lightning Trap	闪电陷阱
Lightning Warp	闪电传送
Living Lightning Support	活体闪电（辅）
Locus Mine Support	核心地雷（辅）
Machinations Support	诡诈阴谋（辅）
Magnetism Support	磁力（辅）
Maim Support	瘫痪（辅）
Malevolence	怨毒光环
Mana Leech Support	魔力偷取（辅）
Mana-Infused Staff	注魔长杖
Manabond	缚魔电场
Manaforged Arrows Support	法铸箭矢（辅）
Mark On Hit Support	击中时施加印记（辅）
Meat Shield Support	肉盾（辅）
Melee Physical Damage Support	近战物理伤害（辅）
Melee Splash Support	近战伤害扩散（辅）
Metadata/Items/Gems/SkillGemAbsolution	赦罪
Metadata/Items/Gems/SkillGemAbyssalCry	炼狱战吼
Metadata/Items/Gems/SkillGemAlchemistsMark	炼金师印记
Metadata/Items/Gems/SkillGemAmbush	伏击
Metadata/Items/Gems/SkillGemAncestralCry	先祖战吼
Metadata/Items/Gems/SkillGemAncestralWarchief	先祖战士长
Metadata/Items/Gems/SkillGemAncestralWarchiefRoyale	先祖战士长
Metadata/Items/Gems/SkillGemAnger	愤怒
Metadata/Items/Gems/SkillGemAnimateArmour	幻化守卫
Metadata/Items/Gems/SkillGemAnimateWeapon	幻化武器
Metadata/Items/Gems/SkillGemArc	电弧
Metadata/Items/Gems/SkillGemArcaneCloak	奥术斗篷
Metadata/Items/Gems/SkillGemArcanistBrand	奥法烙印
Metadata/Items/Gems/SkillGemArcticArmour	极地装甲
Metadata/Items/Gems/SkillGemArcticBreath	电光寒霜
Metadata/Items/Gems/SkillGemArcticBreathRoyale	电光寒霜
Metadata/Items/Gems/SkillGemArmageddonBrand	末日烙印
Metadata/Items/Gems/SkillGemArtilleryBallista	火力弩炮
Metadata/Items/Gems/SkillGemArtilleryBallistaRoyale	火力弩炮
Metadata/Items/Gems/SkillGemAutomation	自动化
Metadata/Items/Gems/SkillGemBackstab	背刺
Metadata/Items/Gems/SkillGemBallLightning	天雷之珠
Metadata/Items/Gems/SkillGemBallLightningRoyale	天雷之珠
Metadata/Items/Gems/SkillGemBarrage	弹幕
Metadata/Items/Gems/SkillGemBattlemagesCry	魔武战号
Metadata/Items/Gems/SkillGemBearTrap	捕熊陷阱
Metadata/Items/Gems/SkillGemBearTrapRoyale	捕熊陷阱
Metadata/Items/Gems/SkillGemBerserk	盛怒
Metadata/Items/Gems/SkillGemBladeBlast	乱剑穿心
Metadata/Items/Gems/SkillGemBladeBlastRoyale	乱剑穿心
Metadata/Items/Gems/SkillGemBladeTrap	剑刃陷阱
Metadata/Items/Gems/SkillGemBladeVortex	飞刃风暴
Metadata/Items/Gems/SkillGemBladeVortexRoyale	飞刃风暴
Metadata/Items/Gems/SkillGemBladefall	虚空刀雨
Metadata/Items/Gems/SkillGemBladefallRoyale	虚空刀雨
Metadata/Items/Gems/SkillGemBladestorm	剑刃风暴
Metadata/Items/Gems/SkillGemBladestormRoyale	剑刃风暴
Metadata/Items/Gems/SkillGemBlastRain	爆裂箭雨
Metadata/Items/Gems/SkillGemBlastRainRoyale	爆裂箭雨
Metadata/Items/Gems/SkillGemBlazingSalvo	怒炎穿心
Metadata/Items/Gems/SkillGemBlazingSalvoRoyale	怒炎穿心
Metadata/Items/Gems/SkillGemBlight	枯萎
Metadata/Items/Gems/SkillGemBlightRoyale	菌潮
Metadata/Items/Gems/SkillGemBlindingAura	盲目光环
Metadata/Items/Gems/SkillGemBlinkArrow	闪现射击
Metadata/Items/Gems/SkillGemBlinkArrowRoyale	闪现射击
Metadata/Items/Gems/SkillGemBloodAndSand	血与沙
Metadata/Items/Gems/SkillGemBloodAndSandRoyale	血与沙
Metadata/Items/Gems/SkillGemBloodOffering	生命奉献
Metadata/Items/Gems/SkillGemBloodRage	狂野怒火
Metadata/Items/Gems/SkillGemBloodreap	绝命之镰
Metadata/Items/Gems/SkillGemBloodreapRoyale	绝命之镰
Metadata/Items/Gems/SkillGemBoneLance	亵渎之矛
Metadata/Items/Gems/SkillGemBoneLanceRoyale	亵渎之矛
Metadata/Items/Gems/SkillGemBoneOffering	装甲奉献
Metadata/Items/Gems/SkillGemBoneshatter	七伤破
Metadata/Items/Gems/SkillGemBurningArrow	燃烧箭矢
Metadata/Items/Gems/SkillGemBurningArrowRoyale	燃烧箭矢
Metadata/Items/Gems/SkillGemCallOfTheWild	野性呼唤
Metadata/Items/Gems/SkillGemCallToArms	自动增助
Metadata/Items/Gems/SkillGemCaptureMonster	捕获魔物
Metadata/Items/Gems/SkillGemChainHook	钩链攻击
Metadata/Items/Gems/SkillGemChainHookRoyale	钩链攻击
Metadata/Items/Gems/SkillGemChannelledSnipe	狙击
Metadata/Items/Gems/SkillGemChargedAttack	刀刃乱舞
Metadata/Items/Gems/SkillGemChargedAttackRoyale	刀刃乱舞
Metadata/Items/Gems/SkillGemChargedDash	蓄力疾风闪
Metadata/Items/Gems/SkillGemChargedDashRoyale	蓄力疾风闪
Metadata/Items/Gems/SkillGemClarity	清晰
Metadata/Items/Gems/SkillGemClarityRoyale	清晰
Metadata/Items/Gems/SkillGemCleave	劈砍
Metadata/Items/Gems/SkillGemCleaveRoyale	劈砍
Metadata/Items/Gems/SkillGemCobraLash	毒蛇鞭击
Metadata/Items/Gems/SkillGemCobraLashRoyale	毒蛇鞭击
Metadata/Items/Gems/SkillGemColdResistAura	冰霜净化
Metadata/Items/Gems/SkillGemColdSnap	霜暴
Metadata/Items/Gems/SkillGemColdSnapRoyale	霜暴
Metadata/Items/Gems/SkillGemConductivity	导电
Metadata/Items/Gems/SkillGemConflagration	燃火箭雨
Metadata/Items/Gems/SkillGemConsecratedPath	奉献之路
Metadata/Items/Gems/SkillGemContagion	顽疾
Metadata/Items/Gems/SkillGemConversionTrap	迷魅陷阱
Metadata/Items/Gems/SkillGemConvocation	号召
Metadata/Items/Gems/SkillGemConvocationNew	号召
Metadata/Items/Gems/SkillGemCorpseEruption	火葬
Metadata/Items/Gems/SkillGemCorpseEruptionRoyale	火葬
Metadata/Items/Gems/SkillGemCorpseWarp	灵体转换
Metadata/Items/Gems/SkillGemCorruptingFever	腐灼热瘟
Metadata/Items/Gems/SkillGemCracklingLance	霹雳长枪
Metadata/Items/Gems/SkillGemCriticalWeakness	刺客印记
Metadata/Items/Gems/SkillGemCriticalWeaknessRoyale	刺客印记
Metadata/Items/Gems/SkillGemCyclone	旋风斩
Metadata/Items/Gems/SkillGemCycloneRoyale	旋风斩
Metadata/Items/Gems/SkillGemDamageInfusion	伤害灌注
Metadata/Items/Gems/SkillGemDamageOverTimeAura	怨毒光环
Metadata/Items/Gems/SkillGemDarkPact	黑暗交易
Metadata/Items/Gems/SkillGemDarkPactRoyale	黑暗交易
Metadata/Items/Gems/SkillGemDarkRitual	混沌之毒
Metadata/Items/Gems/SkillGemDash	冲刺
Metadata/Items/Gems/SkillGemDashRoyale	冲刺
Metadata/Items/Gems/SkillGemDeathAura	陨命光环
Metadata/Items/Gems/SkillGemDecoyTotem	诱饵图腾
Metadata/Items/Gems/SkillGemDefianceBanner	抗争之旗
Metadata/Items/Gems/SkillGemDesecrate	亵渎
Metadata/Items/Gems/SkillGemDesecrateRoyale	亵渎
Metadata/Items/Gems/SkillGemDestructiveLink	毁灭羁绊
Metadata/Items/Gems/SkillGemDetermination	坚定
Metadata/Items/Gems/SkillGemDetonateDead	爆灵术
Metadata/Items/Gems/SkillGemDetonateDeadRoyale	爆灵术
Metadata/Items/Gems/SkillGemDetonateMines	引爆地雷
Metadata/Items/Gems/SkillGemDevouringTotem	吞噬图腾
Metadata/Items/Gems/SkillGemDischarge	解放
Metadata/Items/Gems/SkillGemDiscipline	纪律
Metadata/Items/Gems/SkillGemDiscorectangleSlam	魔方之击
Metadata/Items/Gems/SkillGemDivineBlast	神圣冲击
Metadata/Items/Gems/SkillGemDivineRetribution	神圣报应
Metadata/Items/Gems/SkillGemDivineTempest	圣怨
Metadata/Items/Gems/SkillGemDivineTempestRoyale	神圣寒冰
Metadata/Items/Gems/SkillGemDominatingBlow	霸气之击
Metadata/Items/Gems/SkillGemDominatingBlowRoyale	霸气之击
Metadata/Items/Gems/SkillGemDoubleStrike	双重打击
Metadata/Items/Gems/SkillGemDreadBanner	恐怖之旗
Metadata/Items/Gems/SkillGemDualStrike	双持打击
Metadata/Items/Gems/SkillGemDualStrikeRoyale	双持打击
Metadata/Items/Gems/SkillGemEarthquake	震地
Metadata/Items/Gems/SkillGemEarthquakeRoyale	震地
Metadata/Items/Gems/SkillGemEarthshatter	尖刺战吼
Metadata/Items/Gems/SkillGemElementalHit	元素打击
Metadata/Items/Gems/SkillGemElementalHitRoyale	元素打击
Metadata/Items/Gems/SkillGemElementalProjectiles	元素投掷物
Metadata/Items/Gems/SkillGemElementalWeakness	元素要害
Metadata/Items/Gems/SkillGemElementalWeaknessRoyale	元素要害
Metadata/Items/Gems/SkillGemEnduringCry	坚决战吼
Metadata/Items/Gems/SkillGemEnduringCryRoyale	坚决战吼
Metadata/Items/Gems/SkillGemEnergyBlade	能量之刃
Metadata/Items/Gems/SkillGemEnfeeble	衰弱
Metadata/Items/Gems/SkillGemEnsnaringArrow	诱捕之箭
Metadata/Items/Gems/SkillGemEnsnaringArrowRoyale	诱捕之箭
Metadata/Items/Gems/SkillGemEnvy	嫉妒
Metadata/Items/Gems/SkillGemEssenceDrain	精华吸取
Metadata/Items/Gems/SkillGemEssenceDrainRoyale	灵魂吸取
Metadata/Items/Gems/SkillGemEtherealKnives	虚空匕首
Metadata/Items/Gems/SkillGemEtherealKnivesRoyale	虚空匕首
Metadata/Items/Gems/SkillGemEviscerate	剔骨
Metadata/Items/Gems/SkillGemExplosiveArrow	爆炸箭矢
Metadata/Items/Gems/SkillGemExplosiveArrowRoyale	爆炸箭矢
Metadata/Items/Gems/SkillGemExplosiveConcoction	爆破灵药
Metadata/Items/Gems/SkillGemExsanguinate	赤炼魔光
Metadata/Items/Gems/SkillGemEyeOfWinter	凛冬之眼
Metadata/Items/Gems/SkillGemFireBeam	灼热光线
Metadata/Items/Gems/SkillGemFireNovaMine	火屑地雷
Metadata/Items/Gems/SkillGemFireResistAura	火焰净化
Metadata/Items/Gems/SkillGemFireTrap	火焰陷阱
Metadata/Items/Gems/SkillGemFireTrapRoyale	火焰陷阱
Metadata/Items/Gems/SkillGemFireWeapon	烈焰武器
Metadata/Items/Gems/SkillGemFireball	火球
Metadata/Items/Gems/SkillGemFireballRoyale	火球
Metadata/Items/Gems/SkillGemFirestorm	烈炎风暴
Metadata/Items/Gems/SkillGemFirestormRoyale	烈炎风暴
Metadata/Items/Gems/SkillGemFlameDash	烈焰冲刺
Metadata/Items/Gems/SkillGemFlameDashRoyale	烈焰冲刺
Metadata/Items/Gems/SkillGemFlameLink	烈炎羁绊
Metadata/Items/Gems/SkillGemFlameTotem	圣焰图腾
Metadata/Items/Gems/SkillGemFlameTotemRoyale	圣焰图腾
Metadata/Items/Gems/SkillGemFlameWall	烈焰之墙
Metadata/Items/Gems/SkillGemFlameWhip	怒焰奔腾
Metadata/Items/Gems/SkillGemFlameblast	烈焰爆破
Metadata/Items/Gems/SkillGemFlamethrowerTrap	掷火陷阱
Metadata/Items/Gems/SkillGemFlamethrowerTrapRoyale	掷火陷阱
Metadata/Items/Gems/SkillGemFlammability	易燃
Metadata/Items/Gems/SkillGemFlammableShot	诱燃射击
Metadata/Items/Gems/SkillGemFleshAndStone	血肉与岩石
Metadata/Items/Gems/SkillGemFleshOffering	血肉奉献
Metadata/Items/Gems/SkillGemFlickerStrike	闪现打击
Metadata/Items/Gems/SkillGemForbiddenRite	禁断典仪
Metadata/Items/Gems/SkillGemFreezeMine	冰锥地雷
Metadata/Items/Gems/SkillGemFreezingPulse	冰霜脉冲
Metadata/Items/Gems/SkillGemFreezingPulseRoyale	冰霜脉冲
Metadata/Items/Gems/SkillGemFrenzy	狂怒
Metadata/Items/Gems/SkillGemFrostBlades	冰霜之刃
Metadata/Items/Gems/SkillGemFrostBladesRoyale	冰霜之刃
Metadata/Items/Gems/SkillGemFrostBolt	寒冰弹
Metadata/Items/Gems/SkillGemFrostBoltNova	漩涡
Metadata/Items/Gems/SkillGemFrostBoltNovaRoyale	漩涡
Metadata/Items/Gems/SkillGemFrostBoltRoyale	寒冰弹
Metadata/Items/Gems/SkillGemFrostBomb	寒霜爆
Metadata/Items/Gems/SkillGemFrostBombRoyale	寒霜爆
Metadata/Items/Gems/SkillGemFrostShield	冰霜护盾
Metadata/Items/Gems/SkillGemFrostWall	冰墙
Metadata/Items/Gems/SkillGemFrostbite	冻伤
Metadata/Items/Gems/SkillGemFrostblink	冰霜闪现
Metadata/Items/Gems/SkillGemFrostblinkRoyale	冰霜闪现
Metadata/Items/Gems/SkillGemFrozenLegion	冰封军团
Metadata/Items/Gems/SkillGemGalvanicField	电流场
Metadata/Items/Gems/SkillGemGeneralsCry	将军之吼
Metadata/Items/Gems/SkillGemGeneralsCryRoyale	将军之吼
Metadata/Items/Gems/SkillGemGlacialCascade	冰川之刺
Metadata/Items/Gems/SkillGemGlacialCascadeRoyale	冰川之刺
Metadata/Items/Gems/SkillGemGlacialHammer	冰霜之锤
Metadata/Items/Gems/SkillGemGlacialHammerRoyale	冰霜之锤
Metadata/Items/Gems/SkillGemGluttonyOfElements	元素饕餮
Metadata/Items/Gems/SkillGemGrace	优雅
Metadata/Items/Gems/SkillGemGroundSlam	裂地之击
Metadata/Items/Gems/SkillGemGroundSlamRoyale	裂地之击
Metadata/Items/Gems/SkillGemHaste	迅捷
Metadata/Items/Gems/SkillGemHatred	憎恨
Metadata/Items/Gems/SkillGemHeavyStrike	重击
Metadata/Items/Gems/SkillGemHeavyStrikeRoyale	重击
Metadata/Items/Gems/SkillGemHeraldOfAgony	苦痛之捷
Metadata/Items/Gems/SkillGemHeraldOfAsh	灰烬之捷
Metadata/Items/Gems/SkillGemHeraldOfIce	寒冰之捷
Metadata/Items/Gems/SkillGemHeraldOfPurity	纯净之捷
Metadata/Items/Gems/SkillGemHeraldOfThunder	闪电之捷
Metadata/Items/Gems/SkillGemHexblast	魔蛊爆炸
Metadata/Items/Gems/SkillGemHolyHammers	神圣之锤
Metadata/Items/Gems/SkillGemHolyStrike	神圣打击
Metadata/Items/Gems/SkillGemHydrosphere	水源法球
Metadata/Items/Gems/SkillGemHydrosphereRoyale	水源法球
Metadata/Items/Gems/SkillGemIceCrash	寒冰冲击
Metadata/Items/Gems/SkillGemIceCrashRoyale	寒冰冲击
Metadata/Items/Gems/SkillGemIceNova	冰霜新星
Metadata/Items/Gems/SkillGemIceNovaRoyale	冰霜新星
Metadata/Items/Gems/SkillGemIceShot	冰霜射击
Metadata/Items/Gems/SkillGemIceShotRoyale	冰霜射击
Metadata/Items/Gems/SkillGemIceSiphonTrap	虹吸陷阱
Metadata/Items/Gems/SkillGemIceSiphonTrapRoyale	虹吸陷阱
Metadata/Items/Gems/SkillGemIceSpear	冰矛
Metadata/Items/Gems/SkillGemIceSpearRoyale	冰矛
Metadata/Items/Gems/SkillGemIceTrap	冰冻陷阱
Metadata/Items/Gems/SkillGemIceTrapRoyale	冰冻陷阱
Metadata/Items/Gems/SkillGemIcefire	霜火
Metadata/Items/Gems/SkillGemIgnite	点燃
Metadata/Items/Gems/SkillGemImmortalCall	不朽怒嚎
Metadata/Items/Gems/SkillGemIncinerate	烧毁
Metadata/Items/Gems/SkillGemIncinerateRoyale	烧毁
Metadata/Items/Gems/SkillGemInfernalBlow	炼狱之击
Metadata/Items/Gems/SkillGemInfernalBlowRoyale	炼狱之击
Metadata/Items/Gems/SkillGemInfernalSwarm	地狱火群
Metadata/Items/Gems/SkillGemInfernalSweep	炼狱裂击
Metadata/Items/Gems/SkillGemIntimidatingCry	威吓战吼
Metadata/Items/Gems/SkillGemIntuitiveLink	直觉羁绊
Metadata/Items/Gems/SkillGemKineticBlast	力量爆破
Metadata/Items/Gems/SkillGemKineticBolt	念动飞箭
Metadata/Items/Gems/SkillGemKineticFusillade	念动齐射
Metadata/Items/Gems/SkillGemKineticRain	念动之雨
Metadata/Items/Gems/SkillGemLacerate	破空斩
Metadata/Items/Gems/SkillGemLacerateRoyale	破空斩
Metadata/Items/Gems/SkillGemLancingSteel	断金之刃
Metadata/Items/Gems/SkillGemLeapSlam	跃击
Metadata/Items/Gems/SkillGemLeapSlamRoyale	跃击
Metadata/Items/Gems/SkillGemLightningArrow	闪电箭矢
Metadata/Items/Gems/SkillGemLightningArrowRoyale	闪电箭矢
Metadata/Items/Gems/SkillGemLightningChannel	闪电链结
Metadata/Items/Gems/SkillGemLightningCircle	雷霆之环
Metadata/Items/Gems/SkillGemLightningConduit	闪电通道
Metadata/Items/Gems/SkillGemLightningResistAura	闪电净化
Metadata/Items/Gems/SkillGemLightningStrike	闪电打击
Metadata/Items/Gems/SkillGemLightningTendrils	电能释放
Metadata/Items/Gems/SkillGemLightningTendrilsRoyale	电能释放
Metadata/Items/Gems/SkillGemLightningTowerTrap	电塔陷阱
Metadata/Items/Gems/SkillGemLightningTowerTrapRoyale	电塔陷阱
Metadata/Items/Gems/SkillGemLightningTrap	闪电陷阱
Metadata/Items/Gems/SkillGemLightningTrapRoyale	闪电陷阱
Metadata/Items/Gems/SkillGemLightningWarp	闪电传送
Metadata/Items/Gems/SkillGemLightningWarpRoyale	闪电传送
Metadata/Items/Gems/SkillGemMagmaOrb	熔岩奔涌
Metadata/Items/Gems/SkillGemMagmaOrbRoyale	熔岩奔涌
Metadata/Items/Gems/SkillGemManaInfusedStaff	注魔长杖
Metadata/Items/Gems/SkillGemManabond	缚魔电场
Metadata/Items/Gems/SkillGemMeleeTotem	先祖卫士
Metadata/Items/Gems/SkillGemMeleeTotemRoyale	先祖卫士
Metadata/Items/Gems/SkillGemMirrorArrow	魅影射击
Metadata/Items/Gems/SkillGemMoltenShell	熔岩护盾
Metadata/Items/Gems/SkillGemMoltenStrike	熔岩之击
Metadata/Items/Gems/SkillGemMoltenStrikeRoyale	熔岩之击
Metadata/Items/Gems/SkillGemNewArcticArmour	极地装甲
Metadata/Items/Gems/SkillGemNewBladeVortex	新飞刃风暴
Metadata/Items/Gems/SkillGemNewPhaseRun	暗影迷踪
Metadata/Items/Gems/SkillGemNewPunishment	新惩戒
Metadata/Items/Gems/SkillGemNewShockNova	新式闪电新星
Metadata/Items/Gems/SkillGemNewVulnerability	脆弱
Metadata/Items/Gems/SkillGemNewVulnerabilityRoyale	脆弱
Metadata/Items/Gems/SkillGemOrbOfStorms	风暴漩涡
Metadata/Items/Gems/SkillGemPactOfBeidat	贝达特契约
Metadata/Items/Gems/SkillGemPactOfGhorr	咕尔契约
Metadata/Items/Gems/SkillGemPactOfKtash	科塔席契约
Metadata/Items/Gems/SkillGemPactOfLycia	莉西娅契约
Metadata/Items/Gems/SkillGemPenanceBrand	忏悔烙印
Metadata/Items/Gems/SkillGemPerforate	凿击
Metadata/Items/Gems/SkillGemPestilentStrike	致疫打击
Metadata/Items/Gems/SkillGemPetrifiedBlood	赤血凝结
Metadata/Items/Gems/SkillGemPhaseRun	暗影迷踪
Metadata/Items/Gems/SkillGemPhaseRunRoyale	暗影迷踪
Metadata/Items/Gems/SkillGemPhysCascadeTrap	震波陷阱
Metadata/Items/Gems/SkillGemPlagueBearer	灾难使徒
Metadata/Items/Gems/SkillGemPlaytestAttack	无穷之击
Metadata/Items/Gems/SkillGemPlaytestSlam	无穷猛击
Metadata/Items/Gems/SkillGemPlaytestSpell	无穷法术
Metadata/Items/Gems/SkillGemPoachersMark	盗猎者印记
Metadata/Items/Gems/SkillGemPoachersMarkRoyale	盗猎者印记
Metadata/Items/Gems/SkillGemPoisonArrow	腐蚀箭矢
Metadata/Items/Gems/SkillGemPoisonArrowRoyale	腐蚀箭矢
Metadata/Items/Gems/SkillGemPoisonousConcoction	毒爆灵药
Metadata/Items/Gems/SkillGemPortal	时空之门
Metadata/Items/Gems/SkillGemPowerSiphon	力量抽取
Metadata/Items/Gems/SkillGemPrecision	精准
Metadata/Items/Gems/SkillGemPrecisionRoyale	精准
Metadata/Items/Gems/SkillGemPride	尊严
Metadata/Items/Gems/SkillGemProjectileWeakness	狙击印记
Metadata/Items/Gems/SkillGemProtectiveLink	防御羁绊
Metadata/Items/Gems/SkillGemPuncture	放血
Metadata/Items/Gems/SkillGemPunctureRoyale	放血
Metadata/Items/Gems/SkillGemPunishment	惩戒
Metadata/Items/Gems/SkillGemPurge	定罪波
Metadata/Items/Gems/SkillGemPurgeRoyale	定罪波
Metadata/Items/Gems/SkillGemPurity	元素净化
Metadata/Items/Gems/SkillGemQuickstep	疾步
Metadata/Items/Gems/SkillGemRageVortex	怒火漩涡
Metadata/Items/Gems/SkillGemRainOfArrows	箭雨
Metadata/Items/Gems/SkillGemRainOfArrowsRoyale	箭雨
Metadata/Items/Gems/SkillGemRaiseSpectre	召唤灵体
Metadata/Items/Gems/SkillGemRaiseZombie	魔卫复苏
Metadata/Items/Gems/SkillGemRallyingCry	激励战吼
Metadata/Items/Gems/SkillGemReave	冲击波
Metadata/Items/Gems/SkillGemRecallBrands	烙印召回
Metadata/Items/Gems/SkillGemReckoning	落刃风暴
Metadata/Items/Gems/SkillGemRejuvenationTotem	回春图腾
Metadata/Items/Gems/SkillGemRejuvenationTotemRoyale	回春图腾
Metadata/Items/Gems/SkillGemRendingSteel	裂肉铁刃
Metadata/Items/Gems/SkillGemRighteousFire	正义之火
Metadata/Items/Gems/SkillGemRighteousLightning	正义怒雷
Metadata/Items/Gems/SkillGemRiposte	冰川盾袭
Metadata/Items/Gems/SkillGemRiptide	激流
Metadata/Items/Gems/SkillGemSanctify	净化烈焰
Metadata/Items/Gems/SkillGemSanctifyRoyale	净化烈焰
Metadata/Items/Gems/SkillGemScourgeArrow	天灾之箭
Metadata/Items/Gems/SkillGemScourgeArrowRoyale	天灾之箭
Metadata/Items/Gems/SkillGemSearingBond	灼热连接
Metadata/Items/Gems/SkillGemSearingBondRoyale	灼热连接
Metadata/Items/Gems/SkillGemSeismicCry	震地战吼
Metadata/Items/Gems/SkillGemShadowBlades	幻影之刃
Metadata/Items/Gems/SkillGemShatteringSteel	破碎铁刃
Metadata/Items/Gems/SkillGemShatteringSteelRoyale	破碎铁刃
Metadata/Items/Gems/SkillGemShieldCharge	重盾冲锋
Metadata/Items/Gems/SkillGemShieldChargeRoyale	重盾冲锋
Metadata/Items/Gems/SkillGemShieldCrush	盾牌碾压
Metadata/Items/Gems/SkillGemShieldOfLight	光明之盾
Metadata/Items/Gems/SkillGemShockNova	闪电新星
Metadata/Items/Gems/SkillGemShockNovaRoyale	闪烁新星
Metadata/Items/Gems/SkillGemShockwaveTotem	震波图腾
Metadata/Items/Gems/SkillGemShockwaveTotemRoyale	震波图腾
Metadata/Items/Gems/SkillGemShrapnelBallista	散射弩炮
Metadata/Items/Gems/SkillGemShrapnelShot	电光箭
Metadata/Items/Gems/SkillGemShrapnelShotRoyale	电光箭
Metadata/Items/Gems/SkillGemShrapnelTrap	爆炸陷阱
Metadata/Items/Gems/SkillGemSiegeBallista	攻城炮台
Metadata/Items/Gems/SkillGemSiegeBallistaRoyale	攻城炮台
Metadata/Items/Gems/SkillGemSigilOfPower	威能法印
Metadata/Items/Gems/SkillGemSlashTotem	先祖大剑师
Metadata/Items/Gems/SkillGemSmite	惩击
Metadata/Items/Gems/SkillGemSmiteRoyale	惩击
Metadata/Items/Gems/SkillGemSmokeMine	烟雾地雷
Metadata/Items/Gems/SkillGemSmokeMineRoyale	烟雾地雷
Metadata/Items/Gems/SkillGemSomaticShell	念动壁垒
Metadata/Items/Gems/SkillGemSoulLink	灵魂羁绊
Metadata/Items/Gems/SkillGemSoulrend	裂魂术
Metadata/Items/Gems/SkillGemSpark	电球
Metadata/Items/Gems/SkillGemSpectralHelix	灵幻旋斩
Metadata/Items/Gems/SkillGemSpectralSpinningWeapon	灵体武器
Metadata/Items/Gems/SkillGemSpellDamageAura	奋锐光环
Metadata/Items/Gems/SkillGemSpellslinger	法术节魔
Metadata/Items/Gems/SkillGemSpiritOffering	灵魂奉献
Metadata/Items/Gems/SkillGemSplitArrow	分裂箭矢
Metadata/Items/Gems/SkillGemSplittingSteel	分裂钢刃
Metadata/Items/Gems/SkillGemStaticStrike	充能打击
Metadata/Items/Gems/SkillGemStaticTether	静电锁链
Metadata/Items/Gems/SkillGemSteelskin	钢铁之肤
Metadata/Items/Gems/SkillGemStormBind	缚雷之纹
Metadata/Items/Gems/SkillGemStormBrand	风暴烙印
Metadata/Items/Gems/SkillGemStormBurst	裂风雷球
Metadata/Items/Gems/SkillGemStormCall	风暴呼唤
Metadata/Items/Gems/SkillGemStormCallRoyale	风暴呼唤
Metadata/Items/Gems/SkillGemStormRain	暴雨箭
Metadata/Items/Gems/SkillGemStormblastMine	雷暴地雷
Metadata/Items/Gems/SkillGemSummonCarrionGolem	召唤腐化魔像
Metadata/Items/Gems/SkillGemSummonChaosGolem	召唤混沌魔像
Metadata/Items/Gems/SkillGemSummonFlameGolem	召唤烈焰魔像
Metadata/Items/Gems/SkillGemSummonIceGolem	召唤寒冰魔像
Metadata/Items/Gems/SkillGemSummonLightningGolem	召唤闪电魔像
Metadata/Items/Gems/SkillGemSummonRagingSpirit	召唤愤怒狂灵
Metadata/Items/Gems/SkillGemSummonRagingSpiritRoyale	召唤愤怒狂灵
Metadata/Items/Gems/SkillGemSummonReaper	召唤追命死灵
Metadata/Items/Gems/SkillGemSummonRelic	召唤圣物
Metadata/Items/Gems/SkillGemSummonRockGolem	召唤巨石魔像
Metadata/Items/Gems/SkillGemSummonSkeletons	召唤魔侍
Metadata/Items/Gems/SkillGemSummonSkeletonsRoyale	召唤魔侍
Metadata/Items/Gems/SkillGemSummonSkitterbots	召唤飞掠者
Metadata/Items/Gems/SkillGemSunder	大地震击
Metadata/Items/Gems/SkillGemSunderRoyale	残烬
Metadata/Items/Gems/SkillGemSweep	神圣横扫
Metadata/Items/Gems/SkillGemSweepRoyale	横扫
Metadata/Items/Gems/SkillGemTectonicSlam	破釜一击
Metadata/Items/Gems/SkillGemTempestShield	暴风之盾
Metadata/Items/Gems/SkillGemTemporalChains	时空锁链
Metadata/Items/Gems/SkillGemTemporalRift	时空裂隙
Metadata/Items/Gems/SkillGemThrownShieldProjectile	灵盾投掷
Metadata/Items/Gems/SkillGemThrownShieldProjectileRoyale	灵盾投掷
Metadata/Items/Gems/SkillGemThrownWeapon	灵体投掷
Metadata/Items/Gems/SkillGemThrownWeaponRoyale	灵体投掷
Metadata/Items/Gems/SkillGemThunderstorm	雷霆风暴
Metadata/Items/Gems/SkillGemTornado	龙卷旋风
Metadata/Items/Gems/SkillGemTornadoShot	龙卷射击
Metadata/Items/Gems/SkillGemTouchOfGod	天谴之拳
Metadata/Items/Gems/SkillGemToxicRain	毒雨
Metadata/Items/Gems/SkillGemToxicRainRoyale	毒雨
Metadata/Items/Gems/SkillGemVaalAbsolution	瓦尔：赦罪
Metadata/Items/Gems/SkillGemVaalAncestralWarchief	瓦尔：先祖战士长
Metadata/Items/Gems/SkillGemVaalAnimateWeapon	瓦尔：幻化武器
Metadata/Items/Gems/SkillGemVaalArc	瓦尔：电弧
Metadata/Items/Gems/SkillGemVaalArcticArmour	瓦尔：极地装甲
Metadata/Items/Gems/SkillGemVaalBladeVortex	瓦尔：飞刃风暴
Metadata/Items/Gems/SkillGemVaalBlight	瓦尔：枯萎
Metadata/Items/Gems/SkillGemVaalBurningArrow	瓦尔：燃烧箭矢
Metadata/Items/Gems/SkillGemVaalCausticArrow	瓦尔：腐蚀箭矢
Metadata/Items/Gems/SkillGemVaalChargedAttack	瓦尔：刀刃乱舞
Metadata/Items/Gems/SkillGemVaalClarity	瓦尔：清晰
Metadata/Items/Gems/SkillGemVaalCleave	瓦尔：劈砍
Metadata/Items/Gems/SkillGemVaalColdResistAura	瓦尔：不净之冰
Metadata/Items/Gems/SkillGemVaalColdSnap	瓦尔：霜暴
Metadata/Items/Gems/SkillGemVaalCyclone	瓦尔：旋风斩
Metadata/Items/Gems/SkillGemVaalDetonateDead	瓦尔：爆灵术
Metadata/Items/Gems/SkillGemVaalDiscipline	瓦尔：纪律
Metadata/Items/Gems/SkillGemVaalDomination	瓦尔：霸气之击
Metadata/Items/Gems/SkillGemVaalDoubleStrike	瓦尔：双重打击
Metadata/Items/Gems/SkillGemVaalEarthquake	瓦尔：震地
Metadata/Items/Gems/SkillGemVaalFireResistAura	瓦尔：不净之火
Metadata/Items/Gems/SkillGemVaalFireTrap	瓦尔：火焰陷阱
Metadata/Items/Gems/SkillGemVaalFireball	瓦尔：火球
Metadata/Items/Gems/SkillGemVaalFirestorm	瓦尔：烈炎风暴
Metadata/Items/Gems/SkillGemVaalFlameblast	瓦尔：烈焰爆破
Metadata/Items/Gems/SkillGemVaalFleshOffering	瓦尔：血肉奉献
Metadata/Items/Gems/SkillGemVaalFlickerStrike	瓦尔：闪现打击
Metadata/Items/Gems/SkillGemVaalGlacialHammer	瓦尔：冰霜之锤
Metadata/Items/Gems/SkillGemVaalGrace	瓦尔：优雅
Metadata/Items/Gems/SkillGemVaalGroundSlam	瓦尔：裂地之击
Metadata/Items/Gems/SkillGemVaalHaste	瓦尔：迅捷
Metadata/Items/Gems/SkillGemVaalHeavyStrike	瓦尔：重击
Metadata/Items/Gems/SkillGemVaalIceNova	瓦尔：冰霜新星
Metadata/Items/Gems/SkillGemVaalIceShot	瓦尔：冰霜射击
Metadata/Items/Gems/SkillGemVaalImmortalCall	瓦尔：不朽怒嚎
Metadata/Items/Gems/SkillGemVaalLightningArrow	瓦尔：闪电箭矢
Metadata/Items/Gems/SkillGemVaalLightningResistAura	瓦尔：不净之雷
Metadata/Items/Gems/SkillGemVaalLightningStrike	瓦尔：闪电打击
Metadata/Items/Gems/SkillGemVaalLightningTrap	瓦尔：闪电陷阱
Metadata/Items/Gems/SkillGemVaalLightningWarp	瓦尔：闪电传送
Metadata/Items/Gems/SkillGemVaalMoltenShell	瓦尔：熔岩护盾
Metadata/Items/Gems/SkillGemVaalMoltenStrike	瓦尔：熔岩之击
Metadata/Items/Gems/SkillGemVaalPortal	瓦尔：裂隙
Metadata/Items/Gems/SkillGemVaalPowerSiphon	瓦尔：力量抽取
Metadata/Items/Gems/SkillGemVaalRainOfArrows	瓦尔：箭雨
Metadata/Items/Gems/SkillGemVaalReap	瓦尔：绝命之镰
Metadata/Items/Gems/SkillGemVaalReave	瓦尔：冲击波
Metadata/Items/Gems/SkillGemVaalRejuvenationTotem	瓦尔：回春图腾
Metadata/Items/Gems/SkillGemVaalRighteousFire	瓦尔：正义之火
Metadata/Items/Gems/SkillGemVaalSmite	瓦尔：惩击
Metadata/Items/Gems/SkillGemVaalSpark	瓦尔：电球
Metadata/Items/Gems/SkillGemVaalSplitArrow	瓦尔：分裂箭矢
Metadata/Items/Gems/SkillGemVaalStormCall	瓦尔：风暴呼唤
Metadata/Items/Gems/SkillGemVaalSummonSkeletons	瓦尔：召唤魔侍
Metadata/Items/Gems/SkillGemVaalSweep	瓦尔：横扫
Metadata/Items/Gems/SkillGemVaalThrownWeapon	瓦尔：灵体投掷
Metadata/Items/Gems/SkillGemVaalVenomGyre	瓦尔：剧毒旋风
Metadata/Items/Gems/SkillGemVaalVolcanicFissure	瓦尔：火山裂缝
Metadata/Items/Gems/SkillGemVampiricLink	血灵羁绊
Metadata/Items/Gems/SkillGemVengeance	粉碎重拳
Metadata/Items/Gems/SkillGemVengefulCry	复仇咆哮
Metadata/Items/Gems/SkillGemVenomGyre	剧毒旋风
Metadata/Items/Gems/SkillGemVenomGyreRoyale	剧毒旋风
Metadata/Items/Gems/SkillGemVigilantStrike	戒备打击
Metadata/Items/Gems/SkillGemViperStrike	毒蛇打击
Metadata/Items/Gems/SkillGemViperStrikeRoyale	毒蛇打击
Metadata/Items/Gems/SkillGemVitality	活力
Metadata/Items/Gems/SkillGemVitalityRoyale	活力
Metadata/Items/Gems/SkillGemVoidSphere	虚空法球
Metadata/Items/Gems/SkillGemVoidSphereRoyale	虚空法球
Metadata/Items/Gems/SkillGemVolatileDead	灵体火球
Metadata/Items/Gems/SkillGemVolcanicFissure	火山裂缝
Metadata/Items/Gems/SkillGemVoltaxicBurst	雷电魔爆
Metadata/Items/Gems/SkillGemVortexMine	漩涡地雷
Metadata/Items/Gems/SkillGemVulnerability	绝望
Metadata/Items/Gems/SkillGemVulnerabilityRoyale	绝望
Metadata/Items/Gems/SkillGemWallOfForce	力场之墙
Metadata/Items/Gems/SkillGemWandTeleport	法杖传送
Metadata/Items/Gems/SkillGemWarBanner	战旗
Metadata/Items/Gems/SkillGemWarlordsMark	督军印记
Metadata/Items/Gems/SkillGemWarlordsMarkRoyale	督军印记
Metadata/Items/Gems/SkillGemWhirlingBlades	回旋之刃
Metadata/Items/Gems/SkillGemWhirlingBladesRoyale	回旋之刃
Metadata/Items/Gems/SkillGemWildStrike	野性打击
Metadata/Items/Gems/SkillGemWildStrikeRoyale	野性打击
Metadata/Items/Gems/SkillGemWinterOrb	寒冬宝珠
Metadata/Items/Gems/SkillGemWintertideBrand	冬潮烙印
Metadata/Items/Gems/SkillGemWither	死亡凋零
Metadata/Items/Gems/SkillGemWitheringStep	凋零步
Metadata/Items/Gems/SkillGemWrath	雷霆
Metadata/Items/Gems/SupportGemAddedChaosDamage	附加混沌伤害（辅）
Metadata/Items/Gems/SupportGemAddedChaosDamagePlus	附加混沌伤害（强辅）
Metadata/Items/Gems/SupportGemAddedColdDamage	附加冰霜伤害（辅）
Metadata/Items/Gems/SupportGemAddedColdDamagePlus	附加冰霜伤害（强辅）
Metadata/Items/Gems/SupportGemAddedColdDamageRoyale	附加冰霜伤害（辅）
Metadata/Items/Gems/SupportGemAddedFireDamage	附加火焰伤害（辅）
Metadata/Items/Gems/SupportGemAddedFireDamagePlus	附加火焰伤害（强辅）
Metadata/Items/Gems/SupportGemAddedLightningDamage	附加闪电伤害（辅）
Metadata/Items/Gems/SupportGemAddedLightningDamagePlus	附加闪电伤害（强辅）
Metadata/Items/Gems/SupportGemAddedLightningDamageRoyale	附加闪电伤害（辅）
Metadata/Items/Gems/SupportGemAdditionalAccuracy	额外命中（辅）
Metadata/Items/Gems/SupportGemAdditionalLevel	赋予（辅）
Metadata/Items/Gems/SupportGemAdditionalQuality	增幅（辅）
Metadata/Items/Gems/SupportGemAdditionalXP	启蒙（辅）
Metadata/Items/Gems/SupportGemAncestralCallPlus	先祖召唤（强辅）
Metadata/Items/Gems/SupportGemAnnihilation	抹灭（辅）
Metadata/Items/Gems/SupportGemArcaneSurge	秘术增强（辅）
Metadata/Items/Gems/SupportGemArchmage	大法师（辅）
Metadata/Items/Gems/SupportGemArrowNova	箭矢新星（辅）
Metadata/Items/Gems/SupportGemArrowNovaPlus	箭矢新星（强辅）
Metadata/Items/Gems/SupportGemArrowNovaRoyale	箭矢新星（辅）
Metadata/Items/Gems/SupportGemBarrage	弹幕（辅）
Metadata/Items/Gems/SupportGemBehead	斩首（辅）
Metadata/Items/Gems/SupportGemBlasphemy	诅咒光环（辅）
Metadata/Items/Gems/SupportGemBlasphemyPlus	渎神（强辅）
Metadata/Items/Gems/SupportGemBlasphemyRoyale	渎神（辅）
Metadata/Items/Gems/SupportGemBlessedCall	祝福呼唤（辅）
Metadata/Items/Gems/SupportGemBlind	致盲（辅）
Metadata/Items/Gems/SupportGemBlindRoyale	盲目（辅）
Metadata/Items/Gems/SupportGemBlockChanceReduction	减少格挡几率（辅）
Metadata/Items/Gems/SupportGemBloodMagic	赤嚣（辅）
Metadata/Items/Gems/SupportGemBloodlust	血怒（辅）
Metadata/Items/Gems/SupportGemBloodsoakedBanner	血染旗帜（辅）
Metadata/Items/Gems/SupportGemBloodthirst	血气（辅）
Metadata/Items/Gems/SupportGemBonechill	彻骨（辅）
Metadata/Items/Gems/SupportGemBonespire	白骨尖塔（辅）
Metadata/Items/Gems/SupportGemBrutality	残暴（辅）
Metadata/Items/Gems/SupportGemBrutalityPlus	残暴（强辅）
Metadata/Items/Gems/SupportGemBurningDamagePlus	增加燃烧伤害（强辅）
Metadata/Items/Gems/SupportGemCastOnCrit	暴击时施放（辅）
Metadata/Items/Gems/SupportGemCastOnCritPlus	暴击时施放（强辅）
Metadata/Items/Gems/SupportGemCastOnDamageTaken	受伤时施放（辅）
Metadata/Items/Gems/SupportGemCastOnDeath	死亡时施放（辅）
Metadata/Items/Gems/SupportGemCastOnDeathRoyale	死亡时施放（辅）
Metadata/Items/Gems/SupportGemCastOnKill	近战击败时施放（辅）
Metadata/Items/Gems/SupportGemCastOnStunned	晕眩时施放（辅）
Metadata/Items/Gems/SupportGemCastOnWardBreak	结界破碎时释放（辅）
Metadata/Items/Gems/SupportGemCastWhileChannelling	吟唱时施放（辅）
Metadata/Items/Gems/SupportGemCastWhileChannellingPlus	吟唱时施放（强辅）
Metadata/Items/Gems/SupportGemCastWhileChannellingRoyale	吟唱时施放（辅）
Metadata/Items/Gems/SupportGemChain	连锁（辅）
Metadata/Items/Gems/SupportGemChainPlus	连锁（强辅）
Metadata/Items/Gems/SupportGemChanceToBleed	几率流血（辅）
Metadata/Items/Gems/SupportGemChanceToBleedRoyale	流血几率（辅）
Metadata/Items/Gems/SupportGemChanceToFlee	几率逃跑（辅）
Metadata/Items/Gems/SupportGemChanceToIgnite	几率点燃（辅）
Metadata/Items/Gems/SupportGemChaosAttacks	凋零之触（辅）
Metadata/Items/Gems/SupportGemChargedMines	充能地雷（辅）
Metadata/Items/Gems/SupportGemCloseCombat	近战（辅）
Metadata/Items/Gems/SupportGemClusterTrap	散弹陷阱（辅）
Metadata/Items/Gems/SupportGemColdPenetration	冰霜穿透（辅）
Metadata/Items/Gems/SupportGemColdPenetrationPlus	冰霜穿透（强辅）
Metadata/Items/Gems/SupportGemColdToFire	寒冰转烈焰（辅）
Metadata/Items/Gems/SupportGemCompanionship	忠诚伙伴（辅）
Metadata/Items/Gems/SupportGemConcentratedEffect	集中效应（辅）
Metadata/Items/Gems/SupportGemConcentratedEffectRoyale	集中效应（辅）
Metadata/Items/Gems/SupportGemCongregation	亡灵大军（辅）
Metadata/Items/Gems/SupportGemControlledBlaze	精准炽炎（辅）
Metadata/Items/Gems/SupportGemControlledDestruction	精准破坏（辅）
Metadata/Items/Gems/SupportGemControlledDestructionPlus	精准破坏（强辅）
Metadata/Items/Gems/SupportGemCooldownRecovery	冷却回复（辅）
Metadata/Items/Gems/SupportGemCorruptingCry	腐化战吼（辅）
Metadata/Items/Gems/SupportGemCruelty	凌厉（辅）
Metadata/Items/Gems/SupportGemCrustaceousGrasp	冰电奔涌（辅）
Metadata/Items/Gems/SupportGemCrystalfall	水晶陨落（辅）
Metadata/Items/Gems/SupportGemCullTheWeak	弱肉强食（辅）
Metadata/Items/Gems/SupportGemCullingStrike	终结（辅）
Metadata/Items/Gems/SupportGemCurseOnHit	蛊咒（辅）
Metadata/Items/Gems/SupportGemCurseOnHitPlus	蛊咒（强辅）
Metadata/Items/Gems/SupportGemCursedGround	诅咒之地（辅）
Metadata/Items/Gems/SupportGemDamageAgainstChilled	急冻（辅）
Metadata/Items/Gems/SupportGemDeadlyAilments	致命异常状态（辅）
Metadata/Items/Gems/SupportGemDeadlyAilmentsPlus	致命异常状态（强辅）
Metadata/Items/Gems/SupportGemDeathmark	掠食（辅）
Metadata/Items/Gems/SupportGemDecay	腐蚀（辅）
Metadata/Items/Gems/SupportGemDevour	吞噬（辅）
Metadata/Items/Gems/SupportGemDivineBlessing	神圣祝福（辅）
Metadata/Items/Gems/SupportGemDivineSentinel	神圣哨兵（辅）
Metadata/Items/Gems/SupportGemEarthbreaker	裂地之灵（辅）
Metadata/Items/Gems/SupportGemEclipse	月蚀（辅）
Metadata/Items/Gems/SupportGemEdify	启发（辅）
Metadata/Items/Gems/SupportGemEfficacy	效能（辅）
Metadata/Items/Gems/SupportGemEldritchBlasphemy	古神亵渎（辅）
Metadata/Items/Gems/SupportGemElementalFocus	元素集中（辅）
Metadata/Items/Gems/SupportGemElementalFocusPlus	元素集中（强辅）
Metadata/Items/Gems/SupportGemElementalPenetration	元素穿透（辅）
Metadata/Items/Gems/SupportGemElementalProliferation	元素扩散（辅）
Metadata/Items/Gems/SupportGemEmpowerPlus	赋予（强辅）
Metadata/Items/Gems/SupportGemEnduranceChargeOnMeleeStun	近战击晕获得耐力球（辅）
Metadata/Items/Gems/SupportGemEnergyShieldLeech	能量偷取（辅）
Metadata/Items/Gems/SupportGemEnhancePlus	增幅（强辅）
Metadata/Items/Gems/SupportGemEnlightenPlus	启蒙（强辅）
Metadata/Items/Gems/SupportGemEternalBlessing	永恒祝福 （辅）
Metadata/Items/Gems/SupportGemExcommunicate	神圣驱逐（辅）
Metadata/Items/Gems/SupportGemExemplar	英勇典范（辅）
Metadata/Items/Gems/SupportGemExpertRetaliation	专擅反击（辅）
Metadata/Items/Gems/SupportGemFasterAttack	快速攻击（辅）
Metadata/Items/Gems/SupportGemFasterAttackRoyale	快速攻击（辅）
Metadata/Items/Gems/SupportGemFasterCast	快速施法（辅）
Metadata/Items/Gems/SupportGemFasterCastRoyale	快速施法（辅）
Metadata/Items/Gems/SupportGemFasterProjectiles	快速投射（辅）
Metadata/Items/Gems/SupportGemFasterProjectilesRoyale	快速投射（辅）
Metadata/Items/Gems/SupportGemFeedingFrenzy	狂噬（辅）
Metadata/Items/Gems/SupportGemFirePenetration	火焰穿透（辅）
Metadata/Items/Gems/SupportGemFirePenetrationPlus	火焰穿透（强辅）
Metadata/Items/Gems/SupportGemFissure	裂缝（辅）
Metadata/Items/Gems/SupportGemFistOfWar	战争铁拳（辅）
Metadata/Items/Gems/SupportGemFistOfWarRoyale	战争铁拳（辅）
Metadata/Items/Gems/SupportGemFlamewood	焚木烈火（辅）
Metadata/Items/Gems/SupportGemFocusedBallista	弩炮集火（辅）
Metadata/Items/Gems/SupportGemFocusedChannelling	专注吟唱（辅）
Metadata/Items/Gems/SupportGemFork	分裂（辅）
Metadata/Items/Gems/SupportGemForkPlus	分裂（强辅）
Metadata/Items/Gems/SupportGemFortify	护体（辅）
Metadata/Items/Gems/SupportGemFortifyRoyale	护体（辅）
Metadata/Items/Gems/SupportGemFoulgrasp	邪秽之握（辅）
Metadata/Items/Gems/SupportGemFrenzyChargeOnSlayingFrozenEnemy	霜咬（辅）
Metadata/Items/Gems/SupportGemFrenzyPowerOnTrapTrigger	充能陷阱（辅）
Metadata/Items/Gems/SupportGemFreshMeat	鲜肉（辅）
Metadata/Items/Gems/SupportGemFrigidBond	冰冽连接（辅）
Metadata/Items/Gems/SupportGemFrostmage	寒霜法师（辅）
Metadata/Items/Gems/SupportGemGenerosity	和善（辅）
Metadata/Items/Gems/SupportGemGenerosityPlus	和善（强辅）
Metadata/Items/Gems/SupportGemGluttony	暴食（辅）
Metadata/Items/Gems/SupportGemGreaterAncestralCall	高阶先祖召唤（辅）
Metadata/Items/Gems/SupportGemGreaterChain	高阶连锁（辅）
Metadata/Items/Gems/SupportGemGreaterDevour	高阶吞噬（辅）
Metadata/Items/Gems/SupportGemGreaterFork	高阶分裂（辅）
Metadata/Items/Gems/SupportGemGreaterKineticInstability	高阶念动失稳（辅）
Metadata/Items/Gems/SupportGemGreaterMultipleProjectiles	高阶多重投射（辅）
Metadata/Items/Gems/SupportGemGreaterMultipleProjectilesPlus	高阶多重投射（强辅）
Metadata/Items/Gems/SupportGemGreaterMultistrike	高阶多重打击（辅）
Metadata/Items/Gems/SupportGemGreaterSpellCascade	高阶多重范围施法（辅）
Metadata/Items/Gems/SupportGemGreaterSpellEcho	高阶施法回响（辅）
Metadata/Items/Gems/SupportGemGreaterUnleash	高阶释出（辅）
Metadata/Items/Gems/SupportGemGreaterVolley	高阶齐射（辅）
Metadata/Items/Gems/SupportGemGuardiansBlessing	守卫祝福（辅）
Metadata/Items/Gems/SupportGemHallow	圣化（辅）
Metadata/Items/Gems/SupportGemHandcastAnticipation	释出（辅）
Metadata/Items/Gems/SupportGemHandcastAnticipationRoyale	释出（辅）
Metadata/Items/Gems/SupportGemHandcastSpellBoost	法术凝聚（辅）
Metadata/Items/Gems/SupportGemHarrowingThrong	亡灵大军（辅）
Metadata/Items/Gems/SupportGemHexBloom	魔蛊绽放（辅）
Metadata/Items/Gems/SupportGemHexpass	魔蛊通道（辅）
Metadata/Items/Gems/SupportGemHextoad	魔蛊蟾蜍（辅）
Metadata/Items/Gems/SupportGemHighImpactMineSupport	高爆地雷（辅）
Metadata/Items/Gems/SupportGemHiveborn	裂隙虫群（辅）
Metadata/Items/Gems/SupportGemIgniteProliferation	点燃扩散（辅）
Metadata/Items/Gems/SupportGemImmolate	献祭（辅）
Metadata/Items/Gems/SupportGemImpale	穿刺（辅）
Metadata/Items/Gems/SupportGemImpendingDoom	末日将至（辅）
Metadata/Items/Gems/SupportGemImpendingDoomRoyale	末日将至（辅）
Metadata/Items/Gems/SupportGemIncreasedAreaOfEffect	增大范围（辅）
Metadata/Items/Gems/SupportGemIncreasedAreaOfEffectPlus	增大范围（强辅）
Metadata/Items/Gems/SupportGemIncreasedAreaOfEffectRoyale	增大范围（辅）
Metadata/Items/Gems/SupportGemIncreasedBurningDamage	增加燃烧伤害（辅）
Metadata/Items/Gems/SupportGemIncreasedCriticalDamage	提高暴击伤害（辅）
Metadata/Items/Gems/SupportGemIncreasedCriticalStrikes	提高暴击几率（辅）
Metadata/Items/Gems/SupportGemIncreasedCriticalStrikesRoyale	提高暴击（辅）
Metadata/Items/Gems/SupportGemIncreasedDuration	持续时间总增（辅）
Metadata/Items/Gems/SupportGemIncreasedDurationRoyale	延长时间（辅）
Metadata/Items/Gems/SupportGemInfernalLegion	炎军（辅）
Metadata/Items/Gems/SupportGemInvention	发明（辅）
Metadata/Items/Gems/SupportGemInvertTheRules	逆转规则（辅）
Metadata/Items/Gems/SupportGemIronGrip	钢铁之握（辅）
Metadata/Items/Gems/SupportGemIronWill	钢铁意志（辅）
Metadata/Items/Gems/SupportGemItemQuantity	物品数量增幅（辅）
Metadata/Items/Gems/SupportGemItemRarity	物品稀有度增幅（辅）
Metadata/Items/Gems/SupportGemKineticInstability	念动失稳（辅）
Metadata/Items/Gems/SupportGemKnockback	击退（辅）
Metadata/Items/Gems/SupportGemKnockbackRoyale	击退（辅）
Metadata/Items/Gems/SupportGemLesserMultipleProjectiles	多重投射（辅）
Metadata/Items/Gems/SupportGemLesserMultipleProjectilesRoyale	多重投射（辅）
Metadata/Items/Gems/SupportGemLesserPoison	低阶毒化（辅）
Metadata/Items/Gems/SupportGemLethalDose	致死剂量（辅）
Metadata/Items/Gems/SupportGemLifeGainOnHit	击中生命回复（辅）
Metadata/Items/Gems/SupportGemLifeLeech	生命偷取（辅）
Metadata/Items/Gems/SupportGemLifetap	赤炼（辅）
Metadata/Items/Gems/SupportGemLifetapRoyale	赤炼（辅）
Metadata/Items/Gems/SupportGemLightningPenetration	闪电穿透（辅）
Metadata/Items/Gems/SupportGemLightningPenetrationPlus	闪电穿透（强辅）
Metadata/Items/Gems/SupportGemLivingLightning	活体闪电（辅）
Metadata/Items/Gems/SupportGemLocusMine	核心地雷（辅）
Metadata/Items/Gems/SupportGemMachinations	诡诈阴谋（辅）
Metadata/Items/Gems/SupportGemMagnetism	磁力（辅）
Metadata/Items/Gems/SupportGemMaim	瘫痪（辅）
Metadata/Items/Gems/SupportGemMaimRoyale	瘫痪（辅）
Metadata/Items/Gems/SupportGemManaLeech	魔力偷取（辅）
Metadata/Items/Gems/SupportGemManaforgedArrows	法铸箭矢（辅）
Metadata/Items/Gems/SupportGemMarkOnHit	击中时施加印记（辅）
Metadata/Items/Gems/SupportGemMeatShield	肉盾（辅）
Metadata/Items/Gems/SupportGemMeleeDamageOnFullLife	满血伤害（辅）
Metadata/Items/Gems/SupportGemMeleePhysicalDamage	近战物理伤害（辅）
Metadata/Items/Gems/SupportGemMeleePhysicalDamagePlus	近战物理伤害（强辅）
Metadata/Items/Gems/SupportGemMeleeSplash	近战伤害扩散（辅）
Metadata/Items/Gems/SupportGemMeleeSplashPlus	近战伤害扩散（强辅）
Metadata/Items/Gems/SupportGemMeleeSplashRoyale	近战伤害扩散（辅）
Metadata/Items/Gems/SupportGemMinefield	地雷网（辅）
Metadata/Items/Gems/SupportGemMinionDamage	召唤生物伤害（辅）
Metadata/Items/Gems/SupportGemMinionDamagePlus	召唤生物伤害（强辅）
Metadata/Items/Gems/SupportGemMinionLife	召唤生物生命（辅）
Metadata/Items/Gems/SupportGemMinionPact	神圣宗派（辅）
Metadata/Items/Gems/SupportGemMinionSpeed	召唤生物速度（辅）
Metadata/Items/Gems/SupportGemMirageArcher	幻影射手（辅）
Metadata/Items/Gems/SupportGemMultiTotem	多重图腾（辅）
Metadata/Items/Gems/SupportGemMultiTotemRoyale	多重图腾（辅）
Metadata/Items/Gems/SupportGemMultiTrap	多重陷阱（辅）
Metadata/Items/Gems/SupportGemMulticast	施法回响（辅）
Metadata/Items/Gems/SupportGemMulticastRoyale	法术回响（辅）
Metadata/Items/Gems/SupportGemMultistrike	多重打击（辅）
Metadata/Items/Gems/SupportGemMultistrikePlus	多重打击（强辅）
Metadata/Items/Gems/SupportGemMultistrikeRoyale	多重打击（辅）
Metadata/Items/Gems/SupportGemNightblade	夜刃（辅）
Metadata/Items/Gems/SupportGemOnslaught	动量（辅）
Metadata/Items/Gems/SupportGemOnslaughtOnSlayingShockedEnemy	闪电支配（辅）
Metadata/Items/Gems/SupportGemOvercharge	过载（辅）
Metadata/Items/Gems/SupportGemOverexertion	超能增助（辅）
Metadata/Items/Gems/SupportGemOverheat	过热（辅）
Metadata/Items/Gems/SupportGemOverloadedIntensity	过载强度（辅）
Metadata/Items/Gems/SupportGemPacifism	和平主义（辅）
Metadata/Items/Gems/SupportGemParallelProjectiles	齐射（辅）
Metadata/Items/Gems/SupportGemParallelProjectilesRoyale	齐射（辅）
Metadata/Items/Gems/SupportGemPhysicalProjectileAttackDamage	邪恶投掷（辅）
Metadata/Items/Gems/SupportGemPhysicalToLightning	物理转闪电（辅）
Metadata/Items/Gems/SupportGemPierce	穿透（辅）
Metadata/Items/Gems/SupportGemPinpoint	会心一击（辅）
Metadata/Items/Gems/SupportGemPointBlank	零点射击（辅）
Metadata/Items/Gems/SupportGemPointBlankRoyale	零点射击（辅）
Metadata/Items/Gems/SupportGemPoison	毒化（辅）
Metadata/Items/Gems/SupportGemPowerChargeOnCrit	暴击获得暴击球（辅）
Metadata/Items/Gems/SupportGemPrismaticBurst	棱光魔爆（辅）
Metadata/Items/Gems/SupportGemPulverise	粉碎（辅）
Metadata/Items/Gems/SupportGemPyre	燃焰（辅）
Metadata/Items/Gems/SupportGemRage	怒火（辅）
Metadata/Items/Gems/SupportGemRageRoyale	怒火（辅）
Metadata/Items/Gems/SupportGemRangedAttackTotem	弩炮图腾（辅）
Metadata/Items/Gems/SupportGemRangedAttackTotemRoyale	弩炮图腾（辅）
Metadata/Items/Gems/SupportGemRapidDecay	极速腐化（辅）
Metadata/Items/Gems/SupportGemReducedDuration	持续时间总降（辅）
Metadata/Items/Gems/SupportGemReducedDurationRoyale	缩短时间（辅）
Metadata/Items/Gems/SupportGemReducedMana	启迪（辅）
Metadata/Items/Gems/SupportGemRemoteMine	链爆地雷（辅）
Metadata/Items/Gems/SupportGemReturningProjectiles	投射物归返（辅）
Metadata/Items/Gems/SupportGemRupture	残破（辅）
Metadata/Items/Gems/SupportGemRuthless	无情（辅）
Metadata/Items/Gems/SupportGemSacredWisps	圣洁鬼灵（辅）
Metadata/Items/Gems/SupportGemSacrifice	牺牲（辅）
Metadata/Items/Gems/SupportGemSadism	凌虐（辅）
Metadata/Items/Gems/SupportGemScornfulHerald	蔑视使者（辅）
Metadata/Items/Gems/SupportGemSecondWind	助力之风（辅）
Metadata/Items/Gems/SupportGemSecondWindRoyale	助力之风（辅）
Metadata/Items/Gems/SupportGemShockwave	震波（辅）
Metadata/Items/Gems/SupportGemSlowerProjectiles	投射物减速（辅）
Metadata/Items/Gems/SupportGemSpellCascade	多重范围施法（辅）
Metadata/Items/Gems/SupportGemSpellCascadePlus	多重范围施法（强辅）
Metadata/Items/Gems/SupportGemSpellCascadeRoyale	多重范围施法（辅）
Metadata/Items/Gems/SupportGemSpellEchoPlus	施法回响（强辅）
Metadata/Items/Gems/SupportGemSpellTotem	法术图腾（辅）
Metadata/Items/Gems/SupportGemSpellTotemRoyale	法术图腾（辅）
Metadata/Items/Gems/SupportGemSpellblade	碎影魔刃（辅）
Metadata/Items/Gems/SupportGemSpiritStrike	先祖召唤（辅）
Metadata/Items/Gems/SupportGemSpiritStrikeRoyale	先祖召唤（辅）
Metadata/Items/Gems/SupportGemSplit	投射物分裂（辅）
Metadata/Items/Gems/SupportGemStormBarrier	灌能吟唱（辅）
Metadata/Items/Gems/SupportGemStun	击晕（辅）
Metadata/Items/Gems/SupportGemStunRoyale	眩晕（辅）
Metadata/Items/Gems/SupportGemSummonElementalResistance	元素大军（辅）
Metadata/Items/Gems/SupportGemSummonGhostOnKill	召唤幻影（辅）
Metadata/Items/Gems/SupportGemSummonGhostOnKillRoyale	召唤幻影（辅）
Metadata/Items/Gems/SupportGemSwiftAfflictionPlus	极速腐化（强辅）
Metadata/Items/Gems/SupportGemSwiftAssembly	迅整（辅）
Metadata/Items/Gems/SupportGemSwiftbrand	迅猛烙印（辅）
Metadata/Items/Gems/SupportGemTemporaryForTutorial	低阶减小魔力消耗（辅）
Metadata/Items/Gems/SupportGemTransfusion	渗透（辅）
Metadata/Items/Gems/SupportGemTrap	陷阱（辅）
Metadata/Items/Gems/SupportGemTrapAndMineDamage	陷阱及地雷伤害（辅）
Metadata/Items/Gems/SupportGemTrapCooldown	陷阱冷却（辅）
Metadata/Items/Gems/SupportGemTrapCooldownRoyale	高级陷阱（辅）
Metadata/Items/Gems/SupportGemTrapRoyale	陷阱（辅）
Metadata/Items/Gems/SupportGemTrauma	内伤（辅）
Metadata/Items/Gems/SupportGemTrinity	三位一体（辅）
Metadata/Items/Gems/SupportGemUnboundAilments	异常爆发（辅）
Metadata/Items/Gems/SupportGemUnboundAilmentsPlus	异常爆发（强辅）
Metadata/Items/Gems/SupportGemUnholyTrinity	不洁三体（辅）
Metadata/Items/Gems/SupportGemUnleashPlus	释出（强辅）
Metadata/Items/Gems/SupportGemUrgentOrders	紧急号令（辅）
Metadata/Items/Gems/SupportGemVaalSacrifice	瓦尔献祭（辅）
Metadata/Items/Gems/SupportGemVaalSoulHarvesting	瓦尔：灵魂收割
Metadata/Items/Gems/SupportGemVaalTemptation	瓦尔诱惑（辅）
Metadata/Items/Gems/SupportGemViciousProjectilesPlus	邪恶投掷（强辅）
Metadata/Items/Gems/SupportGemVileToxins	猛毒（辅）
Metadata/Items/Gems/SupportGemVoidManipulation	虚空操纵（辅）
Metadata/Items/Gems/SupportGemVoidManipulationPlus	虚空操纵（强辅）
Metadata/Items/Gems/SupportGemVoidShockwave	虚空震波（辅）
Metadata/Items/Gems/SupportGemVoidstorm	虚空风暴（辅）
Metadata/Items/Gems/SupportGemVolatility	无常（辅）
Metadata/Items/Gems/SupportGemWard	结界（辅）
Metadata/Items/Gems/SupportGemWeaponElementalDamage	武器元素伤害（辅）
Metadata/Items/Gems/SupportGemWeaponElementalDamagePlus	武器元素伤害（强辅）
Metadata/Items/Gems/SupportGemWindburst	风爆术（辅）
Minefield Support	地雷网（辅）
Minion Damage Support	召唤生物伤害（辅）
Minion Life Support	召唤生物生命（辅）
Minion Speed Support	召唤生物速度（辅）
Mirage Archer Support	幻影射手（辅）
Mirror Arrow	魅影射击
Molten Shell	熔岩护盾
Molten Strike	熔岩之击
Momentum Support	动量（辅）
More Duration Support	持续时间总增（辅）
Multiple Projectiles Support	多重投射（辅）
Multiple Totems Support	多重图腾（辅）
Multiple Traps Support	多重陷阱（辅）
Multistrike Support	多重打击（辅）
New Blade Vortex	新飞刃风暴
New Shock Nova	新式闪电新星
NewPunishment	新惩戒
Nightblade Support	夜刃（辅）
Orb of Storms	风暴漩涡
Overcharge Support	过载（辅）
Overexertion Support	超能增助（辅）
Overheat Support	过热（辅）
Overloaded Intensity Support	过载强度（辅）
Pacifism Support	和平主义（辅）
Pact of Beidat	贝达特契约
Pact of Ghorr	咕尔契约
Pact of K'Tash	科塔席契约
Pact of Lycia	莉西娅契约
Penance Brand	忏悔烙印
Perforate	凿击
Pestilent Strike	致疫打击
Petrified Blood	赤血凝结
Phase Run	暗影迷踪
Physical to Lightning Support	物理转闪电（辅）
Pierce Support	穿透（辅）
Pinpoint Support	会心一击（辅）
Plague Bearer	灾难使徒
Playtest Attack	无穷之击
Playtest Slam	无穷猛击
Playtest Spell	无穷法术
Poacher's Mark	盗猎者印记
Point Blank Support	零点射击（辅）
Poisonous Concoction	毒爆灵药
Portal	时空之门
Power Charge On Critical Support	暴击获得暴击球（辅）
Power Siphon	力量抽取
Precision	精准
Predator Support	掠食（辅）
Pride	尊严
Prismatic Burst Support	棱光魔爆（辅）
Protective Link	防御羁绊
Pulverise Support	粉碎（辅）
Puncture	放血
Punishment	惩戒
Purifying Flame	净化烈焰
Purity of Elements	元素净化
Purity of Fire	火焰净化
Purity of Ice	冰霜净化
Purity of Lightning	闪电净化
Pyre Support	燃焰（辅）
Pyroclast Mine	火屑地雷
Quickstep	疾步
Rage Support	怒火（辅）
Rage Vortex	怒火漩涡
Rain of Arrows	箭雨
Raise Spectre	召唤灵体
Raise Zombie	魔卫复苏
Rallying Cry	激励战吼
Reap	绝命之镰
Reave	冲击波
Rejuvenation Totem	回春图腾
Rending Steel	裂肉铁刃
Returning Projectiles Support	投射物归返（辅）
Righteous Fire	正义之火
Righteous Lightning	正义怒雷
Riptide	激流
Rolling Magma	熔岩奔涌
Rupture Support	残破（辅）
Ruthless Support	无情（辅）
Sacred Wisps Support	圣洁鬼灵（辅）
Sacrifice Support	牺牲（辅）
Sadism Support	凌虐（辅）
Scorching Ray	灼热光线
Scornful Herald Support	蔑视使者（辅）
Scourge Arrow	天灾之箭
Searing Bond	灼热连接
Second Wind Support	助力之风（辅）
Seismic Cry	震地战吼
Seismic Trap	震波陷阱
Shadow Blades	幻影之刃
Shattering Steel	破碎铁刃
Shield Charge	重盾冲锋
Shield Crush	盾牌碾压
Shield of Light	光明之盾
Shock Nova	闪电新星
Shockwave Support	震波（辅）
Shockwave Totem	震波图腾
Shrapnel Ballista	散射弩炮
Siege Ballista	攻城炮台
Sigil of Power	威能法印
Siphoning Trap	虹吸陷阱
Slower Projectiles Support	投射物减速（辅）
Smite	惩击
Smoke Mine	烟雾地雷
Snipe	狙击
Sniper's Mark	狙击印记
Somatic Shell	念动壁垒
Soul Link	灵魂羁绊
Soulrend	裂魂术
Spark	电球
Spectral Helix	灵幻旋斩
Spectral Shield Throw	灵盾投掷
Spectral Spinning Weapon	灵体武器
Spectral Throw	灵体投掷
Spell Cascade Support	多重范围施法（辅）
Spell Echo Support	施法回响（辅）
Spell Totem Support	法术图腾（辅）
Spellblade Support	碎影魔刃（辅）
Spellslinger	法术节魔
Spirit Offering	灵魂奉献
Split Arrow	分裂箭矢
Split Projectiles Support	投射物分裂（辅）
Splitting Steel	分裂钢刃
Static Strike	充能打击
Static Tether	静电锁链
Steelskin	钢铁之肤
Storm Brand	风暴烙印
Storm Burst	裂风雷球
Storm Call	风暴呼唤
Storm Rain	暴雨箭
Stormbind	缚雷之纹
Stormblast Mine	雷暴地雷
Stun Support	击晕（辅）
Summon Carrion Golem	召唤腐化魔像
Summon Chaos Golem	召唤混沌魔像
Summon Flame Golem	召唤烈焰魔像
Summon Holy Relic	召唤圣物
Summon Ice Golem	召唤寒冰魔像
Summon Lightning Golem	召唤闪电魔像
Summon Phantasm Support	召唤幻影（辅）
Summon Raging Spirit	召唤愤怒狂灵
Summon Reaper	召唤追命死灵
Summon Skeletons	召唤魔侍
Summon Skitterbots	召唤飞掠者
Summon Stone Golem	召唤巨石魔像
Sunder	大地震击
Sweep	横扫
Swift Affliction Support	极速腐化（辅）
Swift Assembly Support	迅整（辅）
Swiftbrand Support	迅猛烙印（辅）
Swordstorm	落刃风暴
Tectonic Slam	破釜一击
Tempest Shield	暴风之盾
Temporal Chains	时空锁链
Temporal Rift	时空裂隙
Thunderstorm	雷霆风暴
Tornado	龙卷旋风
Tornado Shot	龙卷射击
Touch of God	天谴之拳
Toxic Rain	毒雨
Transfusion Support	渗透（辅）
Trap Support	陷阱（辅）
Trap and Mine Damage Support	陷阱及地雷伤害（辅）
Trauma Support	内伤（辅）
Trinity Support	三位一体（辅）
Unbound Ailments Support	异常爆发（辅）
Unearth	亵渎之矛
Unholy Trinity Support	不洁三体（辅）
Unleash Support	释出（辅）
Urgent Orders Support	紧急号令（辅）
Vaal Absolution	瓦尔：赦罪
Vaal Ancestral Warchief	瓦尔：先祖战士长
Vaal Animate Weapon	瓦尔：幻化武器
Vaal Arc	瓦尔：电弧
Vaal Arctic Armour	瓦尔：极地装甲
Vaal Blade Flurry	瓦尔：刀刃乱舞
Vaal Blade Vortex	瓦尔：飞刃风暴
Vaal Blight	瓦尔：枯萎
Vaal Breach	瓦尔：裂隙
Vaal Burning Arrow	瓦尔：燃烧箭矢
Vaal Caustic Arrow	瓦尔：腐蚀箭矢
Vaal Clarity	瓦尔：清晰
Vaal Cleave	瓦尔：劈砍
Vaal Cold Snap	瓦尔：霜暴
Vaal Cyclone	瓦尔：旋风斩
Vaal Detonate Dead	瓦尔：爆灵术
Vaal Discipline	瓦尔：纪律
Vaal Domination	瓦尔：霸气之击
Vaal Double Strike	瓦尔：双重打击
Vaal Earthquake	瓦尔：震地
Vaal FireTrap	瓦尔：火焰陷阱
Vaal Fireball	瓦尔：火球
Vaal Firestorm	瓦尔：烈炎风暴
Vaal Flameblast	瓦尔：烈焰爆破
Vaal Flesh Offering	瓦尔：血肉奉献
Vaal Flicker Strike	瓦尔：闪现打击
Vaal Glacial Hammer	瓦尔：冰霜之锤
Vaal Grace	瓦尔：优雅
Vaal Ground Slam	瓦尔：裂地之击
Vaal Haste	瓦尔：迅捷
Vaal Heavy Strike	瓦尔：重击
Vaal Ice Nova	瓦尔：冰霜新星
Vaal Ice Shot	瓦尔：冰霜射击
Vaal Immortal Call	瓦尔：不朽怒嚎
Vaal Impurity of Fire	瓦尔：不净之火
Vaal Impurity of Ice	瓦尔：不净之冰
Vaal Impurity of Lightning	瓦尔：不净之雷
Vaal Lightning Arrow	瓦尔：闪电箭矢
Vaal Lightning Strike	瓦尔：闪电打击
Vaal Lightning Trap	瓦尔：闪电陷阱
Vaal Lightning Warp	瓦尔：闪电传送
Vaal Molten Shell	瓦尔：熔岩护盾
Vaal Molten Strike	瓦尔：熔岩之击
Vaal Power Siphon	瓦尔：力量抽取
Vaal Rain of Arrows	瓦尔：箭雨
Vaal Reap	瓦尔：绝命之镰
Vaal Reave	瓦尔：冲击波
Vaal Rejuvenation Totem	瓦尔：回春图腾
Vaal Righteous Fire	瓦尔：正义之火
Vaal Sacrifice Support	瓦尔献祭（辅）
Vaal Smite	瓦尔：惩击
Vaal Soul Harvesting	瓦尔：灵魂收割
Vaal Spark	瓦尔：电球
Vaal Spectral Throw	瓦尔：灵体投掷
Vaal Split Arrow	瓦尔：分裂箭矢
Vaal Storm Call	瓦尔：风暴呼唤
Vaal Summon Skeletons	瓦尔：召唤魔侍
Vaal Sweep	瓦尔：横扫
Vaal Temptation Support	瓦尔诱惑（辅）
Vaal Venom Gyre	瓦尔：剧毒旋风
Vaal Volcanic Fissure	瓦尔：火山裂缝
Vampiric Link	血灵羁绊
Vengeful Cry	复仇咆哮
Venom Gyre	剧毒旋风
Vicious Projectiles Support	邪恶投掷（辅）
Vigilant Strike	戒备打击
Vile Toxins Support	猛毒（辅）
Viper Strike	毒蛇打击
Vitality	活力
Void Manipulation Support	虚空操纵（辅）
Void Shockwave Support	虚空震波（辅）
Void Sphere	虚空法球
Voidstorm Support	虚空风暴（辅）
Volatile Dead	灵体火球
Volatility Support	无常（辅）
Volcanic Fissure	火山裂缝
Volley Support	齐射（辅）
Voltaxic Burst	雷电魔爆
Vortex	漩涡
Vortex Mine	漩涡地雷
Vulnerability	脆弱
Wall of Force	力场之墙
Wand Teleport	法杖传送
War Banner	战旗
Ward Support	结界（辅）
Warlord's Mark	督军印记
Wave of Conviction	定罪波
Whirling Blades	回旋之刃
Wild Strike	野性打击
Wildfire	地狱火群
Windburst Support	风爆术（辅）
Winter Orb	寒冬宝珠
Wintertide Brand	冬潮烙印
Wither	死亡凋零
Withering Step	凋零步
Withering Touch Support	凋零之触（辅）
Wrath	雷霆
Zealotry	奋锐光环
[DNT] Call of the Wild	野性呼唤
";

    const string Own = @"
The Drowned Colossus	溺没巨像
";

    static Dictionary<string, string>? areas, monsters, gems;
    static readonly Dictionary<string, string> own = Split(Own);

    /// <summary>The Chinese name of area, or null when the tables do not carry it.</summary>
    internal static string? Area(string key)
    {
        if (areas is null) areas = Split(Areas);
        return areas.TryGetValue(key, out string? name) ? name : own.TryGetValue(key, out string? mine) ? mine : null;
    }

    /// <summary>The Chinese name of monster, or null when the tables do not carry it.</summary>
    internal static string? Monster(string key)
    {
        if (monsters is null) monsters = Split(Monsters);
        return monsters.TryGetValue(key, out string? name) ? name : own.TryGetValue(key, out string? mine) ? mine : null;
    }

    /// <summary>The Chinese name of gem, or null when the tables do not carry it.</summary>
    internal static string? Gem(string key)
    {
        if (gems is null) gems = Split(Gems);
        return gems.TryGetValue(key, out string? name) ? name : own.TryGetValue(key, out string? mine) ? mine : null;
    }

    static Dictionary<string, string> Split(string raw)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string line in raw.Split('\n'))
        {
            int tab = line.IndexOf('\t');
            if (tab <= 0) continue;
            map[line[..tab]] = line[(tab + 1)..];
        }
        return map;
    }
}

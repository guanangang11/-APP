using System;
using System.Collections.Generic;
using UnityEngine;
using ChuanYue.Mahjong;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ChuanYue.App
{
    /// <summary>
    /// 玩法规则 / 人机 / 分控纯 C# 自测。
    /// 不依赖 UnityEditor：核心是纯静态方法，可在编辑器菜单或运行时调用；
    /// GameManager 不引用它。换三张不在本轮范围，不测。
    /// </summary>
    public static class RulesTest
    {
        private static int _passed;
        private static int _failed;
        private static List<string> _failures = new List<string>();

#if UNITY_EDITOR
        [MenuItem("川悦麻将/运行规则自测")]
        public static void RunFromMenu() { RunAll(); }
#endif

        /// <summary>运行全部自测，返回汇总文本并输出到 Console。</summary>
        public static string RunAll()
        {
            _passed = 0;
            _failed = 0;
            _failures.Clear();
            TestSevenPairs();
            TestQingYiSe();
            TestQingQiDui();
            TestJinGouDiao();
            TestDaDanDiao();
            TestDaiYaoJiu();
            TestGangFlower();
            TestHighFan();
            TestGangPayments();
            TestTenpaiAndHuaZhu();
            TestHuaZhuSettlement();
            TestQiangGang();
            TestFenKongPersistence();
            TestFenKongV2();
            TestBotPersonality();
            string summary = string.Format("规则自测：通过 {0}，失败 {1}", _passed, _failed);
            if (_failed > 0)
                summary += "\n失败项：\n" + string.Join("\n", _failures.ToArray());
            Debug.Log(summary);
            return summary;
        }

        private static void Check(bool cond, string name)
        {
            if (cond) _passed++;
            else
            {
                _failed++;
                _failures.Add(name);
                Debug.LogError("[RulesTest] FAIL: " + name);
            }
        }

        private static void Eq(int actual, int expected, string name)
        {
            Check(actual == expected, name + "（期望 " + expected + "，实际 " + actual + "）");
        }

        private static int[] Counts(params int[] tiles)
        {
            var c = new int[Tile.Kinds];
            foreach (int t in tiles) c[t]++;
            return c;
        }

        private static int[] AddTile(int[] counts, int tile)
        {
            var c = (int[])counts.Clone();
            c[tile]++;
            return c;
        }

        // 万1=0 万2=1 万3=2 万4=3 万5=4 万6=5 万7=6 万8=7 万9=8
        // 条1=9 条2=10 条3=11 条4=12 条5=13 条6=14 条7=15 条8=16 条9=17
        // 筒1=18 筒2=19 筒3=20 筒4=21 筒5=22 筒6=23 筒7=24 筒8=25 筒9=26

        private static void TestSevenPairs()
        {
            // 七对：万1/条2/筒3/万4/条5/筒6/万7 各一对。
            int[] c = Counts(0, 0, 10, 10, 20, 20, 3, 3, 13, 13, 23, 23, 6, 6);
            Check(MahjongRules.IsSevenPairs(c), "七对判定");
            Eq(MahjongRules.Fan(c, false, GangKind.None), 2, "七对番数");
            Eq(MahjongRules.Fan(c, true, GangKind.None), 3, "七对自摸番数");
        }

        private static void TestQingYiSe()
        {
            // 清一色：万 1-2-3、4-5-6、7-8-9、5-5-5、9-9。
            int[] c = Counts(0, 1, 2, 3, 4, 5, 6, 7, 8, 4, 4, 4, 8, 8);
            Check(MahjongRules.IsAllOneSuit(c), "清一色判定");
            Eq(MahjongRules.Fan(c, false, GangKind.None), 2, "清一色番数");
        }

        private static void TestQingQiDui()
        {
            // 清七对：万 1-7 各一对。
            int[] c = Counts(0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6);
            Check(MahjongRules.IsSevenPairs(c), "清七对七对判定");
            Check(MahjongRules.IsAllOneSuit(c), "清七对清一色判定");
            Eq(MahjongRules.Fan(c, false, GangKind.None), 4, "清七对番数");
        }

        private static void TestJinGouDiao()
        {
            // 金钩钓：万 1-2-3、4-5-6、条 1-1-1、筒 9-9-9，单钓万 9。
            int[] c = Counts(0, 1, 2, 3, 4, 5, 9, 9, 9, 26, 26, 26, 8, 8);
            Check(MahjongRules.IsSingleWait(c, 8), "金钩钓单钓判定");
            Eq(MahjongRules.Fan(c, false, GangKind.None, 8, false), 2, "金钩钓番数");
            Check(MahjongRules.FanTypes(c, false, GangKind.None, 8, false).Contains("金钩钓"), "金钩钓番型");
        }

        private static void TestDaDanDiao()
        {
            // 大单钓：万 1-1-1、万 9-9-9、条 5-5-5、筒 5-5-5，单钓万 2。
            int[] c = Counts(0, 0, 0, 8, 8, 8, 13, 13, 13, 22, 22, 22, 1, 1);
            Check(MahjongRules.IsPengPengHu(c), "大单钓碰碰胡判定");
            Check(MahjongRules.IsSingleWait(c, 1), "大单钓单钓判定");
            Eq(MahjongRules.Fan(c, false, GangKind.None, 1, false), 4, "大单钓番数");
        }

        private static void TestDaiYaoJiu()
        {
            // 带幺九：万 1-1-1、万 9-9-9、条 1-1-1、条 9-9-9，单钓筒 1。
            int[] c = Counts(0, 0, 0, 8, 8, 8, 9, 9, 9, 17, 17, 17, 18, 18);
            Check(MahjongRules.IsDaiYaoJiu(c), "带幺九判定");
            Check(MahjongRules.IsPengPengHu(c), "带幺九碰碰胡判定");
            // 碰碰胡 2 + 带幺九 1 + 金钩钓 1 + 大单钓 1 = 5。
            Eq(MahjongRules.Fan(c, false, GangKind.None, 18, false), 5, "带幺九番数");
            var types = MahjongRules.FanTypes(c, false, GangKind.None, 18, false);
            Check(types.Contains("带幺九"), "带幺九番型");
            Check(types.Contains("大单钓"), "带幺九大单钓番型");
        }

        private static void TestGangFlower()
        {
            // 杠上花：万 1-2-3、4-5-6、条 2-3-4、筒 5-6-7、万 9-9；胡筒 7（补牌，非单钓）。
            int[] c = Counts(0, 1, 2, 3, 4, 5, 10, 11, 12, 22, 23, 24, 8, 8);
            Eq(MahjongRules.Fan(c, true, GangKind.None, 24, true), 3, "杠上花番数");
            var types = MahjongRules.FanTypes(c, true, GangKind.None, 24, true);
            Check(types.Contains("杠上花"), "杠上花番型");
            Check(types.Contains("自摸"), "杠上花自摸番型");
            Check(!types.Contains("金钩钓"), "杠上花非金钩钓");
        }

        private static void TestHighFan()
        {
            // 高番：大单钓手牌 + 自摸 + 杠上花 = 碰碰胡 2 + 金钩钓 1 + 大单钓 1 + 自摸 1 + 杠上花 1 = 6。
            int[] c = Counts(0, 0, 0, 8, 8, 8, 13, 13, 13, 22, 22, 22, 1, 1);
            Eq(MahjongRules.Fan(c, true, GangKind.None, 1, true), 6, "高番 6 番");
            Check(MahjongRules.Fan(c, true, GangKind.None, 1, true) <= MahjongRules.MaxFan, "番数不超过 8 封顶");
        }

        private static void TestGangPayments()
        {
            Eq(MahjongRules.GangScore(GangKind.ZhiGang), 2, "直杠 2 番");
            Eq(MahjongRules.GangScore(GangKind.WanGang), 2, "弯杠 2 番");
            Eq(MahjongRules.GangScore(GangKind.AnGang), 2, "暗杠 2 番");
            int[] zhi = MahjongRules.GangPayments(GangKind.ZhiGang, 1, 0);
            Eq(zhi[0], 2, "直杠点杠者付 2 番");
            Eq(zhi[1], 0, "直杠杠牌者不付");
            Eq(zhi[2], 0, "直杠无关者不付");
            int[] wan = MahjongRules.GangPayments(GangKind.WanGang, 2, -1);
            Eq(wan[0], 2, "弯杠其余家付");
            Eq(wan[1], 2, "弯杠其余家付 2");
            Eq(wan[2], 0, "弯杠杠牌者不付");
            Eq(wan[3], 2, "弯杠其余家付 3");
            int[] an = MahjongRules.GangPayments(GangKind.AnGang, 3, -1);
            Eq(an[0], 2, "暗杠其余家付");
            Eq(an[3], 0, "暗杠杠牌者不付");
        }

        private static void TestTenpaiAndHuaZhu()
        {
            // 听牌：万 1-9、筒 5-5-5，单张筒 9，听筒 9，定缺条。
            int[] tenpai = Counts(0, 1, 2, 3, 4, 5, 6, 7, 8, 22, 22, 22, 26);
            Check(MahjongRules.IsTenpai(tenpai, 1), "听牌判定");
            Check(!MahjongRules.IsHuaZhu(tenpai, 1), "听牌者非花猪");
            // 花猪：定缺万，手里有万。
            int[] huaZhu = Counts(0, 1, 2, 3, 4, 5, 9, 10, 11, 18, 19, 20, 8);
            Check(MahjongRules.IsHuaZhu(huaZhu, 0), "花猪判定");
            // 未听牌：全是孤张。
            int[] noTenpai = Counts(9, 11, 13, 15, 17, 10, 12, 14, 16, 19, 21, 23, 25);
            Check(!MahjongRules.IsTenpai(noTenpai, 0), "未听牌判定");
            Check(!MahjongRules.IsHuaZhu(noTenpai, 0), "未听牌者非花猪");
        }

        private static void TestHuaZhuSettlement()
        {
            // 0 号花猪（定缺万，手里有万）；1 号听牌（定缺条，听筒 9）；
            // 2 号听牌（定缺筒，听万 9）；3 号未听牌非花猪（定缺万）。
            int[][] all = new int[4][];
            all[0] = Counts(0, 1, 2, 3, 4, 5, 9, 10, 11, 18, 19, 20, 8);
            all[1] = Counts(0, 1, 2, 3, 4, 5, 6, 7, 8, 22, 22, 22, 26);
            all[2] = Counts(0, 1, 2, 3, 4, 5, 10, 11, 12, 13, 14, 15, 8);
            all[3] = Counts(9, 11, 13, 15, 17, 10, 12, 14, 16, 19, 21, 23, 25);
            int[] missing = { 0, 1, 2, 0 };
            bool[] hasHu = { false, false, false, false };
            // 1、2 号听牌最高番均为 2（平胡 1 + 金钩钓 1）。
            Eq(MahjongRules.BestFan(all[1], 1), 2, "查叫最高番 1 号");
            Eq(MahjongRules.BestFan(all[2], 2), 2, "查叫最高番 2 号");
            var d = MahjongRules.SettleEndWall(all, missing, hasHu);
            Eq(d[0].huaZhu, -6, "花猪赔付 -6 番");
            Eq(d[0].chaJiao, 0, "花猪不赔查叫");
            Eq(d[1].chaJiao, 2, "听牌者查叫收入");
            Eq(d[1].huaZhu, 2, "听牌者花猪收入");
            Eq(d[2].chaJiao, 2, "听牌者 2 查叫收入");
            Eq(d[3].chaJiao, -4, "未听牌者查叫赔付 -4 番");
            Eq(d[3].huaZhu, 2, "未听牌者花猪收入");
            int sum = 0;
            for (int i = 0; i < 4; i++) sum += d[i].total;
            Eq(sum, 0, "查叫/查花猪收支平衡");
        }

        private static void TestQiangGang()
        {
            // 抢杠：听牌手牌 + 弯杠的那张牌能胡；番数按自摸计（比点炮多 1 番）。
            int[] tenpai = Counts(0, 1, 2, 3, 4, 5, 6, 7, 8, 22, 22, 22, 26);
            int[] completed = AddTile(tenpai, 26);
            Check(MahjongRules.IsHu(completed), "抢杠能胡判定");
            int fanDian = MahjongRules.Fan(completed, false, GangKind.None, 26, false);
            int fanZiMo = MahjongRules.Fan(completed, true, GangKind.None, 26, false);
            Eq(fanZiMo, fanDian + 1, "抢杠按自摸计");
        }

        private static void TestFenKongPersistence()
        {
            var fk = new FenKong();
            fk.Restore(5, 3, 0);
            Eq(fk.GamesPlayed, 5, "分控恢复局数");
            Eq(fk.ConsecutiveWins, 3, "分控恢复连胜");
            Eq(fk.Bias, -1, "3 连胜 Bias -1");
            Check(Math.Abs(fk.BotAggression() - 1.0f) < 0.001f, "Bias -1 攻击系数 1.0");
            fk.RecordResult(false, 0);
            Eq(fk.ConsecutiveWins, 0, "输后连胜清零");
            Eq(fk.ConsecutiveLosses, 1, "输后连败 +1");
            var fkNew = new FenKong();
            Eq(fkNew.Bias, 2, "新手 Bias 2");
            Check(Math.Abs(fkNew.BotAggression() - 0.75f) < 0.001f, "新手攻击系数 0.75");
            var fkHard = new FenKong();
            fkHard.Restore(10, 5, 0);
            Eq(fkHard.Bias, -2, "5 连胜 Bias -2");
            Check(Math.Abs(fkHard.BotAggression() - 1.15f) < 0.001f, "连胜攻击系数 1.15");
            Check(ProfileStore.FenKongGamesKey == "cy_fk_games", "分控局数键名");
            Check(ProfileStore.FenKongWinsKey == "cy_fk_wins", "分控连胜键名");
            Check(ProfileStore.FenKongLossesKey == "cy_fk_losses", "分控连败键名");
            // PlayerPrefs 真实往返（写前备份、写后恢复，不污染用户存档）。
            var ps = new ProfileStore();
            int og = PlayerPrefs.GetInt(ProfileStore.FenKongGamesKey, 0);
            int ow = PlayerPrefs.GetInt(ProfileStore.FenKongWinsKey, 0);
            int ol = PlayerPrefs.GetInt(ProfileStore.FenKongLossesKey, 0);
            var fk1 = new FenKong();
            fk1.Restore(7, 2, 1);
            ps.SaveFenKong(fk1);
            var fk2 = new FenKong();
            ps.LoadFenKong(fk2);
            Eq(fk2.GamesPlayed, 7, "分控持久化局数");
            Eq(fk2.ConsecutiveWins, 2, "分控持久化连胜");
            Eq(fk2.ConsecutiveLosses, 1, "分控持久化连败");
            PlayerPrefs.SetInt(ProfileStore.FenKongGamesKey, og);
            PlayerPrefs.SetInt(ProfileStore.FenKongWinsKey, ow);
            PlayerPrefs.SetInt(ProfileStore.FenKongLossesKey, ol);
            PlayerPrefs.Save();
        }

        /// <summary>分控 v2：豆子均衡 + 前期强手牌。</summary>
        private static void TestFenKongV2()
        {
            // 豆子均衡：基线 1 亿，10 局、无连胜连败，基础 Bias 0。
            var fk = new FenKong();
            fk.Restore(10, 0, 0);
            fk.SetBeansState(200000000L, 100000000L);
            Eq(fk.BeansAdjust, -2, "豆子 2 倍基线修正 -2");
            Eq(fk.Bias, -2, "豆子 2 倍基线 Bias -2");
            fk.SetBeansState(160000000L, 100000000L);
            Eq(fk.BeansAdjust, -1, "豆子 1.6 倍基线修正 -1");
            Eq(fk.Bias, -1, "豆子 1.6 倍基线 Bias -1");
            fk.SetBeansState(50000000L, 100000000L);
            Eq(fk.BeansAdjust, 2, "豆子 0.5 倍基线修正 +2");
            Eq(fk.Bias, 2, "豆子 0.5 倍基线 Bias +2");
            fk.SetBeansState(70000000L, 100000000L);
            Eq(fk.BeansAdjust, 1, "豆子 0.7 倍基线修正 +1");
            fk.SetBeansState(100000000L, 100000000L);
            Eq(fk.BeansAdjust, 0, "豆子等于基线修正 0");
            Eq(fk.Bias, 0, "豆子等于基线 Bias 0");
            // 前 5 局不启动均衡（强手牌期）。
            var fkNew = new FenKong();
            fkNew.Restore(2, 0, 0);
            fkNew.SetBeansState(300000000L, 100000000L);
            Eq(fkNew.BeansAdjust, 0, "前 5 局不做豆子均衡");
            Eq(fkNew.Bias, 2, "新手 Bias 仍为 2");
            // 连胜 5 局的基础 Bias -2（之前 >=3 先匹配导致 >=5 不可达，已修）。
            var fkHard = new FenKong();
            fkHard.Restore(10, 5, 0);
            Eq(fkHard.Bias, -2, "连胜 5 局 Bias -2");
            // 均衡与连胜叠加后钳制在 [-2,+2]。
            fkHard.SetBeansState(200000000L, 100000000L);
            Eq(fkHard.Bias, -2, "连胜 + 赢太多仍钳制 -2");
            var fkEasy = new FenKong();
            fkEasy.Restore(10, 0, 3);
            fkEasy.SetBeansState(50000000L, 100000000L);
            Eq(fkEasy.Bias, 2, "连败 + 输太多仍钳制 +2");
            Check(ProfileStore.BeansBaselineKey == "cy_beans_baseline", "豆子基线键名");
            Check(ProfileStore.DefaultBeans == 100000000L, "起始豆 1 亿");
            Check(RewardedAdService.RewardBeans == 20000000L, "广告奖励 2000万豆");
            Check(RewardedAdService.DailyMax == 5, "广告每日上限 5 次");
            Check(RewardedAdService.CountKeyPrefix == "cy_ad_count_", "广告计数键前缀");
            // 经济数量级：万/亿显示 + 破产补助档位。
            Check(BeansFormat.Format(8500000000L) == "85亿", "85亿显示");
            Check(BeansFormat.Format(320000000L) == "3.2亿", "3.2亿显示");
            Check(BeansFormat.Format(5000000L) == "500万", "500万显示");
            Check(BeansFormat.Format(15000L) == "1.5万", "1.5万显示");
            Check(BeansFormat.Format(9999L) == "9999", "万以下原数显示");
            Check(BeansFormat.Format(-5000000L) == "-500万", "负数显示");
            Check(FenKong.ReliefTiers.Length == 6, "破产补助 6 档");
            Check(FenKong.ReliefTiers[0] == 5000000L && FenKong.ReliefTiers[5] == 50000L, "补助档位 500万~5万");
            Check(FenKong.ReliefBeans(new System.Random(1), false) > 0, "补助抽档为正");
            Check(FenKong.ReliefBeans(new System.Random(1), true) == FenKong.ReliefBeans(new System.Random(1), false) * 2, "分享翻倍");

            // 前期强手牌：多种子抽查（13 张成型、14 张不成胡、5 局后不发）。
            var rng = new System.Random(20261204);
            for (int trial = 0; trial < 60; trial++)
            {
                var wall = MahjongRules.NewWall(rng);
                var hand = new List<int>();
                for (int i = 0; i < 13; i++) hand.Add(wall[i]);
                var fk2 = new FenKong();
                fk2.Restore(trial % 5, 0, 0);   // 0~4 局，强手牌期
                int discardSuit = fk2.DealStrongHand(hand, wall, 13, rng);
                Check(discardSuit >= 0 && discardSuit < 3, "强手牌返回定缺花色 trial " + trial);
                var counts = new int[Tile.Kinds];
                foreach (int t in hand) counts[t]++;
                int pairs = 0;
                for (int t = 0; t < Tile.Kinds; t++) if (counts[t] >= 2) pairs++;
                int maxSuit = 0;
                for (int s = 0; s < 3; s++)
                {
                    int n = 0;
                    for (int t = s * 9; t < s * 9 + 9; t++) n += counts[t];
                    if (n > maxSuit) maxSuit = n;
                }
                bool tenpai = MahjongRules.IsTenpai(counts, discardSuit);
                Check(pairs >= 1 && (pairs >= 2 || tenpai || maxSuit >= 10),
                    "强手牌成型（对子/听牌/清一色方向）trial " + trial);
                Check(!MahjongRules.IsHu(counts), "13 张强手牌不成胡 trial " + trial);
                // 14 张（庄家多 1 张）绝不成胡。
                var hand14 = new List<int>(hand);
                hand14.Add(wall[13]);
                var fk3 = new FenKong();
                fk3.Restore(trial % 5, 0, 0);
                fk3.DealStrongHand(hand14, wall, 14, rng);
                var counts14 = new int[Tile.Kinds];
                foreach (int t in hand14) counts14[t]++;
                Check(!MahjongRules.IsHu(counts14), "14 张强手牌不成胡（防天胡）trial " + trial);
            }
            var fkOld = new FenKong();
            fkOld.Restore(5, 0, 0);
            var wallOld = MahjongRules.NewWall(new System.Random(7));
            var handOld = new List<int>();
            for (int i = 0; i < 13; i++) handOld.Add(wallOld[i]);
            Eq(fkOld.DealStrongHand(handOld, wallOld, 13, new System.Random(7)), -1, "5 局后不发强手牌");
        }

        private static void TestBotPersonality()
        {
            Check(BotPersonality.ForName("川妹子").pengBase == 0.95f, "川妹子激进碰牌率");
            Check(BotPersonality.ForName("川妹子").thinkMax == 1.2f, "川妹子思考快");
            Check(BotPersonality.ForName("老茶客").thinkMin == 1.0f, "老茶客思考慢");
            Check(BotPersonality.ForName("老茶客").pengBase == 0.70f, "老茶客碰牌谨慎");
            Check(BotPersonality.ForName("幺鸡哥").wobble > 0.1f, "幺鸡哥随机性大");
            Check(BotPersonality.ForName("幺鸡哥").thinkMax == 2.2f, "幺鸡哥思考飘");
            var brain = new BotBrain(123, BotPersonality.Aggressive);
            brain.SetAggression(0.75f);
            Check(Math.Abs(brain.Aggression - 0.75f) < 0.001f, "攻击系数设置");
            brain.SetAggression(5.0f);
            Check(Math.Abs(brain.Aggression - 1.5f) < 0.001f, "攻击系数上限 1.5");
            brain.SetAggression(0.1f);
            Check(Math.Abs(brain.Aggression - 0.5f) < 0.001f, "攻击系数下限 0.5");
            // 听牌判断（bot 侧）。
            int[] tenpai = Counts(0, 1, 2, 3, 4, 5, 6, 7, 8, 22, 22, 22, 26);
            Check(brain.IsTenpai(tenpai, 1), "Bot 听牌判断");
            // 定缺花色的牌绝不碰。
            int[] counts = Counts(9, 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, 18, 19);
            Check(!brain.WantPeng(counts, 9, 1), "定缺花色不碰");
            Check(!brain.WantGang(GangKind.AnGang, 1, 9), "定缺花色不杠");
        }
    }
}

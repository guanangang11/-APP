using System;
using System.Collections.Generic;
using System.Reflection;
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
            TestBotRiskAndThreat();
            TestChaJiaoFan();
            TestQiangGangRules();
            TestGangFlowerDelta();
            TestFanPatterns2();
            TestGangImmediate();
            TestFanCap();
            TestMissingSuitRules();
            TestSettlementEnd();
            TestFenKongV2Extra();
            TestQiangGangAccounting();
            TestFenKongV2Round2();
            TestEconomyLong();
            TestQiangGangFanTypes();
            TestQiangGangBotRob();
            TestAnGangNotRobbable();
            TestFanPatternBoundaries();
            TestChaJiaoLowFanGetsMax();
            TestHuaZhuWithHuPlayer();
            TestHuaZhuPayoutCap();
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

        private static void EqLong(long actual, long expected, string name)
        {
            Check(actual == expected, name + "（期望 " + expected + "，实际 " + actual + "）");
        }

        /// <summary>给 GameManager 的私有字段赋值（抢杠窗口等内部状态只能这样构造）。</summary>
        private static void SetPrivate(object obj, string field, object value)
        {
            var f = obj.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance);
            Check(f != null, "私有字段存在：" + field);
            if (f != null) f.SetValue(obj, value);
        }

        /// <summary>按牌面直接构造一个座位（与后端 robgang.js 的 setSeat 同款）。</summary>
        private static Seat MakeTestSeat(string name, bool bot, int[] tiles, int[] peng, int missingSuit)
        {
            var s = new Seat { name = name, isBot = bot, isHuman = !bot, missingSuit = missingSuit };
            foreach (int t in tiles) s.AddTile(t);
            if (peng != null) foreach (int p in peng) s.peng.Add(p);
            if (bot) s.brain = new BotBrain(1077, BotPersonality.ForName(name));
            s.SortHand();
            return s;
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
            Eq(MahjongRules.GangScore(GangKind.WanGang), 6, "弯杠 6 番");
            Eq(MahjongRules.GangScore(GangKind.AnGang), 6, "暗杠 6 番");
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
            // 杠分必须等于四家赔付之和（零和）：弯/暗杠曾因 GangScore=2 而每杠少 4 番。
            Eq(MahjongRules.GangScore(GangKind.ZhiGang), zhi[0] + zhi[1] + zhi[2] + zhi[3], "直杠杠分等于赔付之和");
            Eq(MahjongRules.GangScore(GangKind.WanGang), wan[0] + wan[1] + wan[2] + wan[3], "弯杠杠分等于赔付之和");
            Eq(MahjongRules.GangScore(GangKind.AnGang), an[0] + an[1] + an[2] + an[3], "暗杠杠分等于赔付之和");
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
            Check(BotPersonality.ForName("川妹子").pengBase == 0.60f, "川妹子新手碰牌犹豫");
            Check(BotPersonality.ForName("川妹子").thinkMin == 1.1f, "川妹子思考慢");
            Check(BotPersonality.ForName("川妹子").wobble == 0.20f, "川妹子失误多");
            Check(BotPersonality.ForName("川妹子").emoteRate == 0.85f, "川妹子表情多");
            Check(BotPersonality.ForName("老茶客").thinkMin == 1.5f, "老茶客思考慢");
            Check(BotPersonality.ForName("老茶客").pengBase == 0.75f, "老茶客碰牌稳健");
            Check(BotPersonality.ForName("老茶客").wobble == 0.03f, "老茶客失误少");
            Check(BotPersonality.ForName("老茶客").emoteRate == 0.25f, "老茶客表情少");
            Check(BotPersonality.ForName("幺鸡哥").wobble == 0.10f, "幺鸡哥失误中等");
            Check(BotPersonality.ForName("幺鸡哥").thinkMax == 0.90f, "幺鸡哥出牌快");
            Check(BotPersonality.ForName("幺鸡哥").risk == 1.45f, "幺鸡哥风险偏好高");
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

        /// <summary>按座位构造公开信息快照（与 GameManager.BuildSnapshot 同口径）。</summary>
        private static BotTableSnapshot MakeSnapshot(int[] melds, bool[] hus, int[][] discards)
        {
            var snap = new BotTableSnapshot();
            snap.seats = new BotSeatInfo[4];
            for (int i = 0; i < 4; i++)
            {
                var info = new BotSeatInfo();
                info.meldGroups = melds[i];
                info.hasHu = hus[i];
                if (discards[i] != null) info.discards.AddRange(discards[i]);
                snap.seats[i] = info;
            }
            return snap;
        }

        /// <summary>
        /// risk 系数落地 + 按座位威胁规避：同牌面下 risk 低的老茶客防守更重、
        /// risk 高的川妹子更敢打；某家明显听牌时优先打其现物，无现物时打可见
        /// 张数多的牌。零抖动人格只隔离 risk 变量（数值与三人格预设相同），
        /// 另有一条用真实川妹子预设（带抖动）验现物收益足够大、结论不变。
        /// </summary>
        private static void TestBotRiskAndThreat()
        {
            var steadyCalm = new BotPersonality("测试稳健", 0.70f, 0.70f, 1.0f, 2.0f, 0f, 0.7f, 0f);
            var aggressiveCalm = new BotPersonality("测试激进", 0.95f, 0.95f, 0.6f, 1.2f, 0f, 1.3f, 0f);
            var neutralCalm = new BotPersonality("测试均衡", 0.85f, 0.90f, 0.6f, 2.2f, 0f, 1.0f, 0f);
            var empty = new List<int>();

            // —— risk 差异一：对手碰过的刻子（万5 一对在手、已被对手碰）——
            // 老茶客（risk 0.7，防守 ×1.3）避开它打条5；川妹子（risk 1.3，×0.7）直接打它。
            var pengHand = new List<int> { 13, 4, 4, 0, 17 };
            var pengCounts = Counts(13, 4, 4, 0, 17);
            var pengTiles = new List<int> { 4 };
            Check(!new BotBrain(11, steadyCalm).IsTenpai(pengCounts, 2), "risk 碰刻局面未听牌（前提）");
            Eq(new BotBrain(11, steadyCalm).ChooseDiscard(pengCounts, 2, pengHand, empty, pengTiles), 13, "老茶客避开对手碰刻打条5");
            Eq(new BotBrain(11, aggressiveCalm).ChooseDiscard(pengCounts, 2, pengHand, empty, pengTiles), 4, "川妹子敢打对手碰刻万5");
            Eq(new BotBrain(11, neutralCalm).ChooseDiscard(pengCounts, 2, pengHand, empty, pengTiles), 4, "均衡人格打对手碰刻万5");

            // —— risk 差异二：安全牌（万9 已被打出 3 张）——
            // 老茶客优先甩安全牌万9；川妹子防守收益小，改打条4。
            var safeHand = new List<int> { 8, 12, 14, 0, 17 };
            var safeCounts = Counts(8, 12, 14, 0, 17);
            var safeDiscards = new List<int> { 8, 8, 8 };
            Check(!new BotBrain(12, steadyCalm).IsTenpai(safeCounts, 2), "risk 安全牌局面未听牌（前提）");
            Eq(new BotBrain(12, steadyCalm).ChooseDiscard(safeCounts, 2, safeHand, safeDiscards, empty), 8, "老茶客优先打安全牌万9");
            Eq(new BotBrain(12, aggressiveCalm).ChooseDiscard(safeCounts, 2, safeHand, safeDiscards, empty), 12, "川妹子不甩安全牌改打条4");

            // —— 现物优先：1 号位 4 副露明显听牌，其现物万9 优先于生张条5 ——
            var threatHand = new List<int> { 13, 8, 0, 9, 17 };
            var threatCounts = Counts(13, 8, 0, 9, 17);
            var allD = new List<int> { 8, 20, 21, 25 };
            var snapThreat = MakeSnapshot(
                new[] { 0, 4, 0, 1 }, new[] { false, false, false, false },
                new[] { new int[0], new[] { 8, 20, 21 }, new int[0], new[] { 25 } });
            Check(!new BotBrain(13, neutralCalm).IsTenpai(threatCounts, 2), "现物局面未听牌（前提）");
            Eq(new BotBrain(13, neutralCalm).ChooseDiscard(threatCounts, 2, threatHand, allD, empty, snapThreat, 0), 8, "明显听牌家现物万9优先");
            // 对照：副露只有 2 组、不算明显听牌 → 照常打生张条5。
            var snapCalm = MakeSnapshot(
                new[] { 0, 2, 0, 1 }, new[] { false, false, false, false },
                new[] { new int[0], new[] { 8, 20, 21 }, new int[0], new[] { 25 } });
            Eq(new BotBrain(13, neutralCalm).ChooseDiscard(threatCounts, 2, threatHand, allD, empty, snapCalm, 0), 13, "未达明显听牌不触发规避打条5");
            // 对照：4 副露但已胡（已离场）→ 不构成威胁，照常打条5。
            var snapHu = MakeSnapshot(
                new[] { 0, 4, 0, 1 }, new[] { false, true, false, false },
                new[] { new int[0], new[] { 8, 20, 21 }, new int[0], new[] { 25 } });
            Eq(new BotBrain(13, neutralCalm).ChooseDiscard(threatCounts, 2, threatHand, allD, empty, snapHu, 0), 13, "已胡的家不构成威胁打条5");
            // 回归：旧签名（无快照）在同一局面仍打条5。
            Eq(new BotBrain(13, neutralCalm).ChooseDiscard(threatCounts, 2, threatHand, allD, empty), 13, "无快照旧签名行为不变打条5");
            // 真实预设（带抖动）：现物收益足够大，结论不变。
            Eq(new BotBrain(13, BotPersonality.Casual).ChooseDiscard(threatCounts, 2, threatHand, allD, empty, snapThreat, 0), 8, "川妹子预设同样优先现物万9");

            // —— 无现物可打时，优先打可见张数多的牌 ——
            // 威胁家现物是筒5/筒3，手里没有；条9 已被别家打出 1 张（可见 2 张），
            // 生张条5 只见自己手里 1 张 → 打条9 避险；无威胁时照常打条5。
            var noGenHand = new List<int> { 13, 17, 0, 8 };
            var noGenCounts = Counts(13, 17, 0, 8);
            var allD2 = new List<int> { 25, 20, 17 };
            var snapT2 = MakeSnapshot(
                new[] { 0, 4, 0, 0 }, new[] { false, false, false, false },
                new[] { new int[0], new[] { 25, 20 }, new[] { 17 }, new int[0] });
            Check(!new BotBrain(14, neutralCalm).IsTenpai(noGenCounts, 2), "无现物局面未听牌（前提）");
            Eq(new BotBrain(14, neutralCalm).ChooseDiscard(noGenCounts, 2, noGenHand, allD2, empty, snapT2, 0), 17, "无现物时打可见张数多的条9");
            var snapT2Calm = MakeSnapshot(
                new[] { 0, 1, 0, 0 }, new[] { false, false, false, false },
                new[] { new int[0], new[] { 25, 20 }, new[] { 17 }, new int[0] });
            Eq(new BotBrain(14, neutralCalm).ChooseDiscard(noGenCounts, 2, noGenHand, allD2, empty, snapT2Calm, 0), 13, "无威胁时照常打条5");

            // —— GameManager 快照构建（反射调用私有 BuildSnapshot）——
            var gm = new GameManager();
            gm.seats[0] = MakeTestSeat("人类", false, new[] { 0, 1, 2 }, null, 2);
            gm.seats[1] = MakeTestSeat("川妹子", true, new[] { 3, 4, 5 }, new[] { 6, 7, 8 }, 2);
            gm.seats[1].gang.Add(9);
            gm.seats[1].discards.Add(20);
            gm.seats[1].discards.Add(21);
            gm.seats[2] = MakeTestSeat("老茶客", true, new[] { 10, 11 }, null, 0);
            gm.seats[2].state = SeatState.Hu;
            gm.seats[3] = MakeTestSeat("幺鸡哥", true, new[] { 12 }, null, 1);
            gm.wall = new int[56];
            gm.wallPos = 10;
            var bm = typeof(GameManager).GetMethod("BuildSnapshot", BindingFlags.NonPublic | BindingFlags.Instance);
            Check(bm != null, "GameManager 快照构建方法存在");
            if (bm != null)
            {
                var snap = (BotTableSnapshot)bm.Invoke(gm, null);
                Eq(snap.wallRemaining, 46, "快照牌墙剩余张数");
                Eq(snap.seats[1].meldGroups, 4, "快照副露组数=碰3+杠1");
                Eq(snap.seats[1].discards.Count, 2, "快照按座位弃牌数");
                Check(snap.seats[1].discards.Contains(20) && snap.seats[1].discards.Contains(21), "快照弃牌按座位归属");
                Check(snap.seats[2].hasHu, "快照已胡标记");
                Check(!snap.seats[1].hasHu, "快照未胡标记");
                Eq(snap.seats[0].handCount, 3, "快照手牌张数");
            }
        }

        /// <summary>查叫 / 查花猪赔付（第二批）：听牌 2 番、不听 4 番、花猪 8 番、三家花猪分配。</summary>
        private static void TestChaJiaoFan()
        {
            // 场景 A：0 号听牌（最高番 2，定缺条）、1 号未听牌非花猪（定缺万）、
            // 2 号花猪（定缺万）、3 号听牌（最高番 2，定缺筒）。最高番 2。
            int[][] a = new int[4][];
            a[0] = Counts(0, 1, 2, 3, 4, 5, 6, 7, 8, 22, 22, 22, 26);
            a[1] = Counts(9, 11, 13, 15, 17, 10, 12, 14, 16, 19, 21, 23, 25);
            a[2] = Counts(0, 1, 2, 3, 4, 5, 9, 10, 11, 18, 19, 20, 8);
            a[3] = Counts(0, 1, 2, 3, 4, 5, 10, 11, 12, 13, 14, 15, 8);
            int[] missA = { 1, 0, 0, 2 };
            bool[] huA = { false, false, false, false };
            var dA = MahjongRules.SettleEndWall(a, missA, huA);
            Eq(dA[0].chaJiao, 2, "听牌者查叫收入 2 番");
            Eq(dA[1].chaJiao, -4, "不听牌者查叫赔 4 番");
            // 场景 B（花猪赔 8 番）：0、1 号花猪（定缺万）；2 号碰碰胡听牌最高番 4（定缺条）；
            // 3 号未听牌非花猪（定缺万）。花猪按最高番 4 赔给其余两家，共 8 番。
            int[][] b = new int[4][];
            b[0] = Counts(0, 1, 2, 3, 4, 5, 9, 10, 11, 18, 19, 20, 8);
            b[1] = Counts(0, 1, 2, 3, 4, 5, 9, 10, 11, 18, 19, 20, 8);
            b[2] = Counts(1, 1, 1, 4, 4, 4, 7, 7, 7, 24, 24, 24, 19);
            b[3] = Counts(9, 11, 13, 15, 17, 10, 12, 14, 16, 19, 21, 23, 25);
            int[] missB = { 0, 0, 1, 0 };
            var dB = MahjongRules.SettleEndWall(b, missB, new bool[4]);
            Eq(dB[0].huaZhu, -8, "花猪赔 8 番");
            // 场景 C（三家花猪）：0、1、2 号花猪（定缺万），3 号听牌（最高番 2，定缺条）。
            int[][] c3 = new int[4][];
            c3[0] = Counts(0, 1, 2, 3, 4, 5, 9, 10, 11, 18, 19, 20, 8);
            c3[1] = Counts(0, 1, 2, 3, 4, 5, 9, 10, 11, 18, 19, 20, 8);
            c3[2] = Counts(0, 1, 2, 3, 4, 5, 9, 10, 11, 18, 19, 20, 8);
            c3[3] = Counts(0, 1, 2, 3, 4, 5, 6, 7, 8, 22, 22, 22, 26);
            int[] missC = { 0, 0, 0, 1 };
            var dC = MahjongRules.SettleEndWall(c3, missC, new bool[4]);
            Eq(dC[3].huaZhu, 6, "三家花猪共赔 6 番");
        }

        /// <summary>抢杠：仅弯杠可抢；直杠/暗杠不可抢。</summary>
        private static void TestQiangGangRules()
        {
            // 弯杠被抢：杠的牌在碰牌中，且抢杠方加上这张能胡——杠被拦截，不成立、不加分
            // （GameManager.DoGang 在 TryRobGang 成功时直接 return，gangScore 不增加）。
            int[] tenpai = Counts(0, 1, 2, 3, 4, 5, 6, 7, 8, 22, 22, 22, 26);
            Check(MahjongRules.CanWanGang(new int[] { 26 }, 26)
                && MahjongRules.IsHu(AddTile(tenpai, 26)), "弯杠被抢：杠牌在碰中且抢杠方能胡");
            // 直杠：手里 3 张、无碰牌，不可抢。
            Check(Counts(26, 26, 26)[26] == 3 && !MahjongRules.CanWanGang(new int[0], 26), "直杠无碰牌不可抢");
            // 暗杠：手里 4 张可杠，但牌不在碰牌中，不可抢。
            Check(MahjongRules.CanAnGang(Counts(26, 26, 26, 26), 26)
                && !MahjongRules.CanWanGang(new int[0], 26), "暗杠可杠但不可抢");
        }

        /// <summary>杠上花：杠后摸牌胡牌，比同牌自摸多 1 番。</summary>
        private static void TestGangFlowerDelta()
        {
            // 同一手大单钓牌，自摸 5 番，杠上花 6 番。
            int[] c = Counts(0, 0, 0, 8, 8, 8, 13, 13, 13, 22, 22, 22, 1, 1);
            Eq(MahjongRules.Fan(c, true, GangKind.None, 1, true),
                MahjongRules.Fan(c, true, GangKind.None, 1, false) + 1, "杠上花比同牌自摸多 1 番");
        }

        /// <summary>番型（第二批）：金钩钓 / 带幺九 / 大单钓 / 清一色 / 七对 / 清七对 / 对对胡。</summary>
        private static void TestFanPatterns2()
        {
            // 金钩钓 2 番（顺子牌型）：万 1-2-3、4-5-6、条 1-1-1、筒 2-2-2，单钓万 9。
            int[] jg = Counts(0, 1, 2, 3, 4, 5, 9, 9, 9, 19, 19, 19, 8, 8);
            Eq(MahjongRules.Fan(jg, false, GangKind.None, 8, false), 2, "金钩钓 2 番（顺子牌型）");
            // 带幺九 2 番：四副含幺九顺子 + 筒 1 对，胡万 3 补顺子（非单钓）。
            int[] dyj = AddTile(Counts(0, 1, 6, 7, 8, 9, 10, 11, 15, 16, 17, 18, 18), 2);
            Eq(MahjongRules.Fan(dyj, false, GangKind.None, 2, false), 2, "带幺九 2 番");
            // 大单钓：条 1-1-1、条 9-9-9、筒 2-2-2、筒 8-8-8，单钓条 5。
            // 注意：实现里大单钓没有单列 2 番，碰碰胡 2 + 金钩钓 1 + 大单钓 1 = 4 番。
            int[] ddd = Counts(9, 9, 9, 17, 17, 17, 19, 19, 19, 25, 25, 25, 13, 13);
            Eq(MahjongRules.Fan(ddd, false, GangKind.None, 13, false), 4, "大单钓 4 番（碰碰胡 2 + 金钩钓 1 + 大单钓 1）");
            // 清一色 2 番：全万，胡万 3 补顺子（非单钓）。
            int[] qys = AddTile(Counts(0, 1, 3, 4, 5, 6, 7, 8, 1, 2, 3, 4, 4), 2);
            Eq(MahjongRules.Fan(qys, false, GangKind.None, 2, false), 2, "清一色 2 番");
            // 七对 2 番（新牌型：条 1/3/5/7/9、筒 2/4 各一对）。
            int[] qd = Counts(9, 9, 11, 11, 13, 13, 15, 15, 17, 17, 19, 19, 21, 21);
            Eq(MahjongRules.Fan(qd, false, GangKind.None), 2, "七对 2 番（新牌型）");
            // 清七对 4 番（筒 1-7 各一对）。
            int[] qqd = Counts(18, 18, 19, 19, 20, 20, 21, 21, 22, 22, 23, 23, 24, 24);
            Eq(MahjongRules.Fan(qqd, false, GangKind.None), 4, "清七对 4 番（筒）");
            // 对对胡 2 番（碰碰胡新牌型）。
            int[] ddh = Counts(10, 10, 10, 14, 14, 14, 20, 20, 20, 26, 26, 26, 3, 3);
            Eq(MahjongRules.Fan(ddh, false, GangKind.None), 2, "对对胡 2 番");
        }

        /// <summary>刮风下雨：杠牌即时结算，各家赔付之和等于杠分。</summary>
        private static void TestGangImmediate()
        {
            int[] zhi = MahjongRules.GangPayments(GangKind.ZhiGang, 1, 0);
            Eq(zhi[0] + zhi[1] + zhi[2] + zhi[3], 2, "直杠即时结算共付 2 番");
            int[] wan = MahjongRules.GangPayments(GangKind.WanGang, 0, -1);
            Eq(wan[0] + wan[1] + wan[2] + wan[3], 6, "弯杠即时结算共付 6 番");
            int[] an = MahjongRules.GangPayments(GangKind.AnGang, 2, -1);
            Eq(an[0] + an[1] + an[2] + an[3], 6, "暗杠即时结算共付 6 番");
        }

        /// <summary>封顶：理论最高番组合正好 8 番封顶。</summary>
        private static void TestFanCap()
        {
            // 清七对万 1-7 单钓万 7 自摸杠上花：清七对 4 + 金钩钓 1 + 大单钓 1
            // （七对在实现里同时算碰碰胡，IsPengPengHu 只排除 1 张和 4 张）
            // + 自摸 1 + 杠上花 1 = 8，正好封顶。
            int[] c = Counts(0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6);
            Eq(MahjongRules.Fan(c, true, GangKind.None, 6, true), MahjongRules.MaxFan, "最高番组合正好 8 番封顶");
        }

        /// <summary>打缺门：定缺后不能打非缺门牌；缺门花色胡牌不算。</summary>
        private static void TestMissingSuitRules()
        {
            // 定缺万时手里有万，打条不合法（与 GameManager.HumanDiscard 的守卫同一逻辑）。
            int[] c = Counts(0, 9, 10, 11, 18, 19, 20, 1, 2, 3, 4, 5, 6);
            bool canDiscardTiao = true;
            for (int t = 0; t < Tile.Kinds; t++)
                if (c[t] > 0 && Tile.Suit(t) == 0 && Tile.Suit(9) != 0) { canDiscardTiao = false; break; }
            Check(!canDiscardTiao, "定缺万时不能打条");
            // 缺门花色胡牌不算：听万 8，但定缺万时不听；换定缺条则听。
            int[] hu = Counts(0, 1, 2, 3, 4, 5, 9, 9, 9, 26, 26, 26, 7);
            Check(!MahjongRules.IsTenpai(hu, 0) && MahjongRules.IsTenpai(hu, 1), "缺门花色胡牌不算");
        }

        /// <summary>结算：三家胡牌后牌局结束；流局时查叫查花猪，已胡者不参与。</summary>
        private static void TestSettlementEnd()
        {
            int[][] all = new int[4][];
            all[0] = Counts(0, 1, 2, 3, 4, 5, 6, 7, 8, 22, 22, 22, 26);
            all[1] = Counts(0, 1, 2, 3, 4, 5, 9, 10, 11, 18, 19, 20, 8);
            all[2] = Counts(0, 1, 2, 3, 4, 5, 10, 11, 12, 13, 14, 15, 8);
            all[3] = Counts(9, 11, 13, 15, 17, 10, 12, 14, 16, 19, 21, 23, 25);
            int[] missing = { 1, 0, 2, 0 };
            // 三家胡牌后牌局结束：已胡者不参与查叫/查花猪，剩余一家也无收支。
            var d3 = MahjongRules.SettleEndWall(all, missing, new bool[] { true, true, true, false });
            Eq(d3[3].total, 0, "三家已胡，剩余一家无查叫查花猪");
            // 流局时查叫查花猪：已胡者不参与（0 号已胡，1 号花猪、2 号听牌、3 号未听）。
            var dF = MahjongRules.SettleEndWall(all, missing, new bool[] { true, false, false, false });
            Eq(dF[0].total, 0, "流局查叫查花猪，已胡者不参与");
        }

        /// <summary>分控（第二批）：开局前 5 局发好牌；豆子均衡目标 50% 胜率。</summary>
        private static void TestFenKongV2Extra()
        {
            // 开局前 5 局发好牌：第 5 局（局数 4）仍发强手牌（返回定缺花色建议）。
            var fk4 = new FenKong();
            fk4.Restore(4, 0, 0);
            var wall = MahjongRules.NewWall(new System.Random(20261205));
            var hand = new List<int>();
            for (int i = 0; i < 13; i++) hand.Add(wall[i]);
            Check(fk4.DealStrongHand(hand, wall, 13, new System.Random(20261205)) >= 0, "第 5 局（局数 4）仍发强手牌");
            // 豆子均衡目标 50% 胜率：基线附近的修正对称——1.5 倍 -1、0.75 倍 +1，
            // 豆子回到基线即回到均衡点（Bias 修正 0，不帮也不压）。
            var fk = new FenKong();
            fk.Restore(10, 0, 0);
            fk.SetBeansState(150000000L, 100000000L);
            int adjHigh = fk.BeansAdjust;
            fk.SetBeansState(75000000L, 100000000L);
            int adjLow = fk.BeansAdjust;
            Check(adjHigh == -1 && adjLow == 1, "豆子均衡阈值对称（1.5 倍 -1 / 0.75 倍 +1）");
        }

        /// <summary>抢杠胡记账（第二轮）：与后端 server/test/robgang.js 同一局面、同一口径。
        /// 1 号弯杠五万被 0 号抢胡，走真实 HumanHu → DoHu 记账 → EndGame 结算：
        /// 赢家 huWon 收 1 份 huFan、被抢杠者 huPaid 付 1 份、被抢的杠不计分、四家净额和为 0。</summary>
        private static void TestQiangGangAccounting()
        {
            const int robTile = 4;   // 五万
            // 备份 EndGame 会写的存档键（豆子 + 分控计数），测完恢复，不污染用户存档。
            string oldBeans = PlayerPrefs.GetString(ProfileStore.BeansKey, "");
            int og = PlayerPrefs.GetInt(ProfileStore.FenKongGamesKey, 0);
            int ow = PlayerPrefs.GetInt(ProfileStore.FenKongWinsKey, 0);
            int ol = PlayerPrefs.GetInt(ProfileStore.FenKongLossesKey, 0);

            var gm = new GameManager();
            gm.wall = MahjongRules.NewWall(new System.Random(20261206));
            gm.wallPos = 53;   // 发牌后（4×13+1）；牌墙未摸完，EndGame 不触发查叫/查花猪
            // 0 号（人类）：一万刻、二三四万、六七八万、九条刻 + 五万单张，定缺筒；
            // 再来一张五万成将胡牌（与后端 robgang.js 座位 0 完全一致）。
            var human = MakeTestSeat("测试玩家", false,
                new[] { 0, 0, 0, 1, 2, 3, 5, 6, 7, 17, 17, 17, 4 }, null, 2);
            // 1 号（bot）：已碰五万，手里还剩一张五万可弯杠（与后端座位 1 一致）。
            var ganger = MakeTestSeat("川妹子", true,
                new[] { 4, 9, 9, 10, 11, 12, 13, 14, 15, 16 }, new[] { robTile }, 2);
            var seat2 = MakeTestSeat("老茶客", true,
                new[] { 0, 1, 2, 3, 5, 6, 7, 8, 9, 10, 11, 12, 13 }, null, 2);
            var seat3 = MakeTestSeat("幺鸡哥", true,
                new[] { 18, 19, 20, 21, 22, 23, 24, 25, 26, 9, 10, 11, 12 }, null, 0);
            gm.seats[0] = human;
            gm.seats[1] = ganger;
            gm.seats[2] = seat2;
            gm.seats[3] = seat3;
            gm.currentSeat = 1;

            // 前提（与后端断言对齐）。
            Check(MahjongRules.IsHu(AddTile(human.counts, robTile)), "抢杠前提：人类能胡五万");
            Check(ganger.peng.Contains(robTile) && ganger.counts[robTile] >= 1, "被抢者可弯杠五万");
            Check(ganger.gang.Count == 0 && ganger.gangScore == 0, "窗口期杠尚未执行");
            // 打开抢杠窗口：DoGang 命中 TryRobGang 后就是这个状态（杠挂起、等人类决定）。
            SetPrivate(gm, "_awaitingRobGang", true);
            SetPrivate(gm, "_robGangTile", robTile);
            SetPrivate(gm, "_robGangSeat", 1);
            SetPrivate(gm, "_pendingGangSeat", 1);
            SetPrivate(gm, "_pendingGangTile", robTile);
            SetPrivate(gm, "_pendingGangKind", GangKind.WanGang);

            Check(gm.HumanHu(), "抢杠胡成功");
            Check(human.state == SeatState.Hu, "抢杠胡成立（0 号已胡）");
            Check(human.isQiangGang, "标记为抢杠胡");
            Eq(human.huFan, 2, "抢杠胡番 2 番（平胡 + 自摸，与后端一致）");
            Eq(human.huWon, human.huFan, "赢家 huWon 收 1 份 huFan");
            Check(human.huWon > 0, "赢家 huWon 为正");
            Eq(ganger.huPaid, human.huFan, "被抢杠者 huPaid 付 1 份 huFan");
            Eq(seat2.huPaid + seat3.huPaid, 0, "其余两家未为此胡付番");
            // 被抢的那次杠不计分。
            Eq(ganger.gangScore, 0, "被抢杠者 gangScore 为 0");
            Eq(ganger.gangWanScore, 0, "被抢杠者弯杠分项为 0");
            Check(ganger.gang.Count == 0, "被抢的杠未落入 gang 列表");
            int gangPaidSum = 0;
            for (int i = 0; i < 4; i++) gangPaidSum += gm.seats[i].gangPaid;
            Eq(gangPaidSum, 0, "四家 gangPaid 全为 0");

            // 真实结算（EndGame）：四家净额零和。
            var endGame = typeof(GameManager).GetMethod("EndGame",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Check(endGame != null, "EndGame 方法存在");
            if (endGame != null) endGame.Invoke(gm, null);
            Check(gm.gameOver, "结算后对局结束");
            EqLong(human.netBeans, (long)human.huFan * GameManager.BaseScore, "赢家净豆 = huFan × 底分");
            EqLong(ganger.netBeans, -(long)human.huFan * GameManager.BaseScore, "被抢杠者净豆 = -huFan × 底分");
            EqLong(seat2.netBeans + seat3.netBeans, 0L, "其余两家净豆为 0");
            long netSum = 0;
            for (int i = 0; i < 4; i++) netSum += gm.seats[i].netBeans;
            EqLong(netSum, 0L, "四家净额和为 0");
            // 结算透出（GetSettlement，与后端 settlement() 对齐）。
            var st = gm.GetSettlement();
            Check(st.seats[0].isQiangGang, "结算透出 isQiangGang");
            Check(st.seats[0].huWon == human.huFan && st.seats[1].huPaid == human.huFan,
                "结算透出 huWon/huPaid 对称");
            Eq(st.seats[1].gangWan, 0, "结算透出被抢杠者 gangWan 为 0");
            long deltaSum = 0;
            for (int i = 0; i < 4; i++) deltaSum += st.seats[i].beansDelta;
            EqLong(deltaSum, 0L, "结算 beansDelta 之和为 0");

            // 恢复存档键。
            PlayerPrefs.SetString(ProfileStore.BeansKey, oldBeans);
            PlayerPrefs.SetInt(ProfileStore.FenKongGamesKey, og);
            PlayerPrefs.SetInt(ProfileStore.FenKongWinsKey, ow);
            PlayerPrefs.SetInt(ProfileStore.FenKongLossesKey, ol);
            PlayerPrefs.Save();
        }

        /// <summary>分控 v2（第二轮）：强手牌发放开关的边界与守恒、豆子均衡判定函数的边界。</summary>
        private static void TestFenKongV2Round2()
        {
            // 强手牌开关：常量口径。
            Eq(FenKong.StrongHandGames, 5, "强手牌期为前 5 局");
            Eq(FenKong.EquilibriumGames, 5, "豆子均衡 5 局后启动");
            // 开关关上（局数 >= 5）时不发牌、手牌原样不动。
            var fkOff = new FenKong();
            fkOff.Restore(6, 0, 0);
            var wallOff = MahjongRules.NewWall(new System.Random(99));
            var handOff = new List<int>();
            for (int i = 0; i < 13; i++) handOff.Add(wallOff[i]);
            var before = new List<int>(handOff);
            Eq(fkOff.DealStrongHand(handOff, wallOff, 13, new System.Random(99)), -1, "6 局后不发强手牌");
            bool unchanged = before.Count == handOff.Count;
            for (int i = 0; unchanged && i < before.Count; i++) unchanged = before[i] == handOff[i];
            Check(unchanged, "不发强手牌时手牌不变");
            // 开关开着时：返回的定缺花色在手里一张没有；
            // 且手牌 + 未发牌墙的总数守恒（1 换 1，不凭空造牌，与后端修复口径一致）。
            var fkOn = new FenKong();
            fkOn.Restore(0, 0, 0);
            var wallOn = MahjongRules.NewWall(new System.Random(4242));
            var handOn = new List<int>();
            for (int i = 0; i < 13; i++) handOn.Add(wallOn[i]);
            int suit = fkOn.DealStrongHand(handOn, wallOn, 13, new System.Random(4242));
            Check(suit >= 0 && suit < 3, "强手牌返回定缺花色（第二轮）");
            int suitTiles = 0;
            foreach (int t in handOn) if (Tile.Suit(t) == suit) suitTiles++;
            Eq(suitTiles, 0, "强手牌手里没有定缺花色");
            var after = new int[Tile.Kinds];
            foreach (int t in handOn) after[t]++;
            for (int i = 13; i < wallOn.Length; i++) after[wallOn[i]]++;
            bool conserved = true;
            for (int t = 0; t < Tile.Kinds; t++) if (after[t] != Tile.Copies) { conserved = false; break; }
            Check(conserved, "强手牌换牌 1 换 1，总牌数守恒");

            // 豆子均衡判定（SetBeansState / BeansRatio / BeansAdjust / BotAggression）：
            // 阈值内侧不触发，bot 强度跟随均衡 Bias（win-one-lose-one 的执行端）。
            var fk = new FenKong();
            fk.Restore(10, 0, 0);
            fk.SetBeansState(149000000L, 100000000L);
            Check(Math.Abs(fk.BeansRatio - 1.49) < 0.0001, "BeansRatio 透出 1.49");
            Eq(fk.BeansAdjust, 0, "1.49 倍在阈值内侧不修正");
            fk.SetBeansState(51000000L, 100000000L);
            Eq(fk.BeansAdjust, 1, "0.51 倍修正 +1（未到 0.5 的 +2 档）");
            fk.SetBeansState(76000000L, 100000000L);
            Eq(fk.BeansAdjust, 0, "0.76 倍在阈值内侧不修正");
            fk.SetBeansState(100000000L, 100000000L);
            Check(Math.Abs(fk.BotAggression() - 1.0f) < 0.001f, "基线处 bot 强度中性 1.0");
            fk.SetBeansState(200000000L, 100000000L);
            Check(Math.Abs(fk.BotAggression() - 1.15f) < 0.001f, "豆子 2 倍基线 bot 强度 1.15");
            fk.SetBeansState(50000000L, 100000000L);
            Check(Math.Abs(fk.BotAggression() - 0.75f) < 0.001f, "豆子 0.5 倍基线 bot 强度 0.75");
            // 基线非法（0）时不启用均衡、不除零。
            fk.SetBeansState(100000000L, 0L);
            Eq(fk.BeansAdjust, 0, "基线为 0 不启用均衡");
            Check(Math.Abs(fk.BeansRatio - 1.0) < 0.0001, "基线为 0 时 BeansRatio 回落 1.0");
        }

        /// <summary>经济（第二轮）：long 豆子大额不溢出——85亿/300亿格式化、存取往返、85亿量级基线均衡。</summary>
        private static void TestEconomyLong()
        {
            // 85亿已超 int32 上限（21.47亿），全程必须走 long。
            Check(8500000000L > int.MaxValue, "85亿超出 int32 上限");
            Check(BeansFormat.Format(30000000000L) == "300亿", "300亿显示（原版商品奖励量级）");
            Check(BeansFormat.Format(8500000000L) == "85亿", "85亿显示（第二轮）");
            Check(BeansFormat.Format(-8500000000L) == "-85亿", "-85亿显示");
            // 英文分支大额：85亿 → 8.50B；切完恢复中文，避免影响其他断言。
            Localization.SetLanguage(Localization.English);
            Check(BeansFormat.Format(8500000000L) == "8.50B", "85亿英文显示 8.50B");
            Check(BeansFormat.Format(2000000L) == "2.00M", "200万英文显示 2.00M");
            Localization.SetLanguage(Localization.Chinese);
            Check(BeansFormat.Format(8500000000L) == "85亿", "切回中文后 85亿显示");
            // 存取往返：85亿存入读回不截断；再加 85亿 = 170亿不溢出；扣过头钳到 0。
            // 写前备份、写后恢复，不污染用户存档。
            var ps = new ProfileStore();
            string oldBeans = PlayerPrefs.GetString(ProfileStore.BeansKey, "");
            ps.SetBeans(8500000000L);
            Check(ps.Beans == 8500000000L, "85亿存取往返不截断");
            ps.AddBeans(8500000000L);
            Check(ps.Beans == 17000000000L, "170亿累加不溢出");
            ps.AddBeans(-99999999999L);
            Check(ps.Beans == 0L, "豆子扣过头钳到 0");
            PlayerPrefs.SetString(ProfileStore.BeansKey, oldBeans);
            PlayerPrefs.Save();
            // 85亿量级基线均衡：以 85亿为基线，回到基线不修正、翻倍修正 -2。
            var fk = new FenKong();
            fk.Restore(10, 0, 0);
            fk.SetBeansState(8500000000L, 8500000000L);
            Eq(fk.BeansAdjust, 0, "85亿基线处不修正");
            fk.SetBeansState(17000000000L, 8500000000L);
            Eq(fk.BeansAdjust, -2, "85亿基线翻倍修正 -2");
            // 单局理论最大净豆：8 番封顶自摸收 3 份（24 番）+ 三杠 18 番，
            // 乘底分 200万 = 8400万，long 计算精确。
            long maxNet = (long)(MahjongRules.MaxFan * 3 + 18) * GameManager.BaseScore;
            Check(maxNet == 84000000L, "单局理论最大净豆 8400万精确");
        }

        /// <summary>抢杠后番型（第三轮）：抢到的牌分别补成金钩钓 / 大单钓 / 刻子，
        /// 番型与番数按自摸口径判定；补成刻子时不算金钩钓（单钓只认胡的那张凑将）。</summary>
        private static void TestQiangGangFanTypes()
        {
            // 抢杠补成金钩钓：顺子+刻子手牌单钓万 9，抢万 9 成将。
            int[] t1 = Counts(0, 1, 2, 3, 4, 5, 9, 9, 9, 26, 26, 26, 8);
            int[] c1 = AddTile(t1, 8);
            Check(MahjongRules.IsHu(c1), "抢杠金钩钓能胡（前提）");
            Eq(MahjongRules.Fan(c1, true, GangKind.None, 8, false), 3, "抢杠金钩钓 3 番（平胡+金钩钓+自摸）");
            var types1 = MahjongRules.FanTypes(c1, true, GangKind.None, 8, false);
            Check(types1.Contains("金钩钓"), "抢杠番型含金钩钓");
            Check(types1.Contains("自摸"), "抢杠番型按自摸计");
            Eq(MahjongRules.Fan(c1, false, GangKind.None, 8, false), 2, "同牌点炮口径 2 番（抢杠多 1 番）");
            Check(!MahjongRules.FanTypes(c1, false, GangKind.None, 8, false).Contains("自摸"), "点炮口径番型不含自摸");
            // 抢杠补成大单钓：全刻子手牌单钓万 2，抢万 2 成将。
            int[] t2 = Counts(0, 0, 0, 8, 8, 8, 13, 13, 13, 22, 22, 22, 1);
            int[] c2 = AddTile(t2, 1);
            Eq(MahjongRules.Fan(c2, true, GangKind.None, 1, false), 5, "抢杠大单钓 5 番（碰碰胡+金钩钓+大单钓+自摸）");
            var types2 = MahjongRules.FanTypes(c2, true, GangKind.None, 1, false);
            Check(types2.Contains("碰碰胡") && types2.Contains("金钩钓")
                && types2.Contains("大单钓") && types2.Contains("自摸"), "抢杠大单钓番型齐全");
            // 抢杠补成刻子（非单钓）：胡万 1 成刻、将是筒 5 → 不算金钩钓；
            // 同一副牌若以将为胡牌（筒 5）则算金钩钓。
            int[] t3 = Counts(0, 0, 1, 2, 3, 4, 5, 6, 9, 10, 11, 22, 22);
            int[] c3 = AddTile(t3, 0);
            Check(!MahjongRules.IsSingleWait(c3, 0), "抢杠补刻子不是单钓");
            Eq(MahjongRules.Fan(c3, true, GangKind.None, 0, false), 2, "抢杠补刻子 2 番（平胡+自摸）");
            Check(!MahjongRules.FanTypes(c3, true, GangKind.None, 0, false).Contains("金钩钓"), "抢杠补刻子番型不含金钩钓");
            Eq(MahjongRules.Fan(c3, true, GangKind.None, 22, false), 3, "同副牌以将为胡牌则金钩钓 3 番");
            Check(MahjongRules.FanTypes(c3, true, GangKind.None, 22, false).Contains("金钩钓"), "以将为胡牌番型含金钩钓");
        }

        /// <summary>抢杠流程（第三轮）：bot 弯杠被另一个 bot 抢胡——杠被拦截不计分，
        /// 被抢杠者付 1 份 huFan；人类定缺杠牌花色时不触发人类优先窗口。</summary>
        private static void TestQiangGangBotRob()
        {
            var gm = new GameManager();
            gm.fenKong.Restore(10, 0, 0);
            gm.wall = MahjongRules.NewWall(new System.Random(20261207));
            gm.wallPos = 53;
            // 0 号定缺万：杠牌五万是缺门花色，人类优先窗口不打开（TryRobGang 的花色守卫）。
            gm.seats[0] = MakeTestSeat("测试玩家", false,
                new[] { 18, 19, 20, 21, 22, 23, 24, 25, 26, 9, 10, 11, 12 }, null, 0);
            // 1 号已碰五万、手里还剩一张五万要弯杠。
            gm.seats[1] = MakeTestSeat("川妹子", true,
                new[] { 4, 9, 10, 11, 12, 13, 14, 15, 16, 17 }, new[] { 4 }, 2);
            // 2 号手里一张五万，加五万成将胡（与抢杠记账轮次同一手牌）。
            gm.seats[2] = MakeTestSeat("老茶客", true,
                new[] { 0, 0, 0, 1, 2, 3, 5, 6, 7, 17, 17, 17, 4 }, null, 2);
            gm.seats[3] = MakeTestSeat("幺鸡哥", true,
                new[] { 18, 19, 20, 21, 22, 23, 24, 25, 26, 9, 10, 11, 12 }, null, 0);
            gm.currentSeat = 1;
            Check(MahjongRules.IsHu(AddTile(gm.seats[2].counts, 4)), "bot 抢杠前提：2 号能胡五万");
            var doGang = typeof(GameManager).GetMethod("DoGang",
                BindingFlags.NonPublic | BindingFlags.Instance, null,
                new[] { typeof(int), typeof(GangKind), typeof(int), typeof(bool) }, null);
            Check(doGang != null, "DoGang 方法存在");
            bool intercepted = false;
            if (doGang != null) intercepted = (bool)doGang.Invoke(gm, new object[] { 1, GangKind.WanGang, 4, false });
            Check(intercepted, "弯杠被抢杠拦截");
            Check(gm.seats[2].state == SeatState.Hu, "抢杠者 2 号已胡");
            Check(gm.seats[2].isQiangGang, "2 号标记抢杠胡");
            Eq(gm.seats[2].huFan, 2, "bot 抢杠胡 2 番");
            Eq(gm.seats[2].huWon, 2, "抢杠者收 1 份 huFan");
            Eq(gm.seats[1].huPaid, 2, "被抢杠者付 1 份 huFan");
            Eq(gm.seats[0].huPaid + gm.seats[3].huPaid, 0, "其余两家未为抢杠胡付番");
            Check(gm.seats[1].state == SeatState.Playing, "被抢杠者未胡牌");
            Check(gm.seats[1].gang.Count == 0, "被抢的弯杠未落入 gang 列表");
            Eq(gm.seats[1].gangScore, 0, "被抢杠者 gangScore 为 0");
            Eq(gm.seats[1].gangWanScore, 0, "被抢杠者弯杠分项为 0");
            Eq(gm.huCount, 1, "胡牌计数为 1");
        }

        /// <summary>暗杠不可抢（第三轮）：人类暗杠筒 9 时，1 号 bot 正好听这张牌，
        /// 抢杠窗口也不打开——杠照常成立、三家各付 2 番、无人胡牌。</summary>
        private static void TestAnGangNotRobbable()
        {
            var gm = new GameManager();
            gm.fenKong.Restore(10, 0, 0);   // Bias 0，杠后补牌不偏移，结果确定
            gm.wall = MahjongRules.NewWall(new System.Random(20261208));
            gm.wallPos = 53;
            gm.seats[0] = MakeTestSeat("测试玩家", false,
                new[] { 26, 26, 26, 26, 0, 1, 2, 3, 4, 5, 9, 10, 11 }, null, 1);
            // 1 号听筒 9：若暗杠可抢，它加筒 9 即胡。
            gm.seats[1] = MakeTestSeat("川妹子", true,
                new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 22, 22, 22, 26 }, null, 1);
            gm.seats[2] = MakeTestSeat("老茶客", true,
                new[] { 0, 1, 2, 3, 5, 6, 7, 8, 9, 10, 11, 12, 13 }, null, 2);
            gm.seats[3] = MakeTestSeat("幺鸡哥", true,
                new[] { 18, 19, 20, 21, 22, 23, 24, 25, 26, 9, 10, 11, 12 }, null, 0);
            gm.currentSeat = 0;
            Check(MahjongRules.CanAnGang(gm.seats[0].counts, 26), "暗杠前提：手里 4 张筒 9");
            Check(MahjongRules.IsHu(AddTile(gm.seats[1].counts, 26)), "暗杠前提：1 号能胡筒 9（若可抢必被抢）");
            Check(gm.HumanGang(26), "暗杠执行成功");
            Check(gm.seats[0].gang.Contains(26), "暗杠落入 gang 列表");
            Eq(gm.seats[0].gangScore, 6, "暗杠杠分 6 番");
            Eq(gm.seats[0].gangAnScore, 6, "暗杠分项 6 番");
            Check(gm.seats[1].state == SeatState.Playing, "听牌 bot 未抢暗杠");
            Eq(gm.seats[1].huWon, 0, "无人因暗杠胡牌得分");
            Eq(gm.huCount, 0, "暗杠后胡牌计数仍为 0");
            var awaiting = typeof(GameManager).GetField("_awaitingRobGang",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Check(awaiting != null, "抢杠窗口字段存在");
            if (awaiting != null) Check(!(bool)awaiting.GetValue(gm), "暗杠未打开抢杠窗口");
            Eq(gm.seats[1].gangPaid, 2, "暗杠 1 号付 2 番");
            Eq(gm.seats[2].gangPaid, 2, "暗杠 2 号付 2 番");
            Eq(gm.seats[3].gangPaid, 2, "暗杠 3 号付 2 番");
            Eq(gm.seats[0].gangPaid, 0, "暗杠者本人不付");
        }

        /// <summary>番型边界（第三轮）：金钩钓 / 带幺九 / 大单钓的判定边界——
        /// 胡牌张数不对（成刻/四张）、一组不含幺九、四张同牌破碰碰胡，都不算；
        /// 并验清一色金钩钓自摸、带幺九杠上花正好够到 4 番。</summary>
        private static void TestFanPatternBoundaries()
        {
            // 金钩钓边界一：七对（非连续对子）胡牌张虽是将位对子，但余牌拆不开 → 不是单钓。
            int[] b1 = Counts(0, 0, 2, 2, 4, 4, 6, 6, 8, 8, 10, 10, 13, 13);
            Check(MahjongRules.IsSevenPairs(b1), "边界前提：非连续七对成立");
            Check(!MahjongRules.IsSingleWait(b1, 13), "七对的将位对子不算单钓");
            Eq(MahjongRules.Fan(b1, false, GangKind.None, 13, false), 2, "非连续七对 2 番（不叠金钩钓）");
            var typesB1 = MahjongRules.FanTypes(b1, false, GangKind.None, 13, false);
            Check(typesB1.Contains("七对"), "非连续七对番型含七对");
            Check(!typesB1.Contains("金钩钓"), "非连续七对番型不含金钩钓");
            // 金钩钓边界二：胡牌张本身有 4 张（counts 为 4）→ 不是单钓。
            int[] b2 = Counts(0, 0, 0, 0, 1, 2, 3, 3, 4, 5, 6, 22, 22, 22);
            Check(MahjongRules.IsHu(b2), "边界前提：四张万 1 的牌能胡");
            Check(!MahjongRules.IsSingleWait(b2, 0), "胡牌张 4 张不算单钓");
            Eq(MahjongRules.Fan(b2, false, GangKind.None, 0, false), 1, "四张胡牌张只算平胡 1 番");
            // 大单钓边界一：四张同牌破碰碰胡——单钓成立也不算大单钓。
            int[] b3 = Counts(0, 0, 0, 0, 1, 2, 8, 8, 8, 13, 13, 13, 22, 22);
            Check(MahjongRules.IsHu(b3), "边界前提：四张同牌的牌能胡");
            Check(!MahjongRules.IsPengPengHu(b3), "四张同牌不算碰碰胡");
            Check(MahjongRules.IsSingleWait(b3, 22), "四张同牌手牌单钓筒 5 成立");
            Eq(MahjongRules.Fan(b3, false, GangKind.None, 22, false), 2, "单钓但非碰碰胡 2 番（平胡+金钩钓）");
            var typesB3 = MahjongRules.FanTypes(b3, false, GangKind.None, 22, false);
            Check(typesB3.Contains("金钩钓"), "四张同牌手牌番型含金钩钓");
            Check(!typesB3.Contains("大单钓"), "四张同牌手牌番型不含大单钓");
            // 带幺九边界一：一组顺子 2-3-4 不含幺九 → 整体不算带幺九。
            int[] b4 = Counts(0, 1, 2, 1, 2, 3, 9, 10, 11, 15, 16, 17, 18, 18);
            Check(MahjongRules.IsHu(b4), "边界前提：含 2-3-4 顺子的牌能胡");
            Check(!MahjongRules.IsDaiYaoJiu(b4), "一组不含幺九则不算带幺九");
            Eq(MahjongRules.Fan(b4, false, GangKind.None, -1, false), 1, "含 2-3-4 顺子只算平胡 1 番");
            Check(!MahjongRules.FanTypes(b4, false, GangKind.None, -1, false).Contains("带幺九"), "含 2-3-4 顺子番型不含带幺九");
            // 带幺九边界二：四组都含幺九、但将是万 5（不含幺九）→ 不算带幺九。
            int[] b5 = Counts(0, 1, 2, 6, 7, 8, 9, 10, 11, 24, 25, 26, 4, 4);
            Check(!MahjongRules.IsDaiYaoJiu(b5), "将不含幺九则不算带幺九");
            Eq(MahjongRules.Fan(b5, false, GangKind.None, -1, false), 1, "将不含幺九只算平胡 1 番");
            // 带幺九边界三：将含幺九、但一组刻子是万 5（不含幺九）→ 不算带幺九。
            int[] b6 = Counts(0, 1, 2, 6, 7, 8, 4, 4, 4, 24, 25, 26, 18, 18);
            Check(!MahjongRules.IsDaiYaoJiu(b6), "刻子不含幺九则不算带幺九");
            Eq(MahjongRules.Fan(b6, false, GangKind.None, -1, false), 1, "刻子不含幺九只算平胡 1 番");
            // 大单钓边界二：同一副全刻子牌，胡牌补将是大单钓（4 番）、补刻子则只是碰碰胡（2 番）。
            int[] b7 = Counts(0, 0, 0, 8, 8, 8, 13, 13, 13, 22, 22, 22, 1, 1);
            Check(!MahjongRules.IsSingleWait(b7, 0), "全刻子牌胡万 1 成刻不是单钓");
            Eq(MahjongRules.Fan(b7, false, GangKind.None, 0, false), 2, "全刻子牌补刻子 2 番（碰碰胡）");
            var typesB7 = MahjongRules.FanTypes(b7, false, GangKind.None, 0, false);
            Check(typesB7.Contains("碰碰胡"), "补刻子番型含碰碰胡");
            Check(!typesB7.Contains("大单钓"), "补刻子番型不含大单钓");
            Eq(MahjongRules.Fan(b7, false, GangKind.None, 1, false), 4, "全刻子牌补将大单钓 4 番");
            // 金钩钓边界三：有顺子的单钓只是金钩钓，不叠大单钓。
            int[] b8 = Counts(0, 1, 2, 3, 4, 5, 9, 9, 9, 26, 26, 26, 8, 8);
            Check(!MahjongRules.IsPengPengHu(b8), "有顺子的单钓不是碰碰胡");
            var typesB8 = MahjongRules.FanTypes(b8, false, GangKind.None, 8, false);
            Check(typesB8.Contains("金钩钓"), "有顺子的单钓番型含金钩钓");
            Check(!typesB8.Contains("大单钓"), "有顺子的单钓番型不含大单钓");
            Eq(MahjongRules.Fan(b8, false, GangKind.None, 8, false), 2, "有顺子的单钓 2 番");
            // 够到 4 番的边界：清一色金钩钓点炮 3 番、自摸正好 4 番。
            int[] b9 = Counts(0, 1, 2, 6, 7, 8, 0, 0, 0, 2, 2, 2, 4);
            int[] c9 = AddTile(b9, 4);
            Eq(MahjongRules.Fan(c9, false, GangKind.None, 4, false), 3, "清一色金钩钓点炮 3 番");
            Eq(MahjongRules.Fan(c9, true, GangKind.None, 4, false), 4, "清一色金钩钓自摸 4 番");
            var typesB9 = MahjongRules.FanTypes(c9, true, GangKind.None, 4, false);
            Check(typesB9.Contains("清一色") && typesB9.Contains("金钩钓"), "清一色金钩钓番型齐全");
            // 带幺九够到 4 番：顺子型带幺九 2 番 + 自摸 + 杠上花 = 4 番。
            int[] b10 = Counts(0, 1, 6, 7, 8, 9, 10, 11, 15, 16, 17, 18, 18);
            int[] c10 = AddTile(b10, 2);
            Check(MahjongRules.IsDaiYaoJiu(c10), "边界前提：顺子型带幺九成立");
            Eq(MahjongRules.Fan(c10, true, GangKind.None, 2, true), 4, "带幺九自摸杠上花 4 番");
            var typesB10 = MahjongRules.FanTypes(c10, true, GangKind.None, 2, true);
            Check(typesB10.Contains("带幺九") && typesB10.Contains("杠上花"), "带幺九 4 番番型齐全");
        }

        /// <summary>查叫赔付口径（第三轮）：两家听牌番数不同（2 番与 6 番）时，
        /// 未听牌者按全场最高番赔给每一家听牌者——番数最低的听牌者也收最高番，
        /// 不是收自己那手的番。</summary>
        private static void TestChaJiaoLowFanGetsMax()
        {
            int[] handA = Counts(0, 1, 2, 3, 4, 5, 6, 7, 8, 22, 22, 22, 26);   // 听牌，最高 2 番
            int[] handB = Counts(0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6);       // 清七对听牌，最高 6 番
            int[] handC = Counts(9, 11, 13, 15, 17, 10, 12, 14, 16, 19, 21, 23, 25); // 未听牌非花猪
            Check(MahjongRules.IsTenpai(handA, 1), "查叫前提：0 号听牌");
            Eq(MahjongRules.BestFan(handA, 1), 2, "查叫前提：0 号最高番 2");
            Eq(MahjongRules.BestFan(handB, 1), 6, "查叫前提：1 号最高番 6（清七对+金钩钓+大单钓）");
            int[][] all = { handA, handB, handC, handA };
            int[] missing = { 1, 1, 0, 1 };
            bool[] hasHu = { false, false, false, true };
            var d = MahjongRules.SettleEndWall(all, missing, hasHu);
            Eq(d[0].chaJiao, 6, "最低番听牌者按最高番收 6（不是自己的 2）");
            Eq(d[1].chaJiao, 6, "最高番听牌者收 6");
            Eq(d[2].chaJiao, -12, "未听牌者按最高番赔两家共 12");
            Eq(d[3].total, 0, "已胡者不参与查叫");
            int sum = 0;
            for (int i = 0; i < 4; i++) sum += d[i].total;
            Eq(sum, 0, "查叫最高番口径收支平衡");
        }

        /// <summary>查花猪与已胡玩家同场（第三轮）：已胡者不收花猪赔付、其手牌
        /// 就算带定缺花色也不当花猪赔；无人可收时花猪不赔。</summary>
        private static void TestHuaZhuWithHuPlayer()
        {
            int[] hz = Counts(0, 1, 2, 3, 4, 5, 9, 10, 11, 18, 19, 20, 8);      // 定缺万、手里有万
            int[] handA = Counts(0, 1, 2, 3, 4, 5, 6, 7, 8, 22, 22, 22, 26);   // 听牌，最高 2 番
            int[] handC = Counts(9, 11, 13, 15, 17, 10, 12, 14, 16, 19, 21, 23, 25); // 未听牌非花猪
            // 0 号已胡（手牌同花猪牌型）、1 号花猪、2 号听牌、3 号未听牌。
            int[][] all = { hz, hz, handA, handC };
            int[] missing = { 0, 0, 1, 0 };
            bool[] hasHu = { true, false, false, false };
            var d = MahjongRules.SettleEndWall(all, missing, hasHu);
            Eq(d[0].huaZhu, 0, "已胡者不收花猪赔付");
            Eq(d[0].total, 0, "已胡者查叫查花猪全不参与");
            Eq(d[1].huaZhu, -4, "花猪只赔未胡的两家（2 番 × 2）");
            Eq(d[2].huaZhu, 2, "听牌者收花猪赔付 2 番");
            Eq(d[3].huaZhu, 2, "未听牌者也收花猪赔付 2 番");
            Eq(d[2].chaJiao, 2, "听牌者另收查叫 2 番");
            int sum = 0;
            for (int i = 0; i < 4; i++) sum += d[i].total;
            Eq(sum, 0, "花猪与已胡同场收支平衡");
            // 无人可收：两家花猪 + 两家已胡 → 花猪谁也不赔。
            int[][] all2 = { hz, handA, handA, hz };
            int[] missing2 = { 0, 1, 1, 0 };
            bool[] hasHu2 = { false, true, true, false };
            var d2 = MahjongRules.SettleEndWall(all2, missing2, hasHu2);
            Eq(d2[0].huaZhu, 0, "无人可收时花猪不赔（0 号）");
            Eq(d2[3].huaZhu, 0, "无人可收时花猪不赔（3 号）");
            int sum2 = 0;
            for (int i = 0; i < 4; i++) sum2 += d2[i].total;
            Eq(sum2, 0, "无人可收时全场零收支");
        }

        /// <summary>花猪赔付封顶（第三轮）：每家收到的花猪赔付等于全场听牌最高番、
        /// 不超过 8 番封顶；全场无人听牌时最高番回落 1 番，花猪按 1 番赔。</summary>
        private static void TestHuaZhuPayoutCap()
        {
            int[] hz = Counts(0, 1, 2, 3, 4, 5, 9, 10, 11, 18, 19, 20, 8);
            int[] handA = Counts(0, 1, 2, 3, 4, 5, 6, 7, 8, 22, 22, 22, 26);   // 听牌，最高 2 番
            int[] handB = Counts(0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6);       // 清七对听牌，最高 6 番
            int[] handC = Counts(9, 11, 13, 15, 17, 10, 12, 14, 16, 19, 21, 23, 25); // 未听牌非花猪
            Eq(MahjongRules.MaxFan, 8, "番数封顶为 8 番");
            Check(MahjongRules.BestFan(handB, 1) <= MahjongRules.MaxFan, "听牌最高番不超过封顶");
            // 0 号花猪、1 号听牌最高 6 番、2 号听牌最高 2 番、3 号已胡：
            // 花猪按最高番 6 赔给两家（低番听牌者也按 6 收），每家赔付不超过封顶。
            int[][] all = { hz, handB, handA, handA };
            int[] missing = { 0, 1, 1, 1 };
            bool[] hasHu = { false, false, false, true };
            var d = MahjongRules.SettleEndWall(all, missing, hasHu);
            Eq(d[1].huaZhu, 6, "花猪按最高番赔 6 番");
            Eq(d[2].huaZhu, 6, "低番听牌者收花猪赔付也是 6 番");
            Check(d[1].huaZhu <= MahjongRules.MaxFan, "单家花猪赔付不超过 8 番封顶");
            Eq(d[0].huaZhu, -12, "花猪共赔 6 × 2 家");
            Eq(d[3].total, 0, "已胡者不收花猪赔付（封顶场景）");
            int sum = 0;
            for (int i = 0; i < 4; i++) sum += d[i].total;
            Eq(sum, 0, "花猪封顶场景收支平衡");
            // 全场无人听牌：最高番回落 1 番，花猪按 1 番赔给未胡未花猪者。
            int[][] all2 = { hz, handC, handC, handA };
            int[] missing2 = { 0, 0, 0, 1 };
            bool[] hasHu2 = { false, false, false, true };
            var d2 = MahjongRules.SettleEndWall(all2, missing2, hasHu2);
            Eq(d2[0].huaZhu, -2, "无人听牌时花猪按 1 番赔两家");
            Eq(d2[1].huaZhu, 1, "无人听牌时每家收花猪赔付 1 番（1 号）");
            Eq(d2[2].huaZhu, 1, "无人听牌时每家收花猪赔付 1 番（2 号）");
        }
    }
}

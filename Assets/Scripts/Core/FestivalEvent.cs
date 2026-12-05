using System;
using System.Globalization;

namespace ChuanYue.App
{
    /// <summary>节日活动日历识别出的节日。None 表示当前不在任何节日窗口内。</summary>
    public enum Festival
    {
        None = 0,
        SpringFestival, // 春节（农历正月初一前后 15 天）
        Lantern,        // 元宵（农历正月十五，当天）
        DragonBoat,     // 端午（农历五月初五，当天）
        MidAutumn,      // 中秋（农历八月十五，当天）
        NationalDay,    // 国庆（10 月 1 日至 7 日）
        NewYearDay,     // 元旦（1 月 1 日，当天）
        Christmas,      // 圣诞（12 月 24 日至 26 日）
        // 以下三个后加，追加在枚举末尾以免改变已有节日的数值。
        Qixi,           // 七夕（农历七月初七，当天）
        DoubleNinth,    // 重阳（农历九月初九，当天）
        ChildrenDay,    // 儿童节（6 月 1 日，当天）
    }

    /// <summary>节日活动日历核心（无 UI、无 Unity 依赖，纯 System）。
    /// 职责只有三件：判定某天处于哪个节日窗口、算剩余/等待天数、
    /// 给出每个节日对应的资源键映射常量（背景图由调用方按索引/键取图）。
    ///
    /// 窗口定义：
    /// - 春节：农历正月初一前 15 天至后 15 天（共 31 天）。
    /// - 元宵：农历正月十五当天。它落在春节窗口内，优先级高于春节，
    ///   元宵当天 Current() 返回 Lantern 而不是 SpringFestival。
    /// - 端午：农历五月初五当天。中秋：农历八月十五当天。
    /// - 七夕：农历七月初七当天。重阳：农历九月初九当天。
    /// - 国庆：10 月 1 日至 10 月 7 日。元旦：1 月 1 日当天。
    /// - 圣诞：12 月 24 日至 12 月 26 日。儿童节：6 月 1 日当天。
    /// 农历换算用 System.Globalization.ChineseLunisolarCalendar，
    /// 闰月年份的月份序号按 GetLeapMonth 的闰月序号平移，已实测
    /// 2023（闰二月）、2025（闰六月）、2026 年的春节/端午/中秋均正确。
    ///
    /// 资源键映射（本类只给常量，不取图）：
    /// - LoadingBgIndex(f)：LoadingArt.FestivalBg(index) 的索引。
    /// - FestivalArtBgKey(f)：Resources/Art/Festival/ 下的节日大背景文件名
    ///   （不带扩展名）；春节/中秋/端午/七夕/重阳/圣诞/元旦/儿童节有专属大背景，
    ///   其余节日（元宵/国庆）返回 null，调用方应改用 LoadingBgIndex
    ///   取 LoadingArt 的节日背景。</summary>
    public static class FestivalEvent
    {
        /// <summary>春节窗口在正月初一前后的天数（前后各 15 天）。</summary>
        public const int SpringFestivalHalfWindowDays = 15;

        // ---- LoadingArt.FestivalBg 索引映射（与 LoadingArt.cs 的 switch 一一对应） ----
        public const int BgIndexNone = -1;
        public const int BgIndexSpringFestival = 0;  // loading_bg_springfest
        public const int BgIndexMidAutumn = 1;       // loading_bg_midautumn
        public const int BgIndexDragonBoat = 2;      // loading_bg_dragonboat
        public const int BgIndexLantern = 3;         // loading_bg_lantern
        public const int BgIndexChristmas = 7;       // loading2_bg_christmas（另有 17 号松树版）
        public const int BgIndexQixi = 8;            // loading3_bg_qixi（另有 24 号黄昏鹊桥版）
        public const int BgIndexChildrenDay = 11;    // loading3_bg_children（另有 21 号游乐场版）
        public const int BgIndexNationalDay = 12;    // loading4_bg_national
        public const int BgIndexNewYearDay = 13;     // loading4_bg_newyear_day
        public const int BgIndexDoubleNinth = 25;    // loading7_bg_double_ninth

        // ---- Art/Festival 专属大背景资源键（Resources 路径 Art/Festival/ + 键名） ----
        public const string FestivalArtBgSpringFestival = "fest_spring_bg";
        public const string FestivalArtBgMidAutumn = "fest_mid_bg";
        public const string FestivalArtBgDragonBoat = "fest_boat_bg";
        public const string FestivalArtBgQixi = "fest_qixi_bg";
        public const string FestivalArtBgDoubleNinth = "fest_ninth_bg";
        public const string FestivalArtBgChristmas = "fest_xmas_bg";
        public const string FestivalArtBgNewYearDay = "fest_newyear_bg";
        public const string FestivalArtBgChildrenDay = "fest_children_bg";

        /// <summary>节日对应的 LoadingArt.FestivalBg 索引；None 返回 -1。</summary>
        public static int LoadingBgIndex(Festival festival)
        {
            switch (festival)
            {
                case Festival.SpringFestival: return BgIndexSpringFestival;
                case Festival.Lantern: return BgIndexLantern;
                case Festival.DragonBoat: return BgIndexDragonBoat;
                case Festival.MidAutumn: return BgIndexMidAutumn;
                case Festival.NationalDay: return BgIndexNationalDay;
                case Festival.NewYearDay: return BgIndexNewYearDay;
                case Festival.Christmas: return BgIndexChristmas;
                case Festival.Qixi: return BgIndexQixi;
                case Festival.DoubleNinth: return BgIndexDoubleNinth;
                case Festival.ChildrenDay: return BgIndexChildrenDay;
                default: return BgIndexNone;
            }
        }

        /// <summary>节日对应的 Art/Festival 专属大背景键；没有专属大背景的节日返回 null。</summary>
        public static string FestivalArtBgKey(Festival festival)
        {
            switch (festival)
            {
                case Festival.SpringFestival: return FestivalArtBgSpringFestival;
                case Festival.MidAutumn: return FestivalArtBgMidAutumn;
                case Festival.DragonBoat: return FestivalArtBgDragonBoat;
                case Festival.Qixi: return FestivalArtBgQixi;
                case Festival.DoubleNinth: return FestivalArtBgDoubleNinth;
                case Festival.Christmas: return FestivalArtBgChristmas;
                case Festival.NewYearDay: return FestivalArtBgNewYearDay;
                case Festival.ChildrenDay: return FestivalArtBgChildrenDay;
                default: return null;
            }
        }

        /// <summary>今天所处的节日（按本地时间 DateTime.Now 判定）。</summary>
        public static Festival Current()
        {
            return Current(DateTime.Now);
        }

        /// <summary>指定日期所处的节日；不在任何窗口内返回 None。
        /// 重叠时优先级：元宵 &gt; 春节 &gt; 中秋 &gt; 端午 &gt; 七夕 &gt; 重阳 &gt; 国庆
        /// &gt; 儿童节 &gt; 圣诞 &gt; 元旦（真实重叠只有三处：元宵落在春节窗口内、
        /// 端午可能与 6 月 1 日儿童节同日、重阳可能落在国庆窗口内，
        /// 优先级均按此序取前者）。</summary>
        public static Festival Current(DateTime date)
        {
            DateTime start, end;
            return Current(date, out start, out end);
        }

        /// <summary>同 Current(DateTime)，并带出命中窗口的起止日期（含首尾两天）。</summary>
        public static Festival Current(DateTime date, out DateTime windowStart, out DateTime windowEnd)
        {
            DateTime day = date.Date;
            Festival[] priority =
            {
                Festival.Lantern,
                Festival.SpringFestival,
                Festival.MidAutumn,
                Festival.DragonBoat,
                Festival.Qixi,
                Festival.DoubleNinth,
                Festival.NationalDay,
                Festival.ChildrenDay,
                Festival.Christmas,
                Festival.NewYearDay,
            };
            for (int i = 0; i < priority.Length; i++)
            {
                // 锚点年份取前后各一年，跨年边界（如元旦看去年/今年窗口）也不会漏判。
                for (int year = day.Year - 1; year <= day.Year + 1; year++)
                {
                    DateTime s, e;
                    if (TryGetWindow(priority[i], year, out s, out e) && day >= s && day <= e)
                    {
                        windowStart = s;
                        windowEnd = e;
                        return priority[i];
                    }
                }
            }
            windowStart = day;
            windowEnd = day;
            return Festival.None;
        }

        /// <summary>今天的天数读数：处于节日窗口内时返回距窗口结束还剩几天
        /// （窗口最后一天返回 0）；不在窗口内时返回距下一个节日窗口开始还有几天。</summary>
        public static int DaysLeft()
        {
            return DaysLeft(DateTime.Now);
        }

        /// <summary>同 DaysLeft()，按指定日期计算。</summary>
        public static int DaysLeft(DateTime date)
        {
            DateTime day = date.Date;
            DateTime start, end;
            Festival current = Current(day, out start, out end);
            if (current != Festival.None)
            {
                return (end - day).Days;
            }
            DateTime nextStart;
            if (TryGetNextWindowStart(day, out nextStart))
            {
                return (nextStart - day).Days;
            }
            return -1; // 理论上不会发生：任何日期后一年内必有节日窗口。
        }

        /// <summary>下一个节日窗口（严格在指定日期之后开始的最近一个）及其开始日期。
        /// 当前正处于某节日时，返回的是该节日之后的下一个。找不到返回 false。</summary>
        public static bool TryGetNextFestival(DateTime date, out Festival festival, out DateTime windowStart)
        {
            DateTime day = date.Date;
            festival = Festival.None;
            windowStart = day;
            bool found = false;
            Festival[] all =
            {
                Festival.SpringFestival,
                Festival.Lantern,
                Festival.DragonBoat,
                Festival.MidAutumn,
                Festival.NationalDay,
                Festival.NewYearDay,
                Festival.Christmas,
                Festival.Qixi,
                Festival.DoubleNinth,
                Festival.ChildrenDay,
            };
            for (int year = day.Year; year <= day.Year + 1; year++)
            {
                for (int i = 0; i < all.Length; i++)
                {
                    DateTime s, e;
                    if (TryGetWindow(all[i], year, out s, out e) && s > day)
                    {
                        if (!found || s < windowStart)
                        {
                            found = true;
                            festival = all[i];
                            windowStart = s;
                        }
                    }
                }
            }
            return found;
        }

        /// <summary>取某节日在锚点年份的窗口起止日期（含首尾两天，均为零点）。
        /// 农历节日的锚点年份即农历年（与公历年同号：该农历年的正月初一落在同号公历年内）。</summary>
        public static bool TryGetWindow(Festival festival, int anchorYear, out DateTime start, out DateTime end)
        {
            start = DateTime.MinValue;
            end = DateTime.MinValue;
            switch (festival)
            {
                case Festival.SpringFestival:
                {
                    DateTime cny = LunarToGregorian(anchorYear, 1, 1);
                    start = cny.AddDays(-SpringFestivalHalfWindowDays);
                    end = cny.AddDays(SpringFestivalHalfWindowDays);
                    return true;
                }
                case Festival.Lantern:
                    start = end = LunarToGregorian(anchorYear, 1, 15);
                    return true;
                case Festival.DragonBoat:
                    start = end = LunarToGregorian(anchorYear, 5, 5);
                    return true;
                case Festival.MidAutumn:
                    start = end = LunarToGregorian(anchorYear, 8, 15);
                    return true;
                case Festival.Qixi:
                    start = end = LunarToGregorian(anchorYear, 7, 7);
                    return true;
                case Festival.DoubleNinth:
                    start = end = LunarToGregorian(anchorYear, 9, 9);
                    return true;
                case Festival.ChildrenDay:
                    start = end = new DateTime(anchorYear, 6, 1);
                    return true;
                case Festival.NationalDay:
                    start = new DateTime(anchorYear, 10, 1);
                    end = new DateTime(anchorYear, 10, 7);
                    return true;
                case Festival.NewYearDay:
                    start = end = new DateTime(anchorYear, 1, 1);
                    return true;
                case Festival.Christmas:
                    start = new DateTime(anchorYear, 12, 24);
                    end = new DateTime(anchorYear, 12, 26);
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>农历（年，月，日）转公历日期（零点）。
        /// ChineseLunisolarCalendar.ToDateTime 的月份参数是含闰月的序号：
        /// 闰月占一个序号，闰月之后的正月序号要 +1。
        /// GetLeapMonth(year) 返回闰月所占的序号（无闰月返回 0），
        /// 因此目标正月序号 &gt;= 该值时平移一位。闰正月在现行历法年代不出现，
        /// 正月（月=1）的换算不受此平移影响。</summary>
        private static DateTime LunarToGregorian(int lunarYear, int lunarMonth, int lunarDay)
        {
            ChineseLunisolarCalendar cal = new ChineseLunisolarCalendar();
            int ordinal = lunarMonth;
            int leapOrdinal = cal.GetLeapMonth(lunarYear);
            if (leapOrdinal > 0 && lunarMonth >= leapOrdinal)
            {
                ordinal = lunarMonth + 1;
            }
            return cal.ToDateTime(lunarYear, ordinal, lunarDay, 0, 0, 0, 0).Date;
        }

        private static bool TryGetNextWindowStart(DateTime day, out DateTime nextStart)
        {
            Festival festival;
            return TryGetNextFestival(day, out festival, out nextStart);
        }
    }
}

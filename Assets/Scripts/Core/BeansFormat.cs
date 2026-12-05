using System.Globalization;

namespace ChuanYue.App
{
    /// <summary>豆子数量显示与单位常量。
    /// 原版以万/亿为单位（REA 报告 §4.3：propId 15 欢乐豆以“亿”为单位发放，
    /// 配置里有 5亿/10亿/300亿；§5.2 商品即时奖励 300亿豆、每日 10亿豆）。
    /// 显示规则：&gt;= 1 亿显示 x.xx 亿；&gt;= 1 万显示 x.xx 万；否则显示原数。
    /// 末尾的 .00 去掉（1.50 亿 → 1.5 亿）。负数保留负号。</summary>
    public static class BeansFormat
    {
        public const long Wan = 10000L;        // 1 万
        public const long Yi = 100000000L;     // 1 亿
        public const long Thousand = 1000L;    // 英文分支：1K
        public const long Million = 1000000L;  // 英文分支：1M（100 万）
        public const long Billion = 1000000000L; // 英文分支：1B（10 亿）

        public static string Format(long beans)
        {
            if (Localization.IsEnglish) return FormatEn(beans);
            // long.MinValue 取负会溢出回自身导致无限递归，这里按 MaxValue 近似显示（末位差 1，两位小数下不可见）
            if (beans == long.MinValue) return "-" + Format(long.MaxValue);
            if (beans < 0) return "-" + Format(-beans);
            if (beans >= Yi)
            {
                double v = beans / (double)Yi;
                return Trim(v) + "亿";
            }
            if (beans >= Wan)
            {
                double v = beans / (double)Wan;
                // 四舍五入后顶到 10000 万时进位显示为亿（如 99999999 → 1亿，而不是 10000万）
                if (v >= 9999.995) return Trim(beans / (double)Yi) + "亿";
                return Trim(v) + "万";
            }
            return beans.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>英文分支（Localization.CurrentLanguage == 1 时走这里）：
        /// 万/亿不能直译，改用 K/M/B：&gt;= 10 亿显示 x.xxB；&gt;= 100 万显示 x.xxM；
        /// &gt;= 1000 显示 x.xxK；更小显示带千分位逗号的原数。
        /// 小数固定两位不去尾零（2.00M、1.50B），负数处理与中文分支同款。</summary>
        private static string FormatEn(long beans)
        {
            // 同 Format：防 long.MinValue 取负溢出导致的无限递归
            if (beans == long.MinValue) return "-" + FormatEn(long.MaxValue);
            if (beans < 0) return "-" + FormatEn(-beans);
            if (beans >= Billion)
            {
                double v = beans / (double)Billion;
                return v.ToString("0.00", CultureInfo.InvariantCulture) + "B";
            }
            if (beans >= Million)
            {
                double v = beans / (double)Million;
                // 四舍五入后顶到 1000.00M 时进位为 B（如 999999999 → 1.00B）
                if (v >= 999.995) return (beans / (double)Billion).ToString("0.00", CultureInfo.InvariantCulture) + "B";
                return v.ToString("0.00", CultureInfo.InvariantCulture) + "M";
            }
            if (beans >= Thousand)
            {
                double v = beans / (double)Thousand;
                // 同上：999999 → 1.00M，而不是 1000.00K
                if (v >= 999.995) return (beans / (double)Million).ToString("0.00", CultureInfo.InvariantCulture) + "M";
                return v.ToString("0.00", CultureInfo.InvariantCulture) + "K";
            }
            return beans.ToString("N0", CultureInfo.InvariantCulture);
        }

        private static string Trim(double v)
        {
            string s = v.ToString("0.00", CultureInfo.InvariantCulture);
            if (s.EndsWith(".00")) return s.Substring(0, s.Length - 3);
            if (s.EndsWith("0")) return s.Substring(0, s.Length - 1);
            return s;
        }
    }
}

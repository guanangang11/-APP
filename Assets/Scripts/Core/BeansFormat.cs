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

        public static string Format(long beans)
        {
            if (beans < 0) return "-" + Format(-beans);
            if (beans >= Yi)
            {
                double v = beans / (double)Yi;
                return Trim(v) + "亿";
            }
            if (beans >= Wan)
            {
                double v = beans / (double)Wan;
                return Trim(v) + "万";
            }
            return beans.ToString();
        }

        private static string Trim(double v)
        {
            string s = v.ToString("0.00");
            if (s.EndsWith(".00")) return s.Substring(0, s.Length - 3);
            if (s.EndsWith("0")) return s.Substring(0, s.Length - 1);
            return s;
        }
    }
}

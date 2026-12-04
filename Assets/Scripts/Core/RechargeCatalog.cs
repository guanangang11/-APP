using System;
using System.Collections.Generic;

namespace ChuanYue.App
{
    /// <summary>充值商品目录（数据表，UI 只读表、不硬编码价格）。
    /// 面向全球市场：价格为美元标价。合规说明：豆子/钻石均为虚拟货币，
    /// 只能用于游戏内消费，不可提现、不可兑换现金。真实扣款必须走服务端验单
    /// 后才发货，本文件只管商品定义。</summary>
    public enum RechargeCurrency { Beans, Diamonds }

    [Serializable]
    public class RechargeProduct
    {
        public string id;          // 如 bean_6、dia_30
        public string name;        // 如 "6000万豆"
        public RechargeCurrency currency;
        public long amount;        // 到账数量（豆或钻，首充双倍前）。豆子用 long：85 亿超 int32 上限。
        public int priceCents;     // 价格（美分），99 = $0.99
        public int diamondCost;    // 兑换类专用：需花费的钻石数；充值类为 0
        public string tag;         // 展示角标，如 "首充双倍"、"超值"

        public string PriceText { get { return "$" + (priceCents / 100) + "." + (priceCents % 100).ToString("00"); } }
        public string AmountText { get { return currency == RechargeCurrency.Beans ? BeansFormat.Format(amount) + " 豆" : amount.ToString() + " 钻"; } }
    }

    public static class RechargeCatalog
    {
        /// <summary>豆子包：$0.99 / $4.99 / $9.99 / $19.99 / $49.99 / $99.99。
        /// 原版量级 ×10000：6000万 / 3.2亿 / 7.5亿 / 15亿 / 40亿 / 85亿。</summary>
        public static readonly List<RechargeProduct> BeanPacks = new List<RechargeProduct>
        {
            new RechargeProduct { id = "bean_099",  name = "6000万豆", currency = RechargeCurrency.Beans, amount = 60000000L,   priceCents = 99,   tag = "首充双倍" },
            new RechargeProduct { id = "bean_499",  name = "3.2亿豆",  currency = RechargeCurrency.Beans, amount = 320000000L,  priceCents = 499,  tag = "首充双倍" },
            new RechargeProduct { id = "bean_999",  name = "7.5亿豆",  currency = RechargeCurrency.Beans, amount = 750000000L,  priceCents = 999,  tag = "首充双倍" },
            new RechargeProduct { id = "bean_1999", name = "15亿豆",   currency = RechargeCurrency.Beans, amount = 1500000000L, priceCents = 1999, tag = "首充双倍" },
            new RechargeProduct { id = "bean_4999", name = "40亿豆",   currency = RechargeCurrency.Beans, amount = 4000000000L, priceCents = 4999, tag = "首充双倍" },
            new RechargeProduct { id = "bean_9999", name = "85亿豆",   currency = RechargeCurrency.Beans, amount = 8500000000L, priceCents = 9999, tag = "首充双倍" },
        };

        /// <summary>钻石包：$0.99 / $4.99 / $9.99。</summary>
        public static readonly List<RechargeProduct> DiamondPacks = new List<RechargeProduct>
        {
            new RechargeProduct { id = "dia_099",  name = "60 钻",  currency = RechargeCurrency.Diamonds, amount = 60,  priceCents = 99,  tag = "首充双倍" },
            new RechargeProduct { id = "dia_499", name = "320 钻", currency = RechargeCurrency.Diamonds, amount = 320, priceCents = 499, tag = "首充双倍" },
            new RechargeProduct { id = "dia_999", name = "750 钻", currency = RechargeCurrency.Diamonds, amount = 750, priceCents = 999, tag = "首充双倍" },
        };

        /// <summary>豆换钻（商城内兑换，非充值）：10 钻 = 1000万豆（×10000 放大前是 1000 豆）。</summary>
        public static readonly List<RechargeProduct> ExchangePacks = new List<RechargeProduct>
        {
            new RechargeProduct { id = "ex_1000",  name = "1000万豆", currency = RechargeCurrency.Beans, amount = 10000000L,  priceCents = 0, diamondCost = 10,  tag = "" },
            new RechargeProduct { id = "ex_3000",  name = "3000万豆", currency = RechargeCurrency.Beans, amount = 30000000L,  priceCents = 0, diamondCost = 30,  tag = "" },
            new RechargeProduct { id = "ex_6000",  name = "6000万豆", currency = RechargeCurrency.Beans, amount = 60000000L,  priceCents = 0, diamondCost = 60,  tag = "" },
            new RechargeProduct { id = "ex_10000", name = "1亿豆",    currency = RechargeCurrency.Beans, amount = 100000000L, priceCents = 0, diamondCost = 100, tag = "" },
        };

        public static RechargeProduct Find(string id)
        {
            foreach (var p in BeanPacks) if (p.id == id) return p;
            foreach (var p in DiamondPacks) if (p.id == id) return p;
            foreach (var p in ExchangePacks) if (p.id == id) return p;
            return null;
        }

        /// <summary>该档位是否还能享受首充双倍（每个商品 id 终身一次）。</summary>
        public static bool CanFirstDouble(string productId)
        {
            return UnityEngine.PlayerPrefs.GetInt(FirstDoubleKey(productId), 0) == 0;
        }

        public static void MarkFirstDoubleUsed(string productId)
        {
            UnityEngine.PlayerPrefs.SetInt(FirstDoubleKey(productId), 1);
            UnityEngine.PlayerPrefs.Save();
        }

        public static string FirstDoubleKey(string productId) { return "cy_first_" + productId; }
    }
}

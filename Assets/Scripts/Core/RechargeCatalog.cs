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
        public string name;        // 如 "6000 豆"
        public RechargeCurrency currency;
        public int amount;         // 到账数量（豆或钻，首充双倍前）
        public int priceCents;     // 价格（美分），99 = $0.99
        public int diamondCost;    // 兑换类专用：需花费的钻石数；充值类为 0
        public string tag;         // 展示角标，如 "首充双倍"、"超值"

        public string PriceText { get { return "$" + (priceCents / 100) + "." + (priceCents % 100).ToString("00"); } }
        public string AmountText { get { return amount.ToString() + (currency == RechargeCurrency.Beans ? " 豆" : " 钻"); } }
    }

    public static class RechargeCatalog
    {
        /// <summary>豆子包：$0.99 / $4.99 / $9.99 / $19.99 / $49.99 / $99.99。</summary>
        public static readonly List<RechargeProduct> BeanPacks = new List<RechargeProduct>
        {
            new RechargeProduct { id = "bean_099",  name = "6000 豆",    currency = RechargeCurrency.Beans, amount = 6000,   priceCents = 99,   tag = "首充双倍" },
            new RechargeProduct { id = "bean_499",  name = "32000 豆",   currency = RechargeCurrency.Beans, amount = 32000,  priceCents = 499,  tag = "首充双倍" },
            new RechargeProduct { id = "bean_999",  name = "75000 豆",   currency = RechargeCurrency.Beans, amount = 75000,  priceCents = 999,  tag = "首充双倍" },
            new RechargeProduct { id = "bean_1999", name = "150000 豆",  currency = RechargeCurrency.Beans, amount = 150000, priceCents = 1999, tag = "首充双倍" },
            new RechargeProduct { id = "bean_4999", name = "400000 豆",  currency = RechargeCurrency.Beans, amount = 400000, priceCents = 4999, tag = "首充双倍" },
            new RechargeProduct { id = "bean_9999", name = "850000 豆",  currency = RechargeCurrency.Beans, amount = 850000, priceCents = 9999, tag = "首充双倍" },
        };

        /// <summary>钻石包：$0.99 / $4.99 / $9.99。</summary>
        public static readonly List<RechargeProduct> DiamondPacks = new List<RechargeProduct>
        {
            new RechargeProduct { id = "dia_099",  name = "60 钻",  currency = RechargeCurrency.Diamonds, amount = 60,  priceCents = 99,  tag = "首充双倍" },
            new RechargeProduct { id = "dia_499", name = "320 钻", currency = RechargeCurrency.Diamonds, amount = 320, priceCents = 499, tag = "首充双倍" },
            new RechargeProduct { id = "dia_999", name = "750 钻", currency = RechargeCurrency.Diamonds, amount = 750, priceCents = 999, tag = "首充双倍" },
        };

        /// <summary>豆换钻（商城内兑换，非充值）：10 钻 = 1000 豆。</summary>
        public static readonly List<RechargeProduct> ExchangePacks = new List<RechargeProduct>
        {
            new RechargeProduct { id = "ex_1000",  name = "1000 豆",  currency = RechargeCurrency.Beans, amount = 1000,  priceCents = 0, diamondCost = 10,  tag = "" },
            new RechargeProduct { id = "ex_3000",  name = "3000 豆",  currency = RechargeCurrency.Beans, amount = 3000,  priceCents = 0, diamondCost = 30,  tag = "" },
            new RechargeProduct { id = "ex_6000",  name = "6000 豆",  currency = RechargeCurrency.Beans, amount = 6000,  priceCents = 0, diamondCost = 60,  tag = "" },
            new RechargeProduct { id = "ex_10000", name = "10000 豆", currency = RechargeCurrency.Beans, amount = 10000, priceCents = 0, diamondCost = 100, tag = "" },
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

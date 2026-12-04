using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>一条购买记录（写 PlayerPrefs 的 cy_orders，JSON 数组）。</summary>
    [Serializable]
    public class OrderRecord
    {
        public string orderId;       // CY + yyyyMMddHHmmss + 4 位随机
        public string productId;
        public string productName;
        public int priceCents;       // 实付金额（美分）；兑换类为 0
        public string currency;      // "beans" / "diamonds"
        public long amountGranted;   // 实际到账数（已含首充双倍）。long：85 亿豆超 int32 上限。
        public string channel;       // Simulated / AppleIAP / GooglePlay / Exchange
        public string status;        // success / cancelled / failed
        public string time;          // yyyy-MM-dd HH:mm
    }

    [Serializable]
    public class OrderList
    {
        public List<OrderRecord> orders = new List<OrderRecord>();
    }

    /// <summary>购买记录存取（PlayerPrefs + JsonUtility，最新在前，最多留 50 条）。
    /// 注意：本地记录只是给玩家查看的流水；真实对账以服务端订单为准。</summary>
    public static class OrderStore
    {
        public const string OrdersKey = "cy_orders";
        private const int MaxRecords = 50;

        public static List<OrderRecord> Load()
        {
            string json = PlayerPrefs.GetString(OrdersKey, "");
            if (string.IsNullOrEmpty(json)) return new List<OrderRecord>();
            try
            {
                var list = JsonUtility.FromJson<OrderList>(json);
                return list != null && list.orders != null ? list.orders : new List<OrderRecord>();
            }
            catch
            {
                return new List<OrderRecord>();
            }
        }

        public static void Add(OrderRecord r)
        {
            var list = Load();
            list.Insert(0, r);
            while (list.Count > MaxRecords) list.RemoveAt(list.Count - 1);
            PlayerPrefs.SetString(OrdersKey, JsonUtility.ToJson(new OrderList { orders = list }));
            PlayerPrefs.Save();
        }
    }

    /// <summary>充值服务：选商品 → 渠道下单 → 支付回调 → 发货 → 记账。
    /// 发货规则：支付成功后才加豆/钻；首充双倍每个商品 id 终身一次。
    /// 真实渠道接通前，客户端回调成功不等于钱到账——必须等服务端验单，
    /// 正式实现里应把“验单通过”作为发货的前置条件（见 RECHARGE.md）。</summary>
    public static class RechargeService
    {
        private static readonly System.Random _rng = new System.Random();

        public static string NewOrderId()
        {
            return "CY" + DateTime.Now.ToString("yyyyMMddHHmmss") + _rng.Next(1000, 10000);
        }

        /// <summary>购买一个充值商品。成功发货后调用 onDone(true, 到账数)。</summary>
        public static void Buy(RechargeProduct product, PaymentChannel channel,
            GameObject uiRoot, ProfileStore profile, Action<bool, long, string> onDone)
        {
            if (product == null || product.priceCents <= 0)
            {
                onDone(false, 0, "商品无效");
                return;
            }
            var provider = PaymentProviderFactory.Get(channel);
            string orderId = provider.CreateOrder(product);
            provider.Pay(orderId, product, uiRoot, result =>
            {
                if (result == null || !result.IsSuccess)
                {
                    Record(product, channel.ToString(), 0,
                        result != null && result.status == PaymentStatus.Cancelled ? "cancelled" : "failed", orderId);
                    onDone(false, 0, result != null ? result.message : "支付失败");
                    return;
                }
                long granted = Fulfill(product, profile);
                Record(product, channel.ToString(), granted, "success", orderId);
                onDone(true, granted, "支付成功，已到账 " + (product.currency == RechargeCurrency.Beans ? BeansFormat.Format(granted) + " 豆" : granted + " 钻"));
            });
        }

        /// <summary>钻石换豆子（商城内兑换，不走支付渠道，直接扣钻发豆）。</summary>
        public static bool Exchange(RechargeProduct product, ProfileStore profile, out string message)
        {
            message = "";
            if (product == null || product.diamondCost <= 0)
            {
                message = "兑换商品无效";
                return false;
            }
            if (profile.Diamonds < product.diamondCost)
            {
                message = "钻石不足";
                return false;
            }
            profile.AddDiamonds(-product.diamondCost);
            profile.AddBeans(product.amount);
            OrderStore.Add(new OrderRecord
            {
                orderId = NewOrderId(),
                productId = product.id,
                productName = product.name + "（钻石兑换）",
                priceCents = 0,
                currency = "beans",
                amountGranted = product.amount,
                channel = "Exchange",
                status = "success",
                time = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            });
            message = "已兑换 " + BeansFormat.Format(product.amount) + " 豆";
            return true;
        }

        /// <summary>发货：首充双倍只生效一次，用完即记 cy_first_&lt;id&gt;。</summary>
        private static long Fulfill(RechargeProduct product, ProfileStore profile)
        {
            bool first = RechargeCatalog.CanFirstDouble(product.id);
            long granted = first ? product.amount * 2 : product.amount;
            if (product.currency == RechargeCurrency.Beans) profile.AddBeans(granted);
            else profile.AddDiamonds((int)granted);
            if (first) RechargeCatalog.MarkFirstDoubleUsed(product.id);
            return granted;
        }

        private static void Record(RechargeProduct product, string channel, long granted, string status, string orderId)
        {
            OrderStore.Add(new OrderRecord
            {
                orderId = orderId,
                productId = product.id,
                productName = product.name,
                priceCents = product.priceCents,
                currency = product.currency == RechargeCurrency.Beans ? "beans" : "diamonds",
                amountGranted = granted,
                channel = channel,
                status = status,
                time = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            });
        }
    }
}

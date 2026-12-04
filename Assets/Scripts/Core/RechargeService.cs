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

        /// <summary>购买一个充值商品。成功发货后调用 onDone(true, 到账数)。
        /// 联网模式：支付成功后必须经服务端验单才发货（/api/shop/verify），
        /// 发货数以服务端返回为准，本地不再自己加豆/加钻；验单失败不发货。</summary>
        public static void Buy(RechargeProduct product, PaymentChannel channel,
            GameObject uiRoot, ProfileStore profile, Action<bool, long, string> onDone)
        {
            if (GameModeManager.IsOnline)
            {
                BuyOnline(product, channel, uiRoot, profile, onDone);
                return;
            }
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

        /// <summary>联网购买：渠道支付 → 服务端验单（/api/shop/verify）→ 服务端发货。
        /// 收据（receipt）目前为空：真实渠道（Apple IAP / Google Play）的收据
        /// 需由各渠道的 Pay 回调带回，当前两个真实渠道还是空实现（TODO），
        /// stub 验单模式下空收据可通过；切 live 验单前必须把收据接进来。</summary>
        public static void BuyOnline(RechargeProduct product, PaymentChannel channel,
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
                string transactionId = !string.IsNullOrEmpty(result.transactionId) ? result.transactionId : orderId;
                string channelName = channel == PaymentChannel.AppleIAP ? "apple" : channel == PaymentChannel.GooglePlay ? "google" : "apple";
                ApiClient.ShopVerify(channelName, product.id, "", transactionId, (ok, verify) =>
                {
                    if (!ok || verify == null)
                    {
                        Record(product, channel.ToString(), 0, "failed", orderId);
                        onDone(false, 0, "支付成功但验单失败，请在购买记录中查看或联系客服");
                        return;
                    }
                    profile.SyncCurrency(verify.beans, verify.diamonds);
                    Record(product, channel.ToString(), verify.granted, "success", orderId);
                    string got = product.currency == RechargeCurrency.Beans
                        ? BeansFormat.Format(verify.granted) + " 豆"
                        : verify.granted + " 钻";
                    onDone(true, verify.granted, "支付成功，已到账 " + got +
                        (verify.firstDouble ? "（首充双倍）" : ""));
                });
            });
        }

        /// <summary>钻石换豆子（商城内兑换，不走支付渠道，直接扣钻发豆）。</summary>
        public static bool Exchange(RechargeProduct product, ProfileStore profile, out string message)
        {
            if (GameModeManager.IsOnline)
            {
                // 联网模式是异步接口（调服务端），同步签名无法返回结果；
                // 调用方（RechargePanel）应改调 ExchangeOnline。
                message = "联网模式请稍候";
                return false;
            }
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

        /// <summary>联网钻石换豆子：调服务端 /api/shop/exchange，服务端扣钻发豆，
        /// 返回最新余额后同步本地缓存。失败不扣钻（服务端校验在先）。</summary>
        public static void ExchangeOnline(RechargeProduct product, ProfileStore profile, Action<bool, string> onDone)
        {
            if (product == null || product.diamondCost <= 0)
            {
                onDone(false, "兑换商品无效");
                return;
            }
            ApiClient.ShopExchange(product.id, (ok, dto) =>
            {
                if (!ok || dto == null)
                {
                    onDone(false, "兑换失败，请检查网络后重试");
                    return;
                }
                profile.SyncCurrency(dto.beans, dto.diamonds);
                OrderStore.Add(new OrderRecord
                {
                    orderId = NewOrderId(),
                    productId = product.id,
                    productName = product.name + "（钻石兑换）",
                    priceCents = 0,
                    currency = "beans",
                    amountGranted = dto.grantedBeans,
                    channel = "Exchange",
                    status = "success",
                    time = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                });
                onDone(true, "已兑换 " + BeansFormat.Format(dto.grantedBeans) + " 豆");
            });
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

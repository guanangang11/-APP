using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_PURCHASING
using UnityEngine.Purchasing;
#endif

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
                onDone(false, 0, Localization.Get("商品无效"));
                return;
            }
            var provider = ResolveProvider(channel);
            string orderId = provider.CreateOrder(product);
            provider.Pay(orderId, product, uiRoot, result =>
            {
                if (result == null || !result.IsSuccess)
                {
                    Record(product, channel.ToString(), 0,
                        result != null && result.status == PaymentStatus.Cancelled ? "cancelled" : "failed", orderId);
                    onDone(false, 0, result != null ? Localization.Get(result.message) : Localization.Get("支付失败"));
                    return;
                }
                long granted = Fulfill(product, profile);
                Record(product, channel.ToString(), granted, "success", orderId, profile);
                onDone(true, granted, Localization.Get("支付成功，已到账 ") + (product.currency == RechargeCurrency.Beans ? BeansFormat.Format(granted) + Localization.Get(" 豆") : granted + Localization.Get(" 钻")));
            });
        }

        /// <summary>联网购买：渠道支付 → 服务端验单（/api/shop/verify）→ 服务端发货。
        /// 真实渠道（Unity Purchasing）的收据由 UnityPurchasingProvider 在
        /// ProcessPurchase 里暂存，验单时按 transactionId 取出随请求发给服务端；
        /// 收据为空时不发货。模拟渠道仍传空收据（stub 验单模式可通过）。</summary>
        public static void BuyOnline(RechargeProduct product, PaymentChannel channel,
            GameObject uiRoot, ProfileStore profile, Action<bool, long, string> onDone)
        {
            if (product == null || product.priceCents <= 0)
            {
                onDone(false, 0, Localization.Get("商品无效"));
                return;
            }
            var provider = ResolveProvider(channel);
            string orderId = provider.CreateOrder(product);
            provider.Pay(orderId, product, uiRoot, result =>
            {
                if (result == null || !result.IsSuccess)
                {
                    Record(product, channel.ToString(), 0,
                        result != null && result.status == PaymentStatus.Cancelled ? "cancelled" : "failed", orderId);
                    onDone(false, 0, result != null ? Localization.Get(result.message) : Localization.Get("支付失败"));
                    return;
                }
                string transactionId = !string.IsNullOrEmpty(result.transactionId) ? result.transactionId : orderId;
                string channelName = channel == PaymentChannel.AppleIAP ? "apple" : channel == PaymentChannel.GooglePlay ? "google" : "apple";
                // 真实渠道：收据必须随验单发给服务端；收据为空不发货。
                // 模拟渠道仍传空收据（stub 验单模式可通过）。
                bool isRealChannel = channel == PaymentChannel.AppleIAP || channel == PaymentChannel.GooglePlay;
                string receipt = "";
                if (isRealChannel)
                {
                    receipt = UnityPurchasingProvider.GetReceipt(transactionId);
                    if (string.IsNullOrEmpty(receipt))
                    {
                        Record(product, channel.ToString(), 0, "failed", orderId);
                        onDone(false, 0, Localization.Get("支付成功但未取到购买收据，未发货：请在购买记录中查看或联系客服（错误码 UP_NO_RECEIPT）"));
                        return;
                    }
                }
                ApiClient.ShopVerify(channelName, product.id, receipt, transactionId, (ok, verify) =>
                {
                    if (!ok || verify == null)
                    {
                        Record(product, channel.ToString(), 0, "failed", orderId);
                        onDone(false, 0, Localization.Get("支付成功但验单失败，请在购买记录中查看或联系客服"));
                        return;
                    }
                    // 验单通过：确认交易（消耗型商品确认后才消耗，之后可再次购买；
                    // 验单失败时不确认，交易保持 Pending，商店下次启动会重新投递）。
                    if (isRealChannel) UnityPurchasingProvider.ConfirmPurchase(transactionId);
                    profile.SyncCurrency(verify.beans, verify.diamonds);
                    Record(product, channel.ToString(), verify.granted, "success", orderId, profile, transactionId);
                    string got = product.currency == RechargeCurrency.Beans
                        ? BeansFormat.Format(verify.granted) + Localization.Get(" 豆")
                        : verify.granted + Localization.Get(" 钻");
                    onDone(true, verify.granted, Localization.Get("支付成功，已到账 ") + got +
                        (verify.firstDouble ? Localization.Get("（首充双倍）") : ""));
                });
            });
        }

        /// <summary>恢复购买（供 UI 调用，本轮只留入口、不接 UI）：认领商店里未确认的
        /// 交易——上次验单失败保持 Pending 的、换设备/重装后商店重新投递的——逐笔走
        /// 与 BuyOnline 完全相同的服务端验单路径：收据为空不发货、验单通过才
        /// ConfirmPurchase 并发货（到账数以服务端返回为准），不另开后门。
        /// onDone(成功, 恢复到账笔数, 说明)。Simulated 渠道为空操作，直接回调
        /// (true, 0, …)；真实渠道必须联网验单，离线时直接回调失败，不在本地凭收据发货。
        /// 验单未通过的交易不确认、不记失败流水，保持 Pending，下次启动商店重新投递，
        /// 可再次恢复。</summary>
        public static void RestorePurchases(PaymentChannel channel, ProfileStore profile, Action<bool, int, string> onDone)
        {
            if (channel == PaymentChannel.Simulated)
            {
                onDone(true, 0, Localization.Get("模拟渠道没有可恢复的购买"));
                return;
            }
            if (!GameModeManager.IsOnline)
            {
                onDone(false, 0, Localization.Get("恢复购买需要联网验单，请联网后重试"));
                return;
            }
            string channelName = channel == PaymentChannel.AppleIAP ? "apple" : "google";
            int remaining = 0;
            int grantedCount = 0;
            int failedCount = 0;
            Action finishOne = () =>
            {
                remaining--;
                if (remaining > 0) return;
                if (grantedCount > 0)
                {
                    string msg = Localization.Get("已恢复 ") + grantedCount + Localization.Get(" 笔购买并到账");
                    if (failedCount > 0) msg += Localization.Get("；另有 ") + failedCount + Localization.Get(" 笔验单未通过，已保留，重启游戏后会自动重试");
                    onDone(true, grantedCount, msg);
                }
                else
                {
                    onDone(false, 0, Localization.Get("恢复到的购买验单未通过，已保留，重启游戏后会自动重试"));
                }
            };
            UnityPurchasingProvider.Restore(channel, (restored, error) =>
            {
                if (restored == null)
                {
                    onDone(false, 0, string.IsNullOrEmpty(error) ? Localization.Get("恢复购买失败，请稍后再试") : Localization.Get(error));
                    return;
                }
                if (restored.Count == 0)
                {
                    onDone(true, 0, Localization.Get("没有可恢复的购买"));
                    return;
                }
                remaining = restored.Count;
                foreach (var tx in restored)
                {
                    var product = RechargeCatalog.Find(tx.productId);
                    if (product == null || string.IsNullOrEmpty(tx.transactionId) || string.IsNullOrEmpty(tx.receipt))
                    {
                        // 对不上目录或没有收据：不发货，保持未确认，下次启动还会重新投递。
                        failedCount++;
                        finishOne();
                        continue;
                    }
                    ApiClient.ShopVerify(channelName, product.id, tx.receipt, tx.transactionId, (ok, verify) =>
                    {
                        if (!ok || verify == null)
                        {
                            failedCount++;
                            finishOne();
                            return;
                        }
                        UnityPurchasingProvider.ConfirmPurchase(tx.transactionId);
                        profile.SyncCurrency(verify.beans, verify.diamonds);
                        Record(product, channel.ToString(), verify.granted, "success", NewOrderId(), profile, tx.transactionId);
                        grantedCount++;
                        finishOne();
                    });
                }
            });
        }

        /// <summary>钻石换豆子（商城内兑换，不走支付渠道，直接扣钻发豆）。</summary>
        public static bool Exchange(RechargeProduct product, ProfileStore profile, out string message)
        {
            if (GameModeManager.IsOnline)
            {
                // 联网模式是异步接口（调服务端），同步签名无法返回结果；
                // 调用方（RechargePanel）应改调 ExchangeOnline。
                message = Localization.Get("联网模式请稍候");
                return false;
            }
            message = "";
            if (product == null || product.diamondCost <= 0)
            {
                message = Localization.Get("兑换商品无效");
                return false;
            }
            if (profile.Diamonds < product.diamondCost)
            {
                message = Localization.Get("钻石不足");
                return false;
            }
            profile.AddDiamonds(-product.diamondCost);
            profile.AddBeans(product.amount);
            OrderStore.Add(new OrderRecord
            {
                orderId = NewOrderId(),
                productId = product.id,
                productName = product.name + Localization.Get("（钻石兑换）"),
                priceCents = 0,
                currency = "beans",
                amountGranted = product.amount,
                channel = "Exchange",
                status = "success",
                time = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            });
            message = Localization.Get("已兑换 ") + BeansFormat.Format(product.amount) + Localization.Get(" 豆");
            return true;
        }

        /// <summary>联网钻石换豆子：调服务端 /api/shop/exchange，服务端扣钻发豆，
        /// 返回最新余额后同步本地缓存。失败不扣钻（服务端校验在先）。</summary>
        public static void ExchangeOnline(RechargeProduct product, ProfileStore profile, Action<bool, string> onDone)
        {
            if (product == null || product.diamondCost <= 0)
            {
                onDone(false, Localization.Get("兑换商品无效"));
                return;
            }
            ApiClient.ShopExchange(product.id, (ok, dto) =>
            {
                if (!ok || dto == null)
                {
                    onDone(false, Localization.Get("兑换失败，请检查网络后重试"));
                    return;
                }
                profile.SyncCurrency(dto.beans, dto.diamonds);
                OrderStore.Add(new OrderRecord
                {
                    orderId = NewOrderId(),
                    productId = product.id,
                    productName = product.name + Localization.Get("（钻石兑换）"),
                    priceCents = 0,
                    currency = "beans",
                    amountGranted = dto.grantedBeans,
                    channel = "Exchange",
                    status = "success",
                    time = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                });
                onDone(true, Localization.Get("已兑换 ") + BeansFormat.Format(dto.grantedBeans) + Localization.Get(" 豆"));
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

        private static void Record(RechargeProduct product, string channel, long granted, string status, string orderId,
            ProfileStore profile = null, string dedupId = null)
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
            // 累计充值统计的唯一计入点：三条到账路径（本地 Buy 发货后、联网
            // BuyOnline 验单通过后、RestorePurchases 恢复验单通过后）都只经
            // Record(..., "success", ...) 汇合到这里，别处不再重复加。
            // 失败/取消流水 status 不是 success，不计；钻石兑换不走 Record
            // （Exchange/ExchangeOnline 直接写 OrderStore 且 priceCents=0），不计。
            if (status == "success")
                CountRechargeOnce(profile, product, !string.IsNullOrEmpty(dedupId) ? dedupId : orderId);
        }

        // 已计入累计充值额的交易号集合（PlayerPrefs，换行分隔，最多留最近 500 个）。
        // 防重口径：同一笔商店交易无论被正常购买流程到账、还是被恢复购买流程
        // 重新投递后再次验单到账，都以 transactionId 只计一次；本地模拟渠道
        // 没有 transactionId 时退回用本次订单的 orderId（每笔 Buy 生成唯一值）。
        private const string CountedRechargeTxKey = "cy_stat_recharge_counted_tx";
        private const int MaxCountedRechargeTx = 500;

        private static void CountRechargeOnce(ProfileStore profile, RechargeProduct product, string dedupId)
        {
            if (profile == null || product == null || product.priceCents <= 0) return;
            if (!string.IsNullOrEmpty(dedupId))
            {
                string raw = PlayerPrefs.GetString(CountedRechargeTxKey, "");
                var ids = new List<string>();
                if (!string.IsNullOrEmpty(raw))
                {
                    foreach (var s in raw.Split('\n'))
                        if (!string.IsNullOrEmpty(s)) ids.Add(s);
                }
                if (ids.Contains(dedupId)) return; // 同一笔交易已计过：恢复重投不重复计
                ids.Add(dedupId);
                while (ids.Count > MaxCountedRechargeTx) ids.RemoveAt(0);
                PlayerPrefs.SetString(CountedRechargeTxKey, string.Join("\n", ids.ToArray()));
                PlayerPrefs.Save();
            }
            profile.AddRechargeCents(product.priceCents);
        }

        /// <summary>按渠道取支付提供者。真实渠道（Apple IAP / Google Play）在联网
        /// 模式下走 UnityPurchasingProvider（可验单）；本地模式下真实渠道无法验单，
        /// 仍走原工厂的 stub（直接返回失败，绝不假装成功发货）。Simulated 始终走原工厂。</summary>
        private static IPaymentProvider ResolveProvider(PaymentChannel channel)
        {
            if (GameModeManager.IsOnline && (channel == PaymentChannel.AppleIAP || channel == PaymentChannel.GooglePlay))
                return UnityPurchasingProvider.ForChannel(channel);
            return PaymentProviderFactory.Get(channel);
        }
    }

    /// <summary>Unity Purchasing 真实渠道（Apple IAP / Google Play 共用一个实现，
    /// 按当前平台走对应商店）。商品以 RechargeCatalog 为准：注册全部 priceCents &gt; 0
    /// 的商品（豆包 6 个 + 钻石包 3 个，共 9 个消耗型 Consumable，可重复购买）；
    /// 钻石兑换（priceCents == 0）不是商店商品，不注册。
    /// 购买流程：初始化一次 → 按 RechargeCatalog 注册商品 → InitiatePurchase →
    /// ProcessPurchase 里取收据（按 transactionId 暂存，返回 Pending）→
    /// RechargeService.BuyOnline 把收据发服务端验单 → 验单通过才 ConfirmPurchase。
    /// 注意：PaymentResult 没有收据字段（IPaymentProvider.cs 未动），收据走静态
    /// GetReceipt(transactionId) 查询；Simulated 渠道不受影响，仍走原工厂。
    /// IPaymentProvider.cs 里的 AppleIAPProvider / GooglePlayBillingProvider 两个
    /// stub 保留，待真机验证通过后再删（见 hidden_files/UNITY_PURCHASING.md）。
    /// 错误码（放在 PaymentResult.message 开头，格式 [CODE] 说明）：
    /// UP_NOT_READY 商店未初始化；UP_INIT_FAILED 初始化失败；
    /// UP_PRODUCT_MISSING 商品未在商店建好；UP_PRODUCT_NOT_AVAILABLE 商品不可购买；
    /// UP_USER_CANCELLED 用户取消；UP_PAYMENT_DECLINED 支付被拒；
    /// UP_EXISTING_PENDING 有未完成交易；UP_SIGNATURE_INVALID 收据签名无效；
    /// UP_NO_RECEIPT 支付成功但无收据（不发货）；UP_UNKNOWN 未知错误；
    /// UP_RESTORE_BUSY 已有恢复购买在进行；UP_RESTORE_FAILED 平台恢复失败；
    /// UP_RESTORE_TIMEOUT 恢复购买超时。
    /// 恢复购买：Restore() 认领 ProcessPurchase 暂存的未确认交易，并调平台恢复
    /// 流程（iOS 走 IAppleExtensions、Android 走 IGooglePlayStoreExtensions 的
    /// RestoreTransactions），收集到的交易交回 RechargeService.RestorePurchases
    /// 逐笔走服务端验单（与正常购买同一路径），验单通过才 ConfirmPurchase 发货。
    /// 只有 com.unity.purchasing 接入时才编译真实实现（UNITY_PURCHASING 宏），
    /// 否则 Pay 直接返回 UP_NOT_READY 失败，绝不假装成功。</summary>
    public class UnityPurchasingProvider : IPaymentProvider
#if UNITY_PURCHASING
        , IStoreListener
#endif
    {
        private readonly PaymentChannel _channel;

        public PaymentChannel Channel { get { return _channel; } }
        public string DisplayName { get { return _channel == PaymentChannel.GooglePlay ? "Google Play 结算" : "Apple 内购"; } }
        public bool IsAvailable
        {
            get
            {
                return Application.platform == RuntimePlatform.IPhonePlayer
                    || Application.platform == RuntimePlatform.Android;
            }
        }

        // 收据暂存：transactionId → 商店收据 JSON（iOS 为 App Store 收据，Android 为购买凭证）。
        private static readonly Dictionary<string, string> _receipts = new Dictionary<string, string>();

        // 每个渠道一个共享实例：工厂每次 new 一个 provider，商店初始化只做一次，
        // 监听器必须常驻，静态持有。
        private static UnityPurchasingProvider _apple;
        private static UnityPurchasingProvider _google;

        public static UnityPurchasingProvider ForChannel(PaymentChannel channel)
        {
            if (channel == PaymentChannel.GooglePlay)
            {
                if (_google == null) _google = new UnityPurchasingProvider(PaymentChannel.GooglePlay);
                return _google;
            }
            if (_apple == null) _apple = new UnityPurchasingProvider(PaymentChannel.AppleIAP);
            return _apple;
        }

        private UnityPurchasingProvider(PaymentChannel channel) { _channel = channel; }

        /// <summary>按 transactionId 取收据（BuyOnline 发服务端验单用）。取不到返回 ""。</summary>
        public static string GetReceipt(string transactionId)
        {
            if (string.IsNullOrEmpty(transactionId)) return "";
            string receipt;
            return _receipts.TryGetValue(transactionId, out receipt) ? receipt : "";
        }

        /// <summary>一笔恢复流程收集到的交易（恢复购买内部传递用）：
        /// RechargeService 拿它逐笔走与正常购买相同的服务端验单路径。</summary>
        public class RestoredPurchase
        {
            public string productId;
            public string transactionId;
            public string receipt;
        }

        /// <summary>恢复购买：认领已暂存的未确认交易，并调平台恢复流程拉取其余
        /// 未确认交易，收集齐后 onDone(交易列表, null)；失败 onDone(null, 带错误码
        /// 的说明)。发货不在这里做（由 RechargeService 走服务端验单）。
        /// 包未接入时直接返回 UP_NOT_READY，绝不假装恢复成功。</summary>
        public static void Restore(PaymentChannel channel, Action<List<RestoredPurchase>, string> onDone)
        {
#if UNITY_PURCHASING
            ForChannel(channel).BeginRestore(onDone);
#else
            onDone(null, "[UP_NOT_READY] Unity Purchasing 未接入（com.unity.purchasing 缺失），无法恢复购买。");
#endif
        }

        public string CreateOrder(RechargeProduct product)
        {
            return RechargeService.NewOrderId();
        }

        public void Pay(string orderId, RechargeProduct product, GameObject uiRoot, Action<PaymentResult> onResult)
        {
#if UNITY_PURCHASING
            EnqueuePurchase(orderId, product, onResult);
#else
            onResult(new PaymentResult { status = PaymentStatus.Failed, orderId = orderId, message = "[UP_NOT_READY] Unity Purchasing 未接入（com.unity.purchasing 缺失），无法发起真实支付。" });
#endif
        }

#if UNITY_PURCHASING
        private class PendingPurchase
        {
            public string orderId;
            public RechargeProduct product;
            public Action<PaymentResult> onResult;
        }

        private static IStoreController _store;
        private static readonly List<PendingPurchase> _pending = new List<PendingPurchase>();
        private static readonly Dictionary<string, Product> _pendingProducts = new Dictionary<string, Product>();
        private static bool _initialized;
        private static bool _initializing;
        private static string _initError;
        private static bool _purchaseInFlight;
        private static IExtensionProvider _extensions;
        // 已交给正常购买流程（BuyOnline 验单中）的交易，恢复购买不重复认领。
        private static readonly HashSet<string> _inPurchaseFlow = new HashSet<string>();
        private static bool _restoreInFlight;
        private static List<RestoredPurchase> _restoreCollected;
        private static HashSet<string> _restoreSeen;
        private static Action<List<RestoredPurchase>, string> _restoreDone;

        /// <summary>注册商品：以 RechargeCatalog 为准，全部 priceCents &gt; 0 的商品
        /// 都注册为消耗型（Consumable，可重复购买）。</summary>
        private static void RegisterProducts(ConfigurationBuilder builder)
        {
            foreach (var p in RechargeCatalog.BeanPacks)
                if (p.priceCents > 0) builder.AddProduct(p.id, ProductType.Consumable);
            foreach (var p in RechargeCatalog.DiamondPacks)
                if (p.priceCents > 0) builder.AddProduct(p.id, ProductType.Consumable);
        }

        private void EnqueuePurchase(string orderId, RechargeProduct product, Action<PaymentResult> onResult)
        {
            if (product == null || string.IsNullOrEmpty(product.id))
            {
                onResult(new PaymentResult { status = PaymentStatus.Failed, orderId = orderId, message = "[UP_PRODUCT_MISSING] 商品无效。" });
                return;
            }
            _pending.Add(new PendingPurchase { orderId = orderId, product = product, onResult = onResult });
            if (_initialized) { TryStartNext(); return; }
            if (!string.IsNullOrEmpty(_initError))
            {
                FailAllPending("[UP_INIT_FAILED] 商店初始化失败：" + _initError);
                return;
            }
            EnsureInitialized();
        }

        private void EnsureInitialized()
        {
            if (_initialized || _initializing) return;
            _initializing = true;
            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
            RegisterProducts(builder);
            UnityPurchasing.Initialize(this, builder);
        }

        private static void FailAllPending(string message)
        {
            var list = new List<PendingPurchase>(_pending);
            _pending.Clear();
            foreach (var req in list)
                req.onResult(new PaymentResult { status = PaymentStatus.Failed, orderId = req.orderId, message = message });
        }

        private static void TryStartNext()
        {
            if (_purchaseInFlight || _store == null || _pending.Count == 0) return;
            var req = _pending[0];
            var storeProduct = _store.GetProductById(req.product.id);
            if (storeProduct == null)
            {
                _pending.RemoveAt(0);
                req.onResult(new PaymentResult { status = PaymentStatus.Failed, orderId = req.orderId, message = "[UP_PRODUCT_MISSING] 商品 " + req.product.id + " 未在商店中找到：请先在 App Store Connect / Google Play Console 创建同 ID 的内购商品。" });
                TryStartNext();
                return;
            }
            if (!storeProduct.availableToPurchase)
            {
                _pending.RemoveAt(0);
                req.onResult(new PaymentResult { status = PaymentStatus.Failed, orderId = req.orderId, message = "[UP_PRODUCT_NOT_AVAILABLE] 商品 " + req.product.id + " 当前不可购买。" });
                TryStartNext();
                return;
            }
            _purchaseInFlight = true;
            _store.InitiatePurchase(storeProduct);
        }

        /// <summary>验单通过后确认交易（消耗型商品：确认即消耗，之后可再次购买）。
        /// 验单失败时不调，交易保持 Pending，商店下次启动会重新投递。</summary>
        public static void ConfirmPurchase(string transactionId)
        {
            if (_store == null || string.IsNullOrEmpty(transactionId)) return;
            Product product;
            if (_pendingProducts.TryGetValue(transactionId, out product))
            {
                _store.ConfirmPendingPurchase(product);
                _pendingProducts.Remove(transactionId);
            }
        }

        /// <summary>开始一次恢复：先认领 ProcessPurchase 已暂存的未确认交易，
        /// 再确保商店已初始化，最后调平台恢复流程；30 秒超时兜底（平台回调不达时
        /// 用已收集到的交易完成，一笔都没有则报超时）。</summary>
        private void BeginRestore(Action<List<RestoredPurchase>, string> onDone)
        {
            if (_restoreInFlight)
            {
                onDone(null, "[UP_RESTORE_BUSY] 恢复购买正在进行中，请稍候。");
                return;
            }
            _restoreInFlight = true;
            _restoreCollected = new List<RestoredPurchase>();
            _restoreSeen = new HashSet<string>();
            _restoreDone = onDone;
            PaymentCoroutineHost.Instance.StartCoroutine(RestoreTimeout());
            ClaimStashed();
            if (_initialized) { StartPlatformRestore(); return; }
            if (!string.IsNullOrEmpty(_initError))
            {
                FinishRestore(false, "[UP_INIT_FAILED] 商店初始化失败：" + _initError);
                return;
            }
            EnsureInitialized();
        }

        /// <summary>认领已暂存（_pendingProducts 里）但还没被正常购买流程接手的
        /// 未确认交易：换设备/重装、或上次启动验单失败遗留下来的都在这里。</summary>
        private static void ClaimStashed()
        {
            foreach (var kv in _pendingProducts)
            {
                string transactionId = kv.Key;
                if (_inPurchaseFlow.Contains(transactionId)) continue;
                string receipt;
                if (!_receipts.TryGetValue(transactionId, out receipt) || string.IsNullOrEmpty(receipt)) continue;
                AddRestored(kv.Value.definition.id, transactionId, receipt);
            }
        }

        private static void AddRestored(string productId, string transactionId, string receipt)
        {
            if (_restoreCollected == null || _restoreSeen == null) return;
            if (string.IsNullOrEmpty(transactionId) || !_restoreSeen.Add(transactionId)) return;
            _restoreCollected.Add(new RestoredPurchase { productId = productId, transactionId = transactionId, receipt = receipt });
        }

        private void StartPlatformRestore()
        {
            if (_extensions != null)
            {
                if (Application.platform == RuntimePlatform.IPhonePlayer)
                {
                    var apple = _extensions.GetExtension<IAppleExtensions>();
                    if (apple != null)
                    {
                        apple.RestoreTransactions((bool success, string error) =>
                        {
                            FinishRestore(success, "[UP_RESTORE_FAILED] 恢复购买失败" + (string.IsNullOrEmpty(error) ? "。" : "：" + error));
                        });
                        return;
                    }
                }
                else if (Application.platform == RuntimePlatform.Android)
                {
                    var google = _extensions.GetExtension<IGooglePlayStoreExtensions>();
                    if (google != null)
                    {
                        google.RestoreTransactions((bool success, string error) =>
                        {
                            FinishRestore(success, "[UP_RESTORE_FAILED] 恢复购买失败" + (string.IsNullOrEmpty(error) ? "。" : "：" + error));
                        });
                        return;
                    }
                }
            }
            // 无平台恢复接口（编辑器等环境）：以已认领的暂存交易为准直接完成。
            FinishRestore(true, null);
        }

        private static void FinishRestore(bool success, string failMessage)
        {
            if (!_restoreInFlight) return;
            _restoreInFlight = false;
            // 完成前再扫一遍暂存，兜住与平台回调前后脚到达的交易。
            if (success) ClaimStashed();
            var list = _restoreCollected;
            var done = _restoreDone;
            _restoreCollected = null;
            _restoreSeen = null;
            _restoreDone = null;
            if (done == null) return;
            if (success) done(list, null);
            else done(null, string.IsNullOrEmpty(failMessage) ? "[UP_RESTORE_FAILED] 恢复购买失败。" : failMessage);
        }

        private static System.Collections.IEnumerator RestoreTimeout()
        {
            yield return new WaitForSeconds(30f);
            if (!_restoreInFlight) yield break;
            if (_restoreCollected != null && _restoreCollected.Count > 0) FinishRestore(true, null);
            else FinishRestore(false, "[UP_RESTORE_TIMEOUT] 恢复购买超时，请检查网络后重试。");
        }

        // ---- IStoreListener ----

        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            _store = controller;
            _extensions = extensions;
            _initialized = true;
            _initializing = false;
            _initError = null;
            if (_restoreInFlight) StartPlatformRestore();
            TryStartNext();
        }

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            OnInitializeFailed(error, null);
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            _initialized = false;
            _initializing = false;
            _initError = error.ToString() + (string.IsNullOrEmpty(message) ? "" : "（" + message + "）");
            FailAllPending("[UP_INIT_FAILED] 商店初始化失败：" + _initError);
            if (_restoreInFlight) FinishRestore(false, "[UP_INIT_FAILED] 商店初始化失败：" + _initError);
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            var product = args.purchasedProduct;
            string transactionId = product.transactionID;
            string receipt = product.receipt;
            if (!string.IsNullOrEmpty(transactionId))
            {
                if (!string.IsNullOrEmpty(receipt)) _receipts[transactionId] = receipt;
                _pendingProducts[transactionId] = product;
            }
            // 找到与本次到货商品对应的排队请求（正常购买）；没有则说明是上次
            // 未完成的交易被商店重新投递，收据已暂存，等“恢复购买”入口认领。
            int index = FindPendingIndex(product.definition.id);
            if (index >= 0)
            {
                if (!string.IsNullOrEmpty(transactionId)) _inPurchaseFlow.Add(transactionId);
                var req = _pending[index];
                _pending.RemoveAt(index);
                _purchaseInFlight = false;
                if (string.IsNullOrEmpty(receipt))
                {
                    req.onResult(new PaymentResult { status = PaymentStatus.Failed, orderId = req.orderId, transactionId = transactionId, message = "[UP_NO_RECEIPT] 支付成功但未取到购买收据，未发货：请在购买记录中查看或联系客服。" });
                }
                else
                {
                    req.onResult(new PaymentResult { status = PaymentStatus.Success, orderId = req.orderId, transactionId = transactionId, message = "支付成功，验单中" });
                }
                TryStartNext();
            }
            else if (_restoreInFlight)
            {
                // 恢复进行中到达的未确认交易：一并收集，恢复完成后统一走验单。
                AddRestored(product.definition.id, transactionId, receipt);
            }
            // 验单通过前不确认：BuyOnline 验单成功后调 ConfirmPurchase；
            // 验单失败则保持 Pending，商店下次启动重新投递。
            return PurchaseProcessingResult.Pending;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            _purchaseInFlight = false;
            if (_pending.Count == 0) return;
            // 一次只发起一笔购买，失败的即队首请求。
            var req = _pending[0];
            _pending.RemoveAt(0);
            string code = MapFailureReason(failureReason);
            PaymentStatus status = failureReason == PurchaseFailureReason.UserCancelled ? PaymentStatus.Cancelled : PaymentStatus.Failed;
            string text = failureReason == PurchaseFailureReason.UserCancelled ? "用户取消了支付"
                : failureReason == PurchaseFailureReason.PaymentDeclined ? "支付被拒：请检查支付方式或余额"
                : failureReason == PurchaseFailureReason.ProductUnavailable ? "商品当前不可购买"
                : failureReason == PurchaseFailureReason.ExistingPurchasePending ? "有未完成的交易待处理，请稍后再试"
                : failureReason == PurchaseFailureReason.PurchasingUnavailable ? "当前设备或商店不支持内购"
                : failureReason == PurchaseFailureReason.SignatureInvalid ? "收据签名无效"
                : "购买失败，请稍后再试";
            req.onResult(new PaymentResult { status = status, orderId = req.orderId, message = "[" + code + "] " + text });
            TryStartNext();
        }

        private static int FindPendingIndex(string productId)
        {
            for (int i = 0; i < _pending.Count; i++)
                if (_pending[i].product != null && _pending[i].product.id == productId) return i;
            return _pending.Count > 0 ? 0 : -1;
        }

        private static string MapFailureReason(PurchaseFailureReason reason)
        {
            switch (reason)
            {
                case PurchaseFailureReason.UserCancelled: return "UP_USER_CANCELLED";
                case PurchaseFailureReason.PaymentDeclined: return "UP_PAYMENT_DECLINED";
                case PurchaseFailureReason.ProductUnavailable: return "UP_PRODUCT_NOT_AVAILABLE";
                case PurchaseFailureReason.ExistingPurchasePending: return "UP_EXISTING_PENDING";
                case PurchaseFailureReason.PurchasingUnavailable: return "UP_PURCHASING_UNAVAILABLE";
                case PurchaseFailureReason.SignatureInvalid: return "UP_SIGNATURE_INVALID";
                default: return "UP_UNKNOWN";
            }
        }
#else
        /// <summary>包未接入时的空实现：确认交易无操作。</summary>
        public static void ConfirmPurchase(string transactionId) { }
#endif
    }
}

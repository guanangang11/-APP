using System;
using System.Collections;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>充值支付渠道（可插拔，面向全球市场）。
    /// 合规红线：
    /// - 虚拟豆/钻不可提现、不可兑换现金；发货前必须经服务端验单。
    /// - iOS 上架必须走 Apple 内购（StoreKit），Android 走 Google Play 结算；
    ///   本游戏面向全球市场，不设中国市场支付渠道。
    /// - SimulatedPaymentProvider 仅供开发测试，上架前必须替换为真实渠道。</summary>
    public enum PaymentChannel { Simulated, AppleIAP, GooglePlay }

    public enum PaymentStatus { Success, Cancelled, Failed }

    [Serializable]
    public class PaymentResult
    {
        public PaymentStatus status;
        public string orderId;
        public string transactionId;
        public string message;
        public bool IsSuccess { get { return status == PaymentStatus.Success; } }
    }

    /// <summary>支付渠道接口。所有真实渠道都必须实现：下单 → 支付 → 回调。
    /// 发货不在这里做，由 RechargeService 在回调成功后统一处理。</summary>
    public interface IPaymentProvider
    {
        PaymentChannel Channel { get; }
        string DisplayName { get; }
        /// <summary>当前平台/构建是否可用该渠道。</summary>
        bool IsAvailable { get; }
        /// <summary>创建本地订单号（真实渠道应在服务端创建订单，这里只生成占位号）。</summary>
        string CreateOrder(RechargeProduct product);
        /// <summary>发起支付，结果通过 onResult 回调（成功/取消/失败）。uiRoot 用于弹确认框等界面。</summary>
        void Pay(string orderId, RechargeProduct product, GameObject uiRoot, Action<PaymentResult> onResult);
    }

    /// <summary>模拟支付（仅测试）：点购买后 1.5 秒弹确认框，确认即成功、取消即取消。
    /// 用于跑通“选商品 → 选渠道 → 付款 → 发货 → 记账”全流程，不产生真实扣款。</summary>
    public class SimulatedPaymentProvider : IPaymentProvider
    {
        public PaymentChannel Channel { get { return PaymentChannel.Simulated; } }
        public string DisplayName { get { return "模拟支付（测试）"; } }
        // 只在编辑器 / 调试包里出现，正式包不展示，避免误上架。
        public bool IsAvailable { get { return Debug.isDebugBuild || Application.isEditor; } }

        public string CreateOrder(RechargeProduct product)
        {
            return RechargeService.NewOrderId();
        }

        public void Pay(string orderId, RechargeProduct product, GameObject uiRoot, Action<PaymentResult> onResult)
        {
            PaymentCoroutineHost.Instance.StartCoroutine(PayFlow(orderId, product, uiRoot, onResult));
        }

        private IEnumerator PayFlow(string orderId, RechargeProduct product, GameObject uiRoot, Action<PaymentResult> onResult)
        {
            yield return new WaitForSeconds(1.5f);
            if (uiRoot == null)
            {
                onResult(new PaymentResult { status = PaymentStatus.Success, orderId = orderId, transactionId = "SIM-" + orderId, message = "模拟支付成功" });
                yield break;
            }
            string first = RechargeCatalog.CanFirstDouble(product.id) ? Localization.Get("（首充双倍）") : "";
            var box = Panels.OpenPanel(uiRoot, Localization.Get("确认支付"));
            var body = UiFactory.MakeText(box, "Body", Localization.Get("模拟支付") + first + "\n" + Localization.Get(product.name) + "  " + product.PriceText + "\n" + Localization.Get("确认后立即到账（测试，不扣真实款项）。"), 26, Palette.Ink);
            UiFactory.Place(body.GetComponent<RectTransform>(), 0, 60, 1000, 260);
            var ok = UiFactory.MakeButton(box, "BtnConfirmPay", Localization.Get("确认支付 ") + product.PriceText, Palette.GoldBtn, () =>
            {
                UnityEngine.Object.Destroy(box.transform.parent.gameObject);
                onResult(new PaymentResult { status = PaymentStatus.Success, orderId = orderId, transactionId = "SIM-" + orderId, message = "模拟支付成功" });
            });
            UiFactory.Place(ok.GetComponent<RectTransform>(), -180, -220, 320, 80);
            var cancel = UiFactory.MakeButton(box, "BtnCancelPay", Localization.Get("取消"), Palette.BlueBtn, () =>
            {
                UnityEngine.Object.Destroy(box.transform.parent.gameObject);
                onResult(new PaymentResult { status = PaymentStatus.Cancelled, orderId = orderId, message = "用户取消支付" });
            });
            UiFactory.Place(cancel.GetComponent<RectTransform>(), 180, -220, 200, 80);
        }
    }

    /// <summary>Apple 内购（空实现，占位）。
    /// TODO（接通真实支付时）：用 Unity Purchasing（com.unity.purchasing）或
    /// StoreKit 2 配置商品，商品 ID 与 RechargeProduct.id 一一对应；
    /// 在 App Store Connect 建好内购项后，购买成功把收据发服务端，
    /// 用 App Store Server API / App Store Server Notifications 验单，
    /// 验单通过才由 RechargeService 发货。
    /// iOS 是唯一合规的 iOS 充值渠道。</summary>
    public class AppleIAPProvider : IPaymentProvider
    {
        public PaymentChannel Channel { get { return PaymentChannel.AppleIAP; } }
        public string DisplayName { get { return "Apple 内购"; } }
        public bool IsAvailable { get { return Application.platform == RuntimePlatform.IPhonePlayer; } }

        public string CreateOrder(RechargeProduct product)
        {
            // TODO: 真实实现应在服务端创建订单；此处仅生成本地占位号。
            return RechargeService.NewOrderId();
        }

        public void Pay(string orderId, RechargeProduct product, GameObject uiRoot, Action<PaymentResult> onResult)
        {
            // TODO: 接 Unity Purchasing：InitiatePurchase(product.id)，在
            // ProcessPurchase 回调里把收据发服务端验单，验单通过再回调成功。
            // 未接通前直接返回失败，绝不假装成功发货。
            onResult(new PaymentResult { status = PaymentStatus.Failed, orderId = orderId, message = "Apple 内购尚未接通：需在 App Store Connect 配置商品 ID 并接入 Unity Purchasing + 服务端验单（App Store Server API）。" });
        }
    }

    /// <summary>Google Play 结算（空实现，占位）。
    /// TODO（接通真实支付时）：接 Google Play Billing Library（或 Unity Purchasing
    /// 的 Google Play 通道），商品 ID 与 RechargeProduct.id 一一对应；
    /// 在 Google Play Console 建好商品后，购买成功先确认消费（消耗型商品必须
    /// consume/acknowledge，否则无法重复购买），再把购买凭证发服务端，
    /// 用 Google Play Developer API（purchases.products.get）验单，
    /// 验单通过才由 RechargeService 发货。
    /// Android 唯一合规的充值渠道。</summary>
    public class GooglePlayBillingProvider : IPaymentProvider
    {
        public PaymentChannel Channel { get { return PaymentChannel.GooglePlay; } }
        public string DisplayName { get { return "Google Play 结算"; } }
        public bool IsAvailable { get { return Application.platform == RuntimePlatform.Android; } }

        public string CreateOrder(RechargeProduct product)
        {
            // TODO: 真实实现应在服务端创建订单；此处仅生成本地占位号。
            return RechargeService.NewOrderId();
        }

        public void Pay(string orderId, RechargeProduct product, GameObject uiRoot, Action<PaymentResult> onResult)
        {
            // TODO: 接 BillingClient：queryProductDetails → launchBillingFlow，
            // onPurchasesUpdated 里先 consume（消耗型）再把 purchaseToken 发服务端验单。
            // 未接通前直接返回失败，绝不假装成功发货。
            onResult(new PaymentResult { status = PaymentStatus.Failed, orderId = orderId, message = "Google Play 结算尚未接通：需在 Google Play Console 配置商品 ID 并接入 Billing Library + 服务端验单（Google Play Developer API）。" });
        }
    }

    /// <summary>渠道工厂：按当前平台给出可用渠道。iOS 只给 Apple 内购，安卓只给 Google Play 结算。</summary>
    public static class PaymentProviderFactory
    {
        public static IPaymentProvider[] AvailableProviders()
        {
            var all = new IPaymentProvider[]
            {
                new SimulatedPaymentProvider(),
                new AppleIAPProvider(),
                new GooglePlayBillingProvider(),
            };
            var list = new System.Collections.Generic.List<IPaymentProvider>();
            foreach (var p in all) if (p.IsAvailable) list.Add(p);
            return list.ToArray();
        }

        public static IPaymentProvider Get(PaymentChannel channel)
        {
            switch (channel)
            {
                case PaymentChannel.GooglePlay: return new GooglePlayBillingProvider();
                case PaymentChannel.AppleIAP: return new AppleIAPProvider();
                default: return new SimulatedPaymentProvider();
            }
        }
    }

    /// <summary>协程宿主：给非 MonoBehaviour 的支付流程提供 StartCoroutine。
    /// 场景切换不销毁，避免支付中途被打断。</summary>
    public class PaymentCoroutineHost : MonoBehaviour
    {
        private static PaymentCoroutineHost _instance;
        public static PaymentCoroutineHost Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = new GameObject("PaymentHost");
                    _instance = go.AddComponent<PaymentCoroutineHost>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }
    }
}

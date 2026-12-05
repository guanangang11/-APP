using System;

namespace ChuanYue.App
{
    /// <summary>与后端服务器 JSON 协议一一对应的 DTO。
    /// 字段名必须与服务端字段完全一致（JsonUtility 按字段名匹配，区分大小写，
    /// 多余字段忽略、缺失字段留默认值）。豆子用 long（Int64），与服务端
    /// JS Number（安全整数 &lt; 2^53）对应；85 亿豆已超 int32 上限。
    /// 协议见 server/README.md 与 server/CLIENT_INTEGRATION.md。</summary>

    [Serializable]
    public class UserDto
    {
        public string userId;
        public string nickname;
        public long beans;
        public int diamonds;
        public int level;
        public int exp;
        public int games;
        public int wins;
    }

    [Serializable]
    public class AuthDto
    {
        public bool ok;
        public string token;
        public UserDto user;
        public string error;
    }

    [Serializable]
    public class ProfileDto
    {
        public bool ok;
        public UserDto user;
        public string error;
    }

    [Serializable]
    public class ProductDto
    {
        public string id;
        public string name;
        public string currency;   // "beans" / "diamonds"
        public long amount;
        public int priceCents;
        public int diamondCost;
        public string tag;
    }

    [Serializable]
    public class CatalogDto
    {
        public bool ok;
        public ProductDto[] beanPacks;
        public ProductDto[] diamondPacks;
        public ProductDto[] exchangePacks;
        public string error;
    }

    [Serializable]
    public class VerifyDto
    {
        public bool ok;
        public string orderId;
        public long granted;
        public bool firstDouble;
        public long beans;
        public int diamonds;
        public string verifiedBy;
        public string error;
        public string detail;
    }

    [Serializable]
    public class ExchangeDto
    {
        public bool ok;
        public long beans;
        public int diamonds;
        public long grantedBeans;
        public string error;
    }

    [Serializable]
    public class AdsStartDto
    {
        public bool ok;
        public string adToken;
        public long rewardBeans;
        public int remaining;
        public string error;
    }

    [Serializable]
    public class AdsCompleteDto
    {
        public bool ok;
        public long grantedBeans;
        public long beans;
        public int remaining;
        public int retryAfterSec;
        public string error;
    }

    [Serializable]
    public class ErrorDto
    {
        public bool ok;
        public string error;
    }

    // ---------- WebSocket 对局快照（服务端 game.js snapshot()） ----------

    [Serializable]
    public class GangOptionDto
    {
        public int tile;
        public string kind;   // "an" 暗杠 / "wan" 弯杠
    }

    [Serializable]
    public class OptionsDto
    {
        public bool canHu;
        public bool canPeng;
        public GangOptionDto[] canGang;
        public bool canRobGang;
        public bool awaitingMissing;
    }

    [Serializable]
    public class SeatDto
    {
        public string name;
        public bool isBot;
        public int handCount;
        public int[] discards;
        public int[] peng;
        public int[] gang;
        public int missingSuit;
        public string state;   // "playing" / "hu" / "done"
        public int gangScore;
        public int huFan;
        public string[] fanTypes;
        public long netBeans;
    }

    [Serializable]
    public class GameStateDto
    {
        public string type;
        public string roomId;
        public string phase;   // "awaiting_missing" / "playing" / "over"
        public int currentSeat;
        public int wallLeft;
        public int huCount;
        public int lastDiscardTile;
        public int lastDiscardSeat;
        public int[] myHand;
        public SeatDto[] seats;
        public OptionsDto options;
        public string[] log;
        public LogEntryDto[] logEntries;
    }

    [Serializable]
    public class LogEntryDto
    {
        public string message;
        public string code;
        public string[] args;
    }

    [Serializable]
    public class SeatSettlementDto
    {
        public string name;
        public bool isHu;
        public string[] fanTypes;
        public int huFan;
        public int gangZhi;
        public int gangWan;
        public int gangAn;
        public int gangScore;
        public int gangPaid;
        public int chaJiao;
        public int huaZhu;
        public long beansDelta;
        public bool isGangFlower;
        public bool isQiangGang;
    }

    [Serializable]
    public class SettlementDto
    {
        public string type;
        public string roomId;
        public bool wallExhausted;
        public bool bankruptProtected;
        public long reliefBeans;
        public int maxFan;
        public long myNetBeans;
        public long myBeans;
        public SeatSettlementDto[] seats;
    }

    /// <summary>只取 type 字段的轻量消息头（路由分发用）。</summary>
    [Serializable]
    public class MsgTypeDto
    {
        public string type;
    }

    [Serializable]
    public class AuthedDto
    {
        public string type;
        public UserDto user;
    }

    [Serializable]
    public class JoinedDto
    {
        public string type;
        public string roomId;
        public bool resumed;
    }

    [Serializable]
    public class LogDto
    {
        public string type;
        public string message;
        public string code;
        public string[] args;
    }

    [Serializable]
    public class ErrorMsgDto
    {
        public string type;
        public string error;
    }
}

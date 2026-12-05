using System.Collections.Generic;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>图片多语言统一入口：图里画死文字的图片，英文版另存一份
    /// 同名 + "_en" 后缀的文件放在同一文件夹（如
    /// Art/Tutorial/tut_hu_demo.png 与 Art/Tutorial/tut_hu_demo_en.png），
    /// 生成英文图时只换文字、画面其余不变。
    ///
    /// 用法：把原来直接写 Resources.Load&lt;Sprite&gt;(path) /
    /// Resources.Load&lt;Texture2D&gt;(path) 的整幅图加载点改走
    /// LoadSprite(path) / LoadTexture(path)，path 仍是不带扩展名的
    /// Resources 相对路径。
    ///
    /// 规则：英文模式（Localization.IsEnglish）下先试 path + "_en"，
    /// 加载不到回退原图；中文模式直接原图。所以没做英文版的图行为
    /// 与原来完全一致，装饰性汉字（福字、春联、牌面字）只要不生成
    /// _en 文件就原样保留。结果按「语言 + 路径」缓存（含未命中），
    /// 同一帧/同一面板反复取图不会重复 Load；切语言后键不同，
    /// 不会串用上一语言的图。</summary>
    public static class ArtLocalized
    {
        public const string EnglishSuffix = "_en";

        private static readonly Dictionary<string, Sprite> SpriteCache =
            new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, Texture2D> TextureCache =
            new Dictionary<string, Texture2D>();

        /// <summary>按当前语言加载 Sprite：英文模式优先 path+"_en"，
        /// 缺图回退 path；中文模式直接 path。文件不存在返回 null，
        /// 与 Resources.Load&lt;Sprite&gt; 的原有约定一致。</summary>
        public static Sprite LoadSprite(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            string key = Key(path);
            Sprite cached;
            if (SpriteCache.TryGetValue(key, out cached)) return cached;
            Sprite result = null;
            if (Localization.IsEnglish)
                result = Resources.Load<Sprite>(path + EnglishSuffix);
            if (result == null)
                result = Resources.Load<Sprite>(path);
            SpriteCache[key] = result;
            return result;
        }

        /// <summary>按当前语言加载 Texture2D，规则同 LoadSprite。</summary>
        public static Texture2D LoadTexture(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            string key = Key(path);
            Texture2D cached;
            if (TextureCache.TryGetValue(key, out cached)) return cached;
            Texture2D result = null;
            if (Localization.IsEnglish)
                result = Resources.Load<Texture2D>(path + EnglishSuffix);
            if (result == null)
                result = Resources.Load<Texture2D>(path);
            TextureCache[key] = result;
            return result;
        }

        /// <summary>清掉全部缓存（一般不需要：缓存键带语言标记，
        /// 切语言不会串图；仅供调试或资源热更时手动调用）。</summary>
        public static void ClearCache()
        {
            SpriteCache.Clear();
            TextureCache.Clear();
        }

        private static string Key(string path)
        {
            return (Localization.IsEnglish ? "en|" : "zh|") + path;
        }
    }
}

using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own 3D character art, generated procedurally by
    /// hidden_files/gen_characters.py. No original assets are used: the
    /// three low-poly models (chuanmeizi / laochake / yaojige), their albedo + face
    /// textures and the nine half-body portraits are all drawn / built by
    /// that script in our own Sichuan style. Loaded at runtime from
    /// Resources/Models and Resources/Art/Characters so no scene holds
    /// references, matching the project's runtime-built architecture.
    /// Every accessor returns null when its file is missing; callers fall
    /// back to a solid colour or hide the character.</summary>
    public static class CharacterArt
    {
        private const string ModelRoot = "Models/";
        private const string Root = "Art/Characters/";

        // 3D models (.obj in Resources/Models, imported as GameObjects).
        public static GameObject ChuanmeiziModel { get { return Model("chuanmeizi"); } }
        public static GameObject LaochakeModel  { get { return Model("laochake"); } }
        public static GameObject YaojigeModel   { get { return Model("yaojige"); } }

        // Albedo atlases + face textures (1024x1024, Default import).
        public static Texture2D ChuanmeiziAlbedo { get { return Tex("chuanmeizi_albedo"); } }
        public static Texture2D ChuanmeiziFace   { get { return Tex("chuanmeizi_face"); } }
        public static Texture2D LaochakeAlbedo  { get { return Tex("laochake_albedo"); } }
        public static Texture2D LaochakeFace    { get { return Tex("laochake_face"); } }
        public static Texture2D YaojigeAlbedo   { get { return Tex("yaojige_albedo"); } }
        public static Texture2D YaojigeFace     { get { return Tex("yaojige_face"); } }

        // Half-body portraits (1024x1536, Sprite import).
        public static Sprite ChuanmeiziFront { get { return Sprite("chuanmeizi_portrait_front"); } }
        public static Sprite ChuanmeiziSide  { get { return Sprite("chuanmeizi_portrait_side"); } }
        public static Sprite ChuanmeiziLaugh { get { return Sprite("chuanmeizi_portrait_laugh"); } }
        public static Sprite LaochakeFront  { get { return Sprite("laochake_portrait_front"); } }
        public static Sprite LaochakeSide   { get { return Sprite("laochake_portrait_side"); } }
        public static Sprite LaochakeLaugh  { get { return Sprite("laochake_portrait_laugh"); } }
        public static Sprite YaojigeFront   { get { return Sprite("yaojige_portrait_front"); } }
        public static Sprite YaojigeSide    { get { return Sprite("yaojige_portrait_side"); } }
        public static Sprite YaojigeLaugh   { get { return Sprite("yaojige_portrait_laugh"); } }

        public static Sprite ChuanmeiziPortrait(int index)
        {
            switch (index)
            {
                case 1: return ChuanmeiziSide;
                case 2: return ChuanmeiziLaugh;
                default: return ChuanmeiziFront;
            }
        }

        public static Sprite LaochakePortrait(int index)
        {
            switch (index)
            {
                case 1: return LaochakeSide;
                case 2: return LaochakeLaugh;
                default: return LaochakeFront;
            }
        }

        public static Sprite YaojigePortrait(int index)
        {
            switch (index)
            {
                case 1: return YaojigeSide;
                case 2: return YaojigeLaugh;
                default: return YaojigeFront;
            }
        }

        private static GameObject Model(string name)
        {
            return Resources.Load<GameObject>(ModelRoot + name);
        }

        private static Texture2D Tex(string name)
        {
            return Resources.Load<Texture2D>(Root + name);
        }

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }
    }
}

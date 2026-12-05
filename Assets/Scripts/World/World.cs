using System.Collections;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own 3D lobby: bright-blue sky, marble floor, gold ginkgo trees,
    /// built from primitives with own materials. No original models used.</summary>
    public class HallScene : MonoBehaviour
    {
        void Start()
        {
            BackgroundPrefs.PlaySceneBgm();
            Camera.main.backgroundColor = Palette.SkyLight;
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            BuildFloor();
            BuildSkyBackdrop();
            BuildGinkgo(-9, 0, -4);
            BuildGinkgo(9, 0, -4);
            BuildGinkgo(-11, 0, 3);
            var character = new GameObject("LobbyCharacter");
            character.transform.position = new Vector3(0, 0, -1.5f);
            character.AddComponent<LobbyCharacter>();
            BuildHallCharacters();
            var light = new GameObject("Sun").AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.95f, 0.8f);
            light.intensity = 1.1f;
            light.transform.rotation = Quaternion.Euler(50, -30, 0);
        }

        void BuildFloor()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "MarbleFloor";
            floor.transform.localScale = new Vector3(3, 1, 2);
            var mat = new Material(Shader.Find("Standard"));
            var marble = HallArt.MarbleFloor;
            if (marble != null)
            {
                mat.mainTexture = marble;
                mat.mainTextureScale = new Vector2(3, 2);
                mat.color = Color.white;
            }
            else
            {
                mat.color = Palette.Marble;
            }
            mat.SetFloat("_Glossiness", 0.35f);
            floor.GetComponent<Renderer>().material = mat;
        }

        void BuildSkyBackdrop()
        {
            // Own painted sky + misty mountains on a backdrop quad at the far
            // end of the lobby (camera looks from z=-9 toward +z). Unlit so it
            // stays bright; its pale base blends into the marble floor.
            // Round-3 panorama first (selected in settings, cy_lobby_bg),
            // falling back to the original HallSky when the file is missing.
            // The panorama is square 2048x2048 on a 60x28 quad, so it
            // stretches horizontally; for a painted sky backdrop that is fine.
            Texture2D skyTex = null;
            var pano = BackgroundArt.LobbyPanorama(BackgroundPrefs.LobbyBgIndex);
            if (pano != null) skyTex = pano.texture;
            else skyTex = HallArt.HallSky;
            if (skyTex == null) return;
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "SkyBackdrop";
            quad.transform.position = new Vector3(0, 10, 14);
            quad.transform.rotation = Quaternion.Euler(0, 180, 0);
            quad.transform.localScale = new Vector3(60, 28, 1);
            var mat = new Material(Shader.Find("Unlit/Texture"));
            mat.mainTexture = skyTex;
            quad.GetComponent<Renderer>().material = mat;
        }

        /// <summary>Three bot character models flanking the lobby
        /// character, facing the camera (models face +z; the camera looks
        /// from -z, so rotate 180). None of them blocks the centre view.
        /// A missing model file skips that character silently.</summary>
        void BuildHallCharacters()
        {
            CharacterSpawner.Spawn(CharacterArt.ChuanmeiziModel, CharacterArt.ChuanmeiziAlbedo, CharacterArt.ChuanmeiziFace,
                new Vector3(-4.5f, 0, 0.5f), 180f);
            CharacterSpawner.Spawn(CharacterArt.LaochakeModel, CharacterArt.LaochakeAlbedo, CharacterArt.LaochakeFace,
                new Vector3(4.5f, 0, 0.5f), 180f);
            CharacterSpawner.Spawn(CharacterArt.YaojigeModel, CharacterArt.YaojigeAlbedo, CharacterArt.YaojigeFace,
                new Vector3(-7.5f, 0, 2f), 180f);
        }

        void BuildGinkgo(float x, float y, float z)
        {
            var tree = new GameObject("Ginkgo");
            tree.transform.position = new Vector3(x, y, z);
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localPosition = new Vector3(0, 1.2f, 0);
            trunk.transform.localScale = new Vector3(0.25f, 1.2f, 0.25f);
            var bark = new Material(Shader.Find("Standard"));
            bark.color = new Color(0.45f, 0.32f, 0.2f);
            trunk.GetComponent<Renderer>().material = bark;
            var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            canopy.transform.SetParent(tree.transform, false);
            canopy.transform.localPosition = new Vector3(0, 2.8f, 0);
            canopy.transform.localScale = new Vector3(2.2f, 1.6f, 2.2f);
            var gold = new Material(Shader.Find("Standard"));
            gold.color = new Color(0.95f, 0.72f, 0.15f);
            gold.SetFloat("_Glossiness", 0.2f);
            canopy.GetComponent<Renderer>().material = gold;
        }
    }

    /// <summary>Own stylised lobby character from primitives, with idle
    /// breathing + blinking (procedural animation, no original rig used).</summary>
    public class LobbyCharacter : MonoBehaviour
    {
        private Transform _body;
        private Transform _eyeL;
        private Transform _eyeR;
        private float _t;
        private float _nextBlink;

        void Start()
        {
            var robe = new Material(Shader.Find("Standard"));
            robe.color = new Color(0.1f, 0.55f, 0.55f); // teal dress
            var skin = new Material(Shader.Find("Standard"));
            skin.color = new Color(0.98f, 0.85f, 0.72f);
            var gold = new Material(Shader.Find("Standard"));
            gold.color = new Color(0.95f, 0.75f, 0.2f);
            gold.SetFloat("_Metallic", 0.6f);

            _body = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
            _body.SetParent(transform, false);
            _body.localPosition = new Vector3(0, 0.95f, 0);
            _body.localScale = new Vector3(0.85f, 1.0f, 0.6f);
            _body.GetComponent<Renderer>().material = robe;

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            head.SetParent(transform, false);
            head.localPosition = new Vector3(0, 1.95f, 0);
            head.localScale = new Vector3(0.55f, 0.6f, 0.55f);
            head.GetComponent<Renderer>().material = skin;

            var hair = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            hair.SetParent(transform, false);
            hair.localPosition = new Vector3(0, 2.08f, -0.08f);
            hair.localScale = new Vector3(0.6f, 0.45f, 0.6f);
            var hairMat = new Material(Shader.Find("Standard"));
            hairMat.color = new Color(0.12f, 0.1f, 0.12f);
            hair.GetComponent<Renderer>().material = hairMat;

            _eyeL = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            _eyeL.SetParent(transform, false);
            _eyeL.localPosition = new Vector3(-0.12f, 1.97f, 0.26f);
            _eyeL.localScale = new Vector3(0.07f, 0.09f, 0.04f);
            _eyeR = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            _eyeR.SetParent(transform, false);
            _eyeR.localPosition = new Vector3(0.12f, 1.97f, 0.26f);
            _eyeR.localScale = new Vector3(0.07f, 0.09f, 0.04f);
            var eyeMat = new Material(Shader.Find("Standard"));
            eyeMat.color = Color.black;
            _eyeL.GetComponent<Renderer>().material = eyeMat;
            _eyeR.GetComponent<Renderer>().material = eyeMat;

            var sash = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            sash.SetParent(transform, false);
            sash.localPosition = new Vector3(0, 1.25f, 0.32f);
            sash.localScale = new Vector3(0.5f, 0.08f, 0.05f);
            sash.GetComponent<Renderer>().material = gold;
            _nextBlink = 2.5f;
        }

        void Update()
        {
            _t += Time.deltaTime;
            // Breathing: gentle chest scale.
            float breath = 1f + 0.02f * Mathf.Sin(_t * 1.4f);
            if (_body != null) _body.localScale = new Vector3(0.85f * breath, 1.0f, 0.6f * breath);
            // Blink every ~3s.
            if (_t >= _nextBlink)
            {
                _nextBlink = _t + 2.5f + Random.value;
                StartCoroutine(Blink());
            }
        }

        IEnumerator Blink()
        {
            if (_eyeL == null) yield break;
            _eyeL.localScale = new Vector3(0.07f, 0.015f, 0.04f);
            _eyeR.localScale = new Vector3(0.07f, 0.015f, 0.04f);
            yield return new WaitForSeconds(0.12f);
            _eyeL.localScale = new Vector3(0.07f, 0.09f, 0.04f);
            _eyeR.localScale = new Vector3(0.07f, 0.09f, 0.04f);
        }
    }

    /// <summary>Own 3D table: felt centre, wood frame, silver trim, emerald gem.</summary>
    public class Table3D : MonoBehaviour
    {
        void Start()
        {
            // One game = one turn: advance the BGM rotation counter first,
            // then play the scene BGM (table long BGM alternates every game).
            BackgroundPrefs.NextBgmTurn();
            BackgroundPrefs.PlaySceneBgm();
            var felt = new Material(Shader.Find("Standard"));
            felt.color = Palette.TableFelt;
            felt.SetFloat("_Glossiness", 0.15f);
            // Own velvet texture when available; a missing texture keeps
            // the solid felt colour (never breaks the build).
            // Round-3 table cloth first (selected in settings,
            // cy_table_cloth), falling back to the original felt texture.
            Texture2D feltTex = null;
            var cloth = BackgroundArt.TableCloth(BackgroundPrefs.TableClothIndex);
            if (cloth != null) feltTex = cloth.texture;
            else feltTex = TableArt.FeltGreen;
            if (feltTex != null)
            {
                felt.mainTexture = feltTex;
                felt.mainTextureScale = new Vector2(3, 3);
            }
            // Settings choice (cy_table_centre, 0-55): centre pattern from
            // TableDecorArt on the felt centre. The pattern carries its own
            // felt backing, so it replaces the cloth texture untiled and
            // untinted; a missing file keeps the cloth / felt texture
            // chosen above.
            var centreSprite = TableDecorArt.Centre(Mathf.Clamp(
                PlayerPrefs.GetInt("cy_table_centre", 0), 0, TableDecorArt.CentreCount - 1));
            if (centreSprite != null)
            {
                felt.mainTexture = centreSprite.texture;
                felt.mainTextureScale = new Vector2(1, 1);
                felt.color = Color.white;
            }
            var wood = new Material(Shader.Find("Standard"));
            wood.color = new Color(0.55f, 0.38f, 0.2f);
            var woodTex = TableArt.WoodFrame;
            if (woodTex != null)
            {
                wood.mainTexture = woodTex;
                wood.mainTextureScale = new Vector2(2, 1);
            }
            // Settings choice (cy_table_frame, 0-41): frame strip from
            // TableDecorArt on the table frame material, untiled and
            // untinted; a missing file keeps the wood texture above.
            var frameSprite = TableDecorArt.Frame(Mathf.Clamp(
                PlayerPrefs.GetInt("cy_table_frame", 0), 0, TableDecorArt.FrameCount - 1));
            if (frameSprite != null)
            {
                wood.mainTexture = frameSprite.texture;
                wood.mainTextureScale = new Vector2(1, 1);
                wood.color = Color.white;
            }
            var silver = new Material(Shader.Find("Standard"));
            silver.color = new Color(0.85f, 0.88f, 0.9f);
            silver.SetFloat("_Metallic", 0.85f);
            silver.SetFloat("_Glossiness", 0.6f);
            var emerald = new Material(Shader.Find("Standard"));
            emerald.color = new Color(0.1f, 0.6f, 0.4f);
            emerald.SetFloat("_Metallic", 0.3f);
            emerald.SetFloat("_Glossiness", 0.8f);

            var top = GameObject.CreatePrimitive(PrimitiveType.Cube);
            top.name = "TableTop";
            top.transform.SetParent(transform, false);
            top.transform.localPosition = new Vector3(0, 0, 0);
            top.transform.localScale = new Vector3(7, 0.3f, 7);
            top.GetComponent<Renderer>().material = wood;

            var centre = GameObject.CreatePrimitive(PrimitiveType.Cube);
            centre.name = "FeltCentre";
            centre.transform.SetParent(transform, false);
            centre.transform.localPosition = new Vector3(0, 0.17f, 0);
            centre.transform.localScale = new Vector3(5.4f, 0.06f, 5.4f);
            centre.GetComponent<Renderer>().material = felt;

            var gem = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            gem.name = "Emerald";
            gem.transform.SetParent(transform, false);
            gem.transform.localPosition = new Vector3(0, 0.2f, 3.1f);
            gem.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            gem.GetComponent<Renderer>().material = emerald;

            foreach (float cx in new float[] { -3.4f, 3.4f })
                foreach (float cz in new float[] { -3.4f, 3.4f })
                {
                    var guard = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    guard.name = "CornerGuard";
                    guard.transform.SetParent(transform, false);
                    guard.transform.localPosition = new Vector3(cx, 0.2f, cz);
                    guard.transform.localScale = new Vector3(0.5f, 0.3f, 0.5f);
                    guard.GetComponent<Renderer>().material = silver;
                }

            var light = new GameObject("TableLight").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.0f;
            light.transform.rotation = Quaternion.Euler(55, 0, 0);
            BuildTableCharacters();
        }

        /// <summary>Three bot character models behind the table edges,
        /// facing the table centre. Seat 1 (下家/川妹子) right, seat 2
        /// (对家/老茶客) far, seat 3 (上家/幺鸡哥) left; the human seat
        /// (near side) has no model. Models face +z, so rotate each to
        /// face the centre. A missing model file skips that seat silently.</summary>
        void BuildTableCharacters()
        {
            CharacterSpawner.Spawn(CharacterArt.ChuanmeiziModel, CharacterArt.ChuanmeiziAlbedo, CharacterArt.ChuanmeiziFace,
                new Vector3(4.8f, 0, 0), -90f);
            CharacterSpawner.Spawn(CharacterArt.LaochakeModel, CharacterArt.LaochakeAlbedo, CharacterArt.LaochakeFace,
                new Vector3(0, 0, -4.8f), 0f);
            CharacterSpawner.Spawn(CharacterArt.YaojigeModel, CharacterArt.YaojigeAlbedo, CharacterArt.YaojigeFace,
                new Vector3(-4.8f, 0, 0), 90f);
        }
    }

    /// <summary>Instantiates a bot character model with its textures.
    /// The .mtl references textures by bare filename, but Unity's importer
    /// only looks next to the .obj, so the albedo / face textures may be
    /// unassigned at import; they are assigned here at runtime by material
    /// name (face -> face texture, everything else -> albedo). A null
    /// prefab skips silently; a null texture leaves that material as
    /// imported. Renderer.material gives instance copies, so the shared
    /// imported materials are never modified.</summary>
    public static class CharacterSpawner
    {
        public static GameObject Spawn(GameObject prefab, Texture2D albedo, Texture2D face, Vector3 pos, float rotY)
        {
            if (prefab == null) return null;
            var go = Object.Instantiate(prefab, pos, Quaternion.Euler(0, rotY, 0));
            go.name = prefab.name;
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                var mats = r.materials;
                for (int i = 0; i < mats.Length; i++)
                {
                    var mat = mats[i];
                    if (mat == null) continue;
                    if (mat.name.StartsWith("face") && face != null) mat.mainTexture = face;
                    else if (albedo != null) mat.mainTexture = albedo;
                }
            }
            return go;
        }
    }

    /// <summary>Own effects: Hu light beam, deal animation, selection glow.</summary>
    public static class Effects
    {
        public static void PlayHuBeam(GameObject parent)
        {
            var beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            beam.name = "HuBeam";
            beam.transform.SetParent(parent.transform, false);
            beam.transform.localPosition = new Vector3(0, 2, 0);
            beam.transform.localScale = new Vector3(0.8f, 3, 0.8f);
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(1f, 0.85f, 0.3f, 0.6f);
            mat.SetFloat("_Mode", 3f);
            beam.GetComponent<Renderer>().material = mat;
            var light = beam.AddComponent<Light>();
            light.color = new Color(1f, 0.85f, 0.3f);
            light.intensity = 2.5f;
            Object.Destroy(beam, 2.0f);
        }

        public static IEnumerator DealAnimation(Transform tile, Vector3 from, Vector3 to, float seconds)
        {
            float t = 0;
            while (t < seconds)
            {
                t += Time.deltaTime;
                tile.position = Vector3.Lerp(from, to, t / seconds);
                yield return null;
            }
            tile.position = to;
        }
    }

    /// <summary>App entry. No scene holds script references: everything is added
    /// at runtime so the project opens cleanly in any Unity 2022.3 install.</summary>
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            // No audio sources in the game yet, so no AudioListener volume to set here.
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += (scene, mode) =>
            {
                var root = new GameObject("AppRoot");
                if (scene.name == "Hall")
                {
                    root.AddComponent<HallScene>();
                    root.AddComponent<HallUI>();
                }
                else if (scene.name == "Table")
                {
                    root.AddComponent<Table3D>();
                    root.AddComponent<TableUI>();
                }
            };
        }
    }
}

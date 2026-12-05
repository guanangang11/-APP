using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's audio under
    /// Assets/Resources/Audio. Runs on import in the editor and in CI,
    /// so no hand-written .meta files are needed.
    ///
    /// Long BGM (bgm_*.ogg directly under Assets/Resources/Audio, 88
    /// files, ~900 MB total, 8-10 minutes each) is set to Streaming:
    /// Unity reads and decodes the clip progressively while playing
    /// instead of decompressing the whole track into memory on load
    /// (one 9-minute track would otherwise take ~91 MB of RAM, and
    /// switching tracks never released the old clip). This is item M2
    /// of hidden_files/PERFORMANCE_AUDIT.md.
    ///
    /// Short SFX (Assets/Resources/Audio/Sfx/, 60 files, 1-5 s each) is
    /// set to DecompressOnLoad: the fully decoded size of all 60 clips
    /// is small, and one-shot UI/game sounds need the lowest possible
    /// playback latency, so they are decoded once at load rather than
    /// on every play.
    ///
    /// The 26 legacy .wav files directly under Assets/Resources/Audio
    /// (button_click.wav, lobby_bgm.wav, hu.wav, ...) match neither
    /// rule and keep Unity's default import settings, exactly as
    /// before; audio anywhere else in the project is untouched too.
    ///
    /// Compression format stays Vorbis for both groups and the quality
    /// setting is never touched (project default).
    /// NOTE: locals are declared once at the top of OnPreprocessAudio
    /// and reused below; redeclaring them inside a nested block
    /// triggers CS0136 (that exact bug broke earlier builds in
    /// HallArtPostprocessor.cs).</summary>
    public class AudioPostprocessor : AssetPostprocessor
    {
        private const string AudioDir = "Assets/Resources/Audio";
        private const string SfxDir = "Assets/Resources/Audio/Sfx";

        void OnPreprocessAudio()
        {
            var ai = (AudioImporter)assetImporter;
            string dir = System.IO.Path.GetDirectoryName(assetPath).Replace('\\', '/');
            string file = System.IO.Path.GetFileName(assetPath);
            var settings = ai.defaultSampleSettings;

            if (dir == SfxDir)
            {
                // Short one-shot sounds: fully decoded in memory for
                // minimal latency; total decoded size stays small.
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                ai.defaultSampleSettings = settings;
                return;
            }

            if (dir == AudioDir && file.StartsWith("bgm_") && file.EndsWith(".ogg"))
            {
                // Long music: stream from the build, never held fully
                // decoded in memory.
                settings.loadType = AudioClipLoadType.Streaming;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                ai.defaultSampleSettings = settings;
            }
        }
    }
}

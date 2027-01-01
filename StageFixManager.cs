using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PhrCustomStageFix
{
    /// <summary>
    /// Restores Unity physics simulation when a custom mod stage is entered again
    /// (or restarted from its initial load) while Physics.autoSimulation is left off.
    /// The stage bundle loader disables autoSimulation while loading and normally
    /// re-enables it when finished; on later entries the re-enable is skipped, so
    /// Rigidbody velocities accumulate but nothing ever moves and the player is stuck.
    /// </summary>
    public sealed class StageFixManager : MonoBehaviour
    {
        private string _lastScene = "";
        private int _lastHandle = -1;
        private HeroMods.StageModStageLoader _loader;
        private int _restoreCount;
        private float _nextDebugLog;
        private float _nextDiag;
        private int _diagTicks;

        private void Update()
        {
            try
            {
                Scene sc = SceneManager.GetActiveScene();
                if (sc.handle != _lastHandle || sc.name != _lastScene)
                {
                    _lastHandle = sc.handle;
                    _lastScene = sc.name ?? "";
                    _loader = null;
                    _nextDiag = 0f;
                    _diagTicks = 0;
                    if (Plugin.DebugLogging && _lastScene != "HubEntrance" && _lastScene != "TitleScreen")
                        Plugin.LogSource?.LogInfo($"DIAG scene -> {_lastScene}");
                }

                if (!Plugin.DebugLogging) return;
                if (_lastScene == "HubEntrance" || _lastScene == "TitleScreen") return;
                if (_diagTicks >= 80) return;
                if (Time.unscaledTime < _nextDiag) return;
                _nextDiag = Time.unscaledTime + 0.4f;
                _diagTicks++;
                PlayerCore p = PlayerCore.instance;
                if (p == null) { Plugin.LogSource?.LogInfo("DIAG no player"); return; }
                Vector3 pos = p.transform.position;
                Vector3 vel = p.rigidbody != null ? p.rigidbody.velocity : Vector3.zero;
                string st = p.physics != null && p.physics.currentState != null ? p.physics.currentState.GetIl2CppType().Name : "null";
                Plugin.LogSource?.LogInfo($"DIAG t={Time.time:F2} ts={Time.timeScale:F2} autoSim={Physics.autoSimulation} pos=({pos.x:F1},{pos.y:F1},{pos.z:F1}) vel=({vel.x:F1},{vel.y:F1},{vel.z:F1}) state={st} tAlive={p.timeAlive:F2} respawning={p.respawning}");
            }
            catch (Exception ex)
            {
                if (Plugin.DebugLogging) Plugin.LogSource?.LogError("DIAG error: " + ex);
            }
        }

        private void LateUpdate()
        {
            try
            {
                if (Physics.autoSimulation) return;
                if (Time.timeScale <= 0f) return;

                string sceneName = _lastScene;
                if (string.IsNullOrEmpty(sceneName) || sceneName == "HubEntrance" || sceneName == "TitleScreen" || sceneName == "CustomStage")
                    return;

                if (_loader == null)
                    _loader = UnityEngine.Object.FindObjectOfType<HeroMods.StageModStageLoader>();
                if (_loader == null || !_loader.loaded || _loader.reloading) return;
                if (!HeroMods.StageModStageLoader.bundleSceneValid) return;
                if (HeroMods.StageModStageLoader.loadedBundleScene.name != sceneName) return;
                if (_loader.manifestSpawned == null || _loader.manifestSpawned.Count == 0) return;

                PlayerCore p = PlayerCore.instance;
                if (p == null || !p.isActiveAndEnabled || p.physics == null) return;

                Physics.autoSimulation = true;
                DismissStuckLoadingOverlay();
                _restoreCount++;
                if (_restoreCount <= 3 || Time.unscaledTime >= _nextDebugLog)
                {
                    _nextDebugLog = Time.unscaledTime + 10f;
                    Plugin.LogSource?.LogInfo($"Restored Physics.autoSimulation on '{sceneName}' (restore #{_restoreCount}).");
                }
            }
            catch (Exception ex)
            {
                if (Plugin.DebugLogging) Plugin.LogSource?.LogError("LateUpdate error: " + ex);
            }
        }
        /// <summary>
        /// The native stage loader normally calls LoadingScreen.StopLoading() when it unfreezes,
        /// but that final step is skipped on the same restarts where autoSimulation is left off.
        /// Clear the loading overlay together with restoring physics so the playable stage is visible.
        /// </summary>
        private static void DismissStuckLoadingOverlay()
        {
            try
            {
                LoadingScreen ls = LoadingScreen.Instance;
                if (ls != null)
                {
                    ls.IsLoading = false;
                    ls.IsLoadingSimple = false;
                    ls.IsLoadingBlackFader = false;
                    ls.IsLoadingAssetBundle = false;
                    ls.IsTransitioning = false;
                    if (ls.canvasGroup != null)
                    {
                        ls.canvasGroup.alpha = 0f;
                        ls.canvasGroup.blocksRaycasts = false;
                        ls.canvasGroup.interactable = false;
                    }
                }
            }
            catch { }

            try
            {
                // ClearFade() stops the fader Animator, forces its CanvasGroup alpha to 0
                // and clears isBlack. Setting faderGroup.alpha directly is not enough,
                // because the Animator keeps driving the alpha back to 1 (black screen
                // after a death respawn).
                ScreenFader sf = ScreenFader.BlackFader;
                if (sf != null)
                    sf.ClearFade();
            }
            catch { }
        }
    }
}

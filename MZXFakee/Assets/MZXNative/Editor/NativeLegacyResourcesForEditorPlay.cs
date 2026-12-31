using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MZX.Native.EditorPort
{
    // Entering Play is cancelled once so SaveAssets/MoveAsset/Refresh run only
    // in stable Edit mode. The existing helper owns all paths, GUIDs and journal IO.
    [InitializeOnLoad]
    public static class NativeLegacyResourcesForEditorPlay
    {
        enum Phase { Idle, WaitingToPrepare, Preparing, Prepared, Entering, Playing, WaitingToRestore, RecoveryRequired }
        const string Prefix = "MZX.Native.LegacyResources.EditorPlay.";
        const string SceneRoot = "Assets/MZXNative/Scenes/";
        const string JournalRelative = "Research/FullGamePort/native-full-player-resource-directory-exclusions.json";
        static bool ticking, startupRecoveryChecked;
        static Phase State { get => (Phase)SessionState.GetInt(Prefix + "phase", 0); set => SessionState.SetInt(Prefix + "phase", (int)value); }
        static string Target { get => SessionState.GetString(Prefix + "target", ""); set => SessionState.SetString(Prefix + "target", value); }
        static string TransactionJson { get => SessionState.GetString(Prefix + "transaction", ""); set => SessionState.SetString(Prefix + "transaction", value); }
        static bool PermitExit { get => SessionState.GetBool(Prefix + "permit", false); set => SessionState.SetBool(Prefix + "permit", value); }
        static string Journal => Path.GetFullPath(Path.Combine(Application.dataPath, "..", JournalRelative));
        static bool StableEdit => !EditorApplication.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode &&
                                  !EditorApplication.isCompiling && !EditorApplication.isUpdating && !BuildPipeline.isBuildingPlayer;

        static NativeLegacyResourcesForEditorPlay()
        {
            if (Application.isBatchMode) return; // Batch builds keep the existing BuildPlayer transaction.
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorApplication.update += Tick;
            // A reload inside Begin cannot safely resume an unfinished filesystem operation.
            // Recover its persisted journal in stable Edit mode instead of retrying the Play request.
            if (State == Phase.Preparing) State = Phase.WaitingToRestore;
            if (State == Phase.Entering && EditorApplication.isPlaying) State = Phase.Playing;
        }

        static bool NativePath(string path) => !string.IsNullOrEmpty(path) && path.StartsWith(SceneRoot, StringComparison.Ordinal);

        static string NativeTargetSignature()
        {
            var start = EditorSceneManager.playModeStartScene;
            if (start != null)
            {
                var path = AssetDatabase.GetAssetPath(start);
                return NativePath(path) ? "start:" + path + ":" + AssetDatabase.AssetPathToGUID(path) : null;
            }
            var scenes = EditorSceneManager.GetSceneManagerSetup().Where(scene => scene.isLoaded).ToArray();
            // Avoid changing global Resources visibility for a mixed native/prototype setup.
            if (scenes.Length == 0 || !scenes.Any(scene => scene.isActive) || scenes.Any(scene => !NativePath(scene.path))) return null;
            return "loaded:" + string.Join("|", scenes.Select(scene => scene.path + ":" + scene.isActive));
        }

        static NativeLegacyResourceExclusion.Transaction ReadJournal()
        {
            if (!File.Exists(Journal)) return null;
            return JsonUtility.FromJson<NativeLegacyResourceExclusion.Transaction>(File.ReadAllText(Journal));
        }

        static NativeLegacyResourceExclusion.Transaction OwnedTransaction()
        {
            if (string.IsNullOrEmpty(TransactionJson)) return null;
            var transaction = JsonUtility.FromJson<NativeLegacyResourceExclusion.Transaction>(TransactionJson);
            var current = ReadJournal();
            if (transaction == null || current == null || transaction.started != current.started ||
                !string.Equals(transaction.project, current.project, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Editor Play resource transaction no longer owns the active journal.");
            return transaction;
        }

        static void RequirePrepared()
        {
            var transaction = OwnedTransaction();
            if (transaction == null || ReadJournal().state != "excluded")
                throw new InvalidOperationException("Editor Play legacy resources are not fully excluded.");
            foreach (var folder in transaction.folders)
                if (AssetDatabase.IsValidFolder(folder.source) || !AssetDatabase.IsValidFolder(folder.destination) ||
                    AssetDatabase.AssetPathToGUID(folder.destination) != folder.guid)
                    throw new InvalidOperationException("Editor Play resource folder identity changed: " + folder.source);
        }

        static void CancelAndRestore(string reason)
        {
            PermitExit = false;
            EditorApplication.isPlaying = false;
            State = Phase.WaitingToRestore;
            if (!string.IsNullOrEmpty(reason)) Debug.LogWarning("Native Editor Play cancelled: " + reason);
        }

        static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (BuildPipeline.isBuildingPlayer) return;
            if (state == PlayModeStateChange.ExitingEditMode)
            {
                var target = NativeTargetSignature();
                if (State == Phase.Entering && PermitExit && target == Target)
                {
                    try { RequirePrepared(); PermitExit = false; return; }
                    catch (Exception error) { Debug.LogException(error); CancelAndRestore(null); return; }
                }
                if (State == Phase.Idle && target == null) return;
                if (State == Phase.Idle)
                {
                    Target = target; TransactionJson = ""; PermitExit = false;
                    State = Phase.WaitingToPrepare;
                    EditorApplication.isPlaying = false;
                    return;
                }
                // A second Play request or a changed scene must never bypass preflight.
                EditorApplication.isPlaying = false;
                if (State == Phase.Prepared || State == Phase.Entering || State == Phase.Playing)
                    CancelAndRestore("the scene or Play request changed during resource preparation.");
            }
            else if (state == PlayModeStateChange.EnteredPlayMode)
            {
                if (State == Phase.Entering) State = Phase.Playing;
            }
            else if (state == PlayModeStateChange.ExitingPlayMode)
            {
                if (State == Phase.Playing || State == Phase.Entering) State = Phase.WaitingToRestore;
            }
            else if (state == PlayModeStateChange.EnteredEditMode)
            {
                if (State == Phase.Playing || State == Phase.Entering || State == Phase.Prepared) State = Phase.WaitingToRestore;
            }
        }

        static void ResetSession()
        {
            PermitExit = false; TransactionJson = ""; Target = ""; State = Phase.Idle;
            startupRecoveryChecked = true;
        }

        static void Tick()
        {
            if (ticking || !StableEdit || State == Phase.RecoveryRequired) return;
            ticking = true;
            try
            {
                if (State == Phase.Idle && !startupRecoveryChecked)
                {
                    startupRecoveryChecked = true;
                    var journal = ReadJournal();
                    // After an Editor crash SessionState is gone; the helper validates the
                    // persisted project, allowed paths and GUIDs before recovering anything.
                    if (journal != null && journal.state != "restored") NativeLegacyResourceExclusion.RecoverInterrupted();
                }
                else if (State == Phase.WaitingToPrepare)
                {
                    if (NativeTargetSignature() != Target) { ResetSession(); return; }
                    State = Phase.Preparing;
                    var transaction = NativeLegacyResourceExclusion.Begin();
                    TransactionJson = JsonUtility.ToJson(transaction);
                    State = Phase.Prepared;
                    // Let all imports and possible assembly reloads settle before requesting Play.
                }
                else if (State == Phase.Prepared)
                {
                    if (NativeTargetSignature() != Target) { State = Phase.WaitingToRestore; return; }
                    RequirePrepared(); PermitExit = true; State = Phase.Entering;
                    EditorApplication.isPlaying = true;
                }
                else if (State == Phase.Entering || State == Phase.Playing)
                {
                    // Stable Edit here means Unity/user cancelled the resumed Play request.
                    // Restore once; do not repeatedly reopen Save/Play prompts.
                    PermitExit = false; State = Phase.WaitingToRestore;
                }
                else if (State == Phase.WaitingToRestore)
                {
                    var owned = OwnedTransaction();
                    if (owned != null) NativeLegacyResourceExclusion.Restore(owned);
                    else NativeLegacyResourceExclusion.RecoverInterrupted();
                    ResetSession();
                }
            }
            catch (Exception error)
            {
                PermitExit = false;
                // Begin already attempts rollback. Preserve its journal if that rollback
                // failed, and make one explicit recovery attempt on the following stable tick.
                State = State == Phase.WaitingToRestore || State == Phase.Idle ? Phase.RecoveryRequired : Phase.WaitingToRestore;
                Debug.LogException(error);
                if (State == Phase.RecoveryRequired)
                    Debug.LogError("Legacy Resources recovery needs attention. The GUID journal was retained; use MZX/Native/Recover Editor Legacy Resources.");
            }
            finally { ticking = false; }
        }

        [MenuItem("MZX/Native/Recover Editor Legacy Resources")]
        public static void RequestRecovery()
        {
            if (!StableEdit) throw new InvalidOperationException("Recover legacy Resources only after Play mode, imports and builds have stopped.");
            // This explicit menu action delegates ownership recovery to the existing
            // validated journal helper, including journals from an interrupted build.
            TransactionJson = "";
            State = Phase.WaitingToRestore;
        }
    }
}

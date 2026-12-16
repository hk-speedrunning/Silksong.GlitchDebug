using System.Collections;
using DebugMod;
using DebugMod.Hitbox;
using DebugMod.Keybinds;
using DebugMod.SaveStates;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using USceneManager = UnityEngine.SceneManagement.SceneManager;

namespace GlitchDebug;

public class Keybinds
{
    [BindableMethod(name = "GLITCHES_TOGGLEDUPEDSTATES", category = "CATEGORY_GLITCHES")]
    public static void ToggleDupedStates()
    {
        GlitchDebugPlugin.Instance.SaveDupedStates.Value ^= true;
        DebugMod.DebugMod.LogConsole($"Duped states {(GlitchDebugPlugin.Instance.SaveDupedStates.Value ? "enabled" : "disabled")}");
    }
    
    [BindableMethod(name = "GLITCHES_MMSDUPETOBENCH", category = "CATEGORY_GLITCHES")]
    public static void MMS_Dupe() {
        GameManager.instance.StartCoroutine(DupeToTut_01());
    }

    private static IEnumerator DupeToTut_01()
    {
        Addressables.LoadSceneAsync($"Scenes/Tut_01");
        yield return new WaitUntil(() => USceneManager.GetActiveScene().name == "Tut_01");
        var loadop = Addressables.LoadSceneAsync($"Scenes/Tut_01", LoadSceneMode.Additive);
        yield return loadop;

        GameManager.instance.ReadyForRespawn(false);
    }
    
    [BindableMethod(name = "GLITCHES_TOGGLENOCLIP", category = "CATEGORY_GLITCHES")]
    public static void ToggleNoclip()
    {
        var rb2d = HeroController.instance.GetComponent<Rigidbody2D>();
        rb2d.bodyType = rb2d.bodyType == RigidbodyType2D.Dynamic ? RigidbodyType2D.Kinematic :  RigidbodyType2D.Dynamic;
    }

    [BindableMethod(name = "GLITCHES_TOGGLEBENCHSTORAGE", category = "CATEGORY_GLITCHES")]
    public static void ToggleBenchStorage()
    {
        PlayerData.instance.atBench = !PlayerData.instance.atBench;
        DebugMod.DebugMod.LogConsole($"{(PlayerData.instance.atBench ? "Given" : "Taken away")} bench storage");
    }

    [BindableMethod(name = "GLITCHES_TOGGLEPOGOSTORAGE", category = "CATEGORY_GLITCHES")]
    public static void TogglePogoStorage()
    {
        if (HeroController.instance.currentDownspike && !HeroController.instance.currentDownspike.EnemyDamager.endedDamage)
        {
            HeroController.instance.currentDownspike.CancelAttack();
        }
        else
        {
            HeroController.instance.currentDownspike = HeroController.instance.downSpike;
            HeroController.instance.currentDownspike.StartSlash();
        }
    }
    
    [BindableMethod(name = "GLITCHES_DUPEACTIVEROOM", category = "CATEGORY_GLITCHES")]
    public static void DupeActiveRoom()
    {
        GameManager.instance.StartCoroutine(LoadRoom(USceneManager.GetActiveScene().name));
    }
    private static IEnumerator LoadRoom(string sceneName)
    {
        var loadOp = USceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        loadOp!.allowSceneActivation = true;
        yield return loadOp;
        GameManager.instance.RefreshTilemapInfo(sceneName);

        var settings = DebugMod.DebugMod.settings;
        if (settings.ShowHitBoxes > 0)
        {
            int cs = settings.ShowHitBoxes;
            settings.ShowHitBoxes = 0;
            yield return new WaitUntil(() => HitboxViewer.State == 0);
            settings.ShowHitBoxes = cs;
        }
    }

    [BindableMethod(name = "GLITCHES_UNDUPEACTIVEROOM", category = "CATEGORY_GLITCHES")]
    public static void UndupeActiveRoom()
    {
        GameManager.instance.StartCoroutine(UndupeActiveRoomCoro());
    }

    private static IEnumerator UndupeActiveRoomCoro()
    {
        yield return new WaitUntil(() => GameManager.instance.IsInSceneTransition == false);
        for (int i = SceneManager.loadedSceneCount - 1; i > 0; i--)
        {
            var unloadOp = SceneManager.UnloadSceneAsync((Scene)SceneWatcher.LoadedScenes[i].sceneObject!);
            yield return unloadOp;
        }
    }

    [BindableMethod(name = "GLITCHES_RESETALLSCENEDATA", category = "CATEGORY_GLITCHES")]
    public static void ResetAllSceneData()
    {
        SceneData.instance.Reset();
        BindableFunctions.ResetCurrentScene();
        
        DebugMod.DebugMod.LogConsole("All Scene Data reset.");
    }
    
    // Doesn't appear to work & unlikely to be useful
    // [BindableMethod(name = "Print load names", category = "CATEGORY_GLITCHES")]
    // public static void PrintLoadNames()
    // {
    //     IEnumerable<TransitionPoint> transitionPoints = TransitionPoint.TransitionPoints;
    //     IEnumerable<TransitionPoint> leftLoads = transitionPoints.Where(t => t.GetGatePosition() == GlobalEnums.GatePosition.left && t.GetComponent<Collider>())
    //         .OrderBy(load => -load.gameObject.GetComponent<Collider>().bounds.center.y);
    //     IEnumerable<TransitionPoint> rightLoads = transitionPoints.Where(t => t.GetGatePosition() == GlobalEnums.GatePosition.right && t.GetComponent<Collider>())
    //         .OrderBy(load => -load.gameObject.GetComponent<Collider>().bounds.center.y);
    //     IEnumerable<TransitionPoint> topLoads = transitionPoints.Where(t => t.GetGatePosition() == GlobalEnums.GatePosition.top && t.GetComponent<Collider>())
    //         .OrderBy(load => load.gameObject.GetComponent<Collider>().bounds.center.x);
    //     IEnumerable<TransitionPoint> bottomLoads = transitionPoints.Where(t => t.GetGatePosition() == GlobalEnums.GatePosition.bottom && t.GetComponent<Collider>())
    //         .OrderBy(load => load.gameObject.GetComponent<Collider>().bounds.center.x);
    //     IEnumerable<TransitionPoint> doorLoads = transitionPoints.Where(t => t.GetGatePosition() == GlobalEnums.GatePosition.door && t.GetComponent<Collider>())
    //         .OrderBy(load => load.gameObject.GetComponent<Collider>().bounds.center.x);
    //     IEnumerable<TransitionPoint> otherLoads = transitionPoints.Where(t => t.GetGatePosition() == GlobalEnums.GatePosition.unknown && t.GetComponent<Collider>())
    //         .OrderBy(load => load.gameObject.GetComponent<Collider>().bounds.center.x);
    //     
    //     foreach (TransitionPoint tp in leftLoads.Concat(rightLoads).Concat(topLoads).Concat(bottomLoads).Concat(doorLoads).Concat(otherLoads))
    //     {
    //         DebugMod.DebugMod.LogConsole(tp.name);
    //     }
    //
    //     // string[] names = transitionPoints.Select(t => t.name).ToArray();
    //
    //
    //     // foreach (string name in names) Console.AddLine(name);
    //     // TransitionPoint[] leftLoads = transitionPoints.Where(t => t.entryPoint.StartsWith("left"));
    //     // TransitionPoint[] rightLoads = transitionPoints.Where(t => t.entryPoint.StartsWith("left"));
    //     // TransitionPoint[] leftLoads = transitionPoints.Where(t => t.entryPoint.StartsWith("left"));
    //     // TransitionPoint[] leftLoads = transitionPoints.Where(t => t.entryPoint.StartsWith("left"));
    //     // var scenes = SceneWatcher.LoadedScenes;
    //     // string[] loadedScenes = scenes.Select(s => s.name).ToArray();
    //     // Console.AddLine($"{(PlayerData.instance.atBench ? "Given" : "Taken away")} bench storage");
    // }
}
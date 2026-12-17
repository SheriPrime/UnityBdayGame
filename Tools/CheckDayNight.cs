using System;
using System.Linq;
using DayNight;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

public static class CheckDayNight
{
    static void Check(bool ok,string message) { if(!ok)throw new Exception(message); }
    public static string Run()
    {
        GameplayRegressionChecks.Run();
        var c=Object.FindAnyObjectByType<DayNightController>();
        Check(c && c.lamps.Length==14 && c.windows.Length==18 && c.flies.pool.Length==14,"Village scene wiring");
        Check(SortingLayer.layers.All(l=>c.sky.targetSortingLayers.Contains(l.id)),"Sorting layers");
        Check(c.lamps.All(l=>l.lightSource.lightCookieSprite && l.bulb.sprite),"Lamps");
        var cfg=DayNightSettings.Load();
        foreach(bool bright in new[]{true,false})
        {
            Color prev=Color.white;
            for(int i=0;i<=5400;i++)
            {
                cfg.LightAt(i/10f,bright,out var color,out var power);
                Color actual=color*power;
                Check(actual.grayscale>=(bright?.60f:.40f),"Readability");
                Check(Mathf.Abs(actual.grayscale-prev.grayscale)<.01f,"Lighting discontinuity");
                prev=actual;
            }
        }
        var home=EditorSceneManager.OpenScene("Assets/_Project/Scenes/home.unity",OpenSceneMode.Additive);
        try
        {
            var bed=home.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<RestInteractable>()).Single();
            Check(bed.panel && bed.fade.transition && bed.chime.clip,"Bed");
            Check(!home.GetRootGameObjects().Any(g=>g.GetComponentInChildren<UnityEngine.Rendering.Universal.Light2D>()),"Untinted home");
        }
        finally { EditorSceneManager.CloseScene(home,true); }
        return "PASS regression, scene wiring, both brightness curves and bed";
    }
}

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Set actual Game View targets before taking captures; capture output resizing alone
// does not exercise viewport/canvas layout. Uses the inspected Unity 6000.6 Editor API.
public static class ViewportMilkMoon
{
    static readonly BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
    public static string Native()=>Set(480,270);
    public static string FullHd()=>Set(1920,1080);
    public static string Wide()=>Set(2560,1080);
    public static string Tall()=>Set(1920,1200);
    static string Set(int width,int height)
    {
        var assembly=typeof(EditorWindow).Assembly;
        var viewType=assembly.GetType("UnityEditor.GameView");var window=EditorWindow.GetWindow(viewType);
        var selection=viewType.GetProperty("selectedSizeIndex",Flags);
        if(SessionState.GetInt("MilkMoon.OriginalViewport",-1)<0)SessionState.SetInt("MilkMoon.OriginalViewport",(int)selection.GetValue(window));
        var sizesType=assembly.GetType("UnityEditor.GameViewSizes");
        var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
        var sizes=singleton.GetProperty("instance",Flags).GetValue(null);
        var groupType=sizesType.GetProperty("currentGroupType",Flags).GetValue(sizes);
        var group=sizesType.GetMethod("GetGroup",Flags).Invoke(sizes,new[]{groupType});
        var sizeType=assembly.GetType("UnityEditor.GameViewSize");var mode=Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeType"),"FixedResolution");
        var size=Activator.CreateInstance(sizeType,new object[]{mode,width,height,"Milk Moon check"});
        group.GetType().GetMethod("AddCustomSize",Flags).Invoke(group,new[]{size});
        int index=(int)group.GetType().GetMethod("GetTotalCount",Flags).Invoke(group,null)-1;
        selection.SetValue(window,index);window.Repaint();return "Requested actual viewport "+width+"x"+height;
    }
    public static string Restore()
    {
        int index=SessionState.GetInt("MilkMoon.OriginalViewport",-1);if(index<0)return "No viewport override";
        var type=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");var window=EditorWindow.GetWindow(type);
        type.GetProperty("selectedSizeIndex",Flags).SetValue(window,index);window.Repaint();SessionState.EraseInt("MilkMoon.OriginalViewport");return "Original viewport restored";
    }
}

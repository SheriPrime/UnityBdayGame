using System.Linq;

// Keep generator and atlas keys independent of filenames. See Tools/AssetPaths.py.
public static class ProjectAssetPaths
{
    public const string Root = "Assets/_Project/";

    public static string FileStem(string key) =>
        string.Concat(key.Split('_').Select(part => char.ToUpperInvariant(part[0]) + part.Substring(1)));

    public static string Art(string feature, string key)
    {
        if ((feature == "Honeywick" && key == "north") ||
            (feature == "MilkMoon" && key == "ripple_ring"))
            return $"Assets/{feature}/Art/{key}.png";
        return $"{Root}Art/Sprites/{feature}/{FileStem(key)}.png";
    }

    public static string Audio(string feature, string key)
    {
        if (feature == "MilkMoon" && (key == "ring_pulse" || key == "cow_snore_loop"))
            return $"Assets/MilkMoon/Audio/{key}.ogg";
        bool music = key.StartsWith("mm_lullaby");
        string folder = music ? "Music" : "SFX";
        string prefix = music ? "BGM" : "SFX";
        return $"{Root}Audio/{folder}/{feature}/{prefix}_{FileStem(key)}.ogg";
    }
}

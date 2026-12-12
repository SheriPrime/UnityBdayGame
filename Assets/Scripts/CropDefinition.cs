using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "Farming/Crop Definition")]
public class CropDefinition : ScriptableObject
{
    public string cropId = "wheat";
    public TileBase[] growthTiles;
    [Min(0.1f)] public float secondsPerStage = 5f;
    [Min(1)] public int harvestYield = 1;
    [Min(1)] public int harvestItemId = 4;
}

using UnityEngine;
namespace MilkMoon
{
    [ExecuteAlways] public class PixelCanvas:MonoBehaviour
    {
        public Canvas canvas; int width,height;
        void Update(){if(width==Screen.width&&height==Screen.height)return;width=Screen.width;height=Screen.height;float fit=Mathf.Min(width/480f,height/270f);canvas.scaleFactor=fit>=1?Mathf.Floor(fit):fit;}
    }
}

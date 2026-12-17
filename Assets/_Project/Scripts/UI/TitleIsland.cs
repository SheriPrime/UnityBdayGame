using UnityEngine;

// The title screen uses the village's 16-pixel tiles. Keep motion on that grid.
public sealed class TitleIsland : MonoBehaviour
{
    public Camera view;
    public Transform boat, kitten, butterfly, bank, lilies;
    public UnityEngine.Tilemaps.Tilemap water;
    public Transform[] smoke;
    Vector3 mooring, seat, flowers, chimney;
    float aspect;

    void Awake()
    {
        mooring = boat.localPosition;
        seat = kitten.localPosition;
        flowers = butterfly.localPosition;
        chimney = smoke[0].localPosition;
    }

    static Vector3 Pixels(float x, float y) => new Vector3(Mathf.Round(x), Mathf.Round(y), 0) / 16;

    void Update()
    {
        // Match the menu canvas's Expand scaling, with the island in the right half.
        if (aspect != view.aspect)
        {
            aspect = view.aspect;
            float halfHeight = Mathf.Max(90, 160 / aspect);
            float halfWidth = halfHeight * aspect;
            view.orthographicSize = halfHeight / 16;
            transform.position = Pixels(halfWidth * .5f - 12, 0);
            bank.position = Pixels(160 - halfWidth, halfHeight - 90);
            lilies.position = Pixels(15 - halfWidth, 21 - halfHeight);
        }
        float t = Time.unscaledTime;
        water.transform.localPosition = Pixels(Mathf.Sin(t * .6f) * 3, 0);
        boat.localPosition = mooring + Pixels(2 * Mathf.Sin(.8f*t), 1.4f * Mathf.Sin(2*t));
        kitten.localPosition = seat + Pixels(0, Mathf.Sin(3*t) > .25f ? 1 : 0);
        butterfly.localPosition = flowers + Pixels(11 * Mathf.Sin(1.4f*t), 5 * Mathf.Sin(2.3f*t));
        butterfly.localScale = new Vector3(Mathf.Sin(13*t) > 0 ? 1 : .4f, 1, 1);
        for (int i = 0; i < smoke.Length; i++)
        {
            float age = Mathf.Repeat(t * .36f + (float)i / smoke.Length, 1);
            smoke[i].localPosition = chimney + Pixels(15 * age * age, age * 28);
            smoke[i].localScale = Vector3.one * Mathf.Sin(age * Mathf.PI);
        }
    }
}

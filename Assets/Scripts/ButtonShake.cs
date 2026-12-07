using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonTremble : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float intensity = 2f;      // max offset in pixels
    public float rotation = 1.5f;     // max rotation in degrees
    public float speed = 40f;         // how fast the noise changes

    RectTransform rt;
    Vector2 basePos;
    bool hovered;
    float seed;

    void Awake()
    {
        rt = (RectTransform)transform;
        seed = Random.value * 100f;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        basePos = rt.anchoredPosition;
        hovered = true;
    }

    public void OnPointerExit(PointerEventData e)
    {
        hovered = false;
        rt.anchoredPosition = basePos;
        rt.localRotation = Quaternion.identity;
    }

    void OnDisable()
    {
        if (hovered)
        {
            hovered = false;
            rt.anchoredPosition = basePos;
            rt.localRotation = Quaternion.identity;
        }
    }

    void Update()
    {
        if (!hovered) return;

        float t = Time.unscaledTime * speed + seed;
        float x = (Mathf.PerlinNoise(t, 0f) - 0.5f) * 2f * intensity;
        float y = (Mathf.PerlinNoise(0f, t) - 0.5f) * 2f * intensity;
        float r = (Mathf.PerlinNoise(t, t) - 0.5f) * 2f * rotation;

        rt.anchoredPosition = basePos + new Vector2(x, y);
        rt.localRotation = Quaternion.Euler(0f, 0f, r);
    }
}

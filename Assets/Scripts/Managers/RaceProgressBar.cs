using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RaceProgressBar : MonoBehaviour
{
    [System.Serializable]
    public class BarIcon
    {
        public Gopher gopher;
        public Sprite icon;
    }

    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform goalPoint;
    [SerializeField] private RectTransform barArea;
    [SerializeField] private float iconHeight = 48f;
    [SerializeField] private BarIcon[] barIcons;

    private readonly Dictionary<MinecartController, RectTransform> icons = new Dictionary<MinecartController, RectTransform>();
    private readonly Vector3[] corners = new Vector3[4];

    private void Update()
    {
        Vector2 start = startPoint.position;
        Vector2 course = (Vector2)goalPoint.position - start;
        if (course.sqrMagnitude < 0.0001f) return;

        barArea.GetWorldCorners(corners);
        Vector3 left = (corners[0] + corners[1]) * 0.5f;
        Vector3 right = (corners[2] + corners[3]) * 0.5f;

        foreach (MinecartController cart in MinecartController.All)
        {
            if (!icons.ContainsKey(cart)) icons[cart] = CreateIcon(cart);

            float t = Mathf.Clamp01(Vector2.Dot((Vector2)cart.transform.position - start, course) / course.sqrMagnitude);
            icons[cart].position = Vector3.Lerp(left, right, t);
        }
    }

    private RectTransform CreateIcon(MinecartController cart)
    {
        GameObject go = new GameObject(cart.name + " Icon", typeof(RectTransform), typeof(Image));
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(barArea.parent, false);

        Image image = go.GetComponent<Image>();
        image.raycastTarget = false;

        GopherSetup setup = cart.GetComponentInParent<GopherSetup>();
        Gopher gopher = setup != null ? setup.ourGopher : null;

        Sprite sprite = gopher != null ? gopher.gopherSprite : null;
        if (gopher != null && barIcons != null)
        {
            string clean = gopher.name.Replace("(Clone)", "").Trim();
            foreach (BarIcon b in barIcons)
            {
                if (b.gopher != null && b.icon != null && (b.gopher == gopher || b.gopher.name == clean))
                {
                    sprite = b.icon;
                    break;
                }
            }
        }

        image.sprite = sprite;
        float aspect = sprite != null ? sprite.rect.width / sprite.rect.height : 1f;
        rect.sizeDelta = new Vector2(iconHeight * aspect, iconHeight);

        return rect;
    }
}
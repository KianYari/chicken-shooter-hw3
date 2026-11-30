using UnityEngine;

namespace ChickenShooter
{
    // World space rectangle seen by the orthographic main camera.
    public static class ScreenBounds
    {
        public static Rect World
        {
            get
            {
                Camera cam = Camera.main;
                float height = cam.orthographicSize * 2f;
                float width = height * cam.aspect;
                Vector2 center = cam.transform.position;
                return new Rect(center.x - width / 2f, center.y - height / 2f, width, height);
            }
        }

        public static bool IsOutside(Vector2 point, float margin)
        {
            Rect r = World;
            return point.x < r.xMin - margin || point.x > r.xMax + margin ||
                   point.y < r.yMin - margin || point.y > r.yMax + margin;
        }
    }
}

using UnityEngine;

namespace ChickenShooter
{
    // Catmull-Rom curve that passes through every waypoint.
    public static class Spline
    {
        // t = 0 is the first point, t = points.Length - 1 is the last one.
        public static Vector2 Evaluate(Vector2[] points, float t)
        {
            int last = points.Length - 1;
            int i = Mathf.Clamp((int)t, 0, last - 1);
            float u = Mathf.Clamp01(t - i);

            Vector2 p0 = points[Mathf.Max(i - 1, 0)];
            Vector2 p1 = points[i];
            Vector2 p2 = points[i + 1];
            Vector2 p3 = points[Mathf.Min(i + 2, last)];

            return 0.5f * (2f * p1 +
                           (p2 - p0) * u +
                           (2f * p0 - 5f * p1 + 4f * p2 - p3) * (u * u) +
                           (3f * p1 - p0 - 3f * p2 + p3) * (u * u * u));
        }
    }
}

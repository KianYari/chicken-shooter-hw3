using UnityEngine;

namespace ChickenShooter
{
    // Slot positions of each formation shape. x is centered on 0, y goes down from 0.
    public static class FormationLayout
    {
        public static Vector2[] Build(FormationShape shape, int count, int columns, Vector2 spacing)
        {
            Vector2[] slots = new Vector2[count];

            for (int i = 0; i < count; i++)
            {
                int row = i / columns;
                int column = i % columns;
                int inRow = Mathf.Min(columns, count - row * columns);
                float x = (column - (inRow - 1) / 2f) * spacing.x;
                float y = -row * spacing.y;

                if (shape == FormationShape.V)
                {
                    // Each row is a V with its tip at the bottom.
                    x = (column - (columns - 1) / 2f) * spacing.x;
                    y += Mathf.Abs(column - (columns - 1) / 2f) * spacing.y * 0.5f - (columns - 1) / 4f * spacing.y;
                }
                else if (shape == FormationShape.Compact)
                {
                    // Every second row is shifted half a step, which packs the flock tighter.
                    x += (row % 2 == 0 ? -0.25f : 0.25f) * spacing.x;
                }

                slots[i] = new Vector2(x, y);
            }

            return slots;
        }
    }
}

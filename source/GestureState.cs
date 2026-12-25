using System;

namespace IronWall
{
    // A button has a single physical state even when both hands request it.
    internal sealed class ButtonOwners
    {
        int owners;

        public bool Held { get { return owners != 0; } }

        public bool Set(int mask, bool down)
        {
            bool before = Held;
            owners = down ? owners | mask : owners & ~mask;
            return Held != before;
        }
    }

    internal sealed class TwoHandStroke
    {
        readonly float distance, window;
        float left, right, elapsed;
        bool tracking;

        public TwoHandStroke(float distance, float window)
        {
            this.distance = distance;
            this.window = window;
        }

        public void Reset() { tracking = false; }

        // Coordinates increase in the desired direction (z for push, -y for press).
        public bool Sample(float a, float b, float dt)
        {
            elapsed += dt;
            if (!tracking || elapsed > window)
            {
                tracking = true;
                left = a;
                right = b;
                elapsed = 0;
                return false;
            }
            if (a - left <= distance || b - right <= distance) return false;
            Reset();
            return true;
        }
    }

    internal static class CursorMap
    {
        public static float Axis(float value, float min, float max, float margin, bool invert)
        {
            if (max <= min) return .5f;
            float t = Math.Max(0, Math.Min(1, (value - min) / (max - min)));
            return margin + (invert ? 1 - t : t) * (1 - 2 * margin);
        }
    }
}

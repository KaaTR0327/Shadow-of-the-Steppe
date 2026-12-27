using System;

namespace Steppe
{
    // World units match the prototype's 1280 x 720 coordinate space. Y grows upwards.
    public readonly struct Box
    {
        public readonly float Left, Right, Low, High;
        public Box(float a, float b, float low, float high)
        {
            Left = Math.Min(a,b);
            Right = Math.Max(a,b);
            Low = low;
            High = high;
        }
        public bool Touches(Box other) => Left <= other.Right && Right >= other.Left
            && Low <= other.High && High >= other.Low;
    }
}

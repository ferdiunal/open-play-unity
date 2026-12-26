// Adapted from Mirror's ExponentialMovingAverage (MIT). See Runtime/THIRD-PARTY-NOTICES.md in this package.
using System;

namespace OpenPlay.Net
{
    /// <summary>
    /// An average of about the last <c>n</c> values, with their standard deviation. It keeps no list: each value costs one addition.
    ///
    /// <para>Not thread-safe; use it from one thread.</para>
    /// </summary>
    public sealed class MovingAverage
    {
        private readonly double _alpha;

        /// <summary>Creates an empty average.</summary>
        /// <param name="samples">How many values the average covers; less than 1 counts as 1.</param>
        public MovingAverage(int samples)
        {
            _alpha = 2.0 / (Math.Max(1, samples) + 1.0);
        }

        /// <summary>The average so far; 0 before the first value.</summary>
        public double Mean { get; private set; }

        /// <summary>The variance of the values around the average.</summary>
        public double Variance { get; private set; }

        /// <summary>The standard deviation: how far the values usually are from the average.</summary>
        public double Deviation => Math.Sqrt(Variance);

        /// <summary>How many values were added since the last <see cref="Clear"/>.</summary>
        public int Count { get; private set; }

        /// <summary>Adds one value. The first one is the average.</summary>
        /// <param name="value">The value.</param>
        public void Add(double value)
        {
            Count++;
            if (Count == 1)
            {
                Mean = value;
                Variance = 0;
                return;
            }
            var difference = value - Mean;
            Mean += _alpha * difference;
            Variance = (1.0 - _alpha) * (Variance + _alpha * difference * difference);
        }

        /// <summary>Forgets everything.</summary>
        public void Clear()
        {
            Mean = 0;
            Variance = 0;
            Count = 0;
        }

        /// <summary>Rounds to the nearest whole number; a half goes away from zero, as in the other SDKs.</summary>
        internal static double RoundHalfAway(double value) => value >= 0 ? Math.Floor(value + 0.5) : -Math.Floor(-value + 0.5);
    }
}

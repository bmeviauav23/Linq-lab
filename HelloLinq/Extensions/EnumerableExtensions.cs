using System;
using System.Collections.Generic;

namespace HelloLinq.Extensions.Enumerable;

public static class EnumerableExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        public int Sum(Func<T, int> sumSelector)
        {
            var result = 0;
            foreach (var elem in source)
            {
                result += sumSelector(elem);
            }
            return result;
        }

        public double Average(Func<T, int> sumSelector)
        {
            var result = 0.0; // Az osztás művelet miatt double
            var elements = 0;
            foreach (var elem in source)
            {
                elements++;
                result += sumSelector(elem);
            }
            return result / elements;
        }

        public int Min(Func<T, int> valueSelector)
        {
            int value = int.MaxValue;
            foreach (var elem in source)
            {
                var currentValue = valueSelector(elem);
                if (currentValue < value)
                {
                    value = currentValue;
                }
            }
            return value;
        }

        public int Max(Func<T, int> valueSelector) => -source.Min(e => -valueSelector(e));

        public IEnumerable<T> Where(Predicate<T> predicate)
        {
            foreach (var elem in source)
            {
                if (predicate(elem))
                {
                    yield return elem;
                }
            }
        }

        public IEnumerable<TValue> Select<TValue>(Func<T, TValue> selector)
        {
            foreach (var elem in source)
            {
                yield return selector(elem);
            }
        }
    }
}

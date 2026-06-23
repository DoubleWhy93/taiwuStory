using System;
using System.Collections.Generic;
using System.Linq;

namespace TaiwuStory.HistoryProbe
{
    internal static class OptionalValueMapper
    {
        public static List<TResult> Map<TSource, TResult>(
            IEnumerable<TSource> source,
            Func<TSource, TResult> selector)
        {
            if (selector == null) throw new ArgumentNullException(nameof(selector));
            return (source ?? Enumerable.Empty<TSource>()).Select(selector).ToList();
        }
    }
}

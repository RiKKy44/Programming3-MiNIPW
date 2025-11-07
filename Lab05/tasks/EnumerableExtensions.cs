using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace tasks;

/// <summary>
/// Here you should implement various extension methods for IEnumerable<T>.
/// </summary>
public static class EnumerableExtensions
{
    public static TResult Fold<TSource, TAccumulate, 
        TResult>(this IEnumerable<TSource> source,
        TAccumulate seed, 
        Func<TAccumulate, TSource, TAccumulate> func, 
        Func<TAccumulate, TResult> resultSelector)
    {
        TAccumulate acc = seed;
        var enumerator = source.GetEnumerator();
        while (enumerator.MoveNext())
        {
            var item = enumerator.Current;
            acc = func(acc, item);
        }
        return resultSelector(acc);

    }
    public static (int min, int max, double average, double standardDeviation) ComputeStatistics(this IEnumerable<int> source)
    {
        if (source == null || !source.Any())
        {
            throw new ArgumentNullException("Source sequence must contain at least one element.");
        }
        var seed = (count: 0, sum: 0.0, sumOfSquares: 0.0, min: int.MaxValue, max: int.MinValue);

        Func<(int count, double sum, double sumOfSquares, int min, int max), int,
             (int count, double sum, double sumOfSquares, int min, int max)>
             func = (acc, x) => (count: acc.count + 1, sum: acc.sum += x,
                                sumOfSquares: acc.sumOfSquares + x * x,
                                min: Math.Min(acc.min, x),
                                max: Math.Max(acc.max, x));

        Func<(int count, double sum, double sumOfSquares, int min, int max),
            (int min, int max, double average, double standardDeviation)>
            resultSelector = acc =>
            {
                double avg = acc.sum / acc.count;
                double variance = (acc.sumOfSquares / acc.count) - avg * avg;
                double sd = Math.Sqrt(variance);
                return (acc.min, acc.max, avg, sd);
            };

        return source.Fold(seed, func, resultSelector);
    }
    
    public static IEnumerable<IEnumerable<T>>Batch<T>
        (this IEnumerable<T> source, int size)
    {
        if(source == null)
        {
            throw new ArgumentNullException(nameof(source));
        }
        if (size < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "Batch size must be at least 1.");
        }
        var enumerator = source.GetEnumerator();
        while (enumerator.MoveNext()) {
            var batch = new List<T>(size) { enumerator.Current };
            int i = 1;
            while (enumerator.MoveNext() && i++ < size) {
                batch.Add(enumerator.Current);
            
            }
            yield return batch;
        }
    }

    public static IEnumerable<IEnumerable<T>> SlidingWindow<T>
    (this IEnumerable<T> source, int size)
    {
        if (source == null)
        {
            throw new ArgumentNullException(nameof(source));
        }
        if (size < 1)
        {
            throw new ArgumentException("Window size must be at least 1", nameof(size));
        }
        var window = new Queue<T>(size);
        var enumerator = source.GetEnumerator();
        while(window.Count<size && enumerator.MoveNext())
        {
            window.Enqueue(enumerator.Current);
        }
        if (window.Count < size)
        {
            yield break;

        }

        yield return new List<T>(window);

        while (enumerator.MoveNext())
        {
            window.Dequeue();
            window.Enqueue(enumerator.Current);
            yield return new List<T>(window);
        }
    }
   


}
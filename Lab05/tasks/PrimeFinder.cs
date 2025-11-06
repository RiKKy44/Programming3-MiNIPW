namespace tasks;
/// <summary>
/// Here you should implement the Sieve of Eratosthenes algorithm to find all prime numbers up to a given upper bound.
/// </summary>
public static class PrimeFinder
{
    public static IEnumerable<int> SieveOfEratosthenes(int upperBound)
    {
        if(upperBound < 2)
        {
            yield break;
        }
        bool[] isPrime = new bool[upperBound+1];
        for (int i = 2; i <= upperBound; i++)
        {
            isPrime[i] = true;
        }
        for (int i = 2; i * i <= upperBound; i++)
        {
            if (isPrime[i])
            {
                for (int j = i * i; j <= upperBound; j += i)
                {
                    isPrime[j] = false;
                }


            }
        }
        for (int i = 2; i <= upperBound; i++)
        {
            if (isPrime[i])
            {
                yield return i;
            }
        }
    }
}
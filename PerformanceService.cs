public class PerformanceService
{
    public int CountMatches(
        List<int> source,
        List<int> lookup)
    {
        int matches = 0;
        HashSet<int> lookupSet = new HashSet<int>(lookup);

        foreach (int number in source)
        {
            if (lookupSet.Contains(number))
            {
                matches++;
            }
        }

        return matches;
    }
}
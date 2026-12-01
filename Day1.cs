namespace AdventOfCode2026;

internal class Day1
{
    int[] counts;

    public Day1()
    {
        var input = new StreamReader("inputs/day1.txt")!.ReadToEnd();
        var ids = input.Replace("\r", "").Split('\n').Select(int.Parse);
        counts = new int[1000];
        foreach (int id in ids) counts[id]++;
    }

    public int Part1()
    {
        (int id, int count)[] largest = new (int, int)[3];
        for (int i = 0; i < counts.Length; i++)
        {
            if (counts[i] > largest[2].count)
            {
                if (counts[i] > largest[1].count)
                {
                    if (counts[i] > largest[0].count)
                    {
                        largest[2] = largest[1];
                        largest[1] = largest[0];
                        largest[0] = (i, counts[i]);
                    }
                    else
                    {
                        largest[2] = largest[1];
                        largest[1] = (i, counts[i]);
                    }
                }
                else
                {
                    largest[2] = (i, counts[i]);
                }
            }
        }
        return largest.Aggregate(1, (a, b) => a * b.id);
    }

    public int Part2()
    {
        (int id, int count)[] smallest = [
            (0, int.MaxValue),
            (0, int.MaxValue),
            (0, int.MaxValue),
        ];
        for (int i = 0; i < counts.Length; i++)
        {
            if (counts[i] == 0) continue;
            if (counts[i] < smallest[2].count)
            {
                if (counts[i] < smallest[1].count)
                {
                    if (counts[i] < smallest[0].count)
                    {
                        smallest[2] = smallest[1];
                        smallest[1] = smallest[0];
                        smallest[0] = (i, counts[i]);
                    }
                    else
                    {
                        smallest[2] = smallest[1];
                        smallest[1] = (i, counts[i]);
                    }
                }
                else
                {
                    smallest[2] = (i, counts[i]);
                }
            }
        }
        return smallest.Aggregate(1, (a, b) => a * b.id);
    }
}

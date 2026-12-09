namespace AdventOfCode2026;

internal class Day8
{
    string seed;
    int start;
    int length;

    public Day8()
    {
        string[] lines = new StreamReader("inputs/day8.txt").ReadToEnd().Replace("\r", "").Split('\n');
        seed = lines[0].Split(": ")[1];
        start = int.Parse(lines[1].Split(": ")[1]);
        length = int.Parse(lines[2].Split(": ")[1]);
    }

    static char AtPos(string seed, long n)
    {
        while (n >= seed.Length)
        {
            long b = (long)Math.Floor(0.5 + Math.Sqrt(0.25 + 2 * (n - seed.Length)));
            long p = n - seed.Length - b * (b - 1) / 2;
            n = 2 * (b - 1) - p;
        }
        return seed[(int)n];
    }

    public string Part1() => new([..Enumerable.Range(start - 1, length).Select(n => AtPos(seed, n))]);

    public string Part2() => new([..Enumerable.Range(start - 1, length).Select(n => AtPos(seed, n + 100000000000000))]);
}

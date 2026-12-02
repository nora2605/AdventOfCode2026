namespace AdventOfCode2026;

internal class Day2
{
    byte[] steps;

    public Day2()
    {
        var input = new StreamReader("inputs/day2.txt")!.ReadToEnd();
        steps = [..input.ToCharArray().Select(c => (byte)"roygbv".IndexOf(c))];
    }

    public int Part1()
    {
        byte cur = 0;
        int agg = 0;
        foreach (var step in steps)
        {
            agg += (5 + step - cur) % 6 + 1;
            cur = step;
        }

        return agg;
    }

    public int Part2() => 6 * steps.Length - 5;
}

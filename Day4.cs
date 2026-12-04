using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026;

internal class Day4
{
    byte[][] barcodes;

    public Day4()
    {
        var input = new StreamReader("inputs/day4.txt").ReadToEnd();
        barcodes = [..input.Replace("\r", "").Split('\n').Select(l => (byte[])[..l.Select(c => (byte)"?roygbv".IndexOf(c))])];
    }

    public int Part1()
    {
        int agg = 0;
        foreach (var code in barcodes)
        {
            bool found = true;
            for (int len = 1; len < code.Length; len++)
            {
                byte[] seq = new byte[len];
                found = true;
                for (int i = 0; i < code.Length; i++)
                {
                    if (seq[i % len] == 0)
                    {
                        seq[i % len] = code[i];
                    }
                    else if (code[i] != 0 && seq[i % len] != code[i])
                    {
                        found = false;
                        break;
                    }
                }
                if (found)
                {
                    agg += len;
                    break;
                }
            }
            if (!found) agg += code.Length;
        }

        return agg;
    }

    public int Part2()
    {
        byte[] giantBarcode = [.. barcodes.Aggregate(Enumerable.Empty<byte>(), (a, b) => a.Concat(b))];
        bool found = true;
        for (int len = 1; len < giantBarcode.Length; len++)
        {
            byte[] seq = new byte[len];
            found = true;
            for (int i = 0; i < giantBarcode.Length; i++)
            {
                if (seq[i % len] == 0)
                {
                    seq[i % len] = giantBarcode[i];
                }
                else if (giantBarcode[i] != 0 && seq[i % len] != giantBarcode[i])
                {
                    found = false;
                    break;
                }
            }
            if (found) return len;
        }
        return giantBarcode.Length;
    }
}

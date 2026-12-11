namespace AdventOfCode.Y2026.Day11;

using System;
using System.Collections.Generic;
using System.Linq;

[ProblemName("Sprawling Warehouse")]
class Solution : Solver {

    public object PartOne(string input) {
        var acc = 2026L;

        foreach (var line in input.Split("\n")) {

            var parts = line.Split(' ');

            if (line.Contains("if")) {
                var cond = parts[7];
                var arg4 = long.Parse(parts[8]);
                if (cond == ">" && acc <= arg4) {
                    continue;
                } else if (cond == "<" && acc >= arg4) {
                    continue;
                }
            }

            if (line.Contains("acc +")) {
                acc = acc + long.Parse(parts[4]);
            } else {
                acc = long.Parse(parts[2]) - acc;
            }
        }

        return acc;
    }

    public object PartTwo(string input) {
        var ranges = new List<Range>() { new Range(2026L, 2026L) };

        foreach (var line in input.Split("\n").Reverse()) {
            var prevRanges = new List<Range>();
            var parts = line.Split(' ');
            long.TryParse(parts[2], out var arg2);
            long.TryParse(parts[4], out var arg4);

            foreach (var range in ranges) {

                long prevFrom;
                long prevTo;

                if (parts[2] == "acc") {
                    // acc + arg4
                    prevFrom = range.from - arg4;
                    prevTo = range.to - arg4;
                } else {
                    // arg2 - acc
                    prevTo = arg2 - range.from;
                    prevFrom = arg2 - range.to;
                }

                if (line.Contains("if")) {
                    var arg8 = long.Parse(parts[8]);
                    var cond = parts[7];
                    if (cond == ">") {
                        // if acc > arg8
                        prevRanges.Add(new Range(range.from, Math.Min(range.to, arg8)));
                        prevRanges.Add(new Range(Math.Max(prevFrom, arg8 + 1), prevTo));
                    } else if (cond == "<") {
                        // if acc < arg8
                        prevRanges.Add(new Range(Math.Max(range.from, arg8), range.to));
                        prevRanges.Add(new Range(prevFrom, Math.Min(prevTo, arg8 - 1)));
                    } else {
                        throw new Exception();
                    }
                } else {
                    prevRanges.Add(new Range(prevFrom, prevTo));
                }

            }
            ranges = Compact(prevRanges);
        }

        return ranges.Sum(r => r.to - r.from + 1);
    }

    record Range(long from, long to);

    List<Range> Compact(List<Range> ranges) {
        ranges = ranges.Where(r => r.from <= r.to).OrderBy(x => x.from).Distinct().ToList();
        var res = new List<Range>();
        var range = ranges[0];
        for (var i = 1; i < ranges.Count; i++) {
            if (ranges[i].from <= range.to + 1) {
                range = new Range(range.from, ranges[i].to);
            } else {
                res.Add(range);
                range = ranges[i];
            }
        }
        res.Add(range);
        return res;
    }

}
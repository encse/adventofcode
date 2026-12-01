namespace AdventOfCode.Y2026.Day01;

using System.Linq;

[ProblemName("Dusty Shed")]
class Solution : Solver {

    public object PartOne(string input) => Solve(input, -1);
    public object PartTwo(string input) => Solve(input, 1);

    long Solve(string input, int dir) =>
        input
            .Split("\n")
            .Select(long.Parse)
            .CountBy(x => x)
            .OrderBy(x => dir * x.Value)
            .Take(3)
            .Aggregate(1L, (acc,item) => acc * item.Key);
}
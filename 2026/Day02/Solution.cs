namespace AdventOfCode.Y2026.Day02;

using System.Collections.Generic;
using System.Linq;

[ProblemName("Fulminating Farmland")]
class Solution : Solver {

    const string field = "roygbv";
    const string optimalOrder = "rvbgyo";

    public object PartOne(string input) => 
        Distance(input);

    public object PartTwo(string input) =>
        Distance(input.OrderBy(optimalOrder.IndexOf));

    int Distance(IEnumerable<char> program) {
        var pos = 0;
        foreach (var nextTarget in program) {
            // Walk up to the next target. 
            // Probably could be made faster with ugly modulo arithmetic.
            pos++;
            while (field[pos % field.Length] != nextTarget) {
                pos++;
            }
        }
        return pos;
    }
}
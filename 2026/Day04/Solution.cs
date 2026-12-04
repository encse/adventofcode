namespace AdventOfCode.Y2026.Day04;

using System.Linq;
using System.Reflection.Metadata;

[ProblemName("Perilous Pier")]
class Solution : Solver {

    public object PartOne(string input) => input.Split('\n').Sum(Solve);

    public object PartTwo(string input) => Solve(input.Replace("\n", ""));

    int Solve(string barcode) =>
        Enumerable
            .Range(1, barcode.Length)
            .First(instrCount => TryInstructions(barcode, instrCount));

    bool TryInstructions(string input, int instrCount) {
        // set each instruction to '?' at the beginning
        var prog = new string('?', instrCount).ToArray();

        for (var i = 0; i < input.Length; i++) {
            var inputChar = input[i];
            var progChar = prog[i % instrCount];

            if (inputChar == '?') {
                continue;
            }

            // The first non '?' occurrence in the input creates a requirement
            // in the program for the later iterations. Compare otherwise.
            if (progChar == '?') {
                prog[i % instrCount] = inputChar;
            } else if (progChar != inputChar) {
                return false;
            }
        }
        return true;
    }
}
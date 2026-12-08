namespace AdventOfCode.Y2026.Day08;

using System;

[ProblemName("Word Pass")]
class Solution : Solver {

    public object PartOne(string input) => Solve(input, 0);

    public object PartTwo(string input) => Solve(input, 100000000000000);

    string Solve(string input, long displacement) {
        var (seed, start, length) = Parse(input);
        start += displacement;
        var res = "";
        for (var i = 0; i < length; i++) {
            res += GetChar(seed, start + i);
        }
        return res;
    }

    char GetChar(string seed, long pos) {
        if (pos <= seed.Length) {
            return seed[(int)pos - 1];
        }

        // the password grows like this:
        // abcd                 // seed
        // 0123                 // indices in the original seed
        // 0,                   // round 1 uses just the character at index 0
        // 2, 1                 // round 2 uses these 
        // 4, 3, 2              // round 3 starts to use characters from the first round (index 4)
        // 6, 5, 4, 3           // round 4 this uses the 6th character which is the last of round 2
        // 8 ...                // etc
        // If we determine the round that generates the pos'th character
        // and compute the index within that round, we can recursively reduce
        // the problem to a smaller 'pos' until we find something that is in 
        // the original seed.

        // The math is not that hard, because each round is just one character longer
        // than the previous one.

        // We get the round for given pos using the well known formula for
        // triangular numbers:
        // (1 + round) / 2 * round + seed.length >= pos

        // Solve for round:
        var round = (-1 + Math.Sqrt(1 + 4 * 2 * (pos - seed.Length))) / 2;
        // But round is an integer:
        round = Math.Ceiling(round);

        var roundEndIndex = (1 + round) / 2 * round + seed.Length + 1;
        // a round is exactly 'round' charactes long, so:
        var roundStartIndex = roundEndIndex - round;

        // and we get
        var indexWithinRound = pos - roundStartIndex;

        // Each round consists of characters from preceeding parts of the 
        // password.

        // abcd                 // seed
        // 0123                 // 
        // 0,                   // round 1
        // 2, 1                 // round 2
        // 4, 3, 2              // round 3
        // 6, 5, 4, 3           // round 4
        // 8 ...                // etc
        // ^ The first column grows by two
        var firstCharacterComesFrom = (round - 1) * 2;

        // And the round is just decreesing from here, so we get.
        var pos2 = firstCharacterComesFrom - indexWithinRound + 1;
        // Therefore:
        return GetChar(seed, (long)pos2);

        // Just dont ask be about the +1...
    }
    (string seed, long start, int length) Parse(string input) {
        var lines = input.Split('\n');
        return (
            lines[0].Split(": ")[1],
            int.Parse(lines[1].Split(": ")[1]),
            int.Parse(lines[2].Split(": ")[1])
        );
    }
}
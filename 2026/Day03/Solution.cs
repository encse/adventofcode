namespace AdventOfCode.Y2026.Day03;

using System;

[ProblemName("Foggy Forest")]
class Solution : Solver {

    public object PartOne(string input) {
        var lines = input.Split('\n');
        var ccol = lines[0].Length;
        var crow = lines.Length;
        var res = 0;
        for (var irow = 0; irow < crow; irow++) {
            for (var icol = 0; icol < ccol; icol++) {
                for (var s = 1; s + icol < ccol && s + irow < crow; s++) {
                    if (HasSquare1(lines, irow, icol, s)) {
                        res++;
                    }
                }
            }
        }
        return res;
    }

    public object PartTwo(string input) {
        var lines = input.Split('\n');
        var ccol = lines[0].Length;
        var crow = lines.Length;
        var res = 0;
        for (var irow = 0; irow < crow; irow++) {
            for (var icol = 0; icol < ccol; icol++) {
                for (var s = 1; s <= ccol; s++) {
                    if (HasSquare2(lines, irow, icol, s)) {
                        res++;
                    }
                }
            }
        }
        return res;
    }

    bool HasSquare1(string[] map, int irow, int icol, int size) {
        return HasSquare(map, irow, icol, 0, size);
    }
    bool HasSquare2(string[] map, int irow, int icol, int size) {
        for (var drow = 0; drow < size; drow++) {
            var dcol = size - drow;
            if (HasSquare(map, irow, icol, drow, dcol)) {
                return true;
            }
        }
        return false;
    }

    bool HasSquare(string[] map, int irow, int icol, int drow, int dcol) {
        var irow0 = irow;
        var icol0 = icol;
        for (var i = 0; i < 4; i++) {
            if (GetOrDefault(map, irow, icol, '.') != '#') {
                return false;
            }
            irow += drow;
            icol += dcol;
            (drow, dcol) = (-dcol, drow);
        }
        if (irow0 != irow || icol0 != icol) {
            throw new Exception("coki");
        }
        return true;
    }

    char GetOrDefault(string[] map, int irow, int icol, char c) {
        if (icol < 0 || icol >= map[0].Length || irow < 0 || irow >= map.Length) {
            return c;
        }
        return map[irow][icol];
    }
}

namespace AdventOfCode.Y2026.Day07;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Numerics;

[ProblemName("Lava Flows")]
class Solution : Solver {

    public object PartOne(string input) => Solve(input, "SHOVEL");
    public object PartTwo(string input) => Solve(input, "X");

    private string Solve(string input, string v) {
        // Place variable 'v' in the first column of the matrix
        // so that its value can be extracted from the first row
        // after Gauss-Jordan elimination, if uniquely determined.
        var m = BuildMatrix(input, v);

        var crow = m.GetLength(0);
        var ccol = m.GetLength(1);
        var irow = 0;
        var icol = 0;

        // Perform Gauss-Jordan elimination.
        // The last column contains the right-hand side of the equations.
        while (icol < ccol - 1 && irow < crow) {
            // find row to pivot
            var found = false;
            for (var jrow = irow; !found && jrow < crow; jrow++) {
                if (!IsZero(m[jrow, icol])) {
                    found = true;
                    SwapRows(m, irow, jrow);
                }
            }

            if (!found) {
                // we cannot eliminate in this column
                icol++;
                continue;
            }

            MulRow(m, irow, 1 / m[irow, icol]);

            for (var jrow = 0; jrow < crow; jrow++) {
                if (irow != jrow) {
                    AddRow(m, jrow, -m[jrow, icol], irow);
                }
            }

            irow++;
            icol++;
        }

        // Result for 'v' is in first row, last column.
        return m[0, ccol - 1].Real + "," + m[0, ccol - 1].Imaginary;
    }

    bool IsZero(Complex z) => z.Magnitude < 1e-10;

    void MulRow(Complex[,] m, int irow, Complex d) {
        for (var k = 0; k < m.GetLength(1); k++) {
            m[irow, k] *= d;
        }
    }
    void AddRow(Complex[,] m, int irowDst, Complex d, int irowSrc) {
        if (IsZero(d)) {
            return;
        }
        for (var icol = 0; icol < m.GetLength(1); icol++) {
            m[irowDst, icol] += d * m[irowSrc, icol];
        }
    }
    void SwapRows(Complex[,] m, int irow, int jrow) {
        if (irow == jrow) {
            return;
        }

        for (var icol = 0; icol < m.GetLength(1); icol++) {
            var s = m[jrow, icol];
            m[jrow, icol] = m[irow, icol];
            m[irow, icol] = s;
        }
    }

    private Complex[,] BuildMatrix(string input, string firstColumn) {
        var variables = new List<string>() { firstColumn };
        void addVariable(string v) {
            if (!variables.Contains(v)) {
                variables.Add(v);
            }
        }

        var lines = input.Split('\n');
        foreach (var line in lines) {
            if (TryMatch(line, @"(.*) is between (.*) and (.*)", out var g)) {
                addVariable(g[1]);
                addVariable(g[2]);
                addVariable(g[3]);
            } else if (TryMatch(line, @"(.*) is (.*),(.*) from (.*)", out g)) {
                addVariable(g[1]);
                addVariable(g[4]);
            } else if (TryMatch(line, @"(.*) is at (.*),(.*)", out g)) {
                addVariable(g[1]);
            } else {
                throw new Exception();
            }
        }

        // variables + one extra column for the right side of the equation:
        var ccol = variables.Count + 1;
        var crow = lines.Length;

        Complex[,] m = new Complex[crow, ccol];
        for (var irow = 0; irow < crow; irow++) {
            var line = lines[irow];
            if (TryMatch(line, @"(.*) is between (.*) and (.*)", out var g)) {
                m[irow, variables.IndexOf(g[1])] = 2;
                m[irow, variables.IndexOf(g[2])] = -1;
                m[irow, variables.IndexOf(g[3])] = -1;
            } else if (TryMatch(line, @"(.*) is (.*),(.*) from (.*)", out g)) {
                m[irow, variables.IndexOf(g[1])] = 1;
                m[irow, variables.IndexOf(g[4])] = -1;
                m[irow, variables.Count] = new Complex(double.Parse(g[2]), double.Parse(g[3]));
            } else if (TryMatch(line, @"(.*) is at (.*),(.*)", out g)) {
                m[irow, variables.IndexOf(g[1])] = 1;
                m[irow, variables.Count] = new Complex(double.Parse(g[2]), double.Parse(g[3]));
            } else {
                throw new Exception();
            }
        }
        return m;
    }

    private bool TryMatch(string line, string pattern, out string[] g) {
        var match = Regex.Match(line, pattern);
        g = match.Groups.Cast<Group>().Select(x => x.Value).ToArray();
        return match.Success;
    }

}
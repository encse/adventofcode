using System.Collections;

namespace AdventOfCode.Y2026.Day07;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Numerics;

interface Stm { string what { get; } }
record Between(string what, string a, string b) : Stm;
record IsFrom(string what, Complex d, string frm) : Stm;
record IsAt(string what, Complex p) : Stm;

[ProblemName("Lava Flows")]
class Solution : Solver {

    private bool TryMatch(string line, string pattern, out string[] g) {
        var match = Regex.Match(line, pattern);
        g = match.Groups.Cast<Group>().Select(x => x.Value).ToArray();
        return match.Success;
    }

    public object PartOne(string input) => Solve(input, "SHOVEL");
    public object PartTwo(string input) => Solve(input, "X");

    private string Solve(string input, string v) {
        var statements = Parse(input).OrderBy(x => x.what == v ? 0 : 1).ToArray();
        var variableSet = new HashSet<string>();

        foreach (var stm in statements) {
            switch (stm) {
                case Between(var what, var a, var b):
                    variableSet.Add(what);
                    variableSet.Add(a);
                    variableSet.Add(b);
                    break;
                case IsFrom(var what, var d, var frm):
                    variableSet.Add(what);
                    variableSet.Add(frm);
                    break;
                case IsAt(var what, var p):
                    variableSet.Add(what);
                    break;
                default:
                    throw new Exception();
            }
        }
        var left = statements.Select(x => x.what).ToArray();
        var variables = variableSet.ToArray();

        var ccol = variables.Length + 1;
        var crow = statements.Length;
        Complex[,] m = new Complex[crow, ccol];
        {
            for (var irow = 0; irow < crow; irow++) {
                var stm = statements[irow];
                switch (stm) {
                    case Between(var what, var a, var b):
                        m[irow, variables.IndexOf(what)] = 2;
                        m[irow, variables.IndexOf(a)] = -1;
                        m[irow, variables.IndexOf(b)] = -1;
                        break;
                    case IsFrom(var what, var d, var frm):
                        m[irow, variables.IndexOf(what)] = 1;
                        m[irow, variables.IndexOf(frm)] = -1;
                        m[irow, variables.Length] = d;
                        break;
                    case IsAt(var what, var p):
                        m[irow, variables.IndexOf(what)] = 1;
                        m[irow, variables.Length] = p;
                        break;
                    default:
                        throw new Exception();
                }
            }
        }

        {
            var irow = 0;
            var icol = 0;

            while (icol < ccol && irow < crow) {
                for (var jrow = irow; jrow < crow; jrow++) {
                    if (m[jrow, icol] != 0 && irow != jrow) {
                        for (var k = 0; k < ccol; k++) {
                            var s = m[jrow, k];
                            m[jrow, k] = m[irow, k];
                            m[irow, k] = s;
                        }
                        break;
                    }
                }

                if (m[irow, icol] == 0) {
                    icol++;
                    continue;
                }

                var pivot = m[irow, icol];
                for (var k = 0; k < ccol; k++) {
                    m[irow, k] /= pivot;
                }

                for (var jrow = 0; jrow < crow; jrow++) {
                    if (irow != jrow && m[jrow, icol] != 0) {
                        var d = m[jrow, icol];
                        for (var k = 0; k < ccol; k++) {
                            m[jrow, k] -= d * m[irow, k];
                        }
                    }
                }
                irow++;
                icol++;
            }
        }

        return m[0, ccol - 1].Real + "," + m[0, ccol - 1].Imaginary;
    }
    private List<Stm> Parse(string input) {
        List<Stm> res = new List<Stm>(); ;
        foreach (var line in input.Split('\n')) {
            if (TryMatch(line, @"(.*) is between (.*) and (.*)", out var g)) {
                res.Add(new Between(g[1], g[2], g[3]));

            } else if (TryMatch(line, @"(.*) is (.*),(.*) from (.*)", out g)) {
                var d = new Complex(double.Parse(g[2]), double.Parse(g[3]));
                if (g[4] == "X") {
                    res.Add(new IsFrom(g[4], -d, g[1]));
                } else {
                    res.Add(new IsFrom(g[1], d, g[4]));
                }
            } else if (TryMatch(line, @"(.*) is at (.*),(.*)", out g)) {
                var p = new Complex(double.Parse(g[2]), double.Parse(g[3]));
                res.Add(new IsAt(g[1], p));
            } else {
                throw new Exception();
            }
        }
        return res;
    }
}
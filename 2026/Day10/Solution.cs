namespace AdventOfCode.Y2026.Day10;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using System.Numerics;

[ProblemName("Icy Expanse")]
class Solution : Solver {

    public object PartOne(string input) {
        var blocks = input.Split("\n\n");

        var res = 1L;
        foreach (var block in blocks) {
            res *= Solve1(block);
        }
        return res;
    }


    public object PartTwo(string input) {
        var blocks = input.Split("\n\n");

        var res = 1L;
        foreach (var block in blocks) {
            res *= Solve2(block);
            Console.WriteLine(res);
        }
        return res;
    }

    long Solve1(string input) {
        var map = Parse(input);
        var robots = map.Keys.Where(k => map[k] == '@');
        var res = 0L;
        foreach (var robot in robots) {
            res += SolveRobot(map, robot);
        }
        return res;
    }

    long Solve2(string input) {
        var map = Parse(input);
        var robots = map.Keys.Where(k => map[k] == '@').ToArray();

        var q = new PriorityQueue<(Complex[], int), long>();
        var seen = new HashSet<string>();

        string key(Complex[] robots) {
            return string.Join("", robots.Select(r => r.Real + "," + r.Imaginary + ";"));
        }
        q.Enqueue((robots, 0), H(map, robots));
        while (q.Count > 0) {
            var (positions, dist) = q.Dequeue();

            // if (dist > 1000) {
            //     return -1;
            // }
            var k = key(positions);
            if (seen.Contains(k)) {
                continue;
            }
            seen.Add(k);

            if (positions.All(pos => map[pos] == 'S')) {
                return dist;
            }

            foreach (var dir in dirs) {
                var newPositions = positions.Select(pos =>
                    map.GetValueOrDefault(pos + dir, '#') != '#' ? pos + dir : pos
                ).ToArray();
                q.Enqueue((newPositions, dist + 1), dist + 1 + H(map, newPositions));
            }
        }
        throw new Exception();

    }

    long H(Dictionary<Complex, char> map, Complex[] robots) {
        return robots.Max(robot => SolveRobot(map, robot));
    }

    static Complex[] dirs = [1, -1, Complex.ImaginaryOne, -Complex.ImaginaryOne];

    long SolveRobot(Dictionary<Complex, char> map, Complex robot) {
        var q = new Queue<(Complex, int)>();
        var seen = new HashSet<Complex>();

        q.Enqueue((robot, 0));
        while (q.Any()) {
            var (pos, dist) = q.Dequeue();
            if (seen.Contains(pos)) {
                continue;
            }
            seen.Add(pos);

            if (map[pos] == 'S') {
                return dist;
            }

            foreach (var dir in dirs) {
                if (map.GetValueOrDefault(pos + dir, '#') != '#') {
                    q.Enqueue((pos + dir, dist + 1));
                }
            }
        }
        throw new Exception();
    }

    Dictionary<Complex, char> Parse(string input) {
        var lines = input.Split('\n');
        var crow = lines.Length;
        var ccol = lines[0].Length;
        var res = new Dictionary<Complex, char>();
        for (var irow = 0; irow < crow; irow++) {
            for (var icol = 0; icol < ccol; icol++) {
                res[irow * Complex.ImaginaryOne + icol] = lines[irow][icol];
            }
        }
        return res;
    }
}
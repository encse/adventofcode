namespace AdventOfCode.Y2026.Day10;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Numerics;

[ProblemName("Icy Expanse")]
class Solution : Solver {
    static Complex[] dirs = [1, -1, Complex.ImaginaryOne, -Complex.ImaginaryOne];

    public object PartOne(string input) => Solve(input, SolveBlock1);
    public object PartTwo(string input) => Solve(input, SolveBlock2);

    public long Solve(string input, Func<string, long> solveBlock) {
        var blocks = input.Split("\n\n");
        var res = 1L;
        foreach (var block in blocks) {
            res *= solveBlock(block);
        }
        return res;
    }

    long SolveBlock1(string input) {
        var map = Parse(input);
        var areaDistances = AreaDistances(map);
        var robots = Robots(map);

        return robots.Zip(areaDistances, (robot, distances) => distances[robot]).Sum();
    }

    long SolveBlock2(string input) {
        // A* algorithm 

        var map = Parse(input);
        var robots = Robots(map);
        var areaDistances = AreaDistances(map);

        var q = new PriorityQueue<(Complex[], int), long>();
        var seen = new HashSet<string>();

        string key(Complex[] robots) {
            return string.Join("", robots.Select(r => r.Real + "," + r.Imaginary + ";"));
        }

        long h(Complex[] robots) {
            return robots.Zip(areaDistances, (robot, distances) => distances[robot]).Max();
        }

        q.Enqueue((robots, 0), h(robots));
        while (q.Count > 0) {
            var (positions, dist) = q.Dequeue();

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

                if (!seen.Contains(key(newPositions))) {
                    q.Enqueue((newPositions, dist + 1), dist + 1 + h(newPositions));
                }
            }
        }
        throw new Exception();
    }
    Complex[] Robots(Dictionary<Complex, char> map) {
        return GetAll(map, '@');
    }

    Dictionary<Complex, long>[] AreaDistances(Dictionary<Complex, char> map) {
        return GetAll(map, 'S').Select(pos => Dist(map, pos)).ToArray();
    }

    // finds all occurrences of ch in map, and returns them in horizontally ascending order
    Complex[] GetAll(Dictionary<Complex, char> map, char ch) =>
        map.Keys.Where(k => map[k] == ch).OrderBy(p => p.Real).ToArray();

    // precomputes a distance function from 'start' to every other accessible positions in map
    Dictionary<Complex, long> Dist(Dictionary<Complex, char> map, Complex start) {
        // standard breadth first distance finder
        var q = new Queue<(Complex, int)>();
        var seen = new HashSet<Complex>();
        var res = new Dictionary<Complex, long>();
        q.Enqueue((start, 0));
        while (q.Any()) {
            var (pos, dist) = q.Dequeue();
            if (seen.Contains(pos)) {
                continue;
            }
            seen.Add(pos);
            res[pos] = dist;

            foreach (var dir in dirs) {
                if (map.GetValueOrDefault(pos + dir, '#') != '#') {
                    if (!seen.Contains(pos + dir)) {
                        q.Enqueue((pos + dir, dist + 1));
                    }
                }
            }
        }
        return res;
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
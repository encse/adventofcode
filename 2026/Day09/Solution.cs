namespace AdventOfCode.Y2026.Day09;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;

[ProblemName("Peaceful Parlor")]
class Solution : Solver {

    static Complex[] dirs = { 1, -1, Complex.ImaginaryOne, -Complex.ImaginaryOne };

    static Tile[] regularTiles = "7LJF-|".Select(ch => TileFromChar(ch)).ToArray();

    public object PartOne(string input) {
        var m = Fill(Parse(input));
        return ComputeResult(m);
    }
    public object PartTwo(string input) {
        var map = Parse(input);
        Fill(map);

        var nodes = Areas(map).ToList();

        foreach (var solution in Solve(nodes.ToHashSet(), map)) {
            return ComputeResult(solution);
        }
        throw new Exception();
    }

    IEnumerable<Dictionary<Complex, Tile>> Solve(HashSet<Area> nodes, Dictionary<Complex, Tile> map) {
        if (nodes.Count == 0) {
            yield return map.ToDictionary();
            yield break;
        }

        var node = nodes.First();
        try {
            nodes.Remove(node);

            var nodeSolutions = SolveNode(map, node.positions, new HashSet<Complex>()).ToList();
            foreach (var solution in nodeSolutions) {
                foreach (var res in Solve(nodes, solution)) {
                    yield return res;
                }
            }
        } finally {
            nodes.Add(node);
        }
    }

    IEnumerable<Dictionary<Complex, Tile>> SolveNode(Dictionary<Complex, Tile> map, HashSet<Complex> area, HashSet<Complex> added) {
        if (area.Count == 0) {
            yield return map.ToDictionary();
            yield break;
        }

        var pos = area.First();
        area.Remove(pos);
        added.Add(pos);
        try {
            var tiles = PossibleTiles(map, pos).ToList();
            if (tiles.Count == 0) {
                yield break;
            }
            foreach (var tile in tiles) {
                var orginal = map[pos];
                if (orginal != Tile.Damaged) {
                    throw new Exception();
                }

                try {
                    map[pos] = tile;
                    foreach (var res in SolveNode(map, area, added)) {
                        yield return res;
                    }
                } finally {
                    map[pos] = orginal;
                }
            }
        } finally {
            area.Add(pos);
            added.Remove(pos);
        }
    }

    IEnumerable<Tile> PossibleTiles(Dictionary<Complex, Tile> map, Complex pos) {
        if (map[pos] != Tile.Damaged) {
            yield return map[pos];
            yield break;
        }

        if (map[pos] != Tile.Damaged) {
            Console.WriteLine(map[pos]);
            throw new Exception();
        }

        var q = map[pos];
        foreach (var t in "7LJF-|".Select(TileFromChar)) {

            if (map[pos] != Tile.Damaged) {
                Console.WriteLine(map[pos] + " " + q);
                throw new Exception();
            }

            if (Match(map, pos, t)) {
                if (map[pos] != Tile.Damaged) {
                    Console.WriteLine(map[pos] + " " + q);
                    throw new Exception();
                }

                yield return t;
            }
        }
    }

    bool Match(Dictionary<Complex, Tile> map, Complex pos, Tile t) {

        if (map[pos] != Tile.Damaged) {
            throw new Exception();
        }

        var o = map[pos];
        try {
            map[pos] = t;
            var tileExits = Exits(map[pos]);
            // fit check
            foreach (var dir in dirs) {
                var neighbour = map.GetValueOrDefault(pos + dir, Tile.Obstruction);
                if (neighbour == Tile.Damaged) {
                    continue;
                }

                if (Exits(neighbour).Contains(-dir) != tileExits.Contains(dir)) {
                    return false;
                }
            }


            if (!map.Values.Any(x => x == Tile.Damaged)) {
                return true;
            }
            return !HasLoop(map, pos);
        } finally {
            map[pos] = o;
        }
    }

    IEnumerable<Complex> Exits(Tile t) => dirs.Where(dir => HasExit(t, dir));

    Dictionary<Complex, Tile> Parse(string input) {
        var lines = input.Split('\n');
        var crow = lines.Length;
        var ccol = lines[0].Length;
        var map = new Dictionary<Complex, Tile>();
        for (var irow = 0; irow < crow; irow++) {
            for (var icol = 0; icol < ccol; icol++) {
                map[irow * Complex.ImaginaryOne + icol] = TileFromChar(lines[irow][icol]);
            }
        }
        return map;
    }

    long ComputeResult(Dictionary<Complex, Tile> map) {
        var crow = map.Max(x => x.Key.Imaginary) + 1;
        var ccol = map.Max(x => x.Key.Real) + 1;

        var res = 0L;
        for (var irow = 0; irow < crow; irow++) {
            for (var icol = 0; icol < ccol; icol++) {
                var pos = new Complex(icol, irow);
                var t = map[pos];
                if (regularTiles.Contains(t)) {
                    res += Cost(t) * PositionFactor(pos);
                }
            }
        }
        return res;
    }
    Dictionary<Complex, Tile> Fill(Dictionary<Complex, Tile> map) {
        var crow = map.Max(x => x.Key.Imaginary) + 1;
        var ccol = map.Max(x => x.Key.Real) + 1;

        var found = true;
        while (found) {
            found = false;

            for (var irow = 0; irow < crow; irow++) {
                for (var icol = 0; icol < ccol; icol++) {
                    var pos = new Complex(icol, irow);
                    if (map[pos] != Tile.Damaged) {
                        continue;
                    }

                    Tile exits = 0;
                    Tile mayExits = 0;
                    foreach (var dir in dirs) {
                        var tileB = map.GetValueOrDefault(pos + dir, Tile.Obstruction);
                        if (HasExit(tileB, -dir)) {
                            exits |= ToTile(dir);
                        }
                        if (MayExit(tileB, -dir)) {
                            mayExits |= ToTile(dir);
                        }
                    }

                    if (!regularTiles.Contains(exits)) {
                        exits = mayExits;
                    }

                    if (regularTiles.Contains(exits)) {
                        map[pos] = exits;
                        found = true;
                    }
                }
            }
        }

        return map;
    }

    enum Tile { Obstruction = 0, Left = 1, Right = 2, Up = 4, Down = 8, Damaged = 15 }
    Tile ToTile(Complex dir) {
        if (dir == Complex.ImaginaryOne) return Tile.Down;
        if (dir == -Complex.ImaginaryOne) return Tile.Up;
        if (dir == -1) return Tile.Left;
        if (dir == 1) return Tile.Right;
        throw new Exception();
    }

    bool HasExit(Tile t, Complex dir) {
        if (t == Tile.Damaged) {
            return false;
        }
        return MayExit(t, dir);
    }

    bool MayExit(Tile t, Complex dir) {
        return (t & ToTile(dir)) != 0;
    }

    long PositionFactor(Complex pos) {
        return (int)(1000 * pos.Real + 1 + pos.Imaginary);
    }
    long Cost(Tile t) {
        if (t == TileFromChar('|')) return 2;
        if (t == TileFromChar('-')) return 3;
        if (t == TileFromChar('F')) return 5;
        if (t == TileFromChar('7')) return 7;
        if (t == TileFromChar('L')) return 11;
        if (t == TileFromChar('J')) return 13;
        throw new Exception();
    }
    static Tile TileFromChar(char ch) {
        return ch switch {
            '7' => Tile.Left | Tile.Down,
            'L' => Tile.Up | Tile.Right,
            '-' => Tile.Left | Tile.Right,
            '|' => Tile.Up | Tile.Down,
            'F' => Tile.Right | Tile.Down,
            'J' => Tile.Up | Tile.Left,
            '#' => Tile.Obstruction,
            '.' => Tile.Damaged,
            _ => throw new Exception(),
        };
    }

    record Area(HashSet<Complex> positions);
    bool HasLoop(Dictionary<Complex, Tile> map, Complex startPos) {
        foreach (var startDir in Exits(map[startPos])) {
            var dir = startDir;
            var pos = startPos;
            while (true) {
                pos = pos + dir;
                if (pos == startPos) {
                    return true;
                }
                var tile = map.GetValueOrDefault(pos, Tile.Obstruction);

                if (!regularTiles.Contains(tile)) {
                    return false;
                }

                if (!HasExit(tile, -dir)) {
                    throw new Exception("Disconnected tiles");
                }

                dir = Exits(map[pos]).Single(d => d != -dir);
            }
        }
        return false;
    }

    IEnumerable<Area> Areas(Dictionary<Complex, Tile> map) {
        var areas = new HashSet<Area>();

        var damaged = map.Where(kvp => kvp.Value == Tile.Damaged).Select(kvp => kvp.Key).ToHashSet();
        while (damaged.Any()) {
            var q = new Queue<Complex>();
            q.Enqueue(damaged.First());

            var area = new HashSet<Complex>();
            while (q.Any()) {
                var pos = q.Dequeue();
                if (area.Contains(pos)) {
                    continue;
                }
                area.Add(pos);
                damaged.Remove(pos);
                foreach (var dir in dirs) {
                    if (map.GetValueOrDefault(pos + dir, Tile.Obstruction) == Tile.Damaged) {
                        q.Enqueue(pos + dir);
                    }
                }
            }
            areas.Add(new Area(area));
        }
        return areas;
    }


}

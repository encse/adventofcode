namespace AdventOfCode.Y2026.Day09;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;

[ProblemName("Peaceful Parlor")]
class Solution : Solver {

    static Complex dcol = 1;
    static Complex drow = Complex.ImaginaryOne;

    static Complex DirUp = -drow;
    static Complex DirDown = drow;
    static Complex DirRight = dcol;
    static Complex DirLeft = -dcol;

    static Complex[] dirs = { DirDown, DirUp, DirLeft, DirRight };

    public object PartOne(string input) {
        var m = Fill(Parse(input));
        return ComputeResult(m);
    }
    public object PartTwo(string input) {
        var map = Parse(input);
        Fill(map);

        var nodes = Nodes(map).ToList();

        foreach (var solution in Solve(nodes.ToHashSet(), map)) {
            return ComputeResult(solution);
        }
        throw new Exception();
    }

    IEnumerable<Dictionary<Complex, Tile>> Solve(HashSet<Node> nodes, Dictionary<Complex, Tile> map) {
        if (nodes.Count == 0) {
            yield return map.ToDictionary();
            yield break;
        }

        var node = nodes.First();
        try {
            nodes.Remove(node);

            var nodeSolutions = SolveNode(map, node.area, new HashSet<Complex>()).ToList();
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
                map[irow * drow + icol * dcol] = TileFromChar(lines[irow][icol]);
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
                var pos = irow * drow + icol * dcol;
                var t = map[pos];
                if (RegularTile(t)) {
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
                    var pos = irow * drow + icol * dcol;
                    if (map[pos] != Tile.Damaged) {
                        continue;
                    }

                    Tile exits = 0;
                    Tile mayExits = 0;
                    foreach (var dir in new[] { DirDown, DirUp, DirLeft, DirRight, }) {
                        var tileB = map.GetValueOrDefault(pos + dir, Tile.Obstruction);
                        if (HasExit(tileB, -dir)) {
                            exits |= ToTile(dir);
                        }
                        if (MayExit(tileB, -dir)) {
                            mayExits |= ToTile(dir);
                        }
                    }

                    if (!RegularTile(exits)) {
                        exits = mayExits;
                    }

                    if (RegularTile(exits)) {
                        map[pos] = exits;
                        found = true;
                    }
                }
            }
        }

        return map;
    }
    record Highlight(IEnumerable<Complex> points, ConsoleColor color);
    void Tsto(Dictionary<Complex, Tile> map, params Highlight[] highlights) {
        Tsto(ToCharMap(map), highlights);
    }

    void Tsto(Dictionary<Complex, char> map, params Highlight[] highlights) {
        var crow = map.Max(x => x.Key.Imaginary) + 1;
        var ccol = map.Max(x => x.Key.Real) + 1;
        for (var irow = 0; irow < crow; irow++) {
            for (var icol = 0; icol < ccol; icol++) {
                var c = ConsoleColor.Gray;
                foreach (var h in highlights) {
                    if (h.points.Contains(irow * drow + icol * dcol)) {
                        c = h.color;
                    }
                }

                var ch = map[irow * drow + icol * dcol];
                if (ch == 'F') ch = '╭';
                if (ch == 'L') ch = '╰';
                if (ch == 'J') ch = '╯';
                if (ch == '7') ch = '╮';
                if (ch == '|') ch = '│';
                if (ch == '-') ch = '─';
                Terminal.Write(c, ch.ToString());
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    Dictionary<Complex, char> ToCharMap(Dictionary<Complex, Tile> map) {
        return map.Select(kvp => (kvp.Key, CharFromTile(kvp.Value))).ToDictionary();
    }

    bool RegularTile(Tile t) {
        return "7LJF-|".Select(TileFromChar).Contains(t);
    }

    enum Tile { Obstruction = 0, Left = 1, Right = 2, Up = 4, Down = 8, Damaged = 15 }
    Tile ToTile(Complex dir) {
        if (dir == DirDown) return Tile.Down;
        if (dir == DirUp) return Tile.Up;
        if (dir == DirLeft) return Tile.Left;
        if (dir == DirRight) return Tile.Right;
        throw new Exception();
    }
    bool HasExit(Complex pos, Complex dir, Dictionary<Complex, Tile> map) {
        if (!map.ContainsKey(pos)) {
            return false;
        }
        return HasExit(map[pos], dir);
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
    Tile TileFromChar(char ch) {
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

    char CharFromTile(Tile t) {
        return "7LJF-|#.".Single(ch => TileFromChar(ch) == t);
    }


    record Track(HashSet<Complex> points);
    record Node(int id, HashSet<Complex> area);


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

                if (!RegularTile(tile)) {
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

    // Track GetTrack(Dictionary<Complex, Tile> map, Complex pos) {
    //     if (!RegularTile(map[pos])) {
    //         throw new Exception();
    //     }

    //     var exits = Exits(map[pos]);
    //     var res = new List<Complex>();
    //     res.Add(pos);
    //     res.AddRange(Follow(map, pos, exits.First()));
    //     res.AddRange(Follow(map, pos, exits.Last()));
    //     return new Track(res.ToHashSet());
    // }

    // List<Complex> Follow(Dictionary<Complex, Tile> map, Complex pos, Complex dir) {
    //     var res = new List<Complex>();
    //     do {
    //         pos = pos + dir;
    //         res.Add(pos);
    //         dir = Exits(map[pos]).Single(d => d != -dir);
    //     } while (RegularTile(map.GetValueOrDefault(pos, Tile.Obstruction)));
    //     return res;
    // }

    IEnumerable<Node> Nodes(Dictionary<Complex, Tile> map) {
        var nodes = new HashSet<Node>();

        var positions = map.Where(kvp => kvp.Value == Tile.Damaged).Select(kvp => kvp.Key).ToHashSet();
        var id = 0;
        while (positions.Any()) {
            var q = new Queue<Complex>();
            q.Enqueue(positions.First());

            var area = new HashSet<Complex>();
            while (q.Any()) {
                var pos = q.Dequeue();
                if (area.Contains(pos)) {
                    continue;
                }
                area.Add(pos);
                positions.Remove(pos);
                foreach (var dir in dirs) {
                    if (map.GetValueOrDefault(pos + dir, Tile.Obstruction) == Tile.Damaged) {
                        q.Enqueue(pos + dir);
                    }
                }
            }
            nodes.Add(new Node(id++, area));
        }
        return nodes;
    }


}

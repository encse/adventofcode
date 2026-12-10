namespace AdventOfCode.Y2026.Day09;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Numerics;
using AdventOfCode.Y2023.Day23;

// THIS DOESNT WORK YET!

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
        var lines = input.Split('\n');
        var crow = lines.Length;
        var ccol = lines[0].Length;
        var map = new Dictionary<Complex, Tile>();
        for (var irow = 0; irow < crow; irow++) {
            for (var icol = 0; icol < ccol; icol++) {
                map[irow * drow + icol * dcol] = TileFromChar(lines[irow][icol]);
            }
        }

        Console.WriteLine(PositionFactor(0));
        Console.WriteLine(PositionFactor(25 * drow + 2 * dcol));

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
        var g = BuildGraph(map);

        foreach (var n in g.Keys.OrderBy(n => n.area.Count)) {
            Console.WriteLine(n.area.Count + " " + g[n].Count);
        }
        var loop = new List<Edge>();
        Euler(g, g.Keys.First(), loop);
        if (g.Any()) {
            throw new Exception();
        }
        return res;
    }

    void Tsto(Dictionary<Complex, Tile> map) {
        Tsto(ToCharMap(map));
    }

    void Tsto(Dictionary<Complex, char> map) {
        var crow = map.Max(x => x.Key.Imaginary) + 1;
        var ccol = map.Max(x => x.Key.Real) + 1;
        for (var irow = 0; irow < crow; irow++) {
            for (var icol = 0; icol < ccol; icol++) {
                Console.Write(map[irow * drow + icol * dcol]);
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    Dictionary<Complex, char> ToCharMap(Dictionary<Complex, Tile> map) {
        return map.Select(kvp => (kvp.Key, CharFromTile(kvp.Value))).ToDictionary();
    }

    public object PartTwo(string input) {
        return 0;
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


    record Track(HashSet<Complex> endpoints);
    record Node(int id, HashSet<Complex> area);
    record Edge(Node nodeA, Node nodeB, Track track) {
        public Node Other(Node node) {
            if (node == nodeA) return nodeB;
            if (node == nodeB) return nodeA;
            throw new Exception();
        }
    }

    bool TrackConnectsToNode(Track track, Node node, Dictionary<Complex, Tile> map, Dictionary<(Track, Node), bool> cache) {

        var key = (track, node);
        if (cache.ContainsKey(key)) {
            return cache[key];
        }

        foreach (var endpoint in track.endpoints) {
            foreach (var dir in dirs) {
                if (HasExit(map[endpoint], dir) && node.area.Contains(endpoint + dir)) {
                    cache[key] = true;
                    return true;
                }
            }
        }
        cache[key] = false;
        return false;
    }

    Dictionary<Node, List<Edge>> BuildGraph(Dictionary<Complex, Tile> map) {
        Tsto(map);
        var tracks = Tracks(map).ToHashSet();
        var nodes = Nodes(map).ToList();

        var cache = new Dictionary<(Track, Node), bool>();

        var res = new Dictionary<Node, List<Edge>>();
        void add(Node n, Edge e) {
            if (!res.ContainsKey(n)) {
                res[n] = new List<Edge>();
            }
            res[n].Add(e);
        }

        foreach (var nodeA in nodes) {
            foreach (var nodeB in nodes) {
                foreach (var t in tracks) {
                    if (
                        TrackConnectsToNode(t, nodeA, map, cache) &&
                        TrackConnectsToNode(t, nodeB, map, cache)
                    ) {
                        var e = new Edge(nodeA, nodeB, t);
                        add(nodeA, e);
                        add(nodeB, e);
                    }
                }
            }
        }
        return res;
    }

    record Loop(List<Edge> edges);

    void Euler(Dictionary<Node, List<Edge>> g, Node v, List<Edge> loop) {
        while (g.ContainsKey(v) && g[v].Any()) {
            var edge = g[v].First();
            var u = edge.Other(v);

            g[v].Remove(edge);
            g[u].Remove(edge);
            if (!g[u].Any()) {
                g.Remove(u);
            }
            if (g.ContainsKey(v) && !g[v].Any()) {
                g.Remove(v);
            }

            Euler(g, u, loop);
            loop.Add(edge);
        }
    }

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
    IEnumerable<Track> Tracks(Dictionary<Complex, Tile> map) {
        var charmap = ToCharMap(map);

        var tracks = new List<Track>();
        var positions = map.Where(kvp => RegularTile(kvp.Value)).Select(kvp => kvp.Key).ToHashSet();
        var tch = 'A';
        while (positions.Any()) {
            HashSet<Complex> trace = new HashSet<Complex>();

            var pt0 = positions.First();

            for (var i = 0; i < 4; i++) {
                var pt = pt0;
                while (RegularTile(map[pt])) {
                    trace.Add(pt);
                    var found = false;
                    foreach (var dirT in dirs) {
                        if (HasExit(map[pt], dirT) && !trace.Contains(pt + dirT) && RegularTile(map[pt + dirT])) {
                            pt = pt + dirT;
                            found = true;
                            break;
                        }
                    }
                    if (!found) {
                        break;
                    }
                }
            }

            foreach (var pt in trace) {
                if (!trace.Contains(pt)) {
                    throw new Exception("HashSet lookup failed");
                }
            }

            foreach (var pt in trace) {
                positions.Remove(pt);
                charmap[pt] = tch;
            }

            foreach (var pt in trace) {
                Console.WriteLine(pt);
            }
            var endpoints = trace.Where(pos =>
                 dirs.Count(dir => trace.Contains(pos + dir) && HasExit(map[pos + dir], -dir)) != 2
            ).ToList();

            if (!((trace.Count == 1 && endpoints.Count == 1) || endpoints.Count() == 2)) {
                throw new Exception();
            }

            if (endpoints.Any(ep => tracks.Any(t => t.endpoints.Contains(ep)))) {
                throw new Exception();
            }

            tracks.Add(new Track(endpoints.ToHashSet()));
            tch++;
        }


        // Tsto(map);
        // Tsto(charmap);
        return tracks;
    }
}

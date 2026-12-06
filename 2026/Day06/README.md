## --- Day 6: Obscured Airfield ---

Visibility from the storms is so bad that you don't even notice the towering [control tower](https://en.wikipedia.org/wiki/Air_traffic_control#Airport_traffic_control_tower) until you're almost right next to it. Although there haven't been any planes in or out recently, an entire delivery of <em>pixie dust</em> is still here from one of the last planes that made it in. Since it's not a very safe substance to handle, the Elves shoo you away while they transfer it to the train.

Because no planes are flying, the airfield staff are taking this opportunity to install a completely new airfield lighting system. The lighting system is a <em>large, square grid of lights</em>; each light is connected to the orthogonally (not diagonally) adjacent lights by <em>wires</em>.

_Visit the website for the full story and [full puzzle](https://adventofcode.com/2026/day/6) description._

The proper solution is probably giving coordinates to the corners first, then compute the rest from these. Once you know the position of everything in this coordinate system, you figure out the transformation to the one Eric gave as using rotation/translation and possibly flipping.
But I did feel like messing with coordinate transforms today, so went for the Santa way.

To localize a node 'N': measure the distances from the known nodes in the graph (using the algo from part 1). Draw a diamond shape around the known nodes with the computed distances. If they intersect each other in a single point: we have localized 'N'.

This would't necessarily work, because taxi driver metric is not as nice as euclidean. You don't get a single point in 2d if you know the distances from 3 distinct points.

But in this particular problem if you take the labels in increasing order you can put coordinates on them one by one. Each new point rules out candidates for the later labels and it folds out nicely.

The only point that was not localized this way in my input had label '8'.

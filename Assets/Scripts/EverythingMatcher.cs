using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "New Everything Matcher", menuName = "2D/Tiles/EverythingMatcher")]
public class EverythingMatcher : RuleTile<EverythingMatcher.Neighbor>
{
    public class Neighbor : RuleTile.TilingRule.Neighbor
    {
    }

    public override bool RuleMatch(int neighbor, TileBase tile) => neighbor switch
    {
        // Make rule 1 (This) match any tile from any ruleset
        Neighbor.This => tile != null,

        // Make rule 2 (NotThis) only match when there is no tile at all
        _ => tile == null
    };
}
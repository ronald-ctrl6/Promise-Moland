using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "Tiles/Mine Tile")]
public class MineTile : RuleTile
{
    // "This" = hay cualquier bloque; "NotThis" = no hay nada (aire)
    public override bool RuleMatch(int neighbor, TileBase other)
    {
        switch (neighbor)
        {
            case TilingRuleOutput.Neighbor.This: return other != null;
            case TilingRuleOutput.Neighbor.NotThis: return other == null;
        }
        return base.RuleMatch(neighbor, other);
    }
}

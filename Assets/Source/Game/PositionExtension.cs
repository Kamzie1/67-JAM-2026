using UnityEngine;
using YANG.Core.Map;

namespace YANG.Game
{
    public static class PositionExtension
    {
        public static Vector3Int PositionToVector3(this Position p)
        => new Vector3Int(p.X, p.Y, 0); 

        public static Vector3Int ToVector3(this Position p, int rows, int cols)
        => new Vector3Int(p.Y-cols/2, rows/2 - p.X, 0);
        
        public static Position ToPosition(this Vector3Int vec)
            => new Position(vec.x, vec.y);
    }
}
using System.Collections.Generic;

namespace YANG.Core.Map
{
    public static class PositionQueryExtensions
    {
        public static IEnumerable<Position> Valid(this IEnumerable<Position> positions, int rows, int cols)
        {
            foreach (var position in positions)
            {
                if (position.IsValid(rows, cols))
                {
                    yield return position;
                }
            }
        }
        
    }
}
using System.Collections.Generic;

namespace YANG.Core.Map
{
    public static class PositionQueryExtensions
    {
        /// <summary>
        /// Yields positions within the map with size rows x cols
        /// </summary>
        /// <param name="positions"></param>
        /// <param name="rows"></param>
        /// <param name="cols"></param>
        /// <returns></returns>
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
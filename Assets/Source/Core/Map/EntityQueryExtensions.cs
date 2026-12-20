using System.Collections.Generic;
using System.Linq;
using YANG.Core.Map;
using YANG.Core.Units;

public static class EntityQueryExtensions
{
    /// <summary>
    /// Yields Entites that are enemies of the given player
    /// </summary>
    /// <param name="units"></param>
    /// <param name="playerId">Player</param>
    /// <returns></returns>
    public static IEnumerable<Entity> EnemiesOf(this IEnumerable<Entity> units, int playerId)
    {
        foreach (var unit in units)
        {
            if (unit.PlayerId != playerId)
                yield return unit;
        }
    }

    /// <summary>
    /// Yields Entities owned by the player
    /// </summary>
    /// <param name="units"></param>
    /// <param name="playerId">Player</param>
    /// <returns></returns>
    public static IEnumerable<Entity> OwnedBy(this IEnumerable<Entity> units, int playerId)
    {
        foreach (var unit in units)
        {
            if (unit.PlayerId == playerId)
                yield return unit;
        }
    }

    /// <summary>
    /// Yields Entites at given position
    /// </summary>
    /// <param name="units"></param>
    /// <param name="pos">Position</param>
    /// <returns></returns>
    public static IEnumerable<Entity> At(this IEnumerable<Entity> units, Position pos)
    {
        foreach (var unit in units)
        {
            if (unit.Position.Equals(pos))
                yield return unit;
        }
    }

    /// <summary>
    /// Tries to get an Entity from given position
    /// </summary>
    /// <param name="units"></param>
    /// <param name="pos">Position</param>
    /// <param name="entity">reference to that entity at the position</param>
    /// <returns>true if there is an entity there, false otherwise</returns>
    public static bool TryGetAt(this IEnumerable<Entity> units, Position pos, out Entity entity)
    {
        foreach (var u in units)
        {
            if (u.Position.Equals(pos))
            {
                entity = u;
                return true;
            }
        }
        entity = null;
        return false;
    }
    
    /// <summary>
    /// Yields Ships, whose ids are on the ids list 
    /// </summary>
    /// <param name="units"></param>
    /// <param name="ids">List of ships ids</param>
    /// <returns></returns>
    public static IEnumerable<Ship> ShipsWithIds(this IEnumerable<Entity> units, IReadOnlyList<int> ids)
    {
        foreach (var unit in units)
        {
            if (unit is Ship ship && ids.Contains(ship.ShipId))
                yield return ship;
        }
    }

    /// <summary>
    /// Returns Entities within range of starting position and range
    /// </summary>
    /// <param name="units"></param>
    /// <param name="start"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static IEnumerable<Entity> WithinRange(this IEnumerable<Entity> units, Position start, int range)
    {
        foreach (var unit in units)
        {
            if (start.Distance(unit.Position) <= range)
                yield return unit;
        }
    }
    /// <summary>
    /// Yields positions of given units(usefull for chaining)
    /// </summary>
    /// <param name="units"></param>
    /// <returns></returns>
    public static IEnumerable<Position> ToPosition(this IEnumerable<Entity> units)
    {
        foreach (var unit in units)
        {
            yield return unit.Position;
        }
    }

    /// <summary>
    /// Tries to get entity with given id
    /// </summary>
    /// <param name="units"></param>
    /// <param name="id"></param>
    /// <param name="entity"></param>
    /// <returns></returns>
    public static bool TryGetEntityWithId(this IEnumerable<Entity> units, int id, out Entity entity)
    {
        foreach (var u in units)
        {
            if (u.Id == id)
            {
                entity = u;
                return true;
            }
        }
        entity = null;
        return false;
    }
}

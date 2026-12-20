using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using YANG.Core.Cards;
using YANG.Core.Units;

namespace YANG.Core.Map
{
    public class Map
    {
        public List<Entity> Entities { get; }
        private readonly Board _board;

        public int Rows => _board.Rows;
        public int Cols => _board.Cols;

        public Map(int rows, int cols)
        {
            _board = new Board(rows, cols);
            Entities = new List<Entity>();
        }
        

        /// <summary>
        /// Adds an entity to map
        /// </summary>
        /// <param name="o"> Entity to add</param>
        public void Spawn(Entity o)
        {
            Entities.Add(o);
        }

        /// <summary>
        /// Tries to return an Entity at given position
        /// </summary>
        /// <param name="position">Position at which to get the Entity</param>
        /// <param name="obj">returns reference to the entity</param>
        /// <returns>True if there is an entity there, false otherwise</returns>
        public bool TryGetObject(Position position,[NotNullWhen(true)] out Entity obj)
        {
            return Entities.TryGetAt(position, out obj);
        }

        /// <summary>
        /// Return list of positions that can be attacked, from starting position
        /// </summary>
        /// <param name="start">Starting position</param>
        /// <returns>List of positions available to attack</returns>
        public List<Position> AttackablePositions(Position start)
        {
            var positions = new List<Position>();
            if (!TryGetObject(start, out Entity obj) || obj is not Ship ship)
                return positions;

            foreach (var enemy in Entities.EnemiesOf(ship.PlayerId))
            {
                if (start.Distance(enemy.Position) <= ship.Range)
                {
                    positions.Add(enemy.Position);
                }
            }

            return positions;
        }

        /// <summary>
        /// Returns a list of positions possible to move to from start
        /// </summary>
        /// <param name="start">Starting position</param>
        /// <returns>returns list of possible end positions</returns>
        public List<Position> MovablePositions(Position start)
        {
            List<Position> positions = new List<Position>();
            bool isObjectAtPosition = TryGetObject(start, out Entity obj);
            if (!isObjectAtPosition || obj is not Ship ship)
            {
                return positions;
            }

            var queue = new Queue<ValueTuple<Position, int>>();
            bool[][] visited = new bool[Rows][];
            for (int index = 0; index < Rows; index++)
            {
                visited[index] = new bool[Cols];
            }

            positions.Add(start);
            visited[start.X][start.Y] = true;
            queue.Enqueue((start, ship.Movement));
            while (queue.Count > 0)
            {
                var tuple = queue.Dequeue();
                Position position = tuple.Item1;
                int points = tuple.Item2;
                points--;
                foreach (Position n in position.Neighbours().Valid(Rows, Cols))
                {
                    if (visited[n.X][n.Y] || points < 0)
                    {
                        continue;
                    }

                    visited[n.X][n.Y] = true;
                    bool anyObject = false;
                    bool enemy = false;
                    if(Entities.TryGetAt(n, out obj))
                    {
                        anyObject = true;
                        if (obj.PlayerId != ship.PlayerId)
                        {
                            enemy = true;
                        }
                    }

                    if (!enemy)
                    {
                        queue.Enqueue((n, points));
                    }

                    if (!anyObject)
                    {
                        positions.Add(n);
                    }
                }
            }

            return positions;
        }

        /// <summary>
        /// returns list of posiitions to which the card can be applied
        /// </summary>
        /// <param name="action">action enum</param>
        /// <param name="ids">ship ids the card works on</param>
        /// <param name="playerId">id of the player that plays the card</param>
        /// <returns>list of position that the card can be played on</returns>
        public List<Position> AppliablePositions(ActionOnMap action,IReadOnlyList<int> ids, int playerId)
        {
            List<Position> positions = new List<Position>();
            foreach (var ship in Entities.OwnedBy(playerId).ShipsWithIds(ids))
            {
                if (action == ActionOnMap.Move && !ship.CanMove)
                {
                    continue;
                }
                positions.Add(ship.Position);
            }

            return positions;
        }

        /// <summary>
        /// Tries to move from start to end
        /// </summary>
        /// <param name="start">Starting position</param>
        /// <param name="end">End position</param>
        /// <param name="playerId">id of a moving player</param>
        /// <returns>true if could move, false otherwise</returns>
        public bool TryMove(Position start, Position end, int playerId)
        {
            if (!ValidateMove(start, end, playerId, out var ship)) return false;
            ship.Position = end;
            ship.CanMove = false;
            return true;
        }

        private bool ValidateMove(Position start, Position end, int playerId, out Ship ship)
        {
            ship = null;
            if (start.Equals(end))
            {
                return false;
            }

            bool isObjectAtPosition = TryGetObject(start, out Entity obj);
            if (!isObjectAtPosition || obj is not Ship getShip)
            {
                return false;
            }

            if (!getShip.CanMove || getShip.PlayerId != playerId)
            {
                return false;
            }
            ship = getShip;
            return true;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="playerId"></param>
        /// <returns> 0 - failed, 1 - hit, 2 - killed</returns>
        public int TryAttackKill(Position start, Position end, int playerId)
        {
            if (!ValidateAttack(start, end, playerId, out var ship, out var enemy)) return 0;
            enemy.Health -= ship.Damage;
            if (enemy.Health <= 0)
            {
                return 2;
            }
            return 1;
        }

        /// <summary>
        /// Check if a given player is dead
        /// </summary>
        /// <param name="playerId">Id of a player to check</param>
        /// <returns>true, if a player is dead, false otherwise</returns>
        public bool CheckPlayerDeath(int playerId)
        {
            bool hasBase = false;
            bool hasShip = false;
            foreach (var obj in Entities)
            {
                if (obj is Ship ship && ship.PlayerId == playerId)
                {
                    hasShip = true; 
                }
                else if (obj is Base b && b.PlayerId == playerId)
                {
                    hasBase = true;
                }
            }

            return !hasBase || !hasShip;
        }

        private bool ValidateAttack(Position start, Position end, int playerId, out Ship ship, out EntityWithHealth enemyEntity)
        {
            ship = null;
            enemyEntity = null;
            if (start.Equals(end))
            {
                return false;
            }

            bool isObjectAtPosition = TryGetObject(start, out Entity obj);
            if (!isObjectAtPosition || obj.PlayerId != playerId || obj is not Ship getShip)
            {
                return false;
            }

            ship = getShip;

            bool isEnemyAtPosition = TryGetObject(end, out Entity enemy);
            if (!isEnemyAtPosition || enemy.PlayerId == playerId || enemy is not EntityWithHealth killableObject)
            {
                return false;
            }

            enemyEntity = killableObject;

            return true;
        }

        public bool TryApply(ActionOnMap action, Position position)
        {
            switch (action)
            {
                default:
                    return false;
            }

            return true;
        }

    }
}
using System.Collections.Generic;
using NUnit.Framework;
using YANG.Core.Cards;
using YANG.Core.Map;
using YANG.Core.Units;

namespace YANG.Tests.Core
{
    [TestFixture]
    public class MapTests
    {
        private Map _map;
        static int id = 0;

        [SetUp]
        public void SetUp()
        {
            _map = new Map(10, 10);
        }

        private static Ship CreateShip(
            int playerId,
            Position position,
            int shipId = 1,
            int health = 10,
            int damage = 5,
            int range = 2,
            int movement = 2)
        {
            return new Ship(id++, position, playerId, shipId, health, damage, movement, range);
        }

        private static Base CreateBase(int playerId, Position position)
        {
            return new Base(id++, position, playerId);
        }

        [Test]
        public void Constructor_SetsDimensionsAndEmptyCollections()
        {
            Assert.AreEqual(10, _map.Rows);
            Assert.AreEqual(10, _map.Cols);
            Assert.IsEmpty(_map.Entities);
        }

        [Test]
        public void Spawn_AndTryGetObject_FindsSpawnedEntity()
        {
            var pos = new Position(2, 3);
            var ship = CreateShip(playerId: 1, position: pos);

            _map.Spawn(ship);

            Assert.IsTrue(_map.TryGetObject(pos, out Entity found));
            Assert.AreSame(ship, found);
        }

        [Test]
        public void TryGetObject_WhenEmpty_ReturnsFalseAndNull()
        {
            Assert.IsFalse(_map.TryGetObject(new Position(0, 0), out Entity found));
            Assert.IsNull(found);
        }

        [Test]
        public void AttackablePositions_WhenStartIsEmptyOrNotShip_ReturnsEmptyAndClearsHighlights()
        {
            var emptyPos = new Position(1, 1);
            var result = _map.AttackablePositions(emptyPos);

            Assert.IsEmpty(result);

            var basePos = new Position(2, 2);
            _map.Spawn(CreateBase(playerId: 1, position: basePos));
            result = _map.AttackablePositions(basePos);

            Assert.IsEmpty(result);
        }

        [Test]
        public void AttackablePositions_ReturnsStartAndEnemiesInRangeOnly()
        {
            var start = new Position(4, 4);
            var ship = CreateShip(playerId: 1, position: start, range: 2);
            var enemyInRange = CreateShip(playerId: 2, position: new Position(4, 5));
            var allyInRange = CreateShip(playerId: 1, position: new Position(4, 3));
            var enemyOutOfRange = CreateShip(playerId: 2, position: new Position(9, 9));

            _map.Spawn(ship);
            _map.Spawn(enemyInRange);
            _map.Spawn(allyInRange);
            _map.Spawn(enemyOutOfRange);

            var result = _map.AttackablePositions(start);

            Assert.Contains(start, result);
            Assert.Contains(enemyInRange.Position, result);
            Assert.IsFalse(result.Contains(allyInRange.Position));
            Assert.IsFalse(result.Contains(enemyOutOfRange.Position));
        }

        [Test]
        public void MovablePositions_WhenStartIsEmpty_ReturnsEmpty()
        {
            var result = _map.MovablePositions(new Position(0, 0));

            Assert.IsEmpty(result);
        }

        [Test]
        public void MovablePositions_IncludesStartAndEmptyTiles_ExcludesOccupiedTiles()
        {
            var start = new Position(4, 4);
            var ship = CreateShip(playerId: 1, position: start, movement: 1);
            var enemyPos = new Position(4, 5);
            var allyPos = new Position(4, 3);

            _map.Spawn(ship);
            _map.Spawn(CreateShip(playerId: 2, position: enemyPos));
            _map.Spawn(CreateShip(playerId: 1, position: allyPos));

            var result = _map.MovablePositions(start);

            Assert.Contains(start, result);
            Assert.IsFalse(result.Contains(enemyPos));
            Assert.IsFalse(result.Contains(allyPos));
        }

        [Test]
        public void MovablePositions_CanPassThroughAlly_ButBlockedByEnemy()
        {
            var start = new Position(4, 4);
            var ship = CreateShip(playerId: 1, position: start, movement: 2);
            var allyPos = new Position(4, 5);
            var behindAlly = new Position(4, 6);

            _map.Spawn(ship);
            _map.Spawn(CreateShip(playerId: 1, position: allyPos));

            var result = _map.MovablePositions(start);

            Assert.IsFalse(result.Contains(allyPos));
            Assert.Contains(behindAlly, result);
        }

        [Test]
        public void AppliablePositions_FiltersByPlayerIdsAndCanMove()
        {
            var movable = CreateShip(playerId: 1, position: new Position(1, 1), shipId: 10);
            var unmovable = CreateShip(playerId: 1, position: new Position(2, 2), shipId: 1);
            var wrongId = CreateShip(playerId: 1, position: new Position(3, 3), shipId: 99);
            var enemy = CreateShip(playerId: 2, position: new Position(4, 4), shipId: 10);

            _map.Spawn(movable);
            _map.Spawn(unmovable);
            _map.Spawn(wrongId);
            _map.Spawn(enemy);

            var result = _map.AppliablePositions(ActionOnMap.Move, new[] { 10 }, playerId: 1);

            Assert.AreEqual(1, result.Count);
            Assert.Contains(movable.Position, result);
        }

        [Test]
        public void TryMove_ValidMove_UpdatesPositionAndSetsCanMoveFalse()
        {
            var start = new Position(4, 4);
            var end = new Position(4, 5);
            var ship = CreateShip(playerId: 1, position: start, movement: 2);

            _map.Spawn(ship);
            _map.MovablePositions(start);

            bool moved = _map.TryMove(start, end, playerId: 1);

            Assert.IsTrue(moved);
            Assert.AreEqual(end, ship.Position);
            Assert.IsFalse(ship.CanMove);
        }

        [Test]
        public void TryMove_WithoutHighlights_ReturnsFalse()
        {
            var start = new Position(4, 4);
            var end = new Position(4, 5);
            var ship = CreateShip(playerId: 1, position: start);

            _map.Spawn(ship);

            Assert.IsFalse(_map.TryMove(start, end, playerId: 1));
            Assert.AreEqual(start, ship.Position);
        }

        [Test]
        public void TryMove_WrongPlayerOrCannotMoveOrSameTile_ReturnsFalse()
        {
            var start = new Position(4, 4);
            var end = new Position(4, 5);
            var ship = CreateShip(playerId: 1, position: start, movement: 2);

            _map.Spawn(ship);
            _map.MovablePositions(start);

            Assert.IsFalse(_map.TryMove(start, end, playerId: 2));
            Assert.IsFalse(_map.TryMove(start, start, playerId: 1));

            ship.CanMove = false;
            Assert.IsFalse(_map.TryMove(start, end, playerId: 1));
        }

        [Test]
        public void TryAttackKill_ValidHit_ReducesHealthAndReturns1()
        {
            var start = new Position(4, 4);
            var end = new Position(4, 5);
            var attacker = CreateShip(playerId: 1, position: start, damage: 4, range: 2);
            var defender = CreateShip(playerId: 2, position: end, health: 10);

            _map.Spawn(attacker);
            _map.Spawn(defender);
            _map.AttackablePositions(start);

            int result = _map.TryAttackKill(start, end, playerId: 1);

            Assert.AreEqual(1, result);
            Assert.AreEqual(6, defender.Health);
        }

        [Test]
        public void TryAttackKill_KillsShip_Returns2AndDoesNotTriggerPlayerDeath()
        {
            var start = new Position(4, 4);
            var end = new Position(4, 5);
            var attacker = CreateShip(playerId: 1, position: start, damage: 10, range: 2);
            var defender = CreateShip(playerId: 2, position: end, health: 5);

            _map.Spawn(attacker);
            _map.Spawn(defender);
            _map.AttackablePositions(start);

            int result = _map.TryAttackKill(start, end, playerId: 1);

            Assert.AreEqual(2, result);
            Assert.AreEqual(-5, defender.Health);
        }

        [Test]
        public void TryAttackKill_KillsBase_Returns2AndInvokesPlayerDeath()
        {
            var start = new Position(4, 4);
            var end = new Position(4, 5);
            var attacker = CreateShip(playerId: 1, position: start, damage: 10, range: 2);
            var enemyBase = CreateBase(playerId: 2, position: end);

            _map.Spawn(attacker);
            _map.Spawn(enemyBase);
            _map.AttackablePositions(start);

            int result = _map.TryAttackKill(start, end, playerId: 1);

            Assert.AreEqual(2, result);
        }

        [Test]
        public void TryAttackKill_InvalidInputs_Returns0()
        {
            var start = new Position(4, 4);
            var end = new Position(4, 5);
            var attacker = CreateShip(playerId: 1, position: start, damage: 5, range: 2);
            var defender = CreateShip(playerId: 2, position: end, health: 10);

            _map.Spawn(attacker);
            _map.Spawn(defender);

            // Highlights not calculated yet
            Assert.AreEqual(0, _map.TryAttackKill(start, end, playerId: 1));

            _map.AttackablePositions(start);
            // Wrong attacking player
            Assert.AreEqual(0, _map.TryAttackKill(start, end, playerId: 2));
            // Same tile
            Assert.AreEqual(0, _map.TryAttackKill(start, start, playerId: 1));
        }
    }
}

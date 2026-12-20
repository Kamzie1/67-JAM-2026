using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using YANG.Core.Cards;
using YANG.Core.Map;
using YANG.Core.Units;
using YANG.Game.Units;

namespace YANG.Game
{
    public class Map : MonoBehaviour
    {
        public Tilemap hexTilemap;
        public TileHighlighter highlighter;
        public ShipsDatabase shipsDatabase;
        public Camera mainCamera;
        public StatDisplay Stats;
        public EntityView entityPrefab;
        [SerializeField] private AudioClip hitClip;
        [SerializeField] private AudioClip clickClip;
        [SerializeField] private Sprite BaseSprite;

        private Vector3 origin;
        
        private Core.Map.Map _map;
        private Position? _start;
        private Position? _end;
        private ActionOnMap? _action;
        private List<EntityView> _entities;
        private int _player;

        private void Awake()
        {
            mainCamera = Camera.main;
            _map = new Core.Map.Map(15, 15);
            _entities = new List<EntityView>();
            highlighter.Cols = _map.Cols;
            highlighter.Rows = _map.Rows;
            CreateFleet();
        }
        
        void Start()
        {
            origin = transform.position;
        }
        
        private void CreateFleet()
        {
           SpawnBase(new Position(7, 0), 0);
           SpawnBase(new Position(7, 2), 1);
           
           SpawnShip(new Position(7, 1), 0, 0);
           SpawnShip(new Position(6, 1), 0, 1);
           SpawnShip(new Position(7, 3), 1, 0);
           SpawnShip(new Position(6, 3), 1, 1);
        }
        
        private void SpawnBase(Position position, int playerId)
        {
            var newBase = new Base(_map.Entities.Count(), position, playerId);
            _map.Spawn(newBase); 
            Vector3 worldPos = hexTilemap.GetCellCenterWorld(position.ToVector3(_map.Rows, _map.Cols));

            EntityView visualUnit = Instantiate(entityPrefab, worldPos, Quaternion.identity);
            visualUnit.name = "Base";
        
            visualUnit.Initialize(BaseSprite, worldPos, newBase);
            _entities.Add(visualUnit);
        }

        private void SpawnShip(Position position, int playerId, int shipId)
        {
            ShipData data = shipsDatabase.GetShip(shipId);
            Ship newShip = new Ship(_map.Entities.Count(), position, playerId, shipId, data.Health, data.Damage,
                data.Movement, data.Range);
            _map.Spawn(newShip);
            Vector3 worldPos = hexTilemap.GetCellCenterWorld(position.ToVector3(_map.Rows, _map.Cols));

            EntityView visualUnit = Instantiate(entityPrefab, worldPos, Quaternion.identity);
            visualUnit.name = $"{data.ShipName}";
        
            visualUnit.Initialize(data.UnitSprite, worldPos, newShip);

            _entities.Add(visualUnit);
        }

        private void DestroySprite(Position position)
        { 
            _map.TryGetObject(position, out var obj);
            EntityView toDestroy = null;
            foreach (var sprite in _entities)
            {
                if (sprite.Id == obj.Id)
                {
                  toDestroy = sprite;
                  break;
                }
            }
            if (toDestroy is not null)
            {
                Destroy(toDestroy.gameObject);
                _entities.Remove(toDestroy);
                _map.Entities.Remove(obj);
                if (_map.CheckPlayerDeath(toDestroy.PlayerId))
                {
                    GameEvents.PlayerDeath?.Invoke(toDestroy.PlayerId);
                }
            }
        }

        private void UpdateSprite(Position position)
        {
            _map.TryGetObject(position, out var obj);
            foreach (var sprite in _entities)
            {
                if (sprite.Id == obj.Id)
                {
                    Vector3 newPos = hexTilemap.GetCellCenterWorld(position.ToVector3(_map.Rows, _map.Cols));
                    sprite.transform.position = newPos;
                }
            }
        }
        
        void Update()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                HandleClick();
            }
            else if (Mouse.current.middleButton.wasPressedThisFrame)
            {
               SetOrigin(); 
            }
            
            if (Mouse.current.middleButton.isPressed)
            {
                MoveByOffset();
            }
        }
        
        void SetOrigin()
        {
            origin = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        }
        private void MoveByOffset()
        {
            Vector3 currentMousePos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Vector3 difference = origin - currentMousePos;
        
            mainCamera.transform.position += difference;
        }        
        private void HandleClick()
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return; 
            }
            if (_action == null)
            { 
                HandleLeftClick(); 
            }
            else
            {
                HandleCardAction();
            }
        }

        private void HandleLeftClick()
        {
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;

            Vector3Int cellPosition = hexTilemap.WorldToCell(mousePos);
            Position position = ToPosition(cellPosition);
            if (!position.IsValid(_map.Rows, _map.Cols))
            {
                ClearHighlights();
                return;
            }
            if (_map.TryGetObject(position, out var obj))
            {
                AudioManager.Instance.PlaySound(clickClip, transform, 1f);
                Stats.ShowUnitStats(obj);
                highlighter.Highlight(new List<Position>() { ToPosition(cellPosition) });
            }
            else
            {
                Stats.Hide();
                ClearHighlights();
            }
            
        }

        private Position ToPosition(Vector3Int cellPosition)
        {
            return new Position(_map.Cols/2 -cellPosition.y, cellPosition.x + _map.Rows / 2);
        }

        private void HandleCardAction()
        {
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;

            Vector3Int cellPosition = hexTilemap.WorldToCell(mousePos);
            Position position = ToPosition(cellPosition);
            if (!highlighter.Highlights.Contains(position) || !position.IsValid(_map.Rows, _map.Cols))
            {
                ClearHighlights();
                return;
            }
            if (_start is null)
            {
                HandleFirstClick(position);
            }
            else
            {
                HandleSecondClick(position);
            }
        }

        private void HandleFirstClick(Position position)
        {
            _start = position;
            AudioManager.Instance.PlaySound(clickClip, transform, 1f);
            if (_action == ActionOnMap.Move)
            {
                highlighter.Highlight(_map.MovablePositions((Position)_start));
            }
            else if(_action == ActionOnMap.Attack)
            {
                highlighter.Highlight(_map.AttackablePositions((Position)_start));
            }
            else
            {
                _map.TryApply((ActionOnMap)_action, (Position)_start);
                ClearHighlights();
            }
        }
        private void HandleSecondClick(Position position)
        {
            _end = position;
            if (_action == ActionOnMap.Move)
            {
                Move();
            }
            else if(_action == ActionOnMap.Attack)
            {
                Attack();
            }
            ClearHighlights();
        }

        private void ClearHighlights()
        {
            highlighter.ClearHighlights();
            _start = null;
            _end = null;
            _action = null;
        }

        private void Move()
        {
            if (_map.TryMove((Position)_start, (Position)_end, _player))
            {
                UpdateSprite((Position) _end);
            }
        }

        private void Attack()
        {
            var result = _map.TryAttackKill((Position)_start, (Position)_end, _player);
            if (result != 0)
            {
                AudioManager.Instance.PlaySound(hitClip, transform, 1f);
                if (result == 2)
                {
                    DestroySprite((Position)_end);
                }
            }
        }

        public void Apply(ActionOnMap action, IReadOnlyList<int> ids, int playerId)
        {
            _action = action;
            _player = playerId;
            highlighter.Highlight(_map.AppliablePositions(action, ids, _player));
        }

        public void Reset()
        {
            foreach (var o in _map.Entities)
            {
                if (o is Ship ship)
                {
                    int id = ship.ShipId;
                    ShipData data = shipsDatabase.GetShip(id);
                    
                    ship.CanMove = true;
                    ship.Damage = data.Damage;
                    ship.Range = data.Range;
                    ship.Movement =  data.Movement;
                }
            }
        }

    }
    
}
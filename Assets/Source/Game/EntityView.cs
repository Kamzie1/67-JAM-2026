using UnityEngine;
using YANG.Core.Units;

namespace YANG.Game
{
    public class EntityView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        private Entity _entity;
        public int Id => _entity.Id;
        public int PlayerId => _entity.PlayerId;

        public void Initialize(Sprite unitSprite, Vector3 worldPosition, Entity entity)
        {
            spriteRenderer.sprite = unitSprite;
            transform.position = worldPosition;
            _entity = entity;
        }

        public void MoveTo(Vector3 newWorldPosition)
        {
            transform.position = newWorldPosition;
        }
       
    }
}
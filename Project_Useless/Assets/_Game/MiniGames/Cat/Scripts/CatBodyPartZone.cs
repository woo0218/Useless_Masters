using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class CatBodyPartZone : MonoBehaviour
    {
        [SerializeField] private CatBodyPart bodyPart;

        public CatBodyPart BodyPart => bodyPart;

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            var collider = GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                return;
            }

            Gizmos.color = GetGizmoColor(bodyPart);
            var matrix = Gizmos.matrix;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(collider.offset, collider.size);
            Gizmos.matrix = matrix;
        }

        private static Color GetGizmoColor(CatBodyPart part)
        {
            switch (part)
            {
                case CatBodyPart.Ear:
                    return new Color(1f, 0.75f, 0.2f, 0.9f);
                case CatBodyPart.Tail:
                    return new Color(1f, 0.45f, 0.2f, 0.9f);
                case CatBodyPart.Chin:
                    return new Color(0.35f, 1f, 0.65f, 0.9f);
                case CatBodyPart.FrontPaw:
                    return new Color(0.4f, 0.75f, 1f, 0.9f);
                case CatBodyPart.BackPaw:
                    return new Color(0.55f, 0.55f, 1f, 0.9f);
                case CatBodyPart.Belly:
                    return new Color(1f, 0.65f, 0.85f, 0.9f);
                case CatBodyPart.Head:
                    return new Color(0.9f, 1f, 0.35f, 0.9f);
                case CatBodyPart.Back:
                    return new Color(0.65f, 1f, 1f, 0.9f);
                default:
                    return Color.white;
            }
        }
#endif
    }
}

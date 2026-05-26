using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    [CreateAssetMenu(menuName = "Useless Masters/Cat/Personality Data")]
    public sealed class CatPersonalityDataSO : ScriptableObject
    {
        [SerializeField] private string catId = "happy";
        [SerializeField] private string displayName = "해피";
        [SerializeField] private float preferredSpeedMin = 0.2f;
        [SerializeField] private float preferredSpeedMax = 3.2f;
        [SerializeField] private float dangerPhase1Time = 0.7f;
        [SerializeField] private CatBodyPart[] likedBodyParts;
        [SerializeField] private CatBodyPart[] dislikedBodyParts;

        public string CatId => catId;
        public string DisplayName => displayName;
        public float PreferredSpeedMin => preferredSpeedMin;
        public float PreferredSpeedMax => preferredSpeedMax;
        public float DangerPhase1Time => dangerPhase1Time;

        public bool Likes(CatBodyPart bodyPart)
        {
            return Contains(likedBodyParts, bodyPart);
        }

        public bool Dislikes(CatBodyPart bodyPart)
        {
            return Contains(dislikedBodyParts, bodyPart);
        }

        private static bool Contains(CatBodyPart[] bodyParts, CatBodyPart target)
        {
            if (bodyParts == null)
            {
                return false;
            }

            for (var i = 0; i < bodyParts.Length; i++)
            {
                if (bodyParts[i] == target)
                {
                    return true;
                }
            }

            return false;
        }
    }
}

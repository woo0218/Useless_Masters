using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    [CreateAssetMenu(menuName = "Useless Masters/Cat/Reaction Catalog")]
    public sealed class CatReactionCatalogSO : ScriptableObject
    {
        [SerializeField] private CatReactionUnlockDefinition[] reactions;

        public CatReactionUnlockDefinition[] Reactions => reactions;
    }
}

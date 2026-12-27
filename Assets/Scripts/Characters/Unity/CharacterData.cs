using UnityEngine;

namespace Steppe
{
    [CreateAssetMenu(menuName="Steppe/Character")]
    public sealed class CharacterData : ScriptableObject
    {
        public FighterStats stats;
    }
}

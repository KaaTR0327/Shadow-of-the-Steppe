using UnityEngine;

namespace Steppe
{
    [CreateAssetMenu(menuName="Steppe/Combat")]
    public sealed class CombatConfig : ScriptableObject
    {
        public CombatRules rules = new CombatRules();
    }
}

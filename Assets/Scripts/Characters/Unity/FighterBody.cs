using UnityEngine;

namespace Steppe
{
    // The deterministic duel owns collision resolution. Mirror its boxes for physics queries and inspection.
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class FighterBody : MonoBehaviour
    {
        public CharacterData character;
        public BoxCollider2D hurtbox, hitbox;
        Rigidbody2D body;
        void Awake() => body = GetComponent<Rigidbody2D>();

        public void Sync(FighterController fighter)
        {
            body.position = new Vector2(fighter.X, fighter.Y);
            Set(hurtbox, fighter.Hurtbox, body.position);
            hitbox.enabled = fighter.Active;
            if (fighter.Active) Set(hitbox, fighter.Hitbox, body.position);
        }

        static void Set(BoxCollider2D collider, Box b, Vector2 origin)
        {
            collider.offset = new Vector2((b.Left + b.Right)/2, (b.Low + b.High)/2) - origin;
            collider.size = new Vector2(b.Right-b.Left,b.High-b.Low);
        }
    }
}

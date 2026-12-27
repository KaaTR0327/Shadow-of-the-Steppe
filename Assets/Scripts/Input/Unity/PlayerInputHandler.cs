using UnityEngine.InputSystem;

namespace Steppe
{
    public sealed class PlayerInputHandler
    {
        static readonly Key[] Defaults = {
            Key.A,Key.D,Key.W,Key.S,Key.J,Key.K,Key.L,Key.U,Key.I,Key.Space,
            Key.LeftArrow,Key.RightArrow,Key.UpArrow,Key.DownArrow,Key.Numpad1,Key.Numpad2,Key.Numpad3,
            Key.Numpad4,Key.Numpad5,Key.Numpad0
        };
        public static int[] DefaultKeys() => System.Array.ConvertAll(Defaults,k=>(int)k);
        public static bool Allowed(int value)
        {
            var key=(Key)value;
            return key>Key.None && key<=Key.OEM5 && key!=Key.Escape && key!=Key.P && key!=Key.R
                && key!=Key.Enter && key!=Key.NumpadEnter && key!=Key.LeftMeta && key!=Key.RightMeta;
        }
        Command pending;
        public void Poll(int[] keys,int offset)
        {
            var k=Keyboard.current;
            var mouse=offset==0 ? Mouse.current : null;
            if (k==null && mouse==null) { pending=default; return; }
            bool Held(int id)=>k!=null && k[(Key)keys[id+offset]].isPressed;
            bool Press(int id)=>k!=null && k[(Key)keys[id+offset]].wasPressedThisFrame;
            pending.Axis=(Held(1)?1:0)-(Held(0)?1:0);
            pending.Guard=Held(6);
            pending.Crouch=Held(3);
            pending.Jump|=Press(2);
            pending.Dash|=Press(9);
            if (Press(4) || (mouse!=null && mouse.leftButton.wasPressedThisFrame)) pending.Attack=Move.Light;
            if (Press(5)) pending.Attack=pending.Crouch ? Move.Kick : Move.Heavy;
            if (Press(7) || (mouse!=null && mouse.rightButton.wasPressedThisFrame)) pending.Attack=Move.Special;
            if (Press(8)) pending.Attack=Move.Ultimate;
        }
        public Command Take()
        {
            var result=pending;
            pending.Dash=pending.Jump=false;
            pending.Attack=Move.None;
            return result;
        }
        public void Clear()=>pending=default;
    }
}

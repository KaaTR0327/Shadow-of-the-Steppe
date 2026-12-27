using System;

namespace Steppe
{
    [Serializable]
    public sealed class GameSettings
    {
        public const int Actions=10;
        public bool mongolian=true, shake=true, flash=true, fullscreen=true;
        public int effects=8, music=6;
        public int[] bindings;

        public bool Valid => effects>=0 && effects<=10 && music>=0 && music<=10
            && bindings!=null && bindings.Length==2*Actions;

        public bool ValidBindings(Func<int,bool> allowed)
        {
            if (!Valid) return false;
            for (int i=0;i<bindings.Length;i++)
                if (!allowed(bindings[i]) || Array.IndexOf(bindings,bindings[i])!=i) return false;
            return true;
        }

        // A key already in use trades places with the old one, even across players.
        public bool Rebind(int action,int key,Func<int,bool> allowed)
        {
            if (action<0 || action>=bindings.Length || !allowed(key)) return false;
            int other=Array.IndexOf(bindings,key);
            if (other>=0) bindings[other]=bindings[action];
            bindings[action]=key;
            return true;
        }
    }
}

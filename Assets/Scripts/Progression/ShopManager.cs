namespace Steppe
{
    public enum Slot { Weapon, Armor }
    public enum Purchase { Equipped, Purchased, Insufficient, Unavailable }

    public static class ShopManager
    {
        public const int CharacterCost=120, SkinCount=4;
        public static int Cost(int skin) => skin==1 || skin==3 ? 60 : 90;
        public static Slot Type(int skin) => skin<=2 ? Slot.Weapon : Slot.Armor;
        public static bool Owns(PlayerProgress p,int skin) => skin==0 ||
            (skin>=1 && skin<=SkinCount && (p.skins & (1<<(skin-1)))!=0);
        public static bool ValidLoadout(PlayerProgress p) => p.skins>=0 && p.skins<(1<<SkinCount)
            && Owns(p,p.weapon) && Owns(p,p.armor) && p.weapon<=2 && (p.armor==0 || p.armor>=3);

        public static Purchase Wear(PlayerProgress p,Slot slot,int skin)
        {
            if (skin<0 || skin>SkinCount || (skin!=0 && Type(skin)!=slot)) return Purchase.Unavailable;
            bool owned=Owns(p,skin);
            if (!owned)
            {
                if (p.coins<Cost(skin)) return Purchase.Insufficient;
                p.coins-=Cost(skin);
                p.skins|=1<<(skin-1);
            }
            if (slot==Slot.Weapon) p.weapon=skin;
            else p.armor=skin;
            return owned ? Purchase.Equipped : Purchase.Purchased;
        }

        public static Purchase Recruit(PlayerProgress p,int fighter)
        {
            if (fighter<2 || fighter>=6 || p.Unlocked(fighter)) return Purchase.Unavailable;
            if (p.coins<CharacterCost) return Purchase.Insufficient;
            p.coins-=CharacterCost;
            p.characters|=1<<fighter;
            return Purchase.Purchased;
        }
    }
}

using UnityEngine;
using TMPro;
using static Steppe.CanvasKit;

namespace Steppe
{
    public sealed partial class GameManager
    {
        static readonly string[] SkinMn={"Эх загвар","Алтан ир","Цэнхэр дөл","Хүрэл хуяг","Номин хуяг"};
        static readonly string[] SkinEn={"Original","Golden edge","Blue flame","Bronze mail","Jade mail"};
        static readonly string[] FeatsMn={"Анхны ялалт","Гурван цохилт","Төгс хамгаалалт","Гурван даваа",
            "Хар Сүлдийг ялсан","Таван бүлэг","Зургаан дайчин"};
        static readonly string[] FeatsEn={"First victory","Three-hit combo","Perfect block","Three waves",
            "Defeat Khar Suld","Five chapters","Six warriors"};

        string Coins(int amount)=>amount+T(" алт"," gold");
        string LevelText()=>T("Түвшин ","Level ")+player.level+"     •     "+player.experience+" / "+
            PlayerProgress.ExperiencePerLevel+" XP     •     "+Coins(player.coins);

        void ProfileStrip()
        {
            Text(panel,LevelText(),895,637,720,20,Gold);
            Text(panel,T("Ялалт  ","Wins  ")+player.wins+T("     •     Дээд комбо  ","     •     Best combo  ")+
                player.bestCombo,895,675,720,16,Paper);
        }

        void ShopPage(int focus=0)
        {
            Page(T("ДЭЛГҮҮР","SHOP"));
            Preview(0,true);
            ProfileStrip();
            Row(T("Зэвсгийн загвар","Weapon skins"),()=>Skins(Slot.Weapon));
            Row(T("Хуягны загвар","Armor skins"),()=>Skins(Slot.Armor));
            Row(T("Дайчин нээх","Unlock warriors"),()=>RecruitPage(2));
            Row(T("Амжилт ба үзүүлэлт","Achievements & stats"),StatsPage);
            Row(T("Буцах","Back"),ExitMatch);
            menu.Focus(focus);
        }

        void Skins(Slot slot,int focus=0,bool confirm=false)
        {
            Page(slot==Slot.Weapon ? T("ЗЭВСЭГ","WEAPONS") : T("ХУЯГ","ARMOR"));
            int equipped=slot==Slot.Weapon ? player.weapon : player.armor;
            var status=Text(panel,"",895,605,715,18,Paper);
            ProfileStrip();
            for(int i=0;i<3;i++)
            {
                int row=i, id=i==0 || slot==Slot.Weapon ? i : i+2;
                bool owned=ShopManager.Owns(player,id);
                string suffix=id==equipped ? T("   •   Сонгосон","   •   Equipped") :
                    owned ? "" : "   •   "+Coins(ShopManager.Cost(id));
                Row((mn ? SkinMn : SkinEn)[id]+suffix,()=>{
                    if (!owned && player.coins<ShopManager.Cost(id)) { status.text=T("Алт хүрэлцэхгүй","Not enough gold"); return; }
                    if (!owned && (!confirm || row!=focus)) { Skins(slot,row,true); return; }
                    ShopManager.Wear(player,slot,id);
                    Save();
                    Skins(slot,row);
                });
            }
            void Back()=>ShopPage((int)slot);
            Row(T("Буцах","Back"),Back);
            menu.Back=Back;
            menu.Changed=i=>{
                int id=i>=3 ? equipped : i==0 || slot==Slot.Weapon ? i : i+2;
                Preview(0,true,slot==Slot.Weapon ? id : -1,slot==Slot.Armor ? id : -1);
                status.text=confirm && i==focus ? T("Дахин дарж худалдан авна уу","Select again to buy") :
                    T("Зөвхөн харагдах байдал өөрчлөгдөнө","Appearance only");
            };
            menu.Focus(focus);
        }

        void RecruitPage(int fighter,bool confirm=false)
        {
            bool selection=gameObject.scene.name=="CharacterSelection";
            Page(T("ДАЙЧИН НЭЭХ","UNLOCK WARRIORS"));
            var status=Text(panel,"",895,605,716,18,Paper);
            ProfileStrip();
            for (int i=2;i<6;i++)
            {
                int id=i;
                var f=fighters[i];
                Row((mn ? f.mongolian : f.id)+"   •   "+(player.Unlocked(id) ? T("Нээлттэй","Unlocked") :
                    Coins(ShopManager.CharacterCost)),()=>{
                    if (player.Unlocked(id)) return;
                    if (player.coins<ShopManager.CharacterCost) { status.text=T("Алт хүрэлцэхгүй","Not enough gold"); return; }
                    if (!confirm || id!=fighter) { RecruitPage(id,true); return; }
                    if (ShopManager.Recruit(player,id)!=Purchase.Purchased) return;
                    RewardSystem.UpdateAchievements(player);
                    Save();
                    if (selection) { run.Left=id; SelectFighter(false); }
                    else RecruitPage(id);
                });
            }
            void Back() { if (selection) SelectFighter(false); else ShopPage(2); }
            Row(T("Буцах","Back"),Back);
            menu.Back=Back;
            menu.Changed=i=>{
                int id=i+2;
                Preview(id<6 ? id : 0,true);
                int chapter=System.Array.FindIndex(StoryManager.Chapters,ch=>ch.Recruit==id)+1;
                status.text=id>=6 || player.Unlocked(id) ? "" :
                    confirm && id==fighter ? T("Дахин дарж худалдан авна уу","Select again to buy") :
                    T("Үнэгүй нээх бүлэг  ","Free after chapter  ")+chapter;
            };
            menu.Focus(fighter-2);
        }

        string Achievements(Achievement flags,bool includeLocked)
        {
            string lines="";
            for (int i=0;i<FeatsMn.Length;i++)
            {
                bool earned=((int)flags & (1<<i))!=0;
                if (earned || includeLocked) lines+=(earned ? "◆  " : "◇  ")+(mn ? FeatsMn : FeatsEn)[i]+"\n";
            }
            return lines.TrimEnd();
        }

        void StatsPage()
        {
            Page(T("МИНИЙ АХИЦ","MY PROGRESS"));
            ProfileStrip();
            Paragraph(LevelText()+"\n\n"+T("Ялалт / Ялагдал    ","Wins / Losses    ")+player.wins+" / "+player.losses+
                T("\nХоёр тоглогч    ","\nLocal matches    ")+player.localMatches+
                T("\nНийт хохирол    ","\nDamage dealt    ")+player.damage+
                T("\nДээд комбо    ","\nBest combo    ")+player.bestCombo+
                T("\nТөгс хамгаалалт    ","\nPerfect blocks    ")+player.perfectBlocks+
                T("\nДавааны дээд амжилт    ","\nBest wave    ")+player.bestWave+
                T("\nХар Сүлдийг ялсан    ","\nBoss wins    ")+player.bossWins,365,302);
            Art(panel,"Ledger",895,336,480,434,Alpha(Ink,.9f));
            Text(panel,T("АМЖИЛТ","ACHIEVEMENTS"),895,181,432,25,Gold);
            var list=Text(panel,Achievements(player.achievements,true),907,358,383,23,Paper,TextAlignmentOptions.Left);
            list.rectTransform.sizeDelta=new Vector2(383,300);
            list.lineSpacing=35;
            rowY=563;
            Row(T("Буцах","Back"),()=>ShopPage(3));
            menu.Back=()=>ShopPage(3);
            menu.Focus(0);
        }
    }
}

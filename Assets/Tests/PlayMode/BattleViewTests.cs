using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Steppe.Tests
{
    public sealed class BattleViewTests
    {
        [UnityTest]
        public IEnumerator EquippedTrainingHudAndColliders()
        {
            var root=new GameObject("Steppe test");
            try
            {
                var actor=Object.Instantiate(Resources.Load<GameObject>("Actors/Temur"),root.transform);
                var body=actor.GetComponent<FighterBody>();
                var roster=FighterStats.Defaults();
                var battle=new BattleManager(body.character.stats,roster[1],Resources.Load<CombatConfig>("Combat").rules);
                battle.StartTraining();
                battle.Round.State=Phase.Fighting;
                var state=new GameState{Mode=Mode.Training};
                var profile=PlayerProgress.Create(PlayerInputHandler.DefaultKeys());
                profile.coins=200;
                ShopManager.Wear(profile,Slot.Weapon,1);
                ShopManager.Wear(profile,Slot.Armor,3);
                var viewport=CanvasKit.ScreenRoot(root.transform);
                var hud=new BattleUI(viewport,battle,state,true,null,profile);
                battle.Tick(new Command{Attack=Move.Light},default);
                body.Sync(battle.A);
                Assert.IsFalse(body.hitbox.enabled);
                for(int i=0;i<battle.Rules.light.start;i++) battle.Tick(default,default);
                body.Sync(battle.A);
                hud.Draw(battle,1f/60);
                yield return null;
                Assert.IsTrue(body.hitbox.enabled);
                Assert.IsTrue(body.hurtbox.enabled);
                var actorView=viewport.Find("Temur");
                Assert.IsNotNull(actorView.Find("Armor").GetComponent<RawImage>().texture);
                Assert.IsNotNull(actorView.Find("Weapon").GetComponent<RawImage>().texture);
                Assert.AreEqual(3600,battle.Round.Remaining);
            }
            finally { Object.Destroy(root); }
        }
    }
}

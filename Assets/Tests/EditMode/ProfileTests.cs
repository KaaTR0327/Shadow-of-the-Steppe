using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Steppe.Tests
{
    public sealed class ProfileTests
    {
        [Test]
        public void UnityJsonRoundTripAndRecovery()
        {
            string folder=Path.Combine(Application.temporaryCachePath,"SteppeTest-"+Guid.NewGuid().ToString("N"));
            var store=new SaveManager(folder,p=>JsonUtility.ToJson(p),s=>JsonUtility.FromJson<PlayerProgress>(s));
            var keys=PlayerInputHandler.DefaultKeys();
            try
            {
                var profile=store.Load(keys);
                Assert.IsTrue(profile.settings.ValidBindings(PlayerInputHandler.Allowed));
                Assert.IsFalse(profile.settings.Rebind(0,(int)Key.Escape,PlayerInputHandler.Allowed));
                Assert.IsTrue(profile.settings.Rebind(0,(int)Key.H,PlayerInputHandler.Allowed));
                profile.coins=120;
                profile.achievements=Achievement.PerfectGuard;
                Assert.IsTrue(store.Save(profile));
                Assert.AreEqual(Purchase.Purchased,ShopManager.Wear(profile,Slot.Weapon,1));
                Assert.IsTrue(store.Save(profile));
                var copy=store.Load(keys);
                Assert.AreEqual(60,copy.coins);
                Assert.AreEqual(1,copy.weapon);
                Assert.AreEqual(Achievement.PerfectGuard,copy.achievements);
                Assert.AreEqual((int)Key.H,copy.settings.bindings[0]);
                File.WriteAllText(Path.Combine(folder,"progress.json"),"{");
                Assert.AreEqual(120,store.Load(keys).coins);
                Assert.IsTrue(store.Recovered);
            }
            finally
            {
                if (Directory.Exists(folder)) Directory.Delete(folder,true);
            }
        }

        [Test]
        public void ActorDataMatchesPrefab()
        {
            foreach (var stats in FighterStats.Defaults())
            {
                var prefab=Resources.Load<GameObject>("Actors/"+stats.id);
                Assert.IsNotNull(prefab,stats.id);
                var body=prefab.GetComponent<FighterBody>();
                Assert.IsTrue(body.character.stats.Valid);
                Assert.AreEqual(stats.id,body.character.stats.id);
                Assert.IsTrue(body.hitbox.isTrigger);
                Assert.IsFalse(body.hurtbox.isTrigger);
                Assert.AreEqual(RigidbodyType2D.Kinematic,body.GetComponent<Rigidbody2D>().bodyType);
            }
        }
    }
}

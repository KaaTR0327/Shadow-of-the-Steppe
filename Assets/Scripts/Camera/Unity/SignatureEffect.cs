using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static Steppe.CanvasKit;

namespace Steppe
{
    // Sample the fighter's actual strike frame, so pauses, interrupts and hit stop apply to the art too.
    public sealed class SignatureEffect
    {
        readonly RawImage spell, strip;
        readonly Texture2D specialSheet,ultimateSheet;
        readonly TMP_Text title;
        readonly string special, ultimate;
        readonly int side;
        static readonly string[] Tints={"42F6EC","FF7181","FFB841","59FFBC","FF912B","88DEFF","D78AFF"};

        public SignatureEffect(Transform parent,FighterController f,int id,bool mn)
        {
            side=f.Facing;
            special=(mn ? AbilitySystem.SkillsMn : AbilitySystem.Skills)[id];
            ultimate=(mn ? AbilitySystem.UltimatesMn : AbilitySystem.Ultimates)[id];
            specialSheet=FighterAnimation.Sheet("Cast"+f.Stats.id);
            ultimateSheet=FighterAnimation.Sheet("Ultimate"+f.Stats.id);
            spell=Art(parent,"Cast",0,0,512,384,Color.white,specialSheet);
            int x=640-side*312;
            strip=Art(parent,"Skill backdrop",x,192,324,38,Alpha(Ink,.86f));
            title=Text(parent,"",x,192,314,21,Hex(Tints[id]));
            spell.enabled=strip.enabled=title.enabled=false;
        }

        public void Draw(FighterController f,bool end,float x,float y)
        {
            bool casting=!end && f.Casting;
            strip.enabled=title.enabled=casting;
            if (!casting) { spell.enabled=false; return; }
            bool ult=f.Action==Move.Ultimate;
            spell.texture=ult ? ultimateSheet : specialSheet;
            title.text=ult ? ultimate : special;
            var hit=f.Strike;
            int age=f.Frame-hit.start;
            int tail=age-hit.active;
            int fade=ult ? 20 : 14;
            spell.enabled=tail<fade;
            if(!spell.enabled) return;
            int cell=age<0 ? 4*f.Frame/System.Math.Max(1,hit.start) :
                tail<0 ? 4+7*age/System.Math.Max(1,hit.active) : 11+5*tail/fade;
            float width=hit.reach*1.28f;
            float h=ult ? 1.25f : 1;
            spell.uvRect=new Rect((cell%4+(side<0 ? 1 : 0))*.25f,(3-cell/4)*.25f,side*.25f,.25f);
            spell.rectTransform.sizeDelta=new Vector2(width,384*h);
            At(spell.rectTransform,x+side*width*.375f,565-y-139*h);
            float opacity=ult ? .82f : 1;
            spell.color=Alpha(Color.white,opacity*(tail<0 ? 1 : 1-(float)tail/fade));
        }
    }
}

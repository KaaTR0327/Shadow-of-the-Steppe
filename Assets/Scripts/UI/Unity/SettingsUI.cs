using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using static Steppe.CanvasKit;

namespace Steppe
{
    public sealed partial class GameManager
    {
        static readonly string[] ActionsMn={"Зүүн","Баруун","Үсрэх","Суух","Хөнгөн","Хүчтэй","Хаах","Тусгай","Дээд","Бултах"};
        static readonly string[] ActionsEn={"Left","Right","Jump","Crouch","Light","Heavy","Guard","Special","Ultimate","Dash"};
        int captureAction=-1;
        TMP_Text keyHelp;

        void SettingsPage(int focus=0)
        {
            Page(T("ТОХИРГОО","SETTINGS"));
            Preview(3,true);
            rowY=225;
            string Switch(bool value)=>value ? T("Асаалттай","On") : T("Унтраалттай","Off");
            void Apply(int index)
            {
                sound.Mix(Settings.effects/10f,Settings.music/10f);
                Save();
                SettingsPage(index);
            }
            Row(T("Хэл   /   Language     Монгол","Language   /   Хэл     English"),()=>{
                Settings.mongolian=!mn;
                Apply(0);
            });
            Row(T("Дууны эффект    ","Effects    ")+Settings.effects*10+"%",()=>{
                Settings.effects=(Settings.effects+1)%11;
                Apply(1);
            });
            Row(T("Хөгжим    ","Music    ")+(sound.HasMusic ? Settings.music*10+"%" : T("Ая байхгүй","No track")),()=>{
                if (!sound.HasMusic) return;
                Settings.music=(Settings.music+1)%11;
                Apply(2);
            });
            Row(T("Камер доргих    ","Shake    ")+Switch(Settings.shake),()=>{
                Settings.shake=!Settings.shake;
                Apply(3);
            });
            Row(T("Гэрэл гялбах    ","Flash    ")+Switch(Settings.flash),()=>{
                Settings.flash=!Settings.flash;
                Apply(4);
            });
            Row(T("Бүтэн дэлгэц    ","Fullscreen    ")+Switch(Settings.fullscreen),()=>{
                Settings.fullscreen=!Settings.fullscreen;
                if (!Application.isEditor) Screen.fullScreen=Settings.fullscreen;
                Apply(5);
            });
            Row(T("Удирдлага","Key bindings"),()=>Bindings(0));
            Row(T("Буцах","Back"),Home);
            menu.Back=Home;
            menu.Focus(focus);
        }

        void Bindings(int offset,int focus=0)
        {
            Page(T("УДИРДЛАГА   •   ","CONTROLS   •   ")+(offset==0 ? "P1" : "P2"));
            Art(panel,"Help",892,364,636,250,Alpha(Ink,.91f));
            Text(panel,T("ТОВЧ СОЛИХ","CHANGE KEY"),892,297,612,24,Gold);
            keyHelp=Text(panel,T("Үйлдлээ сонгоод шинэ товч дарна уу.\nАшиглаж буй товчийг сонговол байрыг нь солино.",
                "Select an action and press a key.\nKeys already assigned will swap places."),892,372,612,20,Paper);
            keyHelp.rectTransform.sizeDelta=new Vector2(612,88);
            Text(panel,T("P, R, ESC, ENTER товчийг өөрчлөхгүй","P, R, ESC and ENTER are reserved"),892,448,610,16,Gold);
            for (int i=0;i<GameSettings.Actions;i++)
            {
                int action=offset+i;
                string title=(mn ? ActionsMn : ActionsEn)[i]+"     •     "+(Key)keys[action];
                menu.Row(title,278,216+i*32,()=>{
                    captureAction=action;
                    keyHelp.text=T("Шинэ товч дарна уу. ESC дарж цуцална.","Press a key. ESC cancels.");
                },388,17);
            }
            menu.Row(offset==0 ? T("Хоёрдугаар тоглогч   →","Player two   →") : T("Нэгдүгээр тоглогч   →","Player one   →"),
                278,536,()=>Bindings(offset==0 ? GameSettings.Actions : 0),388,17);
            menu.Row(T("Бүх товчийг сэргээх","Restore all keys"),278,568,()=>{
                Settings.bindings=PlayerInputHandler.DefaultKeys();
                Save(); Bindings(offset,11);
            },388,17);
            menu.Row(T("Буцах","Back"),278,600,()=>SettingsPage(6),388,17);
            menu.Back=()=>SettingsPage(6);
            menu.Focus(focus);
        }

        void CaptureKey(Keyboard keyboard)
        {
            if (keyboard==null) return;
            foreach (var key in keyboard.allKeys)
            {
                if (!key.wasPressedThisFrame) continue;
                if (key.keyCode!=Key.Escape)
                {
                    if (!Settings.Rebind(captureAction,(int)key.keyCode,PlayerInputHandler.Allowed))
                    {
                        keyHelp.text=T("Өөр товч сонгоно уу.","Choose a different key.");
                        return;
                    }
                    Save();
                }
                int action=captureAction;
                captureAction=-1;
                Bindings(action/GameSettings.Actions*GameSettings.Actions,action%GameSettings.Actions);
                return;
            }
        }
    }
}

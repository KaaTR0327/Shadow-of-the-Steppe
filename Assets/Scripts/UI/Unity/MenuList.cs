using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using static Steppe.CanvasKit;

namespace Steppe
{
    public sealed class MenuList
    {
        readonly List<TMP_Text> labels=new List<TMP_Text>();
        readonly List<Action> actions=new List<Action>();
        readonly RectTransform parent;
        readonly AudioManager audio;
        readonly RawImage mark, highlight;
        Vector2 mouse;
        public int Index { get; private set; }
        public Action<int> Changed;
        public Action Back;
        public MenuList(RectTransform root,AudioManager sound)
        {
            parent=root;
            audio=sound;
            highlight=Art(root,"Focus",0,0,370,45,Alpha(Gold,.12f));
            mark=Art(root,"Diamond",0,0,10,10,Gold);
            mark.rectTransform.localRotation=Quaternion.Euler(0,0,45);
            if(Mouse.current!=null) mouse=Mouse.current.position.ReadValue();
        }
        public void Row(string value,float x,float y,Action choose,float width=388,int size=22)
        {
            var t=Text(parent,value,x,y,width,size,Paper,TextAlignmentOptions.Left);
            t.enableAutoSizing=true;
            t.fontSizeMin=14;
            t.fontSizeMax=size;
            labels.Add(t);
            actions.Add(choose);
        }
        public void Focus(int index)
        {
            Index=(index+labels.Count)%labels.Count;
            var r=labels[Index].rectTransform;
            var p=r.anchoredPosition;
            At(mark.rectTransform,p.x-r.sizeDelta.x/2-20,-p.y);
            At(highlight.rectTransform,p.x-9,-p.y);
            highlight.rectTransform.sizeDelta=new Vector2(r.sizeDelta.x+48,r.sizeDelta.y+4);
            for(int i=0;i<labels.Count;i++) labels[i].color=i==Index ? Gold : Paper;
            Changed?.Invoke(Index);
        }

        public void Tick()
        {
            var k=Keyboard.current;
            var m=Mouse.current;
            int next=Index;
            bool clicked=false;
            if (m!=null)
            {
                Vector2 point=m.position.ReadValue();
                if (point!=mouse || m.leftButton.wasPressedThisFrame)
                    for(int i=0;i<labels.Count;i++)
                        if (RectTransformUtility.RectangleContainsScreenPoint(labels[i].rectTransform,point,null))
                        {
                            next=i;
                            clicked=m.leftButton.wasPressedThisFrame;
                            break;
                        }
                mouse=point;
            }
            if(k!=null)
            {
                if (k.escapeKey.wasPressedThisFrame) { Back?.Invoke(); return; }
                if(k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame) next--;
                if(k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame) next++;
                clicked |= k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame;
            }
            if(next!=Index) { Focus(next); audio.Play(Cue.Navigate); }
            mark.rectTransform.localScale=Vector3.one*(1+.13f*Mathf.Sin(Time.time*5));
            if (clicked) { audio.Play(Cue.Navigate); actions[Index](); }
        }
    }
}

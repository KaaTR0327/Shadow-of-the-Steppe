using UnityEngine;
using TMPro;
using static Steppe.CanvasKit;

namespace Steppe
{
    public sealed partial class GameManager
    {
        // Keep dialogue away from the silhouette and let TMP wrap both languages.
        void Paragraph(string value,int y,int height=178)
        {
            var label=Text(panel,value,258,y,408,21,Paper,TextAlignmentOptions.Left);
            label.rectTransform.sizeDelta=new Vector2(408,height);
            label.textWrappingMode=TextWrappingModes.Normal;
            label.enableAutoSizing=true;
            label.fontSizeMin=16;
            label.fontSizeMax=21;
        }

        void StoryPage()
        {
            if (run.ShowEnding && player.chapters==StoryManager.Count)
            {
                run.ShowEnding=false;
                Ending(0);
                return;
            }
            Page(T("ТҮҮХЭН ГОРИМ","STORY MODE"));
            Text(panel,player.chapters+" / "+StoryManager.Count,257,213,400,17,Gold);
            var place=Text(panel,"",895,622,720,26,Gold);
            var detail=Text(panel,"",895,666,720,17,Paper);
            for (int i=0;i<StoryManager.Count;i++)
            {
                int index=i;
                Row((i+1)+"    "+StoryManager.Chapters[i].Line(mn,0),()=>{
                    if (StoryManager.Prepare(player,run,index)) Dialogue(0);
                });
            }
            if (player.chapters==StoryManager.Count)
                Row(T("Төгсгөл","Epilogue"),()=>Ending(0));
            Row(T("Буцах","Back"),ExitMatch);
            menu.Changed=i=>{
                if (i>=StoryManager.Count)
                {
                    Preview(0,true);
                    place.text=detail.text="";
                    return;
                }
                var ch=StoryManager.Chapters[i];
                arena.Select(ch.Arena);
                Preview(ch.Rival);
                place.text=(mn ? AreasMn : Areas)[ch.Arena];
                detail.text=!StoryManager.Open(player,i) ? T("Өмнөх бүлгийг давна уу","Clear the previous chapter") :
                    (i<player.chapters ? T("ДАВСАН     •     ","CLEARED     •     ") : "")+
                    (mn ? fighters[ch.Rival].mongolian : fighters[ch.Rival].id);
            };
            menu.Focus(run.Mode==Mode.Story ? run.Chapter : Mathf.Min(player.chapters,StoryManager.Count-1));
        }

        void Dialogue(int step)
        {
            var chapter=StoryManager.Chapters[run.Chapter];
            Page(chapter.Line(mn,0));
            int speaker=step==2 ? 0 : chapter.Rival;
            Preview(speaker,speaker==0);
            Text(panel,step==0 ? (mn ? AreasMn : Areas)[chapter.Arena] :
                mn ? fighters[speaker].mongolian : fighters[speaker].id,258,238,408,24,Gold,TextAlignmentOptions.Left);
            Paragraph(chapter.Line(mn,step+1),364);
            rowY=496;
            if (step<2) Row(T("Цааш","Next"),()=>Dialogue(step+1));
            Row(step<2 ? T("Алгасаад тулалдах","Skip to fight") : T("Тулалдах","Fight"),()=>Load("Battle"));
            menu.Back=StoryPage;
            menu.Focus(0);
        }

        void Ending(int page)
        {
            Page(T("МӨНХ ХӨХ ТЭНГЭР","ETERNAL BLUE SKY"));
            arena.Select(page==0 ? 4 : 0);
            Preview(page==0 ? 6 : 0,page!=0);
            Paragraph(page==0 ? StoryManager.Chapters[StoryManager.Count-1].Line(mn,4) :
                T("Талд үүр цайв. Зургаан дайчин худгийн уснаас ээлжлэн уухад хувин бүрийн ёроолд тэнгэр бүтнээрээ багтаж байлаа. Төмөр босож мордов. Энэ удаа сүүдэр нь хамт байв.",
                  "Dawn came to the steppe. Each of the six drew water from the well. In every bucket lay the whole sky. Temur mounted his horse. This time his shadow rode with him."),330,220);
            rowY=500;
            if (page==0) Row(T("Цааш","Next"),()=>Ending(1));
            else Row(T("Төгсгөл","The End"),ExitMatch);
            Row(T("Бүлгүүд","Chapters"),StoryPage);
            menu.Back=StoryPage;
            menu.Focus(0);
        }
    }
}

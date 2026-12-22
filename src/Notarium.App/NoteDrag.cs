using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 Canvas? dragPreview;
 void ClearDragPreview(){if(dragPreview!=null){Staff.Children.Remove(dragPreview);dragPreview=null;}}
 bool DragTarget(int index,Point p,Point origin,out Note next,out double x,out double y,out int insertion){
 var n=score.Notes[index];next=n;x=p.X;y=p.Y;insertion=index;
 if(!engravingEvents.TryGetValue(index,out var source)||!hitIndex.TryGetValue(index,out var anchor))return false;
 var laneEvents=engravingEvents.Values.Where(e=>e.Staff==n.StaffIndex&&e.Voice==n.Voice).OrderBy(e=>e.Measure).ThenBy(e=>e.Start).ThenBy(e=>e.Index).ToArray();
 int sourcePos=Array.FindIndex(laneEvents,e=>e.Index==index);
 bool incoming=sourcePos>0&&(score.Notes[laneEvents[sourcePos-1].Index].Tie||score.Notes[laneEvents[sourcePos-1].Index].Slur);
 bool horizontal=Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)||Math.Abs(p.Y-origin.Y)<4;
 double px=anchor.X+p.X-origin.X,py=anchor.Y+p.Y-origin.Y;
 var candidates=measureHits.Where(m=>m.Staff==n.StaffIndex&&px>=m.Left&&px<=m.Right&&py>=m.Top-40&&py<=m.Top+80).ToArray();
 if(candidates.Length==0)return false;
 var m=candidates.OrderBy(v=>Math.Abs(py-v.Top-20)).First();
 if(m.Index!=source.Measure&&(n.TupletActual!=1||n.TupletGroup!=null||n.Tie||n.Slur||incoming))return false;
 if(m.Index!=source.Measure&&laneEvents.Where(e=>e.Measure==m.Index).Sum(e=>e.Duration)+n.Ticks>score.CapacityAt(m.Index)+MeasureLayout.Epsilon)return false;
 var ids=laneEvents.Where(e=>e.Measure==m.Index&&e.Index!=index).Select(e=>e.Index).ToArray();
 x=Math.Clamp(px,m.Left+16,m.Right-16);
 if(m.Index==source.Measure){
 var lane=laneEvents.Where(e=>e.Measure==m.Index).Select(e=>e.Index).ToArray();int j=Array.IndexOf(lane,index);
 if(j>0)x=Math.Max(x,hitIndex[lane[j-1]].X+18);
 if(j+1<lane.Length)x=Math.Min(x,hitIndex[lane[j+1]].X-18);
 if(x<m.Left+16||x>m.Right-16)return false;
 }else{
 insertion=ids.Length==0?score.Notes.Count:ids[^1]+1;
 foreach(int i in ids)if(x<hitIndex[i].X){insertion=i;break;}
 }
 int step=n.Rest||horizontal?n.Step:Math.Clamp((int)Math.Round((m.Top+40-py)/5),-8,16);
 int str=n.TabString;string kind=StaffKind(n.StaffIndex);
 if(!horizontal&&InstrumentRules.IsTab(kind))str=Math.Clamp((int)Math.Round((py-m.Top)/10)+1,1,InstrumentRules.Tuning(kind).Length);
 y=n.Rest?m.Top+20:InstrumentRules.IsTab(kind)?m.Top+(str-1)*10:kind=="Drums"?m.Top+40-InstrumentRules.DrumStep(n.DrumPitch)*5:m.Top+40-step*5;
 next=n with{Measure=m.Index,Step=step,TabString=str,Horizontal=NormalizeX(x,m.Left,m.Right)};return true;
 }
 void UpdateDragPreview(Point p){
 if(dragIndex<0||dragIndex>=score.Notes.Count)return;
 bool valid=DragTarget(dragIndex,p,dragStart,out var n,out double x,out double y,out _);
 ClearDragPreview();var brush=valid?SelectionInk:Brushes.IndianRed;
 var canvas=new Canvas{Width=Staff.Width,Height=Staff.Height,IsHitTestVisible=false,Opacity=.8};dragPreview=canvas;
 if(!valid){x=p.X;y=p.Y;}
 void Head(int offset){var spec=HeadAt(n,offset);canvas.Children.Add(new ScoreDrawingHost(HeadDrawing(spec,n.Duration,x+ChordHeadShift(n,offset,EffectiveHeadStemUp(n,dragIndex)),y-offset*5,12,8,brush,ScorePaper,NoteheadName(n,offset,spec))));}
 if(n.Rest||InstrumentRules.IsTab(StaffKind(n.StaffIndex))){var label=new TextBlock{Text=n.Rest?(n.Duration switch{1=>"𝄻",2=>"𝄼",4=>"𝄽",8=>"𝄾",16=>"𝄿",32=>"𝅀",_=>"𝅁"}):n.Fret.ToString(),Foreground=brush,FontSize=24};Canvas.SetLeft(label,x-8);Canvas.SetTop(label,y-18);canvas.Children.Add(label);}
 else{Head(0);foreach(int off in n.Chord??Array.Empty<int>())Head(off);if(n.Duration!=1){bool up=EffectiveHeadStemUp(n,dragIndex);var contact=StemContact(n,x,y,up);double sx=contact.X,end=y-5*(up?Math.Max(0,(n.Chord??Array.Empty<int>()).DefaultIfEmpty(0).Max()):Math.Min(0,(n.Chord??Array.Empty<int>()).DefaultIfEmpty(0).Min()))+(up?-32:32);canvas.Children.Add(new Line{X1=sx,X2=sx,Y1=contact.Y,Y2=end,Stroke=brush,StrokeThickness=1.5});for(int d=n.Duration,j=0;d>=8;d/=2,j++)canvas.Children.Add(new Line{X1=sx,X2=sx+9,Y1=end+(up?j*5:-j*5),Y2=end+(up?j*5+9:-j*5-9),Stroke=brush,StrokeThickness=1.5});}}
 Staff.Children.Add(canvas);Status.Text=valid?"Soltá para confirmar el movimiento · Esc cancela":"Destino no disponible · compás lleno o grupo ligado";
 }
 void CommitNoteDrag(int index,Point p,Point origin){
 ClearDragPreview();if(!DragTarget(index,p,origin,out var next,out _,out _,out int insert))return;
 Remember();VoiceTimeline.Pin(score);if(next.Measure==score.Notes[index].Measure){score.Notes[index]=next;selected=index;}else{score.Notes.RemoveAt(index);if(insert>index)insert--;insert=Math.Clamp(insert,0,score.Notes.Count);score.Notes.Insert(insert,next);selected=insert;}multi.Clear();tupletPick=false;tupletStart=-1;
 }
}

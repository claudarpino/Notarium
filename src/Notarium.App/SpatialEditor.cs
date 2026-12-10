using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 int systemRows=1,dragBar=-1;
 readonly List<(int Index,double X,double Top)> barHits=new();
 readonly List<(int Index,double Left,double Right,double Top,int Staff)> measureHits=new();
 Ellipse? ghost;
 double BarX(int i,double start,double w){if(i%3==2)return 778;double offset=score.BarOffsets.TryGetValue(i,out var v)&&double.IsFinite(v)?Math.Clamp(v,-w*.25,w*.25):0;return start+(i%3+1)*w+offset;}
 void DrawBar(int i,double x,double top,double bottom){
 string style=score.BarStyles.TryGetValue(i,out var v)?v:"Simple";
 if(style=="Discontinua"){for(double y=top;y<bottom;y+=8)Line(x,y,x,Math.Min(y+4,bottom));return;}
 if(style=="Simple"){Line(x,top,x,bottom,null,1.2);return;}
 bool left=style=="Fin repetición"||style=="Ambas repeticiones",right=style=="Inicio repetición"||style=="Ambas repeticiones";
 Line(x-3,top,x-3,bottom,null,right?3:1.2);Line(x+3,top,x+3,bottom,null,left||style=="Final"?3:1.2);
 foreach(double dx in new[]{-10.0,10.0})if(dx<0?left:right){foreach(double dy in new[]{15.0,25.0}){var dot=new Ellipse{Width=4,Height=4,Fill=Brushes.Black,IsHitTestVisible=false};Canvas.SetLeft(dot,x+dx-2);Canvas.SetTop(dot,top+dy-2);Staff.Children.Add(dot);}}
 }
 int FindBar(Point p){foreach(var b in barHits)if(Math.Abs(p.X-b.X)<=7&&p.Y>=b.Top-5&&p.Y<=b.Top+45)return b.Index;return -1;}
 void CommitBar(int i,double x){if(i%3==2)return;double start=99+Math.Abs(score.Key)*11,w=(778-start)/3;double standard=start+(i%3+1)*w;var m=measureHits.FirstOrDefault(z=>z.Index==i);var next=measureHits.FirstOrDefault(z=>z.Index==i+1);double min=m.Left+40,max=next.Right-40;if(min>max)return;double target=Math.Clamp(x,min,max);Remember();score.BarOffsets[i]=Math.Clamp(target-standard,-w*.25,w*.25);}
 bool CanAppend(Note n){var ms=Measures();decimal sum=ms[^1].Sum(i=>score.Notes[i].Ticks);return n.Ticks<=score.CapacityAt(sum+n.Ticks>score.CapacityAt(ms.Count-1)+MeasureLayout.Epsilon?ms.Count:ms.Count-1)&&(ms.Count<systemRows*3||sum+n.Ticks<=score.CapacityAt(ms.Count-1)+MeasureLayout.Epsilon);}
 void AddSystem(object s,RoutedEventArgs e){var ms=Measures();if(ms.Count<systemRows*3||ms.Skip((systemRows-1)*3).Take(3).Select((m,j)=>Math.Abs(m.GroupBy(i=>(score.Notes[i].StaffIndex,score.Notes[i].Voice)).Select(g=>g.Sum(i=>score.Notes[i].Ticks)).DefaultIfEmpty(0).Max()-score.CapacityAt((systemRows-1)*3+j))).Any(v=>v>MeasureLayout.Epsilon)){MessageBox.Show("Completá los tres compases del último pentagrama antes de agregar otro.","Notarium");return;}Remember();score.ConfirmedSystems=systemRows+1;Draw();}
 bool Locate(Point p,out int measure,out int step){measure=-1;step=0;foreach(var m in measureHits){if(p.X<m.Left+10||p.X>m.Right-10||p.Y<m.Top-40||p.Y>m.Top+80)continue;measure=m.Index;activeStaff=m.Staff;step=(int)Math.Round((m.Top+40-p.Y)/5);return step>=-8&&step<=16;}return false;}
 void StaffMove(object s,MouseEventArgs e){var p=e.GetPosition(Staff);if(ghost!=null){Staff.Children.Remove(ghost);ghost=null;}if(dragBar>=0){Staff.Cursor=Cursors.SizeWE;return;}if(dragIndex>=0){Staff.Cursor=Cursors.SizeAll;return;}if(FindBar(p)>=0){Staff.Cursor=Cursors.SizeWE;return;}Staff.Cursor=Cursors.Arrow;if(tupletPick||SelectMode.IsChecked==true||!Locate(p,out int measure,out int step))return;var m=measureHits.First(v=>v.Index==measure&&v.Staff==activeStaff);ghost=new Ellipse{Width=12,Height=8,Fill=Brushes.DodgerBlue,Opacity=.45,IsHitTestVisible=false};Canvas.SetLeft(ghost,p.X-6);Canvas.SetTop(ghost,(restMode?m.Top+20:m.Top+40-step*5)-4);Staff.Children.Add(ghost);}
 void StaffLeave(object s,MouseEventArgs e){if(ghost!=null){Staff.Children.Remove(ghost);ghost=null;}Staff.Cursor=Cursors.Arrow;}
 void InsertAtPoint(Point p){if(!Locate(p,out int m,out int step))return;var region=measureHits.First(v=>v.Index==m&&v.Staff==activeStaff);var n=Make(step) with{Measure=m,Horizontal=NormalizeX(p.X,region.Left,region.Right)};if(InstrumentRules.IsTab(StaffKind(activeStaff)))n=n with{TabString=Math.Clamp((int)Math.Round((p.Y-region.Top)/10)+1,1,InstrumentRules.Tuning(StaffKind(activeStaff)).Length)};if(!VoiceTimeline.Fits(score,m,activeVoice,n.Ticks,activeStaff)){Status.Text="No hay espacio rítmico en la voz activa de este compás.";return;}var ids=VoiceTimeline.Build(score).Where(v=>v.Measure==m&&v.Voice==activeVoice&&v.Staff==activeStaff).Select(v=>v.Index).ToArray();int index=ids.Length==0?score.Notes.Count:ids[^1]+1;foreach(int i in ids){if(p.X<hits.First(v=>v.Index==i).X-4){index=i;break;}}Remember();VoiceTimeline.Pin(score);score.Notes.Insert(index,n);StaffSelector.SelectedIndex=activeStaff;selected=index;Draw();}
 bool OpenBarMenu(Point p){int i=FindBar(p);if(i<0)return false;var menu=new ContextMenu();foreach(string style in new[]{"Simple","Doble","Final","Inicio repetición","Fin repetición","Ambas repeticiones","Discontinua"}){var item=new MenuItem{Header=style};item.Click+=(_,_)=>{Remember();score.BarStyles[i]=style;Draw();};menu.Items.Add(item);}menu.Items.Add(new Separator());foreach(int ending in new[]{0,1,2}){var item=new MenuItem{Header=ending==0?"Quitar casilla":$"Casilla {ending}.ª vez"};item.Click+=(_,_)=>{Remember();if(ending==0)score.Endings.Remove(i);else score.Endings[i]=ending;Draw();};menu.Items.Add(item);}foreach(int passes in new[]{2,3,4}){var item=new MenuItem{Header=$"Repetir {passes} veces"};item.Click+=(_,_)=>{Remember();score.RepeatCounts[i]=passes;Draw();};menu.Items.Add(item);}menu.IsOpen=true;return true;}
}

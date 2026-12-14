using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 int linkMode,linkStart=-1;
 void StartTie(object s,RoutedEventArgs e)=>BeginLink(1);
 void StartSlur(object s,RoutedEventArgs e)=>BeginLink(2);
 void BeginLink(int mode){int first=selected;ResetEditState();linkMode=mode;if(first>=0&&first<score.Notes.Count&&!score.Notes[first].Rest){linkStart=selected=first;Draw();}Status.Text=linkStart<0?"Elegí la primera nota.":"Elegí la última nota. Esc cancela.";}
 void PickLink(Point p){
 int i=-1;double distance=22;foreach(var h in hits){double d=(p-new Point(h.X,h.Y)).Length;if(d<distance){distance=d;i=h.Index;}}
 if(i<0||score.Notes[i].Rest)return;if(linkStart<0){linkStart=selected=i;Draw();Status.Text="Elegí la última nota.";return;}
 var n=score.Notes[linkStart];var lane=VoiceTimeline.Build(score).Where(e=>e.Staff==n.StaffIndex&&e.Voice==n.Voice).ToArray();int a=Array.FindIndex(lane,e=>e.Index==linkStart),b=Array.FindIndex(lane,e=>e.Index==i);if(a<0||b<0||a==b)return;if(a>b)(a,b)=(b,a);
 if(linkMode==1&&(b!=a+1||!LegatoRules.CanTie(score,lane[a],lane[b],Pitches(score.Notes[lane[a].Index]),Pitches(score.Notes[lane[b].Index])))){Status.Text="La unión requiere dos notas consecutivas de igual altura, en la misma voz.";return;}
 if(linkMode==2&&lane.Skip(a).Take(b-a+1).Any(e=>score.Notes[e.Index].Rest)){Status.Text="Elegí una frase sin silencios intermedios.";return;}
 Remember();for(int j=a;j<b;j++){int k=lane[j].Index;score.Notes[k]=linkMode==1?score.Notes[k] with{Tie=true}:score.Notes[k] with{Slur=true};}if(linkMode==2){int k=lane[b].Index;score.Notes[k]=score.Notes[k] with{Slur=false};}
 linkMode=0;linkStart=-1;selected=i;Draw();
 }
 void DrawLegatoCurves(){
 var lookup=hits.ToDictionary(h=>h.Index);var timeline=VoiceTimeline.Build(score);var staffSystems=measureHits.GroupBy(m=>m.Staff).ToDictionary(g=>g.Key,g=>g.GroupBy(m=>m.Top).OrderBy(row=>row.Key).Select(row=>row.OrderBy(m=>m.Left).ToArray()).ToArray());var systemIndices=new Dictionary<(int Staff,int Measure),int>();foreach(var staff in staffSystems)for(int row=0;row<staff.Value.Length;row++)foreach(var m in staff.Value[row])systemIndices[(staff.Key,m.Index)]=row;
 void Curve(double x,double y,double xx,double yy,bool tie){
 if(xx<=x)return;
 double sign=tie?1:-1,span=xx-x,rise=LegatoRules.CurveRise(span,tie);
 double start=y+sign*8,end=yy+sign*8;
 var figure=new PathFigure{StartPoint=new Point(x,start)};
 figure.Segments.Add(new BezierSegment(new Point(x+span/3,start+(end-start)/3+sign*rise*4/3),new Point(x+span*2/3,start+(end-start)*2/3+sign*rise*4/3),new Point(xx,end),true));
 var geometry=new PathGeometry();geometry.Figures.Add(figure);
 Staff.Children.Add(new System.Windows.Shapes.Path{Data=geometry,Stroke=ScoreInk,StrokeThickness=1.4,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,IsHitTestVisible=false});
 }
 void Span(VoiceEvent a,VoiceEvent b,bool tie){
 if(!lookup.TryGetValue(a.Index,out var h)||!lookup.TryGetValue(b.Index,out var k))return;
 if(!systemIndices.TryGetValue((a.Staff,a.Measure),out int first)||!systemIndices.TryGetValue((b.Staff,b.Measure),out int last))return;
 var rows=staffSystems[a.Staff];
 if(first==last){Curve(h.X+3,h.Y,k.X-3,k.Y,tie);return;}
 Curve(h.X+3,h.Y,rows[first][^1].Right-4,h.Y,tie);
 for(int row=first+1;row<last;row++){var m=rows[row];Curve(m[0].Left+4,m[0].Top+20,m[^1].Right-4,m[0].Top+20,tie);}
 Curve(rows[last][0].Left+4,k.Y,k.X-3,k.Y,tie);
 }
 foreach(var group in timeline.GroupBy(e=>(e.Staff,e.Voice))){var lane=group.ToArray();for(int j=0;j+1<lane.Length;j++){
 var n=score.Notes[lane[j].Index];if(n.Tie&&LegatoRules.CanTie(score,lane[j],lane[j+1],Pitches(n),Pitches(score.Notes[lane[j+1].Index])))Span(lane[j],lane[j+1],true);
 }
 for(int j=0;j+1<lane.Length;j++){if(!score.Notes[lane[j].Index].Slur||score.Notes[lane[j].Index].Rest)continue;int end=j+1;while(end+1<lane.Length&&score.Notes[lane[end].Index].Slur&&!score.Notes[lane[end].Index].Rest&&!score.Notes[lane[end+1].Index].Rest)end++;if(!score.Notes[lane[end].Index].Rest)Span(lane[j],lane[end],false);j=end-1;}}
 }
}

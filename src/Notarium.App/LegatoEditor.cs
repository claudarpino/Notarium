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
 var lookup=hits.ToDictionary(h=>h.Index);var timeline=VoiceTimeline.Build(score);
 void Curve(double x,double y,double xx,double yy,bool tie){if(xx<=x)return;double sign=tie?1:-1;var figure=new PathFigure{StartPoint=new Point(x,y+sign*8)};figure.Segments.Add(new QuadraticBezierSegment(new Point((x+xx)/2,(tie?Math.Max(y,yy):Math.Min(y,yy))+sign*(tie?22:30)),new Point(xx,yy+sign*8),true));var geometry=new PathGeometry();geometry.Figures.Add(figure);Staff.Children.Add(new System.Windows.Shapes.Path{Data=geometry,Stroke=ScoreInk,StrokeThickness=1.4,IsHitTestVisible=false});}
 void Span(VoiceEvent a,VoiceEvent b,bool tie){
 if(!lookup.TryGetValue(a.Index,out var h)||!lookup.TryGetValue(b.Index,out var k))return;
 if(a.Measure/3==b.Measure/3){Curve(h.X,h.Y,k.X,k.Y,tie);return;}
 Curve(h.X,h.Y,778,h.Y,tie);
 for(int row=a.Measure/3+1;row<b.Measure/3;row++){var m=measureHits.FirstOrDefault(v=>v.Index==row*3&&v.Staff==a.Staff);if(m.Right>m.Left)Curve(m.Left,m.Top+20,778,m.Top+20,tie);}
 var end=measureHits.First(v=>v.Index==b.Measure/3*3&&v.Staff==b.Staff);Curve(end.Left,k.Y,k.X,k.Y,tie);
 }
 foreach(var group in timeline.GroupBy(e=>(e.Staff,e.Voice))){var lane=group.ToArray();for(int j=0;j+1<lane.Length;j++){
 var n=score.Notes[lane[j].Index];if(n.Tie&&LegatoRules.CanTie(score,lane[j],lane[j+1],Pitches(n),Pitches(score.Notes[lane[j+1].Index])))Span(lane[j],lane[j+1],true);
 }
 for(int j=0;j+1<lane.Length;j++){if(!score.Notes[lane[j].Index].Slur||score.Notes[lane[j].Index].Rest)continue;int end=j+1;while(end+1<lane.Length&&score.Notes[lane[end].Index].Slur&&!score.Notes[lane[end].Index].Rest&&!score.Notes[lane[end+1].Index].Rest)end++;if(!score.Notes[lane[end].Index].Rest)Span(lane[j],lane[end],false);j=end-1;}}
 }
}

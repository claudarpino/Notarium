using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 readonly Dictionary<int,List<UIElement>> barVisuals=new();
 readonly List<UIElement> previewBarElements=new();
 UIElement? barPreview;
 readonly Dictionary<int,double> naturalBarPositions=new();
 double barAnchor;
 double ConstrainBar(int i,double x){var row=displayedSystems.First(a=>a.Contains(i));int col=Array.IndexOf(row,i);var left=measureHits.First(z=>z.Index==i);var right=measureHits.First(z=>z.Index==i+1);double natural=naturalBarPositions[i],prior=col==0?left.Left:naturalBarPositions[row[col-1]],next=naturalBarPositions[row[col+1]];double gap=Math.Min(40,Math.Min(natural-prior,next-natural)*.5);double lo=Math.Max(left.Left+gap,natural-(natural-prior)*.45),hi=Math.Min(right.Right-gap,natural+(next-natural)*.45);return Math.Clamp(x,lo,Math.Max(lo,hi));}
 void DrawTrackedBar(int index,double x,double top,double bottom){
 int start=Staff.Children.Count;DrawBar(index,x,top,bottom);
 if(!barVisuals.TryGetValue(index,out var list))barVisuals[index]=list=new();
 for(int i=start;i<Staff.Children.Count;i++)list.Add(Staff.Children[i]);
 }
 void BeginBarDrag(int index,Point p){
 dragBar=index;dragStart=p;barAnchor=barHits.First(v=>v.Index==index).X;
 if(barVisuals.TryGetValue(index,out var list))foreach(var v in list)v.Opacity=.3;
 Staff.CaptureMouse();UpdateBarPreview(p);
 }
 double BarDragX(Point p)=>barAnchor+p.X-dragStart.X;
 void ClearBarPreview(){foreach(var v in previewBarElements)Staff.Children.Remove(v);previewBarElements.Clear();barPreview=null;foreach(var list in barVisuals.Values)foreach(var v in list)v.Opacity=1;}
 void UpdateBarPreview(Point p){
 if(dragBar<0)return;
 foreach(var v in previewBarElements)Staff.Children.Remove(v);previewBarElements.Clear();
 double x=ConstrainBar(dragBar,BarDragX(p));
 foreach(var hit in barHits.Where(h=>h.Index==dragBar)){
 int first=Staff.Children.Count;DrawBar(dragBar,x,hit.Top,hit.Top+40);
 for(int i=first;i<Staff.Children.Count;i++){var el=Staff.Children[i];el.Opacity=.85;if(el is System.Windows.Shapes.Shape shape){if(shape.Stroke!=null)shape.Stroke=SelectionInk;if(shape.Fill!=null)shape.Fill=SelectionInk;}previewBarElements.Add(el);}
 }
 Status.Text="Arrastrá la barra · soltá para confirmar · Esc cancela";
 }
}

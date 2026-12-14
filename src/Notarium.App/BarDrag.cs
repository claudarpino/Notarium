using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 readonly Dictionary<int,List<UIElement>> barVisuals=new();
 readonly List<UIElement> previewBarElements=new();
 UIElement? barPreview;
 double barAnchor;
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
 var row=displayedSystems.First(a=>a.Contains(dragBar));int col=Array.IndexOf(row,dragBar);double start=99+Math.Abs(score.KeyAt(row[0]))*11,w=(778-start)/row.Length;
 var left=measureHits.First(z=>z.Index==dragBar);var right=measureHits.First(z=>z.Index==dragBar+1);
 double x=start+(col+1)*w+ScoreEdits.BarOffset(col,BarDragX(p),start,778,left.Left,right.Right,row.Length);
 foreach(var hit in barHits.Where(h=>h.Index==dragBar)){
 int first=Staff.Children.Count;DrawBar(dragBar,x,hit.Top,hit.Top+40);
 for(int i=first;i<Staff.Children.Count;i++){var el=Staff.Children[i];el.Opacity=.85;if(el is System.Windows.Shapes.Shape shape){if(shape.Stroke!=null)shape.Stroke=SelectionInk;if(shape.Fill!=null)shape.Fill=SelectionInk;}previewBarElements.Add(el);}
 }
 Status.Text="Arrastrá la barra · soltá para confirmar · Esc cancela";
 }
}

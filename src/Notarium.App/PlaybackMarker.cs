using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
namespace Notarium.App;
public partial class MainWindow {
 Line? playbackMarker;
 void UpdatePlaybackMarker(){
 if(playbackMarker!=null)Staff.Children.Remove(playbackMarker);
 if(playing<0||!hitIndex.TryGetValue(playing,out var h))return;
 playbackMarker=new Line{X1=h.X,X2=h.X,Y1=h.Y-35,Y2=h.Y+25,Stroke=Brushes.MediumSeaGreen,StrokeThickness=2,Opacity=.8,IsHitTestVisible=false};
 Staff.Children.Add(playbackMarker);
 }
}

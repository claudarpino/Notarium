using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
namespace Notarium.App;
public partial class MainWindow {
 Line? playbackMarker;
 void UpdatePlaybackMarker(){
 if(playing<0||!hitIndex.TryGetValue(playing,out var h)){if(playbackMarker!=null)Staff.Children.Remove(playbackMarker);return;}
 playbackMarker??=new Line{Stroke=Brushes.MediumSeaGreen,StrokeThickness=2,Opacity=.8,IsHitTestVisible=false};
 playbackMarker.X1=playbackMarker.X2=h.X;playbackMarker.Y1=h.Y-35;playbackMarker.Y2=h.Y+25;
 if(!Staff.Children.Contains(playbackMarker))Staff.Children.Add(playbackMarker);
 }
}

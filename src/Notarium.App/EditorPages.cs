using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 TextBlock? editorPageTitle;
 double SystemOrigin(int row)=>printingVoices?row*SystemHeight:PageLayout.EditorSystemY(row,SystemHeight);
 void PrepareEditorPages(int rows){
 editorPageTitle=null;
 if(printingVoices){StaffScale.ScaleX=StaffScale.ScaleY=1;Staff.Width=800;return;}
 double scale=PageLayout.EditorScale(SystemHeight),height=PageLayout.A4Height/scale,gap=PageLayout.EditorGap/scale,width=PageLayout.A4Width/scale;
 int per=PageLayout.SystemsPerPage(SystemHeight),pages=(rows+per-1)/per;
 StaffScale.ScaleX=StaffScale.ScaleY=scale;
 Staff.Width=800;Staff.Height=pages*height+(pages-1)*gap;
 double left=(800-width)/2,margin=PageLayout.Margin/scale;
 for(int page=0;page<pages;page++){
 double y=page*(height+gap);
 var shadow=new Rectangle{Width=width,Height=height,Fill=Brushes.Black,Opacity=.16,RadiusX=2,RadiusY=2,IsHitTestVisible=false};Canvas.SetLeft(shadow,left+3/scale);Canvas.SetTop(shadow,y+4/scale);Staff.Children.Add(shadow);
 var sheet=new Rectangle{Width=width,Height=height,Fill=ScorePaper,Stroke=(Brush)Resources["BorderBrush"],StrokeThickness=1/scale,IsHitTestVisible=false};Canvas.SetLeft(sheet,left);Canvas.SetTop(sheet,y);Staff.Children.Add(sheet);
 var guide=new Rectangle{Width=width-2*margin,Height=height-2*margin,Stroke=(Brush)Resources["MutedBrush"],StrokeThickness=.6/scale,StrokeDashArray=new DoubleCollection{3,5},Opacity=.2,IsHitTestVisible=false};Canvas.SetLeft(guide,left+margin);Canvas.SetTop(guide,y+margin);Staff.Children.Add(guide);
 if(page==0){var title=new TextBlock{Text=score.Title,FontFamily=new FontFamily("Georgia"),FontSize=26,Foreground=ScoreInk,Width=800,TextAlignment=TextAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis,IsHitTestVisible=false};Canvas.SetLeft(title,0);Canvas.SetTop(title,y+margin);Staff.Children.Add(title);editorPageTitle=title;
 var meta=new TextBlock{Text=MetadataText(),FontSize=15,Foreground=ScoreInk,Width=800,TextAlignment=TextAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis,IsHitTestVisible=false};Canvas.SetLeft(meta,0);Canvas.SetTop(meta,y+margin+38);Staff.Children.Add(meta);}
 var folio=new TextBlock{Text=(page+1).ToString(),FontSize=12/scale,Foreground=(Brush)Resources["MutedBrush"],Width=800,TextAlignment=TextAlignment.Center,IsHitTestVisible=false};Canvas.SetLeft(folio,0);Canvas.SetTop(folio,y+height-margin*.55);Staff.Children.Add(folio);
 }
 }
}

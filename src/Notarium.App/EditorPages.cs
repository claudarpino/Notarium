using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 TextBlock? editorPageTitle;
 double[] rowOrigins=Array.Empty<double>();
 int editorPageCount=1;
 double SystemOrigin(int row)=>rowOrigins[row];
 void PrepareEditorPages(int rows){
 editorPageTitle=null;
 
 double scale=PageLayout.EditorScale(SystemHeight),height=PageLayout.A4Height/scale,gap=PageLayout.EditorGap/scale,width=PageLayout.A4Width/scale;
 rowOrigins=new double[rows];int pageIndex=0;double yUsed=0;
 for(int row=0;row<rows;row++){
 double header=pageIndex==0?PageLayout.Header:15;
 double h=rowGeometry.Length>row?rowGeometry[row].Height:SystemHeight;
 double capacity=height-2*PageLayout.Margin/scale-PageLayout.Footer/scale-header-15;
 if(yUsed>0&&(yUsed+h>capacity||score.PageBreaks.Contains(displayedSystems[row][0]))){pageIndex++;yUsed=0;header=15;}
 rowOrigins[row]=pageIndex*(height+gap)+PageLayout.Margin/scale+header+yUsed;
 yUsed+=h;
 }
 int pages=editorPageCount=pageIndex+1;
 StaffScale.ScaleX=StaffScale.ScaleY=printingVoices?1:scale;
 Staff.Width=800;Staff.Height=pages*height+(pages-1)*gap;
 double left=(800-width)/2,margin=PageLayout.Margin/scale;
 for(int page=0;page<pages;page++){
 double y=page*(height+gap);
 var shadow=new Rectangle{Width=width,Height=height,Fill=Brushes.Black,Opacity=.16,RadiusX=2,RadiusY=2,IsHitTestVisible=false};Canvas.SetLeft(shadow,left+3/scale);Canvas.SetTop(shadow,y+4/scale);if(!printingVoices)Staff.Children.Add(shadow);
 var sheet=new Rectangle{Width=width,Height=height,Fill=ScorePaper,Stroke=(Brush)Resources["BorderBrush"],StrokeThickness=1/scale,IsHitTestVisible=false};Canvas.SetLeft(sheet,left);Canvas.SetTop(sheet,y);if(!printingVoices)Staff.Children.Add(sheet);
 var guide=new Rectangle{Width=width-2*margin,Height=height-2*margin,Stroke=(Brush)Resources["MutedBrush"],StrokeThickness=.6/scale,StrokeDashArray=new DoubleCollection{3,5},Opacity=.2,IsHitTestVisible=false};Canvas.SetLeft(guide,left+margin);Canvas.SetTop(guide,y+margin);if(!printingVoices)Staff.Children.Add(guide);
 if(page==0&&!printingVoices){var title=new TextBlock{Text=score.Title,FontFamily=new FontFamily("Georgia"),FontSize=26,Foreground=ScoreInk,Width=800,TextAlignment=TextAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis,IsHitTestVisible=false};Canvas.SetLeft(title,0);Canvas.SetTop(title,y+margin);Staff.Children.Add(title);editorPageTitle=title;
 var meta=new TextBlock{Text=MetadataText(),FontSize=15,Foreground=ScoreInk,Width=800,TextAlignment=TextAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis,IsHitTestVisible=false};Canvas.SetLeft(meta,0);Canvas.SetTop(meta,y+margin+38);Staff.Children.Add(meta);}
 var folio=new TextBlock{Text=(page+1).ToString(),FontSize=12/scale,Foreground=(Brush)Resources["MutedBrush"],Width=800,TextAlignment=TextAlignment.Center,IsHitTestVisible=false};Canvas.SetLeft(folio,0);Canvas.SetTop(folio,y+height-margin*.55);if(!printingVoices)Staff.Children.Add(folio);
 }
 }
}

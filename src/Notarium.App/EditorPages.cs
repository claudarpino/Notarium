using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 TextBlock? editorPageTitle;
 double[] rowOrigins=Array.Empty<double>();
 int[] rowPageIndices=Array.Empty<int>();
 int editorPageCount=1;
 double SystemOrigin(int row)=>rowOrigins[row];
 void PrepareEditorPages(int rows){
 editorPageTitle=null;
 
 double scale=PageLayout.EditorScale(SystemHeight),height=PageLayout.A4Height/scale,gap=PageLayout.EditorGap/scale,width=PageLayout.A4Width/scale;
 rowOrigins=new double[rows];rowPageIndices=new int[rows];int pageIndex=0;double yUsed=0;
 for(int row=0;row<rows;row++){
 double header=pageIndex==0?PageLayout.Header:15;
 double h=rowGeometry.Length>row?rowGeometry[row].Height:SystemHeight;
 double capacity=height-2*PageLayout.Margin/scale-PageLayout.Footer/scale-header-15;
 if(yUsed>0&&(yUsed+h>capacity||score.PageBreaks.Contains(displayedSystems[row][0]))){pageIndex++;yUsed=0;header=15;}
 rowPageIndices[row]=pageIndex;rowOrigins[row]=pageIndex*(height+gap)+PageLayout.Margin/scale+header+yUsed;
 yUsed+=h;
 }
 int pages=editorPageCount=pageIndex+1;
 StaffScale.ScaleX=StaffScale.ScaleY=printingVoices?1:scale;
 Staff.Width=800;Staff.Height=pages*height+(pages-1)*gap;
 double left=(800-width)/2,margin=PageLayout.Margin/scale;
 for(int page=0;page<pages;page++){
 int firstElement=Staff.Children.Count;double y=page*(height+gap);
 var shadow=new Rectangle{Width=width,Height=height,Fill=Brushes.Black,Opacity=.16,RadiusX=2,RadiusY=2,IsHitTestVisible=false};Canvas.SetLeft(shadow,left+3/scale);Canvas.SetTop(shadow,y+4/scale);if(!printingVoices)Staff.Children.Add(shadow);
 var sheet=new Rectangle{Width=width,Height=height,Fill=ScorePaper,Stroke=(Brush)Resources["BorderBrush"],StrokeThickness=1/scale,IsHitTestVisible=false};Canvas.SetLeft(sheet,left);Canvas.SetTop(sheet,y);if(!printingVoices)Staff.Children.Add(sheet);
 var guide=new Rectangle{Width=width-2*margin,Height=height-2*margin,Stroke=(Brush)Resources["MutedBrush"],StrokeThickness=.6/scale,StrokeDashArray=new DoubleCollection{3,5},Opacity=.2,IsHitTestVisible=false};Canvas.SetLeft(guide,left+margin);Canvas.SetTop(guide,y+margin);if(!printingVoices)Staff.Children.Add(guide);
 if(page==0){
 double edge=left+margin;double usable=width-2*margin;
 TextBlock AddHeader(string value,double x,double yy,double w,double size,TextAlignment align,string font="Segoe UI",bool italic=false){
 var t=new TextBlock{Text=value,FontFamily=new FontFamily(font),FontSize=size,Foreground=printingVoices?Brushes.Black:ScoreInk,Width=w,TextAlignment=align,TextTrimming=TextTrimming.CharacterEllipsis,FontStyle=italic?FontStyles.Italic:FontStyles.Normal,IsHitTestVisible=false};
 Canvas.SetLeft(t,x);Canvas.SetTop(t,y+margin+yy);Staff.Children.Add(t);return t;
 }
 editorPageTitle=AddHeader(score.Title,edge,0,usable,26,TextAlignment.Center,"Georgia");
 if(!string.IsNullOrWhiteSpace(score.Subtitle))AddHeader(score.Subtitle,edge,33,usable,15,TextAlignment.Center);
 if(!string.IsNullOrWhiteSpace(score.Genre))AddHeader(score.Genre,edge,59,usable*.42,14,TextAlignment.Left,"Georgia",true);
 if(!string.IsNullOrWhiteSpace(score.Source))AddHeader(score.Source,edge,78,usable*.42,11,TextAlignment.Left);
 int creditLine=0;foreach(string credit in EditorialMetadata.Credits(score))AddHeader(credit,edge+usable*.44,59+creditLine++*16,usable*.56,13,TextAlignment.Right);
 }
 var folio=new TextBlock{Text=(page+1).ToString(),FontSize=12/scale,Foreground=(Brush)Resources["MutedBrush"],Width=800,TextAlignment=TextAlignment.Center,IsHitTestVisible=false};Canvas.SetLeft(folio,0);Canvas.SetTop(folio,y+height-margin*.55);if(!printingVoices)Staff.Children.Add(folio);TrackVirtualElements(firstElement,page);
 }
 }
}

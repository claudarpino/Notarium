namespace Notarium.Core;
public static class PageLayout {
 public const double A4Width=210*96.0/25.4,A4Height=297*96.0/25.4;
 public const double Margin=15*96.0/25.4;
 public const double EditorGap=24;
 public const double Header=125;
 public const double Footer=16;
 public static int SystemsPerPage(int systemHeight,double sourceWidth=800)=>Math.Max(1,(int)Math.Floor(((A4Height-2*Margin-Footer)/FitWidth(sourceWidth)-Header-35)/systemHeight));
 public static double EditorScale(int systemHeight,double sourceWidth=800)=>Math.Min(FitWidth(sourceWidth),(A4Height-2*Margin-Footer)/(Header+systemHeight+35));
 public static double EditorPageHeight(int systemHeight)=>A4Height/EditorScale(systemHeight);
 public static double EditorSystemY(int row,int systemHeight){int per=SystemsPerPage(systemHeight);double scale=EditorScale(systemHeight);return (row/per)*(A4Height+EditorGap)/scale+Margin/scale+Header+(row%per)*systemHeight;}
 public static double FitWidth(double sourceWidth)=> (A4Width-2*Margin)/sourceWidth;
 public static IReadOnlyList<(int Start,int Height)> Split(int pixels,int systemPixels,int tailPixels,double maxContentPixels){
 if(pixels<=0||systemPixels<=0||tailPixels<0||!double.IsFinite(maxContentPixels)||maxContentPixels<=0)throw new ArgumentOutOfRangeException();
 var result=new List<(int,int)>();int rows=Math.Max(1,(int)(maxContentPixels/systemPixels));int chunk=checked(rows*systemPixels);
 for(int start=0;start<pixels;){int remaining=pixels-start;int height=remaining<=chunk+tailPixels?remaining:chunk;result.Add((start,height));start+=height;}return result;
 }
}

namespace Notarium.Core;
public static class PageLayout {
 public const double A4Width=210*96.0/25.4,A4Height=297*96.0/25.4;
 public const double Margin=15*96.0/25.4;
 public static double FitWidth(double sourceWidth)=> (A4Width-2*Margin)/sourceWidth;
 public static IReadOnlyList<(int Start,int Height)> Split(int pixels,int systemPixels,int tailPixels,double maxContentPixels){
 if(pixels<=0||systemPixels<=0||tailPixels<0||!double.IsFinite(maxContentPixels)||maxContentPixels<=0)throw new ArgumentOutOfRangeException();
 var result=new List<(int,int)>();int rows=Math.Max(1,(int)(maxContentPixels/systemPixels));int chunk=checked(rows*systemPixels);
 for(int start=0;start<pixels;){int remaining=pixels-start;int height=remaining<=chunk+tailPixels?remaining:chunk;result.Add((start,height));start+=height;}return result;
 }
}

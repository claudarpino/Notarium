using System.Windows;
using System.Windows.Media;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 // SMuFL standard codepoints. Bravura is embedded and does not require installation.
 static readonly Dictionary<string,int> SmuflCodepoints=new(){
 ["noteheadDoubleWhole"]=0xe0a0,
 ["noteheadDoubleWholeSquare"]=0xe0a1,
 ["noteheadWhole"]=0xe0a2,
 ["noteheadHalf"]=0xe0a3,
 ["noteheadBlack"]=0xe0a4,
 ["noteheadNull"]=0xe0a5,
 ["noteheadXDoubleWhole"]=0xe0a6,
 ["noteheadXWhole"]=0xe0a7,
 ["noteheadXHalf"]=0xe0a8,
 ["noteheadXBlack"]=0xe0a9,
 ["noteheadXOrnate"]=0xe0aa,
 ["noteheadXOrnateEllipse"]=0xe0ab,
 ["noteheadPlusDoubleWhole"]=0xe0ac,
 ["noteheadPlusWhole"]=0xe0ad,
 ["noteheadPlusHalf"]=0xe0ae,
 ["noteheadPlusBlack"]=0xe0af,
 ["noteheadCircleXDoubleWhole"]=0xe0b0,
 ["noteheadCircleXWhole"]=0xe0b1,
 ["noteheadCircleXHalf"]=0xe0b2,
 ["noteheadCircleX"]=0xe0b3,
 ["noteheadDoubleWholeWithX"]=0xe0b4,
 ["noteheadWholeWithX"]=0xe0b5,
 ["noteheadHalfWithX"]=0xe0b6,
 ["noteheadVoidWithX"]=0xe0b7,
 ["noteheadSquareWhite"]=0xe0b8,
 ["noteheadSquareBlack"]=0xe0b9,
 ["noteheadTriangleUpDoubleWhole"]=0xe0ba,
 ["noteheadTriangleUpWhole"]=0xe0bb,
 ["noteheadTriangleUpHalf"]=0xe0bc,
 ["noteheadTriangleUpWhite"]=0xe0bd,
 ["noteheadTriangleUpBlack"]=0xe0be,
 ["noteheadTriangleLeftWhite"]=0xe0bf,
 ["noteheadTriangleLeftBlack"]=0xe0c0,
 ["noteheadTriangleRightWhite"]=0xe0c1,
 ["noteheadTriangleRightBlack"]=0xe0c2,
 ["noteheadTriangleDownDoubleWhole"]=0xe0c3,
 ["noteheadTriangleDownWhole"]=0xe0c4,
 ["noteheadTriangleDownHalf"]=0xe0c5,
 ["noteheadTriangleDownWhite"]=0xe0c6,
 ["noteheadTriangleDownBlack"]=0xe0c7,
 ["noteheadTriangleUpRightWhite"]=0xe0c8,
 ["noteheadTriangleUpRightBlack"]=0xe0c9,
 ["noteheadMoonWhite"]=0xe0ca,
 ["noteheadMoonBlack"]=0xe0cb,
 ["noteheadTriangleRoundDownWhite"]=0xe0cc,
 ["noteheadTriangleRoundDownBlack"]=0xe0cd,
 ["noteheadParenthesis"]=0xe0ce,
 ["noteheadSlashedBlack1"]=0xe0cf,
 ["noteheadSlashedBlack2"]=0xe0d0,
 ["noteheadSlashedHalf1"]=0xe0d1,
 ["noteheadSlashedHalf2"]=0xe0d2,
 ["noteheadSlashedWhole1"]=0xe0d3,
 ["noteheadSlashedWhole2"]=0xe0d4,
 ["noteheadSlashedDoubleWhole1"]=0xe0d5,
 ["noteheadSlashedDoubleWhole2"]=0xe0d6,
 ["noteheadDiamondDoubleWhole"]=0xe0d7,
 ["noteheadDiamondWhole"]=0xe0d8,
 ["noteheadDiamondHalf"]=0xe0d9,
 ["noteheadDiamondHalfWide"]=0xe0da,
 ["noteheadDiamondBlack"]=0xe0db,
 ["noteheadDiamondBlackWide"]=0xe0dc,
 ["noteheadDiamondWhite"]=0xe0dd,
 ["noteheadDiamondWhiteWide"]=0xe0de,
 ["noteheadDiamondDoubleWholeOld"]=0xe0df,
 ["noteheadDiamondWholeOld"]=0xe0e0,
 ["noteheadDiamondHalfOld"]=0xe0e1,
 ["noteheadDiamondBlackOld"]=0xe0e2,
 ["noteheadDiamondHalfFilled"]=0xe0e3,
 ["noteheadCircledBlack"]=0xe0e4,
 ["noteheadCircledHalf"]=0xe0e5,
 ["noteheadCircledWhole"]=0xe0e6,
 ["noteheadCircledDoubleWhole"]=0xe0e7,
 ["noteheadCircledBlackLarge"]=0xe0e8,
 ["noteheadCircledHalfLarge"]=0xe0e9,
 ["noteheadCircledWholeLarge"]=0xe0ea,
 ["noteheadCircledDoubleWholeLarge"]=0xe0eb,
 ["noteheadCircledXLarge"]=0xe0ec,
 ["noteheadLargeArrowUpDoubleWhole"]=0xe0ed,
 ["noteheadLargeArrowUpWhole"]=0xe0ee,
 ["noteheadLargeArrowUpHalf"]=0xe0ef,
 ["noteheadLargeArrowUpBlack"]=0xe0f0,
 ["noteheadLargeArrowDownDoubleWhole"]=0xe0f1,
 ["noteheadLargeArrowDownWhole"]=0xe0f2,
 ["noteheadLargeArrowDownHalf"]=0xe0f3,
 ["noteheadLargeArrowDownBlack"]=0xe0f4,
 ["noteheadParenthesisLeft"]=0xe0f5,
 ["noteheadParenthesisRight"]=0xe0f6,
 ["noteheadCircleSlash"]=0xe0f7,
 ["noteheadHeavyX"]=0xe0f8,
 ["noteheadHeavyXHat"]=0xe0f9,
 ["noteheadWholeFilled"]=0xe0fa,
 ["noteheadHalfFilled"]=0xe0fb,
 ["noteheadDiamondOpen"]=0xe0fc,
 ["noteShapeRoundWhite"]=0xe1b0,
 ["noteShapeRoundBlack"]=0xe1b1,
 ["noteShapeSquareWhite"]=0xe1b2,
 ["noteShapeSquareBlack"]=0xe1b3,
 ["noteShapeTriangleRightWhite"]=0xe1b4,
 ["noteShapeTriangleRightBlack"]=0xe1b5,
 ["noteShapeTriangleLeftWhite"]=0xe1b6,
 ["noteShapeTriangleLeftBlack"]=0xe1b7,
 ["noteShapeDiamondWhite"]=0xe1b8,
 ["noteShapeDiamondBlack"]=0xe1b9,
 ["noteShapeTriangleUpWhite"]=0xe1ba,
 ["noteShapeTriangleUpBlack"]=0xe1bb,
 ["noteShapeMoonWhite"]=0xe1bc,
 ["noteShapeMoonBlack"]=0xe1bd,
 ["noteShapeTriangleRoundWhite"]=0xe1be,
 ["noteShapeTriangleRoundBlack"]=0xe1bf,
 ["noteShapeKeystoneWhite"]=0xe1c0,
 ["noteShapeKeystoneBlack"]=0xe1c1,
 ["noteShapeQuarterMoonWhite"]=0xe1c2,
 ["noteShapeQuarterMoonBlack"]=0xe1c3,
 ["noteShapeIsoscelesTriangleWhite"]=0xe1c4,
 ["noteShapeIsoscelesTriangleBlack"]=0xe1c5
 };
 static readonly Lazy<GlyphTypeface?> BravuraFace=new(()=>{
 try{var family=new FontFamily(new Uri("pack://application:,,,/"),"./Fonts/#Bravura");
 return new Typeface(family,FontStyles.Normal,FontWeights.Normal,FontStretches.Normal).TryGetGlyphTypeface(out var face)?face:null;}catch{return null;}
 });
 static readonly Dictionary<string,Geometry?> SmuflOutlines=new();
 static string? HeadGlyph(NoteHeadSpec spec,int duration){
 bool filled=spec.Filled??duration>2;
 string Pick(string black,string half,string whole)=>filled?black:duration==1?whole:half;
 string Pair(string white,string black)=>filled?black:white;
 if(spec.Smufl!=null)return ResolveHeadGlyph(spec,duration);
 return spec.Shape switch{
 "normal"=>Pick("noteheadBlack","noteheadHalf","noteheadWhole"),
 "x"=>Pick("noteheadXBlack","noteheadXHalf","noteheadXWhole"),
 "cross"=>Pick("noteheadPlusBlack","noteheadPlusHalf","noteheadPlusWhole"),
 "diamond"=>Pick("noteheadDiamondBlack","noteheadDiamondHalf","noteheadDiamondWhole"),
 "square"=>Pair("noteheadSquareWhite","noteheadSquareBlack"),
 "triangle"=>Pick("noteheadTriangleUpBlack","noteheadTriangleUpHalf","noteheadTriangleUpWhole"),
 "inverted triangle"=>Pick("noteheadTriangleDownBlack","noteheadTriangleDownHalf","noteheadTriangleDownWhole"),
 "left triangle"=>Pair("noteheadTriangleLeftWhite","noteheadTriangleLeftBlack"),
 "arrow up"=>Pick("noteheadLargeArrowUpBlack","noteheadLargeArrowUpHalf","noteheadLargeArrowUpWhole"),
 "arrow down"=>Pick("noteheadLargeArrowDownBlack","noteheadLargeArrowDownHalf","noteheadLargeArrowDownWhole"),
 "circle-x"=>Pick("noteheadCircleX","noteheadCircleXHalf","noteheadCircleXWhole"),
 "circled"=>Pick("noteheadCircledBlack","noteheadCircledHalf","noteheadCircledWhole"),
 "slashed"=>Pick("noteheadSlashedBlack1","noteheadSlashedHalf1","noteheadSlashedWhole1"),
 "back slashed"=>Pick("noteheadSlashedBlack2","noteheadSlashedHalf2","noteheadSlashedWhole2"),
 "do"=>Pair("noteShapeTriangleUpWhite","noteShapeTriangleUpBlack"),
 "re"=>Pair("noteShapeMoonWhite","noteShapeMoonBlack"),
 "mi"=>Pair("noteShapeDiamondWhite","noteShapeDiamondBlack"),
 "fa"=>Pair("noteShapeTriangleRightWhite","noteShapeTriangleRightBlack"),
 "fa up"=>Pair("noteShapeTriangleLeftWhite","noteShapeTriangleLeftBlack"),
 "so"=>Pair("noteShapeRoundWhite","noteShapeRoundBlack"),
 "la"=>Pair("noteShapeSquareWhite","noteShapeSquareBlack"),
 "ti"=>Pair("noteShapeTriangleRoundWhite","noteShapeTriangleRoundBlack"),
 _=>null};
 }
 static Geometry? SmuflOutline(NoteHeadSpec spec,int duration){
 string? name=HeadGlyph(spec,duration);if(name==null||!SmuflCodepoints.TryGetValue(name,out int cp))return null;
 if(!SmuflOutlines.TryGetValue(name,out var outline)){
 outline=null;var face=BravuraFace.Value;
 if(face!=null&&face.CharacterToGlyphMap.TryGetValue(cp,out ushort id)){
 var g=face.GetGlyphOutline(id,40,40);
 if(!g.Bounds.IsEmpty&&g.Bounds.Width>0&&g.Bounds.Height>0){
 var b=g.Bounds;var centered=new GeometryGroup{Transform=new TranslateTransform(-b.X-b.Width/2,-b.Y-b.Height/2)};centered.Children.Add(g);centered.Freeze();outline=centered;
 }}
 SmuflOutlines[name]=outline;
 }
 return outline;
 }
 static bool TryDrawSmuflHead(DrawingContext dc,NoteHeadSpec spec,int duration,Brush ink){var outline=SmuflOutline(spec,duration);if(outline==null)return false;dc.DrawGeometry(ink,null,outline);return true;}
 readonly Dictionary<(NoteHeadSpec Spec,int Duration,bool Up,double W,double H),Point> stemAnchorCache=new();
 Point HeadStemAnchor(Note n,int offset,bool up){
 var spec=HeadAt(n,offset);double w=n.Grace?8:12,h=n.Grace?5:8;
 if(spec.Shape=="normal"&&spec.Smufl==null&&spec.Text==null)return new Point(up?5:-5,0);
 if(spec.Text!=null||spec.Shape.StartsWith("name-")||spec.Shape=="none")return new Point(up?5:-5,0);
 var key=(spec,n.Duration,up,w,h);if(stemAnchorCache.TryGetValue(key,out var hit))return hit;
 var outline=SmuflOutline(spec,n.Duration);var result=new Point(up?5:-5,0);
 if(outline!=null){var b=outline.Bounds;double sign=up?1:-1;
 // Search just inside the outer contour, starting on the side from which the stem approaches.
 for(double inset=.35;inset<=Math.Min(3,b.Width/2);inset+=.25){double xx=up?b.Right-inset:b.Left+inset;bool found=false;
 for(double yy=up?b.Top:b.Bottom;up?yy<=b.Bottom:yy>=b.Top;yy+=sign*.15){if(!outline.FillContains(new Point(xx,yy)))continue;result=new Point(xx*w/12,yy*h/8);found=true;break;}if(found)break;}
 }
 if(stemAnchorCache.Count>1024)stemAnchorCache.Clear();stemAnchorCache[key]=result;return result;
 }
 double ChordHeadShift(Note n,int offset,bool up){if(n.Duration==1||n.Chord==null||n.Chord.Length==0)return 0;int outer=up?Math.Min(0,n.Chord.Min()):Math.Max(0,n.Chord.Max());if(offset==outer)return 0;return HeadStemAnchor(n,outer,up).X-HeadStemAnchor(n,offset,up).X;}
 bool EffectiveHeadStemUp(Note n,int index){if(beamMembers.Contains(index)){var group=beamGroups.FirstOrDefault(g=>g.Contains(index));if(group!=null){var explicitStem=group.Select(i=>score.Notes[i].StemDirection).FirstOrDefault(v=>v!=0);return explicitStem!=0?explicitStem==1:score.Notes[group[0]].Voice==1;}}return StemUp(n);}
 (double X,double Y) StemContact(Note n,double x,double y,bool up){var offsets=(n.Chord??Array.Empty<int>()).Append(0).ToArray();int offset=up?offsets.Min():offsets.Max();var anchor=HeadStemAnchor(n,offset,up);return(x+anchor.X,y-offset*5+anchor.Y);}
 
}

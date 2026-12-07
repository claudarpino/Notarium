using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 List<int[]> beamGroups=new();HashSet<int> beamMembers=new();readonly HashSet<int> multi=new();Note[] multiCopy=Array.Empty<Note>();
 void PrepareBeams(List<List<int>> ms){beamGroups=RhythmRules.BeamGroups(score,ms);beamMembers=beamGroups.SelectMany(g=>g).ToHashSet();}
 void ApplyBeaming(object s,RoutedEventArgs e){var str=BeatGroups.Text.Trim();if(str.Length>0){var a=str.Split('+');if(a.Any(v=>!int.TryParse(v,out int n)||n<1||n>32)||a.Sum(v=>int.Parse(v))!=score.Numerator){MessageBox.Show("Los grupos deben sumar el numerador del compás.");return;}}Remember();score.AutoBeam=BeamOption.IsChecked==true;score.BeatGrouping=str;Draw();}
 void DrawBeams(){foreach(var g in beamGroups){var h=g.Select(i=>hits.First(v=>v.Index==i)).ToArray();var ns=g.Select(i=>score.Notes[i]).ToArray();bool up=ns.FirstOrDefault(n=>n.StemDirection!=0)?.StemDirection is int d&&d!=0?d==1:ns.SelectMany(n=>new[]{n.Step}.Concat((n.Chord??Array.Empty<int>()).Select(v=>v+n.Step))).Average()<4;
 double[] xx=h.Select(v=>v.X+(up?5:-5)).ToArray();double[] outer=h.Select((v,j)=>v.Y-5*(up?Math.Max(0,(ns[j].Chord??Array.Empty<int>()).DefaultIfEmpty(0).Max()):Math.Min(0,(ns[j].Chord??Array.Empty<int>()).DefaultIfEmpty(0).Min()))).ToArray();
 double slope=Math.Clamp(outer[^1]-outer[0],-10,10)/Math.Max(1,xx[^1]-xx[0]);double y=up?outer.Select((v,j)=>v-slope*(xx[j]-xx[0])).Min()-34:outer.Select((v,j)=>v-slope*(xx[j]-xx[0])).Max()+34;
 double Y(int j,int level)=>y+slope*(xx[j]-xx[0])+(up?1:-1)*5.5*(level-1);
 for(int j=0;j<h.Length;j++){double anchor=h[j].Y-5*(up?Math.Min(0,(ns[j].Chord??Array.Empty<int>()).DefaultIfEmpty(0).Min()):Math.Max(0,(ns[j].Chord??Array.Empty<int>()).DefaultIfEmpty(0).Max()));Line(xx[j],anchor,xx[j],Y(j,1),multi.Contains(g[j])||selected==g[j]?Brushes.DodgerBlue:Brushes.Black,1.3);}
 for(int level=1;level<=4;level++){for(int j=0;j<h.Length-1;j++)if(RhythmRules.Levels(ns[j])>=level&&RhythmRules.Levels(ns[j+1])>=level)Line(xx[j],Y(j,level),xx[j+1],Y(j+1,level),Brushes.Black,3.5);
 for(int j=0;j<h.Length;j++){if(RhythmRules.Levels(ns[j])<level||(j>0&&RhythmRules.Levels(ns[j-1])>=level)||(j+1<h.Length&&RhythmRules.Levels(ns[j+1])>=level))continue;int dir=j==0?1:-1;double dx=dir*Math.Min(9,Math.Abs(xx[j]-xx[j+dir])/2);Line(xx[j],Y(j,level),xx[j]+dx,Y(j,level)+slope*dx,Brushes.Black,3.5);}}
 }}
 void ToggleMulti(Point p){var nearest=hits.OrderBy(h=>(p-new Point(h.X,h.Y)).Length).FirstOrDefault();if(hits.Count==0||(p-new Point(nearest.X,nearest.Y)).Length>22)return;if(multi.Count==0&&selected>=0)multi.Add(selected);if(!multi.Add(nearest.Index))multi.Remove(nearest.Index);selected=multi.Count>0?multi.Min():-1;Draw();Status.Text=$"{multi.Count} elementos seleccionados";}
 void SelectAllNotes(){multi.Clear();foreach(int i in Enumerable.Range(0,score.Notes.Count))multi.Add(i);selected=multi.Count>0?0:-1;Draw();}
 void SelectAllClick(object s,RoutedEventArgs e)=>SelectAllNotes();
 void CopyMulti(){var indices=multi.Count>0?multi.OrderBy(i=>i).ToArray():selected>=0?new[]{selected}:Array.Empty<int>();multiCopy=indices.Select(i=>score.Notes[i] with{Horizontal=null,TupletGroup=null,TupletActual=1,TupletNormal=1}).ToArray();Status.Text=$"{multiCopy.Length} elementos copiados";}
 void CopyClick(object s,RoutedEventArgs e)=>CopyMulti();
 void PasteClick(object s,RoutedEventArgs e)=>PasteMulti();
 void PasteMulti(){if(multiCopy.Length==0)return;int i=multi.Count>0?multi.Max()+1:selected>=0?selected+1:score.Notes.Count;Remember();score.Notes.InsertRange(i,multiCopy.Select(n=>n with{Chord=n.Chord?.ToArray()}));multi.Clear();selected=i;Draw();}
 void DeleteMulti(){Remember();foreach(int i in multi.OrderByDescending(i=>i))score.Notes.RemoveAt(i);multi.Clear();selected=-1;Draw();}
 void AddXmlBeams(System.Xml.Linq.XElement el,int index){var g=beamGroups.FirstOrDefault(a=>a.Contains(index));if(g==null)return;int j=Array.IndexOf(g,index),levels=RhythmRules.Levels(score.Notes[index]);for(int l=1;l<=levels;l++){bool prev=j>0&&RhythmRules.Levels(score.Notes[g[j-1]])>=l,next=j+1<g.Length&&RhythmRules.Levels(score.Notes[g[j+1]])>=l;el.Add(new System.Xml.Linq.XElement("beam",new System.Xml.Linq.XAttribute("number",l),prev&&next?"continue":next?"begin":prev?"end":j==0?"forward hook":"backward hook"));}}
 void AddXmlRepeats(System.Xml.Linq.XElement measure,int index){score.BarStyles.TryGetValue(index-1,out var prev);score.BarStyles.TryGetValue(index,out var style);if(prev=="Inicio repetición"||prev=="Ambas repeticiones"){var bar=new System.Xml.Linq.XElement("barline",new System.Xml.Linq.XAttribute("location","left"),new System.Xml.Linq.XElement("bar-style","heavy-light"),new System.Xml.Linq.XElement("repeat",new System.Xml.Linq.XAttribute("direction","forward")));var attrs=measure.Element("attributes");if(attrs==null)measure.AddFirst(bar);else attrs.AddAfterSelf(bar);}if(style=="Fin repetición"||style=="Ambas repeticiones")measure.Add(new System.Xml.Linq.XElement("barline",new System.Xml.Linq.XAttribute("location","right"),new System.Xml.Linq.XElement("bar-style","light-heavy"),new System.Xml.Linq.XElement("repeat",new System.Xml.Linq.XAttribute("direction","backward"))));}
 int[] BeamSelection()=>multi.Count>0?multi.OrderBy(i=>i).ToArray():selected>=0?new[]{selected}:Array.Empty<int>();
 void JoinSelection(object s,RoutedEventArgs e){var a=BeamSelection();if(a.Length<2||a[^1]-a[0]+1!=a.Length||a.Any(i=>RhythmRules.Levels(score.Notes[i])==0)||!Measures().Any(m=>a.All(m.Contains))){MessageBox.Show("Seleccioná al menos dos figuras consecutivas con corchetes en un mismo compás.");return;}Remember();for(int j=0;j<a.Length;j++)score.Notes[a[j]]=score.Notes[a[j]] with{BeamMode=j==0?3:1};Draw();}
 void SplitSelection(object s,RoutedEventArgs e){var a=BeamSelection();if(a.Length==0)return;Remember();foreach(int i in a)score.Notes[i]=score.Notes[i] with{BeamMode=2};Draw();}
 void ResetBeamSelection(object s,RoutedEventArgs e){var a=BeamSelection();if(a.Length==0)return;Remember();foreach(int i in a)score.Notes[i]=score.Notes[i] with{BeamMode=0};Draw();}
 void ApplyPickup(object s,RoutedEventArgs e){if(!decimal.TryParse(PickupBox.Text,System.Globalization.NumberStyles.Number,System.Globalization.CultureInfo.CurrentCulture,out decimal q)||q<0||q*64>=score.Capacity||q*64!=decimal.Truncate(q*64)){MessageBox.Show("Ingresá una duración menor al compás, en negras (por ejemplo 0,5).");return;}Remember();score.PickupTicks=q*64;Draw();}
}

using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml.Linq;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 sealed record HeadOption(string Name,NoteHeadSpec Spec);
 static readonly HeadOption[] HeadOptions={
 new("Normal",new()),new("Cruz X",new("x")),new("Cruz +",new("cross")),new("Rombo / armónico",new("diamond")),new("Cuadrada",new("square")),new("Rectangular",new("rectangle")),
 new("Triángulo arriba",new("triangle")),new("Triángulo abajo",new("inverted triangle")),new("Triángulo izquierdo",new("left triangle")),new("Flecha arriba",new("arrow up")),new("Flecha abajo",new("arrow down")),
 new("Círculo con X",new("circle-x")),new("Cabeza en círculo",new("circled")),new("Círculo con punto",new("circle dot")),new("Barra diagonal / jazz",new("slash")),new("Óvalo tachado /",new("slashed")),new("Óvalo tachado \\",new("back slashed")),new("Clúster",new("cluster")),new("Invisible",new("none")),
 new("Do · forma Aikin",new("do")),new("Re · forma Aikin",new("re")),new("Mi · forma Aikin",new("mi")),new("Fa · forma Aikin",new("fa")),new("Fa arriba · Aikin",new("fa up")),new("Sol · forma Aikin",new("so")),new("La · forma Aikin",new("la")),new("Si · forma Aikin",new("ti")),
 new("X gruesa",new("other",Smufl:"noteheadHeavyX")),new("Media luna",new("other",Smufl:"noteheadMoonBlack")),new("Óvalo con X",new("other",Smufl:"noteheadVoidWithX")),
 new("Triángulo derecho",new("other",Smufl:"noteheadTriangleRightBlack")),new("Triángulo diagonal",new("other",Smufl:"noteheadTriangleUpRightBlack")),new("Triángulo redondeado",new("other",Smufl:"noteheadTriangleRoundDownBlack")),
 new("Rombo ancho",new("diamond",Smufl:"noteheadDiamondBlackWide")),new("Rombo antiguo",new("diamond",Smufl:"noteheadDiamondBlackOld")),new("Rombo semilleno",new("diamond",Smufl:"noteheadDiamondHalfFilled")),new("Rombo abierto",new("diamond",Smufl:"noteheadDiamondOpen")),
 new("X ornamentada",new("x",Smufl:"noteheadXOrnate")),new("X ornamentada en óvalo",new("x",Smufl:"noteheadXOrnateEllipse")),new("X gruesa con acento",new("x",Smufl:"noteheadHeavyXHat")),new("X en círculo grande",new("circle-x",Smufl:"noteheadCircledXLarge")),new("Barra en círculo",new("other",Smufl:"noteheadCircleSlash")),new("Óvalo en círculo grande",new("circled",Smufl:"noteheadCircledBlackLarge")),
 new("Redonda rellena",new("normal",true,"noteheadWholeFilled")),new("Blanca rellena",new("normal",true,"noteheadHalfFilled")),new("Óvalo entre paréntesis",new("normal",Parenthesized:true)),new("Rombo entre paréntesis",new("diamond",Parenthesized:true)),new("Cruz entre paréntesis",new("x",Parenthesized:true)),
 new("Nombre de nota · Do, Re, Mi",new("name-solfege")),new("Nombre de nota · C, D, E",new("name-letter"))
 };
 static readonly string[] HeadCategories={"Todas","Convencionales","Percusión","Rombos y armónicos","Triángulos","Jazz y barras rítmicas","Música contemporánea","Notación educativa","Variantes especiales"};
 HeadOption activeHeadOption=HeadOptions[0];
 bool updatingHeadFilters;
 static string HeadCategory(HeadOption o){
 var s=o.Spec;
 if(s.Parenthesized||s.Shape=="none"||s.Smufl is "noteheadWholeFilled" or "noteheadHalfFilled")return HeadCategories[8];
 if(s.Shape.StartsWith("name-")||s.Shape is "do" or "re" or "mi" or "fa" or "fa up" or "so" or "la" or "ti")return HeadCategories[7];
 if(s.Shape=="diamond")return HeadCategories[3];
 if(s.Shape.Contains("triangle")||s.Smufl?.Contains("Triangle")==true)return HeadCategories[4];
 if(s.Shape is "slash" or "slashed" or "back slashed"||s.Smufl=="noteheadCircleSlash")return HeadCategories[5];
 if(s.Shape is "x" or "cross" or "circle-x"||s.Smufl is "noteheadHeavyX" or "noteheadVoidWithX")return HeadCategories[2];
 if(s.Shape=="normal")return HeadCategories[1];
 return HeadCategories[6];
 }
 static string HeadSearchKey(string value)=>new string(value.Normalize(System.Text.NormalizationForm.FormD).Where(c=>CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.NonSpacingMark).ToArray()).ToLowerInvariant();
 void BuildNoteheads(){
 updatingHeadFilters=true;
 try{NoteheadCategory.ItemsSource=HeadCategories;NoteheadCategory.SelectedIndex=0;}
 finally{updatingHeadFilters=false;}
 RefreshNoteheadChoices();
 }
 void NoteheadFilterChanged(object sender,SelectionChangedEventArgs e){RefreshNoteheadChoices();}
 void NoteheadSearchChanged(object sender,TextChangedEventArgs e){RefreshNoteheadChoices();}
 void RefreshNoteheadChoices(){
 if(updatingHeadFilters||NoteheadChoice==null||NoteheadCategory==null||NoteheadSearch==null||NoteheadActive==null)return;
 updatingHeadFilters=true;
 try{
 string category=NoteheadCategory.SelectedItem as string??HeadCategories[0];
 string search=HeadSearchKey(NoteheadSearch.Text.Trim());
 var options=HeadOptions.Where(o=>(category==HeadCategories[0]||HeadCategory(o)==category)&&HeadSearchKey(o.Name+" "+HeadCategory(o)+" "+o.Spec.Shape+" "+o.Spec.Smufl).Contains(search)).ToArray();
 NoteheadChoice.Items.Clear();
 ComboBoxItem? activeItem=null;
 foreach(var option in options){
 var panel=new StackPanel{Orientation=Orientation.Horizontal};
 var drawing=HeadDrawing(option.Spec,4,0,0,14,10,Brushes.Gray,Brushes.Transparent,option.Spec.Shape=="name-letter"?"C":option.Spec.Shape=="name-solfege"?"Do":null);
 var image=new Image{Source=new DrawingImage(drawing),Width=24,Height=18,Margin=new Thickness(0,0,5,0),Stretch=Stretch.Uniform};panel.Children.Add(image);
 panel.Children.Add(new TextBlock{Text=option.Name,VerticalAlignment=VerticalAlignment.Center});
 var item=new ComboBoxItem{Content=panel,Tag=option,ToolTip=option.Name+" · "+HeadCategory(option)};
 NoteheadChoice.Items.Add(item);if(option==activeHeadOption)activeItem=item;
 }
 NoteheadChoice.SelectedItem=activeItem;
 NoteheadChoice.IsEnabled=options.Length>0;
 NoteheadActive.Text="Activa: "+activeHeadOption.Name+" · "+options.Length+" de "+HeadOptions.Length;
 }finally{updatingHeadFilters=false;}
 }
 NoteHeadSpec CurrentNotehead(){var spec=activeHeadOption.Spec;return spec with{Filled=NoteheadFill?.SelectedIndex switch{1=>true,2=>false,_=>spec.Filled}};}
 void NoteheadChoiceChanged(object s,SelectionChangedEventArgs e){
 if(updatingHeadFilters)return;
 if(ReferenceEquals(s,NoteheadChoice)&&NoteheadChoice?.SelectedItem is ComboBoxItem item&&item.Tag is HeadOption option){activeHeadOption=option;if(NoteheadActive!=null)NoteheadActive.Text="Activa: "+option.Name+" · "+NoteheadChoice.Items.Count+" de "+HeadOptions.Length;}
 if(Staff!=null)ClearGhost();
 }
 Dictionary<int,NoteHeadSpec> AddedChordHead(Note n,int offset){var heads=new Dictionary<int,NoteHeadSpec>(n.ChordHeads??new());heads[offset]=CurrentNotehead();return heads;}
 NoteHeadSpec HeadAt(Note n,int offset)=>offset!=0&&n.ChordHeads!=null&&n.ChordHeads.TryGetValue(offset,out var head)?head:n.Head??new();
 string? NoteheadName(Note n,int offset,NoteHeadSpec spec){if(spec.Text!=null)return spec.Text;if(!spec.Shape.StartsWith("name-"))return null;int degree=((PitchRules.Baseline(score.ClefOf(n))+n.Step+offset)%7+7)%7;return (spec.Shape=="name-letter"?new[]{"C","D","E","F","G","A","B"}:new[]{"Do","Re","Mi","Fa","Sol","La","Si"})[degree];}
 void ApplyNoteheads(object s,RoutedEventArgs e){
 var ids=(multi.Count>0?multi.ToArray():new[]{selected}).Where(i=>i>=0&&i<score.Notes.Count&&!score.Notes[i].Rest&&!InstrumentRules.IsTab(StaffKind(score.Notes[i].StaffIndex))).Distinct().ToArray();
 if(ids.Length==0){Status.Text="Seleccioná una o más notas.";return;}
 var spec=CurrentNotehead();Remember();foreach(int i in ids)score.Notes[i]=score.Notes[i] with{Head=spec,ChordHeads=null};Draw();
 Status.Text=$"Cabeza aplicada a {ids.Length} elementos.";
 }
 void ApplyIndividualNotehead(object s,RoutedEventArgs e){
 if(selected<0||selected>=score.Notes.Count||score.Notes[selected].Rest){Status.Text="Seleccioná un acorde.";return;}
 int index=selected;var n=score.Notes[index];var offsets=(n.Chord??Array.Empty<int>()).Append(0).Distinct().OrderBy(v=>v).ToArray();
 if(offsets.Length<2){ApplyNoteheads(s,e);return;}
 var panel=new StackPanel{Width=260,Margin=new Thickness(16)};panel.Children.Add(new TextBlock{Text="Altura del acorde",Margin=new Thickness(0,0,0,6)});
 var choice=new ComboBox();foreach(int off in offsets){int degree=((PitchRules.Baseline(score.ClefOf(n))+n.Step+off)%7+7)%7;choice.Items.Add(new ComboBoxItem{Content=new[]{"Do","Re","Mi","Fa","Sol","La","Si"}[degree]+(off==0?" · principal":$" · intervalo {off:+0;-0}"),Tag=off});}choice.SelectedIndex=Array.IndexOf(offsets,0);panel.Children.Add(choice);
 var apply=new Button{Content="Aplicar cabeza elegida",Margin=new Thickness(0,8,0,0)};panel.Children.Add(apply);var w=ToolDialog("Cabeza individual",panel);
 apply.Click+=(_,_)=>{if(choice.SelectedItem is not ComboBoxItem item||item.Tag is not int off)return;var spec=CurrentNotehead();Remember();var map=new Dictionary<int,NoteHeadSpec>(n.ChordHeads??new());if(off==0){foreach(int other in offsets.Where(v=>v!=0))if(!map.ContainsKey(other))map[other]=HeadAt(n,other);score.Notes[index]=n with{Head=spec,ChordHeads=map};}else{map[off]=spec;score.Notes[index]=n with{ChordHeads=map};}w.Close();Draw();};w.ShowDialog();
 }
 void DrawStyledHead(Note n,int offset,double x,double y,double w,double h,Brush ink){
 var spec=HeadAt(n,offset);bool fill=spec.Filled??n.Duration>2;
 if(spec.Shape=="normal"&&spec.Text==null&&spec.Smufl==null&&!spec.Parenthesized){DrawHead(x,y,w,h,fill?ink:ScorePaper,ink);return;}
 var drawing=HeadDrawing(spec,n.Duration,x,y,w,h,ink,ScorePaper,NoteheadName(n,offset,spec));
 if(directDrawing)DirectContext().DrawDrawing(drawing);else Staff.Children.Add(new ScoreDrawingHost(drawing));
 }
 static DrawingGroup HeadDrawing(NoteHeadSpec spec,int duration,double x,double y,double w,double h,Brush ink,Brush paper,string? name=null){
 var result=new DrawingGroup();using var dc=result.Open();if(spec.Shape=="none")return result;
 bool filled=spec.Filled??duration>2;Brush fill=filled?ink:paper;var pen=new Pen(ink,1.25);var thin=new Pen(ink,1.05);var thick=new Pen(ink,2.4);
 dc.PushTransform(new TranslateTransform(x,y));dc.PushTransform(new ScaleTransform(w/12,h/8));
 void Oval(Brush f,double rx=6,double ry=4)=>dc.DrawEllipse(f,pen,new Point(0,0),rx,ry);
 void Shape(string path,Brush? f=null,Pen? p=null)=>dc.DrawGeometry(f,p??pen,Geometry.Parse(path));
 void X(Pen p){dc.DrawLine(p,new Point(-5,-4),new Point(5,4));dc.DrawLine(p,new Point(-5,4),new Point(5,-4));}
 void Plus(){dc.DrawLine(pen,new Point(-5,0),new Point(5,0));dc.DrawLine(pen,new Point(0,-5),new Point(0,5));}
 if(name!=null){Oval(fill,Math.Max(6,name.Length*2.5),4.6);var text=new FormattedText(name,CultureInfo.CurrentCulture,FlowDirection.LeftToRight,new Typeface("Segoe UI"),6.5,filled?paper:ink,1);dc.DrawText(text,new Point(-text.Width/2,-text.Height/2));}
 else if(TryDrawSmuflHead(dc,spec,duration,ink)){ }
 else switch(ResolveHeadGlyph(spec,duration)){
 case "noteheadTriangleRightBlack":case "noteheadTriangleRightWhite":Shape("M -5,-5 L 6,0 -5,5 Z",fill);break;
 case "noteheadTriangleUpRightBlack":case "noteheadTriangleUpRightWhite":Shape("M -6,4 L 6,-5 6,4 Z",fill);break;
 case "noteheadTriangleRoundDownBlack":case "noteheadTriangleRoundDownWhite":Shape("M -6,-3 Q 0,-6 6,-3 L 0,5 Z",fill);break;
 case "noteheadDiamondBlackWide":case "noteheadDiamondWhiteWide":case "noteheadDiamondHalfWide":Shape("M -8,0 L 0,-4 8,0 0,4 Z",fill);break;
 case "noteheadDiamondBlackOld":case "noteheadDiamondHalfOld":case "noteheadDiamondWholeOld":Shape("M -5,0 L 0,-6 5,0 0,6 Z",fill);break;
 case "noteheadDiamondHalfFilled":Shape("M -6,0 L 0,-5 6,0 0,5 Z",paper);Shape("M -6,0 L 0,0 0,5 Z",ink);break;
 case "noteheadDiamondOpen":Shape("M -6,0 L 0,-5 6,0 0,5 Z",paper);break;
 case "noteheadXOrnate":case "noteheadXOrnateEllipse":if(spec.Smufl=="noteheadXOrnateEllipse")Oval(paper,7,5);X(thick);foreach(double dx in new[]{-5.0,5.0})foreach(double dy in new[]{-4.0,4.0})dc.DrawEllipse(ink,null,new Point(dx,dy),1.3,1.3);break;
 case "noteheadHeavyXHat":X(thick);Shape("M -5,-7 L 0,-10 5,-7",null,pen);break;
 case "noteheadCircledXLarge":Oval(paper,8,7);X(pen);break;
 case "noteheadCircleSlash":Oval(paper,6,6);dc.DrawLine(thick,new Point(-4,4),new Point(4,-4));break;
 case "noteheadCircledBlackLarge":case "noteheadCircledHalfLarge":case "noteheadCircledWholeLarge":Oval(paper,9,7);Oval(fill,5,3);break;
 case "noteheadWholeFilled":Oval(fill,7,4);break;case "noteheadHalfFilled":Oval(fill);break;
 case "x":X(pen);break;case "noteheadHeavyX":X(thick);break;case "cross":Plus();break;
 case "diamond":case "mi":Shape("M -6,0 L 0,-5 6,0 0,5 Z",fill);break;
 case "square":case "la":Shape("M -4,-4 H 4 V 4 H -4 Z",fill);break;
 case "rectangle":Shape("M -6,-4 H 6 V 4 H -6 Z",fill);break;
 case "triangle":Shape("M -6,4 L 0,-5 6,4 Z",fill);break;
 case "inverted triangle":Shape("M -6,-4 L 6,-4 0,5 Z",fill);break;
 case "left triangle":case "fa":Shape("M -6,-4 L 6,4 -6,4 Z",fill);break;
 case "fa up":Shape("M 6,-4 L -6,4 6,4 Z",fill);break;
 case "arrow up":Shape("M -5,1 L 0,-5 5,1 2,1 2,5 -2,5 -2,1 Z",fill);break;
 case "arrow down":Shape("M -5,-1 L 0,5 5,-1 2,-1 2,-5 -2,-5 -2,-1 Z",fill);break;
 case "circle-x":Oval(paper,5,5);X(thin);break;
 case "circled":dc.DrawEllipse(paper,pen,new Point(),7,6);Oval(fill,4.5,3);break;
 case "circle dot":Oval(paper,5,5);dc.DrawEllipse(ink,null,new Point(),1.6,1.6);break;
 case "slash":Shape("M -6,4 L 3,-5 6,-3 -3,6 Z",fill);break;
 case "slashed":Oval(fill);dc.DrawLine(thick,new Point(-6,6),new Point(6,-6));break;
 case "back slashed":Oval(fill);dc.DrawLine(thick,new Point(-6,-6),new Point(6,6));break;
 case "cluster":Shape("M -5,-6 H 5 V 6 H -5 Z",fill);break;
 case "do":Shape("M -6,3 L 0,-5 6,3 Q 0,6 -6,3 Z",fill);break;
 case "re":case "noteheadMoonWhite":case "noteheadMoonBlack":Shape("M -6,0 Q 0,-8 6,0 Q 0,5 -6,0 Z",fill);break;
 case "so":Oval(fill,4.8,4.8);break;
 case "ti":Shape("M -6,-4 L 6,-4 3,4 -3,4 Z",fill);break;
 case "noteheadVoidWithX":Oval(paper);X(thin);break;
 default:Oval(fill);break;
 }
 if(spec.Parenthesized){Shape("M -8,-6 Q -13,0 -8,6",null,thin);Shape("M 8,-6 Q 13,0 8,6",null,thin);}
 dc.Pop();dc.Pop();return result;
 }
 static string ResolveHeadGlyph(NoteHeadSpec spec,int duration){string? glyph=spec.Smufl;if(glyph==null)return spec.Shape;bool filled=spec.Filled??duration>2;return glyph switch{"noteheadTriangleRightBlack" or "noteheadTriangleRightWhite"=>filled?"noteheadTriangleRightBlack":"noteheadTriangleRightWhite","noteheadTriangleUpRightBlack" or "noteheadTriangleUpRightWhite"=>filled?"noteheadTriangleUpRightBlack":"noteheadTriangleUpRightWhite","noteheadTriangleRoundDownBlack" or "noteheadTriangleRoundDownWhite"=>filled?"noteheadTriangleRoundDownBlack":"noteheadTriangleRoundDownWhite","noteheadDiamondBlackWide" or "noteheadDiamondWhiteWide" or "noteheadDiamondHalfWide"=>filled?"noteheadDiamondBlackWide":"noteheadDiamondWhiteWide","noteheadDiamondBlackOld" or "noteheadDiamondHalfOld" or "noteheadDiamondWholeOld"=>filled?"noteheadDiamondBlackOld":duration==1?"noteheadDiamondWholeOld":"noteheadDiamondHalfOld","noteheadCircledBlackLarge" or "noteheadCircledHalfLarge" or "noteheadCircledWholeLarge"=>filled?"noteheadCircledBlackLarge":duration==1?"noteheadCircledWholeLarge":"noteheadCircledHalfLarge","noteheadMoonBlack" or "noteheadMoonWhite"=>filled?"noteheadMoonBlack":"noteheadMoonWhite",_=>glyph};}
 static NoteHeadSpec? ReadNotehead(XElement el){var h=el.Element("notehead");var t=el.Element("notehead-text");if(h==null&&t==null)return null;bool? filled=(string?)h?.Attribute("filled") switch{"yes"=>true,"no"=>false,_=>null};string? mode=t?.Nodes().OfType<XComment>().Select(v=>v.Value.Trim()).FirstOrDefault(v=>v is "Calderon:auto:name-solfege" or "Calderon:auto:name-letter");return new NoteHeadSpec(mode!=null?mode["Calderon:auto:".Length..]:(string?)h??(t!=null?"name-solfege":"normal"),filled,(string?)h?.Attribute("smufl"),t==null||mode!=null?null:string.Concat(t.Elements().Select(v=>v.Value)),(string?)h?.Attribute("parentheses")=="yes");}
 void WriteNotehead(XElement el,Note n,int offset){if(n.Rest)return;var spec=HeadAt(n,offset);string? name=NoteheadName(n,offset,spec);if(name!=null){if(spec.Filled.HasValue)el.Add(new XElement("notehead",new XAttribute("filled",spec.Filled.Value?"yes":"no"),"normal"));var textHead=new XElement("notehead-text",new XElement("display-text",name));if(spec.Text==null&&spec.Shape is "name-solfege" or "name-letter")textHead.Add(new XComment("Calderon:auto:"+spec.Shape));el.Add(textHead);return;}if(spec==new NoteHeadSpec())return;var h=new XElement("notehead",spec.Shape);if(spec.Filled.HasValue)h.SetAttributeValue("filled",spec.Filled.Value?"yes":"no");if(spec.Parenthesized)h.SetAttributeValue("parentheses","yes");if(!string.IsNullOrEmpty(spec.Smufl))h.SetAttributeValue("smufl",ResolveHeadGlyph(spec,n.Duration));el.Add(h);}
 }

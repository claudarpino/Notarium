using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 Popup? radial; Canvas? wheel; readonly DispatcherTimer leaveTimer=new(){Interval=TimeSpan.FromMilliseconds(550)};
 Note? copied; int radialIndex=-1;
 void InitRadial(){leaveTimer.Tick+=(_,_)=>{leaveTimer.Stop();if(wheel?.IsMouseOver!=true)CloseRadial();};Deactivated+=(_,_)=>CloseRadial();
 DotMode.Checked+=(_,_)=>DoubleDotMode.IsChecked=false;DoubleDotMode.Checked+=(_,_)=>DotMode.IsChecked=false;}
 void CloseRadial(){leaveTimer.Stop();if(radial!=null)radial.IsOpen=false;radial=null;wheel=null;radialIndex=-1;}
 void StaffRightDown(object s,MouseButtonEventArgs e){e.Handled=true;CloseRadial();var p=e.GetPosition(Staff);if(OpenBarMenu(p))return;if(OpenClefMenu(p))return;double best=22;int index=-1;foreach(var h in hits){var n=score.Notes[h.Index];foreach(int offset in new[]{0}.Concat(n.Rest?Array.Empty<int>():n.Chord??Array.Empty<int>())){double dist=(p-new Point(h.X,h.Y-offset*5)).Length;if(dist<best){best=dist;index=h.Index;}}}if(index<0){OpenStaffDeleteMenu(p);return;}selected=index;radialIndex=index;Draw();radial=new Popup{Placement=PlacementMode.MousePoint,AllowsTransparency=true,StaysOpen=true,HorizontalOffset=-198,VerticalOffset=-115,PlacementTarget=Staff};wheel=new Canvas{Width=396,Height=300,Background=Brushes.Transparent};wheel.MouseEnter+=(_,_)=>leaveTimer.Stop();wheel.MouseLeave+=(_,_)=>leaveTimer.Start();radial.Child=wheel;ShowRoot();radial.IsOpen=true;leaveTimer.Start();}
 bool Valid()=>radialIndex>=0&&radialIndex<score.Notes.Count;
 void ChangeRadial(Func<Note,Note> fn){if(!Valid())return;if(!TryReplaceNote(radialIndex,fn(score.Notes[radialIndex])))return;selected=radialIndex;Draw();ShowRoot();}
 
 Button BubbleButton(string symbol,string tip,Action run,double size=25){
 var b=new Button{Content=symbol,Width=size,Height=size,FontSize=15,Padding=new Thickness(0),Margin=new Thickness(0),BorderThickness=new Thickness(0),Background=Brushes.Transparent,Foreground=Brushes.Black,ToolTip=tip,Focusable=false};
 var template=new ControlTemplate(typeof(Button));var border=new FrameworkElementFactory(typeof(Border));border.SetValue(Border.CornerRadiusProperty,new CornerRadius(12));border.SetValue(Border.BackgroundProperty,new TemplateBindingExtension(Control.BackgroundProperty));var content=new FrameworkElementFactory(typeof(ContentPresenter));content.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Center);content.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);border.AppendChild(content);template.VisualTree=border;b.Template=template;
 b.MouseEnter+=(_,_)=>b.Background=new SolidColorBrush(Color.FromArgb(135,255,255,255));b.MouseLeave+=(_,_)=>b.Background=Brushes.Transparent;b.Click+=(_,_)=>run();System.Windows.Automation.AutomationProperties.SetName(b,tip);return b;
 }
 void Bubble(double cx,double cy,double diameter,Color tint,(string Icon,string Tip,Action Run)[] actions){
 if(wheel==null)return;var canvas=new Canvas{Width=diameter,Height=diameter};
 var disc=new Ellipse{Width=diameter,Height=diameter,Fill=new SolidColorBrush(tint),Stroke=new SolidColorBrush(Color.FromArgb(75,70,80,90)),StrokeThickness=.7};
 disc.Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=7,ShadowDepth=1,Opacity=.16};canvas.Children.Add(disc);
 double radius=diameter*.30;for(int i=0;i<actions.Length;i++){var a=actions[i];double angle=2*Math.PI*i/actions.Length-Math.PI/2;var b=BubbleButton(a.Icon,a.Tip,a.Run);Canvas.SetLeft(b,diameter/2+radius*Math.Cos(angle)-12.5);Canvas.SetTop(b,diameter/2+radius*Math.Sin(angle)-12.5);canvas.Children.Add(b);}
 Canvas.SetLeft(canvas,cx-diameter/2);Canvas.SetTop(canvas,cy-diameter/2);wheel.Children.Add(canvas);
 }
 static Color Pastel(byte r,byte g,byte b)=>Color.FromArgb(222,r,g,b);
 void Wheel(string title,(string Icon,string Tip,Action Run)[] actions,bool back){
 if(wheel==null||!Valid())return;wheel.Children.Clear();var tint=title switch{"Figura" or "Puntillos"=>Pastel(255,246,143),"Alteración"=>Pastel(151,233,169),"Altura"=>Pastel(147,195,247),"Copiar"=>Pastel(250,162,174),_=>Pastel(189,166,245)};
 Bubble(198,115,actions.Length>7?146:126,tint,actions);
 var home=BubbleButton("↶","Volver a los globos",ShowRoot,26);Canvas.SetLeft(home,185);Canvas.SetTop(home,102);wheel.Children.Add(home);
 }
 void ShowRoot(){
 if(wheel==null||!Valid())return;wheel.Children.Clear();var n=score.Notes[radialIndex];
 Bubble(125,110,88,Pastel(255,246,143),new (string,string,Action)[]{("♩","Cambiar figura",Figures),("⇄","Nota / silencio",()=>ChangeRadial(v=>v with{Rest=!v.Rest,Chord=null,Accidental=0,Tie=false,Slur=false,StemDirection=0})),("•","Puntillo",()=>ChangeRadial(v=>v with{Dotted=!v.Dotted,DoubleDotted=false})),("••","Doble puntillo",()=>ChangeRadial(v=>v with{Dotted=!v.DoubleDotted,DoubleDotted=!v.DoubleDotted}))});
 var edit=new List<(string,string,Action)>{("×","Eliminar",()=>{selected=radialIndex;multi.Clear();CloseRadial();DeleteSelected(this,new RoutedEventArgs());}),("⧉","Copiar o pegar",ClipboardMenu),("+","Duplicar",()=>InsertRadial(Valid()?score.Notes[radialIndex]:null))};if(!n.Rest)edit.Add(("▶","Escuchar",PreviewRadial));
 Bubble(124,211,88,Pastel(250,162,174),edit.ToArray());
 if(!n.Rest){
 Bubble(265,65,90,Pastel(147,195,247),new (string,string,Action)[]{("↑","Subir nota",()=>ChangeRadial(v=>v with{Step=Math.Clamp(v.Step+1,-8,16)})),("↓","Bajar nota",()=>ChangeRadial(v=>v with{Step=Math.Clamp(v.Step-1,-8,16)})),("♩↑","Plica arriba",()=>ChangeRadial(v=>v with{StemDirection=1})),("♩↓","Plica abajo",()=>ChangeRadial(v=>v with{StemDirection=-1})),("A","Plica automática",()=>ChangeRadial(v=>v with{StemDirection=0}))});
 Bubble(54,158,88,Pastel(151,233,169),new (string,string,Action)[]{("♯","Sostenido",()=>ChangeRadial(v=>v with{Accidental=1})),("♭","Bemol",()=>ChangeRadial(v=>v with{Accidental=-1})),("♮","Becuadro",()=>ChangeRadial(v=>v with{Accidental=2})),("–","Quitar alteración",()=>ChangeRadial(v=>v with{Accidental=0})),("…","Más alteraciones",Accidentals)});
 Bubble(258,208,94,Pastel(189,166,245),new (string,string,Action)[]{("⌒","Ligaduras",Ties),("♬","Acordes",Chords),("ƒ","Dinámicas y articulaciones",Expression)});
 }
 var close=BubbleButton("×","Cerrar globos",CloseRadial,22);Canvas.SetLeft(close,187);Canvas.SetTop(close,104);wheel.Children.Add(close);
 }
 void Figures(){string[] symbols={"𝅝","𝅗𝅥","♩","♪","𝅘𝅥𝅯","𝅘𝅥𝅰","𝅘𝅥𝅱"},rests={"𝄻","𝄼","𝄽","𝄾","𝄿","𝅀","𝅁"};Wheel("Figura",Durations.Select((d,i)=>(score.Notes[radialIndex].Rest?rests[i]:symbols[i],"Duración 1/"+d,(Action)(()=>ChangeRadial(v=>v with{Duration=d})))).ToArray(),true);}
 void Dots()=>Wheel("Puntillos",new (string,string,Action)[]{("–","Sin puntillo",()=>ChangeRadial(v=>v with{Dotted=false,DoubleDotted=false})),("•","Puntillo",()=>ChangeRadial(v=>v with{Dotted=true,DoubleDotted=false})),("••","Doble puntillo",()=>ChangeRadial(v=>v with{Dotted=true,DoubleDotted=true}))},true);
 void Accidentals()=>Wheel("Alteración",new (string,string,Action)[]{("♯","Sostenido",()=>ChangeRadial(v=>v with{Accidental=1})),("♭","Bemol",()=>ChangeRadial(v=>v with{Accidental=-1})),("♮","Becuadro",()=>ChangeRadial(v=>v with{Accidental=2})),("𝄪","Doble sostenido",()=>ChangeRadial(v=>v with{Accidental=3})),("𝄫","Doble bemol",()=>ChangeRadial(v=>v with{Accidental=-2})),("–","Quitar alteración",()=>ChangeRadial(v=>v with{Accidental=0}))},true);
 void HeightMenu()=>Wheel("Altura",new (string,string,Action)[]{("↑","Subir nota",()=>ChangeRadial(v=>v with{Step=Math.Clamp(v.Step+1,-8,16)})),("↓","Bajar nota",()=>ChangeRadial(v=>v with{Step=Math.Clamp(v.Step-1,-8,16)})),("♩↑","Plica arriba",()=>ChangeRadial(v=>v with{StemDirection=1})),("♩↓","Plica abajo",()=>ChangeRadial(v=>v with{StemDirection=-1})),("A","Plica automática",()=>ChangeRadial(v=>v with{StemDirection=0}))},true);
 void Ties()=>Wheel("Ligaduras",new (string,string,Action)[]{("⌒","Alternar unión",()=>ChangeRadial(v=>v with{Tie=!v.Tie})),("⏜","Alternar expresión",()=>ChangeRadial(v=>v with{Slur=!v.Slur})),("×","Quitar ligaduras",()=>ChangeRadial(v=>v with{Tie=false,Slur=false}))},true);
 void Chords()=>Wheel("Acordes",new (string,string,Action)[]{("3","Tríada diatónica",()=>ChangeRadial(v=>v with{Chord=new[]{2,4}})),("7","Séptima diatónica",()=>ChangeRadial(v=>v with{Chord=new[]{2,4,6}})),("+3","Añadir tercera",()=>ChangeRadial(v=>v with{Chord=(v.Chord??Array.Empty<int>()).Append(2).Distinct().Take(8).ToArray()})),("×","Quitar acorde",()=>ChangeRadial(v=>v with{Chord=null}))},true);
 void Expression()=>Wheel("Expresión",new (string,string,Action)[]{("pp","Pianissimo",()=>ChangeRadial(v=>v with{Dynamic="pp"})),("p","Piano",()=>ChangeRadial(v=>v with{Dynamic="p"})),("mf","Mezzo forte",()=>ChangeRadial(v=>v with{Dynamic="mf"})),("f","Forte",()=>ChangeRadial(v=>v with{Dynamic="f"})),("ff","Fortissimo",()=>ChangeRadial(v=>v with{Dynamic="ff"})),("•","Staccato",()=>ChangeRadial(v=>v with{Articulation="Staccato"})),("–","Tenuto",()=>ChangeRadial(v=>v with{Articulation="Tenuto"})),(">","Acento",()=>ChangeRadial(v=>v with{Articulation="Acento"})),("×","Quitar articulación",()=>ChangeRadial(v=>v with{Articulation=""}))},true);
 void ClipboardMenu()=>Wheel("Copiar",new (string,string,Action)[]{("⧉","Copiar elemento",()=>{if(Valid())copied=score.Notes[radialIndex];ShowRoot();}),("+","Duplicar después",()=>InsertRadial(Valid()?score.Notes[radialIndex]:null)),("▣","Pegar después",()=>InsertRadial(copied))},true);
 void InsertRadial(Note? n){if(!Valid()||n==null)return;var e=VoiceTimeline.Build(score).First(v=>v.Index==radialIndex);if(!VoiceTimeline.Fits(score,e.Measure,e.Voice,n.Ticks,e.Staff))return;Remember();VoiceTimeline.Pin(score);score.Notes.Insert(radialIndex+1,n with{Voice=e.Voice,StaffIndex=e.Staff,Measure=e.Measure,Horizontal=null,Chord=n.Chord?.ToArray()});selected=++radialIndex;Draw();ShowRoot();}
 async void PreviewRadial(){if(!Valid())return;try{StopPlayback();var n=score.Notes[radialIndex];var p=Audio();int ch=ChannelFor(n);var lane=AudioLanes().First(v=>v.Channel==ch);p.Program(lane.Program,ch);p.Volume(lane.Volume,ch);var pitches=Pitches(n);foreach(int pitch in pitches)p.On(pitch,Velocity(n),ch);await Task.Delay(350);if(playback==null)foreach(int pitch in pitches)p.Off(pitch,ch);}catch(Exception ex){MessageBox.Show(ex.Message,"Audio");}}
}

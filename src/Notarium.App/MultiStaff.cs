using System.Windows;
using System.Windows.Controls;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 int activeStaff;
 int[] staffOffsets=Array.Empty<int>();
 int adaptiveSystemHeight,adaptiveTop=55;
 int SystemHeight=>adaptiveSystemHeight>0?adaptiveSystemHeight:140*score.StaffCount;
 int StaffOffset(int staff)=>staffOffsets.Length==score.StaffCount?staffOffsets[staff]:staff*140;
 void PrepareVerticalLayout(bool adaptive){
 adaptiveSystemHeight=0;adaptiveTop=55;staffOffsets=Array.Empty<int>();
 if(!adaptive)return;
 var byStaff=score.Notes.ToLookup(n=>n.StaffIndex);
 var extents=Enumerable.Range(0,score.StaffCount).Select(i=>EngravingLayout.StaffExtents(byStaff[i])).ToArray();
 staffOffsets=new int[score.StaffCount];
 adaptiveTop=Math.Max(55,extents[0].Above+8);
 for(int i=1;i<staffOffsets.Length;i++)staffOffsets[i]=staffOffsets[i-1]+EngravingLayout.StaffGap(extents[i-1],extents[i]);
 adaptiveSystemHeight=Math.Max(140*score.StaffCount,adaptiveTop+staffOffsets[^1]+extents[^1].Below+18);
 }
 void SyncStaves(){if(StaffSelector==null)return;activeStaff=Math.Clamp(activeStaff,0,score.StaffCount-1);StaffSelector.ItemsSource=score.Staves.Count==0?new[]{"Pentagrama 1"}:score.Staves.Select(p=>p.Name).ToArray();StaffSelector.SelectedIndex=activeStaff;}
 void StaffChanged(object s,SelectionChangedEventArgs e){if(StaffSelector==null||StaffSelector.SelectedIndex<0)return;activeStaff=StaffSelector.SelectedIndex;if(Clef!=null){Clef.SelectedIndex=score.ClefAt(activeStaff)=="Fa"?1:score.ClefAt(activeStaff)=="Do"?2:0;} }
 int ChannelFor(Note n){if(StaffKind(n.StaffIndex)=="Drums")return 9;if(score.StaffCount==1)return n.Voice-1;int ch=n.StaffIndex;return ch>=9?ch+1:ch;}
 IEnumerable<(int Channel,int Program,int Volume)> AudioLanes(){if(score.StaffCount==1){if(StaffKind(0)=="Drums"){yield return(9,0,100);yield break;}for(int v=0;v<4;v++)yield return(v,score.Staves.Count==1?score.Staves[0].Program:VoiceProgram(v),VoiceVolume(v));}else{for(int i=0;i<score.StaffCount;i++)yield return(StaffKind(i)=="Drums"?9:i>=9?i+1:i,score.Staves[i].Program,100);}}
 void ManageStaves(object s,RoutedEventArgs e){var panel=new StackPanel{Margin=new Thickness(16),Width=360};var list=new ListBox{Height=130};panel.Children.Add(list);var name=new TextBox{Text="Instrumento",Margin=new Thickness(0,6,0,0)};panel.Children.Add(name);var clef=new ComboBox{ItemsSource=new[]{"Sol","Fa","Do"},SelectedIndex=0};panel.Children.Add(clef);var program=new TextBox{Text="0",ToolTip="Programa MIDI 0–127"};panel.Children.Add(program);var items=score.Staves.Count==0?new List<StaffPart>{new("Instrumento 1",score.Clef,score.Instrument)}:score.Staves.ToList();bool grand=score.GrandStaff;void Refresh(){list.ItemsSource=null;list.ItemsSource=items.Select(p=>$"{p.Name} · {p.Clef} · MIDI {p.Program}").ToArray();}Refresh();var w=ToolDialog("Pentagramas e instrumentos",panel);
 void AddButton(string text,Action run){var b=new Button{Content=text,Margin=new Thickness(0,4,0,0)};b.Click+=(_,_)=>run();panel.Children.Add(b);}
 AddButton("Agregar instrumento",()=>{if(items.Count>=15||!int.TryParse(program.Text,out int p)||p<0||p>127)return;items.Add(new(name.Text,(string)clef.SelectedItem,p));grand=false;Refresh();});
 AddButton("Actualizar seleccionado",()=>{int i=list.SelectedIndex;if(i<0||!int.TryParse(program.Text,out int p)||p<0||p>127)return;items[i]=items[i] with{Name=name.Text,Clef=(string)clef.SelectedItem,Program=p};Refresh();});
 AddButton("Piano (Sol + Fa)",()=>{if(items.Count>1||score.Notes.Any(n=>n.StaffIndex>0))return;items=new(){new("Piano MD","Sol",0),new("Piano MI","Fa",0)};grand=true;Refresh();});
 AddButton("Guitarra TAB",()=>{if(items.Count>=15)return;items.Add(new("Guitarra TAB","Sol",24,"GuitarTab"));grand=false;Refresh();});
 AddButton("Bajo TAB",()=>{if(items.Count>=15)return;items.Add(new("Bajo TAB","Fa",33,"BassTab"));grand=false;Refresh();});
 AddButton("Batería",()=>{if(items.Count>=15||items.Any(v=>v.Kind=="Drums"))return;items.Add(new("Batería","Sol",0,"Drums"));grand=false;Refresh();});
 AddButton("Aplicar",()=>{Remember();score.Staves=items;score.GrandStaff=grand;SyncStaves();Draw();w.Close();});w.ShowDialog();}
}

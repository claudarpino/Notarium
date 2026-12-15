using System.Windows;
using System.Windows.Controls;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 int activeStaff;
 (int[] Offsets,int Top,int Height)[] rowGeometry=Array.Empty<(int[],int,int)>();
 int SystemHeight=>rowGeometry.Length>0?rowGeometry.Max(g=>g.Height):140*score.StaffCount;
 int StaffOffset(int row,int staff)=>rowGeometry.Length>row?rowGeometry[row].Offsets[staff]:staff*140;
 int StaffTop(int row)=>rowGeometry.Length>row?rowGeometry[row].Top:55;
 void PrepareVerticalLayout(bool adaptive,List<int[]> systems,List<List<int>> measures){
 rowGeometry=adaptive?systems.Select(row=>EngravingLayout.SystemGeometry(score,row.SelectMany(m=>measures[m]).Select(i=>score.Notes[i]))).ToArray():Array.Empty<(int[],int,int)>();
 }
 void SyncStaves(){if(StaffSelector==null)return;activeStaff=Math.Clamp(activeStaff,0,score.StaffCount-1);StaffSelector.ItemsSource=score.Staves.Count==0?new[]{"Pentagrama 1"}:score.Staves.Select(p=>p.Name).ToArray();StaffSelector.SelectedIndex=activeStaff;}
 void SyncClefSelector(){
 if(Clef==null)return;
 if(Clef.Items.Count!=ClefRules.All.Length){Clef.Items.Clear();foreach(var d in ClefRules.All)Clef.Items.Add(new ComboBoxItem{Content=d.Name,Tag=d.Id});}
 Clef.SelectedItem=Clef.Items.OfType<ComboBoxItem>().FirstOrDefault(v=>(string?)v.Tag==score.ClefAt(activeStaff));
 }
 void DrawClef(string id,double x,double top,double size){
 var d=ClefRules.Get(id);int defaultLine=d.Sign=="F"?4:d.Sign=="C"?3:2;
 double y=top-18+(defaultLine-d.Line)*10+(51-size)*.4;
 Label(d.Glyph,x,y,size,null,"Segoe UI Symbol");
 if(d.Octave!=0)Label(Math.Abs(d.Octave)==1?"8":"15",x+10,d.Octave>0?y-9:y+size-5,10);
 }
 void SyncStaffInstrument(){
 if(Instrument==null)return;
 int program=ScoreEdits.InstrumentAt(score,activeStaff);
 var item=Instrument.Items.OfType<ComboBoxItem>().FirstOrDefault(v=>int.TryParse(v.Tag?.ToString(),out int p)&&p==program);
 if(item==null){item=new ComboBoxItem{Content=$"MIDI {program}",Tag=program.ToString()};Instrument.Items.Add(item);}
 Instrument.SelectedItem=item;
 }
 void ApplyStaffInstrument(object sender,RoutedEventArgs e){
 if(Instrument.SelectedItem is not ComboBoxItem item||!int.TryParse(item.Tag?.ToString(),out int program))return;
 if(ScoreEdits.InstrumentAt(score,activeStaff)==program)return;
 Remember();ScoreEdits.SetInstrument(score,activeStaff,program);Draw();
 Status.Text="Instrumento MIDI actualizado; claves y notas conservadas.";
 }
 void ApplyStaffClef(object sender,RoutedEventArgs e){
 if(Clef.SelectedItem is ComboBoxItem item&&item.Tag is string chosen)ChangeWrittenClef(activeStaff,0,chosen);
 }
 void ChangeWrittenClef(int staff,int from,string chosen,int until=10001){
 if(!ScoreEdits.CanChangeClef(score,staff,from,chosen,until)){MessageBox.Show("La nueva clave dejaría notas fuera del rango.");return;}
 Remember();ScoreEdits.ChangeClef(score,staff,from,chosen,until);activeStaff=staff;StaffSelector.SelectedIndex=staff;SyncClefSelector();Draw();
 Status.Text=until<10001?$"Clave actualizada solo en los compases {from+1} a {until}.":from==0?"Clave actualizada en todo el pentagrama.":$"Clave actualizada desde el compás {from+1}.";
 }
 bool OpenClefMenu(System.Windows.Point p){
 var hit=measureHits.Where(m=>StaffKind(m.Staff)=="Standard"&&p.Y>=m.Top-25&&p.Y<=m.Top+65&&((p.X>=m.Left&&p.X<=m.Left+22)||(p.X>=20&&p.X<m.Left&&displayedSystems.Any(a=>a[0]==m.Index)))).OrderBy(m=>Math.Abs(p.Y-m.Top-20)).FirstOrDefault();
 if(hit.Right<=hit.Left)return false;
 var menu=new ContextMenu();
 var row=displayedSystems.First(a=>a.Contains(hit.Index));
 foreach(int scope in new[]{0,1,2}){
 var group=new MenuItem{Header=scope==0?"Cambiar clave solo de esta línea":scope==1?"Cambiar clave desde este compás":"Cambiar clave de todo el instrumento"};
 foreach(var d in ClefRules.All){var item=new MenuItem{Header=d.Name};item.Click+=(_,_)=>ChangeWrittenClef(hit.Staff,scope==0?row[0]:scope==1?hit.Index:0,d.Id,scope==0?row[^1]+1:10001);group.Items.Add(item);}
 menu.Items.Add(group);
 }
 AddDeleteStaffItem(menu,hit.Staff);AddDeleteSystemItem(menu,hit.Index);menu.IsOpen=true;return true;
 }
 void DeleteSelectedStaff(object sender,RoutedEventArgs e)=>DeleteCompleteStaff(StaffSelector.SelectedIndex);
 void DeleteCompleteStaff(int staff){
 if(score.StaffCount<=1||staff<0||staff>=score.StaffCount){Status.Text="La partitura debe conservar al menos un pentagrama.";return;}
 string name=score.Staves[staff].Name;
 int count=score.Notes.Count(n=>n.StaffIndex==staff);
 if(MessageBox.Show(this,$"¿Eliminar {name} de toda la partitura, incluyendo sus {count} elementos? Podés deshacer esta acción.","Eliminar pentagrama completo",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
 Remember();ResetEditState();ScoreEdits.DeleteStaff(score,staff);activeStaff=Math.Min(staff,score.StaffCount-1);Sync();Draw();
 Status.Text="Pentagrama eliminado. Ctrl+Z para deshacer.";
 }
 void AddDeleteSystemItem(ContextMenu menu,int measure){
 int row=displayedSystems.FindIndex(a=>a.Contains(measure));if(row<0)return;
 var item=new MenuItem{Header="Eliminar renglón musical completo…",IsEnabled=displayedSystems.Count>1&&!(row==0&&score.PickupTicks>0)};
 item.Click+=(_,_)=>DeleteDisplayedSystem(row);menu.Items.Add(item);
 }
 void DeleteDisplayedSystem(int row){
 if(row<0||row>=displayedSystems.Count||displayedSystems.Count<=1||row==0&&score.PickupTicks>0)return;
 var measures=displayedSystems[row].ToArray();var counts=displayedSystems.Select(a=>a.Length).ToArray();
 if(MessageBox.Show(this,$"¿Eliminar el renglón completo (compases {measures[0]+1}–{measures[^1]+1}) de todos los instrumentos? Podés deshacer esta acción.","Eliminar renglón musical",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
 Remember();ResetEditState();ScoreEdits.DeleteSystem(score,measures,counts,row);Sync();Draw();Status.Text="Renglón eliminado. Ctrl+Z para deshacer.";
 }
 void AddDeleteStaffItem(ContextMenu menu,int staff){
 var item=new MenuItem{Header="Eliminar pentagrama instrumental completo…",IsEnabled=score.StaffCount>1};
 item.Click+=(_,_)=>DeleteCompleteStaff(staff);menu.Items.Add(new Separator());menu.Items.Add(item);
 }
 bool OpenStaffDeleteMenu(Point p){
 var hit=measureHits.Where(m=>p.X>=22&&p.X<=m.Right&&p.Y>=m.Top-15&&p.Y<=m.Top+55).OrderBy(m=>Math.Abs(p.Y-m.Top-20)).FirstOrDefault();
 if(hit.Right<=hit.Left)return false;
 var menu=new ContextMenu();AddDeleteStaffItem(menu,hit.Staff);AddDeleteSystemItem(menu,hit.Index);menu.IsOpen=true;return true;
 }
 void StaffChanged(object s,SelectionChangedEventArgs e){if(StaffSelector==null||StaffSelector.SelectedIndex<0)return;activeStaff=StaffSelector.SelectedIndex;if(Clef!=null){SyncClefSelector();}SyncStaffInstrument(); }
 int ChannelFor(Note n){if(StaffKind(n.StaffIndex)=="Drums")return 9;if(score.StaffCount==1)return n.Voice-1;int ch=n.StaffIndex;return ch>=9?ch+1:ch;}
 IEnumerable<(int Channel,int Program,int Volume)> AudioLanes(){if(score.StaffCount==1){if(StaffKind(0)=="Drums"){yield return(9,0,100);yield break;}for(int v=0;v<4;v++)yield return(v,score.Staves.Count==1?score.Staves[0].Program:VoiceProgram(v),VoiceVolume(v));}else{for(int i=0;i<score.StaffCount;i++)yield return(StaffKind(i)=="Drums"?9:i>=9?i+1:i,score.Staves[i].Program,100);}}
 void ManageStaves(object s,RoutedEventArgs e){var panel=new StackPanel{Margin=new Thickness(16),Width=360};var list=new ListBox{Height=130};panel.Children.Add(list);var name=new TextBox{Text="Instrumento",Margin=new Thickness(0,6,0,0)};panel.Children.Add(name);var clef=new ComboBox{ItemsSource=ClefRules.All.Select(d=>d.Id).ToArray(),SelectedIndex=0};panel.Children.Add(clef);var program=new TextBox{Text="0",ToolTip="Programa MIDI 0–127"};panel.Children.Add(program);var items=score.Staves.Count==0?new List<StaffPart>{new("Instrumento 1",score.Clef,score.Instrument)}:score.Staves.ToList();bool grand=score.GrandStaff;void Refresh(){list.ItemsSource=null;list.ItemsSource=items.Select(p=>$"{p.Name} · {p.Clef} · MIDI {p.Program}").ToArray();}Refresh();var w=ToolDialog("Pentagramas e instrumentos",panel);
 void AddButton(string text,Action run){var b=new Button{Content=text,Margin=new Thickness(0,4,0,0)};b.Click+=(_,_)=>run();panel.Children.Add(b);}
 AddButton("Agregar instrumento",()=>{if(items.Count>=15||!int.TryParse(program.Text,out int p)||p<0||p>127)return;items.Add(new(name.Text,(string)clef.SelectedItem,p));grand=false;Refresh();});
 AddButton("Actualizar seleccionado",()=>{int i=list.SelectedIndex;if(i<0||!int.TryParse(program.Text,out int p)||p<0||p>127)return;items[i]=items[i] with{Name=name.Text,Clef=(string)clef.SelectedItem,Program=p};Refresh();});
 AddButton("Piano (Sol + Fa)",()=>{if(items.Count>1||score.Notes.Any(n=>n.StaffIndex>0))return;items=new(){new("Piano MD","Sol",0),new("Piano MI","Fa",0)};grand=true;Refresh();});
 AddButton("Guitarra TAB",()=>{if(items.Count>=15)return;items.Add(new("Guitarra TAB","Sol",24,"GuitarTab"));grand=false;Refresh();});
 AddButton("Bajo TAB",()=>{if(items.Count>=15)return;items.Add(new("Bajo TAB","Fa",33,"BassTab"));grand=false;Refresh();});
 AddButton("Batería",()=>{if(items.Count>=15||items.Any(v=>v.Kind=="Drums"))return;items.Add(new("Batería","Sol",0,"Drums"));grand=false;Refresh();});
 AddButton("Aplicar",()=>{Remember();score.Staves=items;score.GrandStaff=grand;SyncStaves();Draw();w.Close();});w.ShowDialog();}
}

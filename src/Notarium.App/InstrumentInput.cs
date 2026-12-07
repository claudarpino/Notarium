using System.Windows;
using System.Windows.Controls;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 int activeString=1,activeFret,activeDrum=38;
 string StaffKind(int i)=>i>=0&&i<score.Staves.Count?score.Staves[i].Kind:"Standard";
 void SpecialInput(object s,RoutedEventArgs e){string kind=StaffKind(activeStaff);if(!InstrumentRules.IsTab(kind)&&kind!="Drums"){MessageBox.Show("Seleccioná un pentagrama de tablatura o batería.");return;}var panel=new StackPanel{Margin=new Thickness(16),Width=280};var w=ToolDialog("Entrada de instrumento",panel);var strings=new ComboBox{ItemsSource=Enumerable.Range(1,InstrumentRules.Tuning(kind).Length).ToArray(),SelectedIndex=0};var fret=new TextBox{Text=activeFret.ToString()};var drums=new ComboBox{ItemsSource=new[]{"Crash","Ride","Hi-hat abierto","Hi-hat cerrado","Tom agudo","Tom medio","Redoblante","Tom grave","Tom de piso","Bombo","Hi-hat pedal"},SelectedIndex=6};if(kind=="Drums"){panel.Children.Add(drums);}else{panel.Children.Add(new TextBlock{Text="Cuerda"});panel.Children.Add(strings);panel.Children.Add(new TextBlock{Text="Traste (0–24)"});panel.Children.Add(fret);}var b=new Button{Content="Aplicar para insertar con el mouse",Margin=new Thickness(0,10,0,0)};panel.Children.Add(b);b.Click+=(_,_)=>{if(kind=="Drums")activeDrum=InstrumentRules.DrumPitches[Math.Max(0,drums.SelectedIndex)];else{if(!int.TryParse(fret.Text,out int v)||v<0||v>24)return;activeFret=v;activeString=strings.SelectedIndex+1;}Status.Text="Entrada de instrumento configurada.";w.Close();};w.ShowDialog();}
}

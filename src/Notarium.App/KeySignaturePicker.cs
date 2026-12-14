using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 static readonly string[] MajorKeys={"Do♭","Sol♭","Re♭","La♭","Mi♭","Si♭","Fa","Do","Sol","Re","La","Mi","Si","Fa♯","Do♯"};
 static readonly string[] MinorKeys={"La♭","Mi♭","Si♭","Fa","Do","Sol","Re","La","Mi","Si","Fa♯","Do♯","Sol♯","Re♯","La♯"};
 void RefreshKeyCaption(){if(KeyPickerButton==null||KeySignature==null)return;if(int.TryParse(KeySignature.Text,out int k)&&k>=-7&&k<=7)KeyPickerButton.Content=$"{MajorKeys[k+7]} mayor / {MinorKeys[k+7]} menor";}
 void OpenKeyPicker(object sender,RoutedEventArgs e){
 try{ShowKeyPicker();}catch(Exception ex){MessageBox.Show(this,"No se pudo abrir el selector de armaduras.\n"+ex.Message,"Notarium",MessageBoxButton.OK,MessageBoxImage.Warning);}
 }
 void ShowKeyPicker(){
 var panel=new StackPanel{Margin=new Thickness(16),Width=680};
 var w=ToolDialog("Armaduras musicales",panel);
 w.Background=(Brush)Resources["PanelBrush"];w.Foreground=(Brush)Resources["TextBrush"];
 var ink=(Brush)Resources["TextBrush"];var accent=(Brush)Resources["AccentBrush"];
 panel.Children.Add(new TextBlock{Text="Elegí la armadura",FontSize=23,FontFamily=new FontFamily("Georgia"),Foreground=ink,Margin=new Thickness(0,0,0,6)});
 panel.Children.Add(new TextBlock{Text="La armadura mayor y su relativa menor comparten las mismas alteraciones.",Foreground=ink,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,12)});
 var grid=new UniformGrid{Columns=3};panel.Children.Add(grid);
 string clef=(Clef.SelectedItem as ComboBoxItem)?.Tag as string??score.ClefAt(activeStaff);
 if(!ClefRules.IsValid(clef))clef=score.ClefAt(activeStaff);
 var definition=ClefRules.Get(clef);
 int current=int.TryParse(KeySignature.Text,out int k)?k:score.Key;
 foreach(int key in new[]{0,1,-1,2,-2,3,-3,4,-4,5,-5,6,-6,7,-7}){
 var tile=new StackPanel{Margin=new Thickness(4)};
 var staff=new Canvas{Width=190,Height=64};
 for(int i=0;i<5;i++)staff.Children.Add(new Line{X1=4,X2=186,Y1=14+i*9,Y2=14+i*9,Stroke=ink,StrokeThickness=.8});
 void Glyph(string text,double x,double y,double size){var label=new TextBlock{Text=text,FontFamily=new FontFamily("Segoe UI Symbol"),FontSize=size,Foreground=ink};Canvas.SetLeft(label,x);Canvas.SetTop(label,y);staff.Children.Add(label);}
 int defaultLine=definition.Sign=="F"?4:definition.Sign=="C"?3:2;
 Glyph(definition.Glyph,5,(definition.Sign=="G"?-3:0)+(defaultLine-definition.Line)*9,43);
 if(definition.Octave!=0)Glyph(Math.Abs(definition.Octave)==1?"8":"15",18,definition.Octave>0?0:52,10);
 var positions=PitchRules.SignaturePositions(clef,key>0);
 for(int i=0;i<Math.Abs(key);i++)Glyph(key>0?"♯":"♭",43+i*19,50-positions[i]*4.5-17,23);
 tile.Children.Add(staff);tile.Children.Add(new TextBlock{Text=$"{MajorKeys[key+7]} mayor / {MinorKeys[key+7]} menor",Foreground=ink,HorizontalAlignment=HorizontalAlignment.Center,FontSize=12});
 var b=new Button{Content=tile,Background=(Brush)Resources["ButtonBrush"],BorderBrush=key==current?accent:(Brush)Resources["BorderBrush"],BorderThickness=new Thickness(key==current?2:1),Margin=new Thickness(3),Padding=new Thickness(3),Cursor=System.Windows.Input.Cursors.Hand};
 b.Click+=(_,_)=>{KeySignature.Text=key.ToString();RefreshKeyCaption();w.Close();};grid.Children.Add(b);
 }
 panel.Children.Add(new TextBlock{Text="Para confirmar el cambio en la partitura, pulsá Aplicar configuración.",Foreground=ink,Margin=new Thickness(0,12,0,0),TextWrapping=TextWrapping.Wrap});
 w.ShowDialog();
 }
}

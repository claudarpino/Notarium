using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.Win32;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow : Window {
 Score score=new(); int duration=4,selected=-1; bool dark=true,dirty=false,sync=false; string? path;
 readonly Stack<string> undo=new(),redo=new();
 readonly List<(int Index,double X,double Y)> hits=new();
 Point dragStart; int dragIndex=-1;
 static readonly int[] Durations={1,2,4,8,16,32,64};
 public MainWindow(){InitializeComponent();Sync();Draw();}
 string Snapshot()=>JsonSerializer.Serialize(score);
 void Remember(){undo.Push(Snapshot());redo.Clear();dirty=true;}
 void Restore(string state){score=JsonSerializer.Deserialize<Score>(state)!;selected=-1;dirty=true;Sync();Draw();}
 void Sync(){sync=true;ScoreTitle.Text=score.Title;Clef.SelectedIndex=score.Clef=="Fa"?1:score.Clef=="Do"?2:0;Meter.Text=score.Numerator+"/"+score.Denominator;KeySignature.Text=score.Key.ToString();Tempo.Text=score.Tempo.ToString();sync=false;}
 void Line(double x,double y,double x2,double y2,Brush? b=null,double thickness=1){Staff.Children.Add(new Line{X1=x,Y1=y,X2=x2,Y2=y2,Stroke=b??Brushes.Black,StrokeThickness=thickness,IsHitTestVisible=false});}
 void Label(string s,double x,double y,double size=16,Brush? b=null,string font="Segoe UI"){var t=new TextBlock{Text=s,FontSize=size,FontFamily=new FontFamily(font),Foreground=b??Brushes.Black,IsHitTestVisible=false};Canvas.SetLeft(t,x);Canvas.SetTop(t,y);Staff.Children.Add(t);}
 void Rect(double x,double y,double w,double h,Brush b){var rect=new Rectangle{Width=w,Height=h,Fill=b,IsHitTestVisible=false};Canvas.SetLeft(rect,x);Canvas.SetTop(rect,y);Staff.Children.Add(rect);}
 // Measures are sequential; an overlong event starts the next measure and is flagged if it cannot fit.
 List<List<int>> Measures(){var result=new List<List<int>>{new()};int used=0;for(int i=0;i<score.Notes.Count;i++){int ticks=score.Notes[i].Ticks;if(used>0 && used+ticks>score.Capacity){result.Add(new());used=0;}result[^1].Add(i);used+=ticks;if(used>=score.Capacity && i+1<score.Notes.Count){result.Add(new());used=0;}}return result;}
 void Draw(){
 Staff.Children.Clear();hits.Clear();var measures=Measures();int rows=Math.Max(3,(measures.Count+2)/3);Staff.Height=rows*140+35;
 int incomplete=0,overflow=0;
 for(int row=0;row<rows;row++){
 double top=55+row*140,bottom=top+40;
 for(int k=0;k<5;k++)Line(22,top+k*10,778,top+k*10);
 Label(score.Clef=="Fa"?"𝄢":score.Clef=="Do"?"𝄡":"𝄞",23,top-18,51,null,"Segoe UI Symbol");
 int[] sharp={8,5,9,6,3,7,4},flat={4,7,3,6,2,5,1};
 for(int k=0;k<Math.Abs(score.Key);k++){int step=(score.Key>0?sharp:flat)[k];Label(score.Key>0?"♯":"♭",60+k*11,bottom-step*5-13,19);}
 double meterX=65+Math.Abs(score.Key)*11;
 Label(score.Numerator.ToString(),meterX,top-3,20);Label(score.Denominator.ToString(),meterX,top+17,20);
 double start=meterX+34,w=(778-start)/3;
 for(int col=0;col<3;col++){
 int mi=row*3+col;double left=start+col*w;Line(left+w,top,left+w,bottom,null,1.2);
 if(mi>=measures.Count)continue;
 var ids=measures[mi];int sum=ids.Sum(i=>score.Notes[i].Ticks);
 if(sum<score.Capacity && ids.Count>0)incomplete++;if(sum>score.Capacity)overflow++;
 Label((mi+1).ToString(),left+3,top-28,11,Brushes.DimGray);
 if(sum>score.Capacity)Label("Exceso",left+20,top+55,11,Brushes.Firebrick);
 else if(sum<score.Capacity && ids.Count>0)Label("Incompleto",left+20,top+55,11,Brushes.DarkOrange);
 double spacing=(w-26)/Math.Max(1,ids.Count);
 for(int j=0;j<ids.Count;j++){
 int i=ids[j];var n=score.Notes[i];double x=left+13+j*spacing,y=n.Rest?top+20:bottom-n.Step*5;
 Brush ink=i==selected?Brushes.DodgerBlue:Brushes.Black;hits.Add((i,x,y));
 if(n.Rest){if(n.Duration<=2)Rect(x-6,n.Duration==1?top+10:top+15,12,5,ink);else Label(n.Duration==4?"𝄽":n.Duration==8?"𝄾":n.Duration==16?"𝄿":n.Duration==32?"𝅀":"𝅁",x-8,y-22,30,ink,"Segoe UI Symbol");}
 else {
 for(int k=-2;k>=n.Step;k-=2)Line(x-10,bottom-k*5,x+10,bottom-k*5,ink);
 for(int k=10;k<=n.Step;k+=2)Line(x-10,bottom-k*5,x+10,bottom-k*5,ink);
 if(n.Accidental!=0)Label(n.Accidental==1?"♯":n.Accidental==-1?"♭":"♮",x-19,y-13,18,ink);
 var head=new Ellipse{Width=n.Duration==1?15:12,Height=8,Stroke=ink,StrokeThickness=1.5,Fill=n.Duration<=2?Brushes.White:ink,IsHitTestVisible=false};Canvas.SetLeft(head,x-head.Width/2);Canvas.SetTop(head,y-4);Staff.Children.Add(head);
 if(n.Duration!=1){bool up=n.Step<4;double sx=x+(up?5:-5),end=y+(up?-32:32);Line(sx,y,sx,end,ink,1.3);for(int flag=0,d=n.Duration;d>=8;d/=2,flag++)Line(sx,end+(up?flag*6:-flag*6),sx+10,end+(up?flag*6+10:-flag*6-10),ink,1.4);}
 }
 if(n.Dotted)Rect(x+9,y-1.5,3,3,ink);
 }
 }
 }
 Status.Text=$"{score.Notes.Count} elementos · Figura 1/{duration} · {score.Clef} · {score.Numerator}/{score.Denominator}"+(dirty?" · Sin guardar":"");
 MeasureInfo.Text=$"{measures.Count} compases usados\n{incomplete} incompletos\n{overflow} con exceso";
 SelectionInfo.Text=selected>=0 && selected<score.Notes.Count?$"Elemento {selected+1}\nFigura 1/{score.Notes[selected].Duration}\n"+(score.Notes[selected].Rest?"Silencio":$"Posición {score.Notes[selected].Step}"):"Sin selección";
 }
 int Acc()=>Accidental.SelectedIndex switch{1=>1,2=>-1,3=>2,_=>0};
 Note Make(int step)=>new(step,duration,RestMode.IsChecked==true,DotMode.IsChecked==true,Acc());
 void Insert(int step){Remember();score.Notes.Add(Make(step));selected=score.Notes.Count-1;Draw();}
 void InsertAtEnd(object s,RoutedEventArgs e)=>Insert(4);
 void StaffDown(object s,MouseButtonEventArgs e){var p=e.GetPosition(Staff);if(SelectMode.IsChecked==true){selected=-1;double best=22;foreach(var h in hits){double d=Math.Sqrt(Math.Pow(h.X-p.X,2)+Math.Pow(h.Y-p.Y,2));if(d<best){best=d;selected=h.Index;}}dragIndex=selected;dragStart=p;if(dragIndex>=0)Staff.CaptureMouse();Draw();}else{int row=Math.Max(0,(int)Math.Floor((p.Y-25)/140));int step=Math.Clamp((int)Math.Round((95+row*140-p.Y)/5),-8,16);Insert(step);}}
 void StaffUp(object s,MouseButtonEventArgs e){int index=dragIndex;dragIndex=-1;if(index>=0&&index<score.Notes.Count){int delta=(int)Math.Round((dragStart.Y-e.GetPosition(Staff).Y)/5);var n=score.Notes[index];if(delta!=0&&!n.Rest){Remember();score.Notes[index]=n with{Step=Math.Clamp(n.Step+delta,-8,16)};}}Staff.ReleaseMouseCapture();Draw();}
 void LostCapture(object s,MouseEventArgs e){dragIndex=-1;}
 void Duration(object s,RoutedEventArgs e){duration=int.Parse((string)((Button)s).Tag);Draw();}
 void ApplyNote(object s,RoutedEventArgs e){if(selected<0)return;Remember();score.Notes[selected]=Make(score.Notes[selected].Step);Draw();}
 void DeleteSelected(object s,RoutedEventArgs e){if(selected<0)return;Remember();score.Notes.RemoveAt(selected);selected=-1;Draw();}
 void Transpose(object s,RoutedEventArgs e){Move(int.Parse((string)((Button)s).Tag));}
 void Move(int delta){if(selected<0||score.Notes[selected].Rest)return;Remember();var n=score.Notes[selected];score.Notes[selected]=n with{Step=Math.Clamp(n.Step+delta,-8,16)};Draw();}
 void Undo(object s,RoutedEventArgs e){if(undo.Count==0)return;redo.Push(Snapshot());Restore(undo.Pop());}
 void Redo(object s,RoutedEventArgs e){if(redo.Count==0)return;undo.Push(Snapshot());Restore(redo.Pop());}
 void TitleChanged(object s,TextChangedEventArgs e){if(!sync&&ScoreTitle!=null&&score.Title!=ScoreTitle.Text){Remember();score.Title=ScoreTitle.Text;}}
 void ApplySettings(object s,RoutedEventArgs e){var m=Meter.Text.Split('/');if(m.Length!=2||!int.TryParse(m[0],out int n)||!int.TryParse(m[1],out int d)||n<1||n>32||!Durations.Contains(d)||!int.TryParse(KeySignature.Text,out int k)||Math.Abs((long)k)>7||!int.TryParse(Tempo.Text,out int t)||t<20||t>400){MessageBox.Show("Compás, armadura o tempo inválido.");return;}Remember();score.Clef=((ComboBoxItem)Clef.SelectedItem).Content.ToString()!;score.Numerator=n;score.Denominator=d;score.Key=k;score.Tempo=t;Draw();}
 bool Confirm(){if(!dirty)return true;var a=MessageBox.Show("¿Guardar los cambios?", "Notarium",MessageBoxButton.YesNoCancel);return a==MessageBoxResult.No||(a==MessageBoxResult.Yes&&Save(false));}
 void Reset(Score next,string? file){score=next;path=file;selected=-1;undo.Clear();redo.Clear();dirty=false;Sync();Draw();}
 void NewScore(object s,RoutedEventArgs e){if(Confirm())Reset(new(),null);}
 void OpenScore(object s,RoutedEventArgs e){if(!Confirm())return;var d=new OpenFileDialog{Filter="Partitura Notarium (*.notarium)|*.notarium"};if(d.ShowDialog()!=true)return;try{var loaded=JsonSerializer.Deserialize<Score>(File.ReadAllText(d.FileName))??throw new InvalidDataException();if(loaded.Notes==null||loaded.Notes.Any(n=>n==null||n.Step< -8||n.Step>16||!Durations.Contains(n.Duration)||n.Accidental is < -1 or >2)||loaded.Numerator<1||loaded.Numerator>32||!Durations.Contains(loaded.Denominator)||Math.Abs((long)loaded.Key)>7||loaded.Clef is not ("Sol" or "Fa" or "Do")||loaded.Tempo<20||loaded.Tempo>400)throw new InvalidDataException("Partitura incompatible");Reset(loaded,d.FileName);}catch(Exception ex){MessageBox.Show(ex.Message);}}
 bool Save(bool asNew){string? target=path;if(target==null||asNew){var d=new SaveFileDialog{Filter="Partitura Notarium (*.notarium)|*.notarium",DefaultExt=".notarium"};if(d.ShowDialog()!=true)return false;target=d.FileName;}try{File.WriteAllText(target,JsonSerializer.Serialize(score,new JsonSerializerOptions{WriteIndented=true}));path=target;dirty=false;Draw();return true;}catch(Exception ex){MessageBox.Show(ex.Message);return false;}}
 void SaveScore(object s,RoutedEventArgs e)=>Save(false);
 void SaveAs(object s,RoutedEventArgs e)=>Save(true);
 void ClosingWindow(object? s,System.ComponentModel.CancelEventArgs e){e.Cancel=!Confirm();}
 void ZoomChanged(object s,RoutedPropertyChangedEventArgs<double> e){if(PaperScale!=null)PaperScale.ScaleX=PaperScale.ScaleY=e.NewValue;}
 void Keys(object s,KeyEventArgs e){if(Keyboard.Modifiers==ModifierKeys.Control){switch(e.Key){case Key.S:Save(false);break;case Key.O:OpenScore(this,e);break;case Key.N:NewScore(this,e);break;case Key.Z:Undo(this,e);break;case Key.Y:Redo(this,e);break;default:return;}e.Handled=true;}else if(Keyboard.FocusedElement is not TextBox && Keyboard.FocusedElement is not ComboBox){switch(e.Key){case Key.Delete:DeleteSelected(this,e);break;case Key.Up:Move(1);break;case Key.Down:Move(-1);break;default:return;}e.Handled=true;}}
 void Theme(object s,RoutedEventArgs e){dark=!dark;SetBrush("WindowBrush",dark?"#202832":"#E8EDF2");SetBrush("TextBrush",dark?"#FFFFFF":"#17212B");SetBrush("HeaderBrush",dark?"#17212B":"#F6F8FA");SetBrush("PanelBrush",dark?"#293846":"#DCE5ED");SetBrush("ButtonBrush",dark?"#344556":"#FFFFFF");}
 void SetBrush(string key,string color){Resources[key]=new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));}
}

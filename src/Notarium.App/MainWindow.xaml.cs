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
 Score score = new(); int duration=4; bool dark=true; string? path; readonly Stack<Note> redo = new();
 public MainWindow(){InitializeComponent(); Draw();}
 void Draw(){Staff.Children.Clear(); int rows=Math.Max(3,score.Notes.Count/16+1); Staff.Height=rows*125+45; for(int row=0;row<rows;row++){double y=55+row*125; for(int i=0;i<5;i++) Line(30,y+i*10,690,y+i*10); }
 for(int i=0;i<score.Notes.Count;i++){var n=score.Notes[i]; int row=i/16; double x=55+(i%16)*39,y=95+row*125-n.Step*5; var e=new Ellipse{Width=12,Height=8,Stroke=Brushes.Black,StrokeThickness=1.4,Fill=n.Duration<=2?Brushes.White:Brushes.Black}; Canvas.SetLeft(e,x);Canvas.SetTop(e,y-4);Staff.Children.Add(e);if(n.Duration!=1)Line(x+11,y,x+11,y-30);for(int flag=0,d=n.Duration;d>=8;d/=2,flag++)Line(x+11,y-30+flag*6,x+21,y-20+flag*6); }
 Status.Text=$"{score.Notes.Count} notas · Figura 1/{duration}"; }
 void Line(double x,double y,double x2,double y2)=>Staff.Children.Add(new Line{X1=x,Y1=y,X2=x2,Y2=y2,Stroke=Brushes.Black,StrokeThickness=1});
 void AddNote(object s,MouseButtonEventArgs e){var p=e.GetPosition(Staff);int row=Math.Clamp((int)((p.Y-30)/125),0,Math.Max(2,score.Notes.Count/16));int step=Math.Clamp((int)Math.Round((95+row*125-p.Y)/5),0,8);score.Notes.Add(new Note(step,duration));redo.Clear();Draw();}
 void Duration(object s,RoutedEventArgs e){duration=int.Parse((string)((Button)s).Tag);Draw();}
 void Undo(object s,RoutedEventArgs e){if(score.Notes.Count>0){redo.Push(score.Notes[^1]);score.Notes.RemoveAt(score.Notes.Count-1);}Draw();}
 void Redo(object s,RoutedEventArgs e){if(redo.Count>0)score.Notes.Add(redo.Pop());Draw();}
 void TitleChanged(object s,TextChangedEventArgs e){if(ScoreTitle!=null)score.Title=ScoreTitle.Text;}
 bool Confirm()=>MessageBox.Show("¿Descartar los cambios sin guardar?", "Notarium",MessageBoxButton.YesNo)==MessageBoxResult.Yes;
 void NewScore(object s,RoutedEventArgs e){if(!Confirm())return;score=new();redo.Clear();path=null;ScoreTitle.Text=score.Title;Draw();}
 void OpenScore(object s,RoutedEventArgs e){if(!Confirm())return;var d=new OpenFileDialog{Filter="Partitura Notarium (*.notarium)|*.notarium"};if(d.ShowDialog()!=true)return;try{var loaded=JsonSerializer.Deserialize<Score>(File.ReadAllText(d.FileName))??throw new InvalidDataException();if(loaded.Notes==null||loaded.Notes.Any(n=>n.Step<0||n.Step>8||n.Duration is not (1 or 2 or 4 or 8 or 16 or 32 or 64)))throw new InvalidDataException("Partitura incompatible");score=loaded;redo.Clear();path=d.FileName;ScoreTitle.Text=score.Title;Draw();}catch(Exception ex){MessageBox.Show(ex.Message);}}
 void SaveScore(object s,RoutedEventArgs e){if(path==null){var d=new SaveFileDialog{Filter="Partitura Notarium (*.notarium)|*.notarium",DefaultExt=".notarium"};if(d.ShowDialog()!=true)return;path=d.FileName;}try{File.WriteAllText(path,JsonSerializer.Serialize(score,new JsonSerializerOptions{WriteIndented=true}));Status.Text="Guardado: "+path;}catch(Exception ex){MessageBox.Show(ex.Message);}}
 void Theme(object s,RoutedEventArgs e){dark=!dark;SetBrush("WindowBrush",dark?"#202832":"#E8EDF2");SetBrush("TextBrush",dark?"#FFFFFF":"#17212B");SetBrush("HeaderBrush",dark?"#17212B":"#F6F8FA");SetBrush("PanelBrush",dark?"#293846":"#DCE5ED");SetBrush("ButtonBrush",dark?"#344556":"#FFFFFF");}
 void SetBrush(string key,string color){Resources[key]=new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));}
}

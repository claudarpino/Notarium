using System.Windows;
using System.Windows.Controls;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 void OpenChordMelody(object sender,RoutedEventArgs e){
 if(score.Notes.Count==0){MessageBox.Show("Escribí primero la melodía.");return;}
 var panel=new StackPanel{Margin=new Thickness(16),Width=510};
 var w=ToolDialog("Asistente Chord Melody",panel);
 int staff=activeStaff,voice=activeVoice;
 var scope=new ComboBox{ItemsSource=new[]{"Toda la voz activa","Solo notas seleccionadas"},SelectedIndex=0};
 var tones=new ComboBox{ItemsSource=new[]{"Dos notas","Tres notas"},SelectedIndex=1};
 var density=new ComboBox{ItemsSource=new[]{"Un acorde por compás","Hasta dos acordes por compás"},SelectedIndex=1};
 var mode=new ComboBox{ItemsSource=new[]{"Mayor","Menor natural"},SelectedIndex=0};
 var position=new ComboBox{ItemsSource=new[]{"Melodía arriba","Melodía abajo"},SelectedIndex=0};
 var harmonyDuration=new ComboBox{ItemsSource=new[]{"Igual a la melodía","Negra","Blanca","Corchea","Semicorchea"},SelectedIndex=0};
 var labels=new CheckBox{Content="Agregar cifrado americano",IsChecked=true};
 void Field(string text,Control control){panel.Children.Add(new TextBlock{Text=text,Margin=new Thickness(0,6,0,2)});panel.Children.Add(control);}
 panel.Children.Add(new TextBlock{Text=$"Pentagrama {staff+1} · Voz {voice} · Armadura {score.Key}",FontWeight=FontWeights.SemiBold});
 Field("Alcance",scope);Field("Cantidad de notas por acorde",tones);Field("Densidad",density);Field("Modo tonal",mode);Field("Posición de la melodía",position);Field("Duración de la armonía",harmonyDuration);panel.Children.Add(labels);
 var preview=new ListBox{Height=150,Margin=new Thickness(0,8,0,0)};panel.Children.Add(preview);
 var status=new TextBlock{TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,6,0,0)};panel.Children.Add(status);
 IReadOnlyList<HarmonyChoice> choices=Array.Empty<HarmonyChoice>();
 var apply=new Button{Content="Aplicar armonización",IsEnabled=false,Margin=new Thickness(0,6,0,0)};
 var listen=new Button{Content="Escuchar acorde seleccionado",IsEnabled=false,Margin=new Thickness(0,6,0,0)};
 void Refresh(){try{var ids=scope.SelectedIndex==1?(multi.Count>0?multi.ToArray():selected>=0?new[]{selected}:Array.Empty<int>()):null;choices=ChordMelody.Suggest(score,staff,voice,tones.SelectedIndex+2,density.SelectedIndex+1,mode.SelectedIndex==1,position.SelectedIndex==0,ids);preview.ItemsSource=choices.Select(c=>$"Compás {c.Measure+1} · negra {c.Beat:0.##} · {c.Symbol} · {string.Join(", ",c.Midi)}").ToArray();apply.IsEnabled=choices.Count>0;listen.IsEnabled=choices.Count>0;preview.SelectedIndex=choices.Count>0?0:-1;status.Text=$"{choices.Count} acordes propuestos. Se conservan melodía, ritmo y acordes existentes. Las notas cromáticas o ligadas pueden omitirse.";}catch(Exception ex){choices=Array.Empty<HarmonyChoice>();apply.IsEnabled=listen.IsEnabled=false;status.Text=ex.Message;}}
 foreach(var combo in new[]{scope,tones,density,mode,position})combo.SelectionChanged+=(_,_)=>Refresh();
 listen.Click+=async(_,_)=>{int i=preview.SelectedIndex;if(i<0||i>=choices.Count)return;listen.IsEnabled=false;apply.IsEnabled=false;var c=choices[i];try{StopPlayback();var p=Audio();int ch=ChannelFor(score.Notes[c.Index]);var lane=AudioLanes().First(v=>v.Channel==ch);p.Program(lane.Program,ch);p.Volume(lane.Volume,ch);try{foreach(int pitch in c.Midi)p.On(pitch,80,ch);await Task.Delay(650);}finally{foreach(int pitch in c.Midi)p.Off(pitch,ch);}}catch(Exception ex){status.Text=ex.Message;}finally{listen.IsEnabled=apply.IsEnabled=choices.Count>0;}};
 apply.Click+=(_,_)=>{if(choices.Count==0)return;if(harmonyDuration.SelectedIndex==0){Remember();ChordMelody.Apply(score,choices,labels.IsChecked==true);}else{int figure=new[]{0,4,2,8,16}[harmonyDuration.SelectedIndex];var trial=new Score{Staves=score.Staves,Notes=score.Notes.ToList(),Numerator=score.Numerator,Denominator=score.Denominator,PickupTicks=score.PickupTicks,MeterChanges=score.MeterChanges,ImportedMeasureCapacities=score.ImportedMeasureCapacities};VoiceTimeline.Pin(trial);foreach(var choice in choices){var melody=trial.Notes[choice.Index];var shape=new Note(melody.Step,figure);if(shape.Ticks==melody.Ticks&&shape.Duration==melody.Duration&&!melody.Dotted&&!melody.DoubleDotted){ChordMelody.Apply(trial,new[]{choice},labels.IsChecked==true);continue;}if(!ChordMelody.TryPlanHarmony(trial,choice.Index,shape,choice.Offsets.Select(o=>melody.Step+o),out var harmony,out int existing)||harmony==null){status.Text=$"No hay espacio para la armonía en el compás {choice.Measure+1}. Elegí una duración menor.";return;}trial.Notes[choice.Index]=ChordMelody.MelodyStem(melody) with{Harmony=labels.IsChecked==true?choice.Symbol:melody.Harmony};if(existing>=0)trial.Notes[existing]=harmony;else trial.Notes.Add(harmony);}Remember();score.Notes=trial.Notes;}Draw();w.Close();};
 panel.Children.Add(listen);panel.Children.Add(apply);Refresh();w.ShowDialog();
 }
}

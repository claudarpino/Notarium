using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 int activeVoice=1;bool printingVoices;
 bool Polyphonic=>score.Notes.Any(n=>n.Voice!=1)||Enumerable.Range(0,4).Any(v=>VoiceProgram(v)!=score.Instrument||VoiceVolume(v)!=100);
 void VoiceChanged(object s,SelectionChangedEventArgs e){if(VoiceSelector==null)return;activeVoice=Math.Max(1,VoiceSelector.SelectedIndex+1);if(Staff!=null&&IsLoaded){selected=-1;multi.Clear();Draw();}}
 Brush VoiceInk(Note n)=>printingVoices||!Polyphonic?Brushes.Black:n.Voice switch{1=>Brushes.RoyalBlue,2=>Brushes.Firebrick,3=>Brushes.SeaGreen,_=>Brushes.DarkViolet};
 bool StemUp(Note n)=>n.StemDirection==1||n.StemDirection==0&&(Polyphonic?n.Voice%2==1:n.Step<4);
 double[] VoicePositions(List<int> ids,int measure,double left,double right){if(!Polyphonic)return MeasureLayout.Positions(ids.Select(i=>score.Notes[i]).ToArray(),left,right);var map=VoiceTimeline.Build(score).Where(e=>e.Measure==measure).ToDictionary(e=>e.Index);return ids.Select(i=>left+16+(double)(map[i].Start/Math.Max(1,score.CapacityAt(measure)))*(right-left-32)).ToArray();}
 string MetadataText()=>string.Join(" · ",new[]{score.Subtitle,score.Composer}.Where(v=>!string.IsNullOrWhiteSpace(v)));
 void ApplyMetadata(object s,RoutedEventArgs e){Remember();score.Composer=ComposerBox.Text;score.Subtitle=SubtitleBox.Text;MetadataLine.Text=MetadataText();}
 List<(decimal Time,int Index,bool On)> VoiceSchedule(){var events=new List<(decimal,int,bool)>();var timeline=VoiceTimeline.Build(score);var measures=Measures();decimal cursor=0;
 foreach(var group in RepeatMeasures()){foreach(var e in timeline.Where(v=>v.Measure==group)){var n=score.Notes[e.Index];if(n.Rest)continue;decimal gate=n.Articulation=="Staccato"?e.Duration/2:e.Duration;events.Add((cursor+e.Start,e.Index,true));events.Add((cursor+e.Start+gate,e.Index,false));}cursor+=score.CapacityAt(group);}
 return events.OrderBy(v=>v.Item1).ThenBy(v=>v.Item3).ToList();}
 IEnumerable<int> RepeatMeasures(){int start=0;var ms=Measures();for(int m=0;m<ms.Count;m++){yield return m;score.BarStyles.TryGetValue(m,out var style);if(style=="Fin repetición"||style=="Ambas repeticiones"){for(int j=start;j<=m;j++)yield return j;start=m+1;}if(style=="Inicio repetición"||style=="Ambas repeticiones")start=m+1;}}
 async Task PlayVoices(){try{var player=Audio();var source=new CancellationTokenSource();playback=source;paused=false;for(int v=0;v<4;v++){player.Program(VoiceProgram(v),v);player.Volume(VoiceVolume(v),v);}decimal last=0;var events=VoiceSchedule();try{foreach(var e in events){source.Token.ThrowIfCancellationRequested();int delay=(int)Math.Round((double)(e.Time-last)*60000/(score.Tempo*64));if(delay>0)await Task.Delay(delay,source.Token);last=e.Time;var n=score.Notes[e.Index];foreach(int p in Pitches(n)){if(e.On)player.On(p,Velocity(n),n.Voice-1);else player.Off(p,n.Voice-1);}if(e.On){playing=e.Index;Draw();}}}catch(OperationCanceledException){}finally{if(ReferenceEquals(playback,source)){player.Silence();playback=null;playing=-1;Draw();}source.Dispose();}}catch(Exception ex){StopPlayback();MessageBox.Show(ex.Message,"Audio");}}
 void ExportPolyMidi(string target){using var track=new MemoryStream();int us=60000000/score.Tempo;track.Write(new byte[]{0,255,81,3,(byte)(us>>16),(byte)(us>>8),(byte)us});for(int v=0;v<4;v++)track.Write(new byte[]{0,(byte)(192|v),(byte)VoiceProgram(v),0,(byte)(176|v),7,(byte)VoiceVolume(v)});int last=0;foreach(var e in VoiceSchedule()){int t=(int)Math.Round(e.Time*15);var n=score.Notes[e.Index];foreach(int pitch in Pitches(n)){Var(track,Math.Max(0,t-last));last=t;track.Write(new byte[]{(byte)((e.On?144:128)|(n.Voice-1)),(byte)pitch,(byte)(e.On?Velocity(n):0)});}}track.Write(new byte[]{0,255,47,0});using var file=File.Create(target);file.Write(Encoding.ASCII.GetBytes("MThd"));Big(file,6,4);Big(file,0,2);Big(file,1,2);Big(file,960,2);file.Write(Encoding.ASCII.GetBytes("MTrk"));Big(file,(int)track.Length,4);track.Position=0;track.CopyTo(file);}
}

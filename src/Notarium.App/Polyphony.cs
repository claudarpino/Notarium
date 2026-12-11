using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 int activeVoice=1;bool printingVoices;
 bool Polyphonic=>Enumerable.Range(0,score.StaffCount).Any(i=>StaffKind(i)!="Standard")||score.StaffCount>1||score.Notes.Any(n=>n.Voice!=1)||Enumerable.Range(0,4).Any(v=>VoiceProgram(v)!=score.Instrument||VoiceVolume(v)!=100);
 void VoiceChanged(object s,SelectionChangedEventArgs e){if(VoiceSelector==null)return;activeVoice=Math.Max(1,VoiceSelector.SelectedIndex+1);if(Staff!=null&&IsLoaded){selected=-1;multi.Clear();Draw();}}
 Brush VoiceInk(Note n)=>printingVoices||!drawingPolyphonic?ScoreInk:dark?n.Voice switch{1=>Brushes.LightSkyBlue,2=>Brushes.LightCoral,3=>Brushes.LightGreen,_=>Brushes.Plum}:n.Voice switch{1=>Brushes.RoyalBlue,2=>Brushes.Firebrick,3=>Brushes.SeaGreen,_=>Brushes.DarkViolet};
 bool StemUp(Note n)=>n.StemDirection==1||n.StemDirection==0&&(n.Voice==1);
 Dictionary<int,VoiceEvent> engravingEvents=new();Dictionary<int,decimal[]> engravingTimes=new();Dictionary<int,double> engravingOffsets=new();
 bool drawingPolyphonic;
 void PrepareEngraving(){drawingPolyphonic=Polyphonic;var events=VoiceTimeline.Build(score);engravingEvents=events.ToDictionary(v=>v.Index);engravingTimes=events.GroupBy(v=>v.Measure).ToDictionary(g=>g.Key,g=>g.Select(v=>v.Start).Distinct().OrderBy(t=>t).ToArray());engravingOffsets=EngravingLayout.HeadOffsets(score,events);}
 double[] VoicePositions(List<int> ids,int measure,double left,double right){if(!drawingPolyphonic)return MeasureLayout.Positions(ids.Select(i=>score.Notes[i]).ToArray(),left,right);var columns=EngravingLayout.Columns(engravingTimes.GetValueOrDefault(measure,Array.Empty<decimal>()),score.CapacityAt(measure),left,right-20);var automatic=ids.Select(i=>columns[engravingEvents[i].Start]+engravingOffsets.GetValueOrDefault(i)).ToArray();return EngravingLayout.ManualPositions(score,ids,automatic,left,right);}
 string MetadataText()=>string.Join(" · ",new[]{score.Subtitle,score.Composer}.Where(v=>!string.IsNullOrWhiteSpace(v)));
 void ApplyMetadata(object s,RoutedEventArgs e){Remember();score.Composer=ComposerBox.Text;score.Subtitle=SubtitleBox.Text;MetadataLine.Text=MetadataText();}
 List<(decimal Time,int Index,bool On)> VoiceSchedule(){var events=new List<(decimal,int,bool)>();var timeline=VoiceTimeline.Build(score);var measures=Measures();decimal cursor=0;
 foreach(var group in RepeatMeasures()){foreach(var e in timeline.Where(v=>v.Measure==group)){var n=score.Notes[e.Index];if(n.Rest)continue;decimal gate=n.Articulation=="Staccato"?e.Duration/2:e.Duration;events.Add((cursor+e.Start,e.Index,true));events.Add((cursor+e.Start+gate,e.Index,false));}cursor+=score.CapacityAt(group);}
 return events.OrderBy(v=>v.Item1).ThenBy(v=>v.Item3).ToList();}
 IEnumerable<int> RepeatMeasures()=>RhythmRules.RepeatMeasures(score,Measures().Count);
 decimal polyResumeTime;
 async Task PlayVoices(){try{var player=Audio();var source=new CancellationTokenSource();playback=source;decimal origin=paused?polyResumeTime:0;paused=false;foreach(var lane in AudioLanes()){player.Program(lane.Program,lane.Channel);player.Volume(lane.Volume,lane.Channel);}var events=VoiceSchedule();var gate=new MidiGate();var clock=System.Diagnostics.Stopwatch.StartNew();double msPerTick=60000.0/(score.Tempo*64);var pitches=score.Notes.Select(Pitches).ToArray();
 void Apply((decimal Time,int Index,bool On) e,bool send){var n=score.Notes[e.Index];int channel=ChannelFor(n);foreach(int p in pitches[e.Index]){if(e.On){if(gate.Start(channel,p)&&send)player.On(p,Velocity(n),channel);}else if(gate.End(channel,p)&&send)player.Off(p,channel);}}
 foreach(var e in events.Where(e=>e.Time<origin))Apply(e,false);foreach(var p in gate.Active)player.On(p.Pitch,85,p.Channel);
 try{foreach(var e in events.Where(e=>e.Time>=origin)){source.Token.ThrowIfCancellationRequested();int delay=(int)Math.Max(0,Math.Round((double)(e.Time-origin)*msPerTick-clock.Elapsed.TotalMilliseconds));if(delay>0)await Task.Delay(delay,source.Token);source.Token.ThrowIfCancellationRequested();polyResumeTime=e.Time;Apply(e,true);if(e.On){playing=e.Index;Draw();}}polyResumeTime=0;}catch(OperationCanceledException){}finally{if(ReferenceEquals(playback,source)){player.Silence();playback=null;playing=-1;Draw();}source.Dispose();}}catch(Exception ex){StopPlayback();MessageBox.Show(ex.Message,"Audio");}}
 void ExportPolyMidi(string target){using var track=new MemoryStream();int us=60000000/score.Tempo;track.Write(new byte[]{0,255,81,3,(byte)(us>>16),(byte)(us>>8),(byte)us});foreach(var lane in AudioLanes())track.Write(new byte[]{0,(byte)(192|lane.Channel),(byte)lane.Program,0,(byte)(176|lane.Channel),7,(byte)lane.Volume});int last=0;var gate=new MidiGate();foreach(var e in VoiceSchedule()){int t=(int)Math.Round(e.Time*15);var n=score.Notes[e.Index];foreach(int pitch in Pitches(n)){int ch=ChannelFor(n);if(!(e.On?gate.Start(ch,pitch):gate.End(ch,pitch)))continue;Var(track,Math.Max(0,t-last));last=t;track.Write(new byte[]{(byte)((e.On?144:128)|ChannelFor(n)),(byte)pitch,(byte)(e.On?Velocity(n):0)});}}track.Write(new byte[]{0,255,47,0});using var file=File.Create(target);file.Write(Encoding.ASCII.GetBytes("MThd"));Big(file,6,4);Big(file,0,2);Big(file,1,2);Big(file,960,2);file.Write(Encoding.ASCII.GetBytes("MTrk"));Big(file,(int)track.Length,4);track.Position=0;track.CopyTo(file);}
}

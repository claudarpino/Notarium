using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 int activeVoice=1;bool printingVoices;
 bool Polyphonic=>score.MinimumMeasures>0||score.Notes.Any(n=>n.Tie)||Enumerable.Range(0,score.StaffCount).Any(i=>StaffKind(i)!="Standard")||score.StaffCount>1||score.Notes.Any(n=>n.Voice!=1)||Enumerable.Range(0,4).Any(v=>VoiceProgram(v)!=score.Instrument||VoiceVolume(v)!=100);
 void VoiceChanged(object s,SelectionChangedEventArgs e){if(VoiceSelector==null)return;activeVoice=Math.Max(1,VoiceSelector.SelectedIndex+1);if(Staff!=null&&IsLoaded){selected=-1;multi.Clear();Draw();}}
 Brush VoiceInk(Note n)=>printingVoices||!drawingPolyphonic?ScoreInk:dark?n.Voice switch{1=>Brushes.LightSkyBlue,2=>Brushes.LightCoral,3=>Brushes.LightGreen,_=>Brushes.Plum}:n.Voice switch{1=>Brushes.RoyalBlue,2=>Brushes.Firebrick,3=>Brushes.SeaGreen,_=>Brushes.DarkViolet};
 bool StemUp(Note n)=>n.StemDirection==1||n.StemDirection==0&&(n.Voice==1);
 Dictionary<int,Dictionary<decimal,double>> adaptiveColumns=new();
 ILookup<int,VoiceEvent> eventsByMeasure=Array.Empty<VoiceEvent>().ToLookup(e=>e.Measure);
 Dictionary<int,VoiceEvent> engravingEvents=new();Dictionary<int,decimal[]> engravingTimes=new();Dictionary<int,double> engravingOffsets=new();
 Dictionary<Note,int> noteReferenceIndices=new(System.Collections.Generic.ReferenceEqualityComparer.Instance);
 bool drawingPolyphonic;
 void PrepareEngraving(){adaptiveColumns.Clear();noteReferenceIndices.Clear();for(int i=0;i<score.Notes.Count;i++)noteReferenceIndices[score.Notes[i]]=i;drawingPolyphonic=Polyphonic;var events=VoiceTimeline.Build(score);engravingEvents=events.ToDictionary(v=>v.Index);eventsByMeasure=events.ToLookup(e=>e.Measure);engravingTimes=events.GroupBy(v=>v.Measure).ToDictionary(g=>g.Key,g=>g.Select(v=>v.Start).Distinct().OrderBy(t=>t).ToArray());engravingOffsets=EngravingLayout.HeadOffsets(score,events);}
 double[] VoicePositions(List<int> ids,int measure,double left,double right){if(!drawingPolyphonic)return MeasureLayout.Positions(ids.Select(i=>score.Notes[i]).ToArray(),left,right);Dictionary<decimal,double> columns;if(AdaptiveLayout){if(!adaptiveColumns.TryGetValue(measure,out var cached)){cached=EngravingLayout.AdaptiveColumns(score,eventsByMeasure[measure],left,right);adaptiveColumns[measure]=cached;}columns=cached;}else columns=EngravingLayout.Columns(engravingTimes.GetValueOrDefault(measure,Array.Empty<decimal>()),score.CapacityAt(measure),left,right-20);var automatic=ids.Select(i=>columns[engravingEvents[i].Start]+engravingOffsets.GetValueOrDefault(i)).ToArray();return AdaptiveLayout&&!ids.Any(i=>score.Notes[i].Horizontal.HasValue)?automatic:EngravingLayout.ManualPositions(score,ids,automatic,left,right);}
 string MetadataText()=>string.Join(" · ",new[]{score.Subtitle,score.Composer}.Where(v=>!string.IsNullOrWhiteSpace(v)));
 void ApplyMetadata(object s,RoutedEventArgs e){Remember();score.Title=string.IsNullOrWhiteSpace(TitleBox.Text)?"Nueva partitura":TitleBox.Text.Trim();score.Composer=ComposerBox.Text.Trim();score.Subtitle=SubtitleBox.Text.Trim();score.Lyricist=LyricistBox.Text.Trim();score.Arranger=ArrangerBox.Text.Trim();score.Genre=GenreBox.Text.Trim();score.Source=SourceBox.Text.Trim();Sync();Draw();}
 List<(decimal Time,int Index,bool On)> VoiceSchedule()=>LegatoRules.Schedule(score,RepeatMeasures(),i=>Pitches(score.Notes[i]));
 IEnumerable<int> RepeatMeasures()=>RhythmRules.RepeatMeasures(score,Measures().Count);
 decimal polyResumeTime,playbackOrigin;PlaybackTempo? playbackTempoMap;System.Diagnostics.Stopwatch? playbackClock;
 void CapturePausePosition(){if(playbackClock!=null&&playbackTempoMap!=null)polyResumeTime=playbackTempoMap.TickAt(playbackTempoMap.MillisecondsAt(playbackOrigin)+playbackClock.Elapsed.TotalMilliseconds);playbackClock=null;}
 async Task PlayVoices(){try{var player=Audio();var source=new CancellationTokenSource();playback=source;decimal origin=paused?polyResumeTime:0;paused=false;foreach(var lane in AudioLanes()){player.Program(lane.Program,lane.Channel);player.Volume(lane.Volume,lane.Channel);}var order=RepeatMeasures().ToArray();var tempoMap=new PlaybackTempo(score,order);var pitches=score.Notes.Select(Pitches).ToArray();var events=LegatoRules.Schedule(score,order,i=>pitches[i]);var gate=new MidiGate();var velocities=new Dictionary<(int,int),int>();var clock=System.Diagnostics.Stopwatch.StartNew();playbackOrigin=origin;playbackTempoMap=tempoMap;playbackClock=clock;double originMs=tempoMap.MillisecondsAt(origin);
 void Apply((decimal Time,int Index,bool On) e,bool send){var n=score.Notes[e.Index];int channel=ChannelFor(n);foreach(int p in pitches[e.Index]){if(e.On){if(gate.Start(channel,p)){velocities[(channel,p)]=Math.Min(127,Velocity(n)+(n.Articulation=="Acento"?15:0));if(send)player.On(p,velocities[(channel,p)],channel);}}else if(gate.End(channel,p)){velocities.Remove((channel,p));if(send)player.Off(p,channel);}}}
 foreach(var e in events.Where(e=>e.Time<origin))Apply(e,false);foreach(var p in gate.Active)player.On(p.Pitch,velocities.GetValueOrDefault((p.Channel,p.Pitch),85),p.Channel);
 try{
 var scheduled=events.Select(e=>(e.Time,e.Index,e.On,Click:false,Accent:false));
 if(ClickTrack.IsChecked==true)scheduled=scheduled.Concat(PlaybackTempo.Clicks(score,order).Select(c=>(Time:c.Tick,Index:-1,On:true,Click:true,Accent:c.Accent))).Concat(PlaybackTempo.Clicks(score,order).Select(c=>(Time:c.Tick+2,Index:-1,On:false,Click:true,Accent:c.Accent)));
 foreach(var e in scheduled.Where(e=>e.Time>=origin).OrderBy(e=>e.Time).ThenBy(e=>e.On)){
 source.Token.ThrowIfCancellationRequested();int delay=(int)Math.Max(0,Math.Round(tempoMap.MillisecondsAt(e.Time)-originMs-clock.Elapsed.TotalMilliseconds));if(delay>0)await Task.Delay(delay,source.Token);source.Token.ThrowIfCancellationRequested();polyResumeTime=e.Time;
 if(e.Click){int pitch=e.Accent?76:77;if(e.On)player.On(pitch,e.Accent?100:65,9);else player.Off(pitch,9);}
 else{Apply((e.Time,e.Index,e.On),true);if(e.On){playing=e.Index;UpdatePlaybackMarker();}}
 }polyResumeTime=0;playbackClock=null;}catch(OperationCanceledException){}finally{if(ReferenceEquals(playback,source)){player.Silence();playback=null;playing=-1;Draw();}source.Dispose();}}catch(Exception ex){StopPlayback();MessageBox.Show(ex.Message,"Audio");}}
 void ExportPolyMidi(string target){using var track=new MemoryStream();var tempoMap=new PlaybackTempo(score,RepeatMeasures());foreach(var lane in AudioLanes())track.Write(new byte[]{0,(byte)(192|lane.Channel),(byte)lane.Program,0,(byte)(176|lane.Channel),7,(byte)lane.Volume});int last=0;var gate=new MidiGate();int tempoIndex=0;void WriteTempos(int until){while(tempoIndex<tempoMap.Segments.Count){var segment=tempoMap.Segments[tempoIndex];int tick=(int)Math.Round(segment.Tick*15);if(tick>until)break;Var(track,Math.Max(0,tick-last));last=tick;int us=60000000/segment.Bpm;track.Write(new byte[]{255,81,3,(byte)(us>>16),(byte)(us>>8),(byte)us});tempoIndex++;}}
 var exportPitches=score.Notes.Select(Pitches).ToArray();foreach(var e in LegatoRules.Schedule(score,RepeatMeasures(),i=>exportPitches[i])){int t=(int)Math.Round(e.Time*15);WriteTempos(t);var n=score.Notes[e.Index];foreach(int pitch in exportPitches[e.Index]){int ch=ChannelFor(n);if(!(e.On?gate.Start(ch,pitch):gate.End(ch,pitch)))continue;Var(track,Math.Max(0,t-last));last=t;track.Write(new byte[]{(byte)((e.On?144:128)|ChannelFor(n)),(byte)pitch,(byte)(e.On?Math.Min(127,Velocity(n)+(n.Articulation=="Acento"?15:0)):0)});}}int total=(int)Math.Round(RepeatMeasures().Sum(m=>score.CapacityAt(m))*15);WriteTempos(total);Var(track,Math.Max(0,total-last));track.Write(new byte[]{255,47,0});using var file=File.Create(target);file.Write(Encoding.ASCII.GetBytes("MThd"));Big(file,6,4);Big(file,0,2);Big(file,1,2);Big(file,960,2);file.Write(Encoding.ASCII.GetBytes("MTrk"));Big(file,(int)track.Length,4);track.Position=0;track.CopyTo(file);}
}

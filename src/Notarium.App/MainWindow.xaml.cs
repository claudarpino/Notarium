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
 Score score=new(); int duration=4,selected=-1; bool dark=false,dirty=false,sync=false; string? path;
 readonly Stack<string> undo=new(),redo=new();
 readonly List<(int Index,double X,double Y)> hits=new();
 Point dragStart; int dragIndex=-1;
 static readonly int[] Durations={1,2,4,8,16,32,64};
 public MainWindow(){InitializeComponent();BuildFigures();BuildNoteheads();BuildPiano();InitRadial();Sync();LoadEditorialTheme();InitRecovery();}
 string Snapshot()=>JsonSerializer.Serialize(score);
 void Remember(){CancelDirectTuplet();StopPlayback();PushUndo();redo.Clear();dirty=true;}
 static void TrimHistory(Stack<string> history){long chars=0;int count=0;foreach(var state in history){chars+=state.Length;if(count>0&&(count>=100||chars>16000000))break;count++;}if(count==history.Count)return;var keep=history.Take(count).ToArray();history.Clear();foreach(var state in keep.Reverse())history.Push(state);}
 void PushUndo(){undo.Push(Snapshot());TrimHistory(undo);}
 void Restore(string state){var restored=JsonSerializer.Deserialize<Score>(state)??throw new InvalidDataException("Estado de historial inválido.");ResetEditState();StopPlayback();score=restored;cachedScore=restored;selected=-1;dirty=true;Sync();Draw();}
 void Sync(){sync=true;SyncStaves();ScoreTitle.Text=score.Title;TitleBox.Text=score.Title;ComposerBox.Text=score.Composer;SubtitleBox.Text=score.Subtitle;LyricistBox.Text=score.Lyricist;ArrangerBox.Text=score.Arranger;GenreBox.Text=score.Genre;SourceBox.Text=score.Source;MetadataLine.Text=MetadataText();SyncClefSelector();Meter.Text=score.Numerator+"/"+score.Denominator;KeySignature.Text=score.Key.ToString();RefreshKeyCaption();Tempo.Text=score.Tempo.ToString();SyncStaffInstrument();SyncMeasureLayout();BeamOption.IsChecked=score.AutoBeam;BeatGroups.Text=score.BeatGrouping;PickupBox.Text=(score.PickupTicks/64m).ToString(System.Globalization.CultureInfo.CurrentCulture);sync=false;}
 void Line(double x,double y,double x2,double y2,Brush? b=null,double thickness=1){if(directDrawing){DirectContext().DrawLine(DrawingPen(b??ScoreInk,thickness),new Point(x,y),new Point(x2,y2));return;}Staff.Children.Add(new Line{X1=x,Y1=y,X2=x2,Y2=y2,Stroke=b??ScoreInk,StrokeThickness=thickness,IsHitTestVisible=false});}
 void Label(string s,double x,double y,double size=16,Brush? b=null,string font="Segoe UI"){FlushDirectDrawing();var t=new TextBlock{Text=s,FontSize=size,FontFamily=CachedFont(font),Foreground=b??ScoreInk,IsHitTestVisible=false};Canvas.SetLeft(t,x);Canvas.SetTop(t,y);Staff.Children.Add(t);}
 void Rect(double x,double y,double w,double h,Brush b){if(directDrawing){DirectContext().DrawRectangle(b,null,new Rect(x,y,w,h));return;}var rect=new Rectangle{Width=w,Height=h,Fill=b,IsHitTestVisible=false};Canvas.SetLeft(rect,x);Canvas.SetTop(rect,y);Staff.Children.Add(rect);}
 // Measures are sequential; an overlong event starts the next measure and is flagged if it cannot fit.
 List<List<int>> Measures()=>MeasureLayout.Measures(score);
 bool AdaptiveLayout=>score.MeasuresPerSystem==0;
 int PerSystem=>score.FixedMeasuresPerSystem;
 int AvailableMeasures=>Math.Max(Measures().Count,measureHits.Select(m=>m.Index+1).DefaultIfEmpty(0).Max());
 List<int[]> displayedSystems=new();
 void ApplyMeasureLayout(object sender,RoutedEventArgs e){if(MeasureLayoutChoice.SelectedItem is not ComboBoxItem item||!int.TryParse(item.Tag?.ToString(),out int count)||count==score.MeasuresPerSystem)return;Remember();int slots=AvailableMeasures;score.MeasuresPerSystem=count;score.SystemMeasureCounts.Clear();score.SystemBreaks.Clear();score.PageBreaks.Clear();score.BarOffsets.Clear();score.ConfirmedSystems=Math.Max(1,(slots+PerSystem-1)/PerSystem);Draw();}
 void SyncMeasureLayout(){foreach(ComboBoxItem item in MeasureLayoutChoice.Items)if(item.Tag?.ToString()==score.MeasuresPerSystem.ToString()){MeasureLayoutChoice.SelectedItem=item;break;}}
 readonly HashSet<int> adaptiveFinalBars=new();
 void InsertMeasureInSystem(Point p){
 if(!Locate(p,out int measure,out _)){Status.Text="Elegí un compás de la línea que querés ampliar.";return;}
 int row=displayedSystems.FindIndex(a=>a.Contains(measure));if(row<0)return;
 int count=displayedSystems[row].Length;
 if(count>=8){Status.Text="Máximo de ocho compases por línea.";return;}
 if(AvailableMeasures>=10001){Status.Text="Límite de compases alcanzado.";return;}
 Remember();score.MinimumMeasures=Math.Max(score.MinimumMeasures,AvailableMeasures);
 ScoreEdits.InsertMeasure(score,measure+1);
 score.SystemMeasureCounts[row]=count+1;
 score.ConfirmedSystems=displayedSystems.Count;
 insertMeasurePick=false;Draw();Status.Text=$"Línea {row+1}: {count+1} compases.";
 }
 double lastDrawMilliseconds; double lastLayoutMs,lastSystemsMs,lastOverlayMs,lastViewportMs; int fullDrawCount; int lastVisualCount; int reusedSystemCount;
 readonly List<(UIElement Element,int Page,int Order)> virtualElements=new();
 int activePageCount; bool updatingVirtualPages;
 int virtualFirst=-1,virtualLast=-1;
 readonly HashSet<UIElement> attachedVirtualElements=new();
 void QueueVirtualPages(){if(printingVoices||updatingVirtualPages||ScoreScroll==null||!IsLoaded)return;UpdateVirtualPages();}
 void ScoreScrollChanged(object sender,ScrollChangedEventArgs e){if(e.VerticalChange!=0||e.ViewportHeightChange!=0||e.ExtentHeightChange!=0)QueueVirtualPages();}
 void UpdateVirtualPages(){if(virtualElements.Count==0||printingVoices||updatingVirtualPages||ScoreScroll.ViewportHeight<=0)return;
 updatingVirtualPages=true;try{
 double scale=StaffScale.ScaleY*PaperScale.ScaleY;if(scale<=0)return;
 double stride=(PageLayout.A4Height+PageLayout.EditorGap)/PageLayout.EditorScale(SystemHeight);
 int first=Math.Clamp((int)Math.Floor(Math.Max(0,ScoreScroll.VerticalOffset-16)/scale/stride)-1,0,editorPageCount-1),last=Math.Clamp((int)Math.Floor((ScoreScroll.VerticalOffset+ScoreScroll.ViewportHeight)/scale/stride)+1,0,editorPageCount-1);
 if(first==virtualFirst&&last==virtualLast)return;
 activePageCount=last-first+1;
 var desired=virtualElements.Where(item=>item.Page>=first&&item.Page<=last).Select(item=>item.Element).ToArray();var desiredSet=desired.ToHashSet();
 for(int k=Staff.Children.Count-1;k>=0;){var element=Staff.Children[k];if(!attachedVirtualElements.Contains(element)||desiredSet.Contains(element)){k--;continue;}int end=k;while(k>=0&&attachedVirtualElements.Contains(Staff.Children[k])&&!desiredSet.Contains(Staff.Children[k])){attachedVirtualElements.Remove(Staff.Children[k]);k--;}Staff.Children.RemoveRange(k+1,end-k);}
 for(int insertion=0;insertion<desired.Length;insertion++)if(attachedVirtualElements.Add(desired[insertion]))Staff.Children.Insert(insertion,desired[insertion]);
 virtualFirst=first;virtualLast=last;
 lastVisualCount=Staff.Children.Count;UpdateRenderDiagnostics();
 }finally{updatingVirtualPages=false;}}
 void TrackVirtualElements(int start,int page){if(printingVoices)return;for(int i=start;i<Staff.Children.Count;i++){var element=Staff.Children[i];virtualElements.Add((element,page,virtualElements.Count));attachedVirtualElements.Add(element);}}
 sealed record CachedSystem(UIElement[] Visuals,(int Index,double X,double Y)[] Hits,(int Index,double Left,double Right,double Top,int Staff)[] Measures,(int Index,double X,double Top)[] Bars,Dictionary<int,double> Natural,Dictionary<int,List<UIElement>> BarElements,int Incomplete,int Overflow,string SelectionKey,string RenderKey);
 readonly Dictionary<int,CachedSystem> systemRenderCache=new();
 bool cachedDark; Score? cachedScore;
 // Include every local input to the system renderer; global overlays are regenerated separately.
 string SystemRenderKey(int row,int[] rowMeasures,List<List<int>> measures,double[] demands,bool adaptive){
 return JsonSerializer.Serialize(new{adaptive,drawingPolyphonic,score.GrandStaff,score.Staves,score.StaffCount,score.PickupTicks,Origin=SystemOrigin(row),Top=StaffTop(row),Offsets=Enumerable.Range(0,score.StaffCount).Select(st=>StaffOffset(row,st)).ToArray(),Measures=rowMeasures.Select(m=>new{Index=m,Key=score.KeyAt(m),PreviousKey=score.KeyAt(Math.Max(0,m-1)),Meter=score.MeterAt(m),MeterChange=score.MeterChanges.ContainsKey(m),Capacity=score.CapacityAt(m),Tempo=score.TempoAt(m),TempoChange=score.TempoChanges.ContainsKey(m),BarOffset=score.BarOffsets.GetValueOrDefault(m),BarStyle=score.BarStyles.GetValueOrDefault(m),Ending=score.Endings.GetValueOrDefault(m),Repeat=score.RepeatCounts.GetValueOrDefault(m),Demand=adaptive?demands[m]:0, Clefs=Enumerable.Range(0,score.StaffCount).Select(st=>new{Current=score.ClefAt(st,m),Previous=score.ClefAt(st,Math.Max(0,m-1))}).ToArray(),Notes=m<measures.Count?measures[m].Select(i=>new{Index=i,Note=score.Notes[i],Event=engravingEvents[i],Beam=beamMembers.Contains(i)}).ToArray():null}).ToArray()});
 }
 void UpdateRenderDiagnostics(){if(RenderDiagnostics!=null)RenderDiagnostics.Text=$"Último dibujo: {lastDrawMilliseconds:F1} ms\nDibujos completos: {fullDrawCount}\nSistemas reutilizados: {reusedSystemCount}\nObjetos gráficos: {lastVisualCount:N0}\nPáginas: {editorPageCount}\nPáginas activas: {activePageCount}\nMaquetación: {lastLayoutMs:F1} ms\nSistemas: {lastSystemsMs:F1} ms\nSuperposiciones: {lastOverlayMs:F1} ms\nVirtualización: {lastViewportMs:F1} ms\nMemoria administrada: {GC.GetTotalMemory(false)/1048576.0:F1} MB";}
 void RefreshEditorStatus(){Status.Text=$"{score.Notes.Count} elementos · {(restMode?"Silencio":"Figura")} 1/{duration} · {score.Clef} · {score.Numerator}/{score.Denominator}"+(dirty?" · Sin guardar":"");}
 // Draw static notation directly, keeping interactive WPF elements separate.
 sealed class ScoreDrawingHost : FrameworkElement {
 readonly DrawingVisual visual=new();
 public ScoreDrawingHost(DrawingGroup drawing){IsHitTestVisible=false;AddVisualChild(visual);using var dc=visual.RenderOpen();dc.DrawDrawing(drawing);}
 protected override int VisualChildrenCount=>1;
 protected override Visual GetVisualChild(int index)=>index==0?visual:throw new ArgumentOutOfRangeException(nameof(index));
 }
 bool directDrawing;
 DrawingGroup? directGroup;
 DrawingContext? directContext;
 readonly Dictionary<(Brush,double),Pen> drawingPens=new();
 Pen DrawingPen(Brush brush,double width){var key=(brush,width);if(!drawingPens.TryGetValue(key,out var pen))drawingPens[key]=pen=new Pen(brush,width);return pen;}
 DrawingContext DirectContext(){if(directContext==null){directGroup=new DrawingGroup();directContext=directGroup.Open();}return directContext;}
 void FlushDirectDrawing(){if(directContext==null)return;directContext.Close();directContext=null;Staff.Children.Add(new ScoreDrawingHost(directGroup!));directGroup=null;}
 void DrawHead(double x,double y,double w,double h,Brush fill,Brush? stroke=null,double thickness=1.5){
 if(directDrawing){DirectContext().DrawEllipse(fill,stroke==null?null:DrawingPen(stroke,thickness),new Point(x,y),w/2,h/2);return;}
 var head=new Ellipse{Width=w,Height=h,Fill=fill,Stroke=stroke,StrokeThickness=thickness,IsHitTestVisible=false};Canvas.SetLeft(head,x-w/2);Canvas.SetTop(head,y-h/2);Staff.Children.Add(head);
 }
 void Draw(){
 var renderClock=System.Diagnostics.Stopwatch.StartNew();
 reusedSystemCount=0;
 if(printingVoices||cachedDark!=dark||!ReferenceEquals(cachedScore,score)){systemRenderCache.Clear();cachedScore=score;cachedDark=dark;}
 virtualElements.Clear();attachedVirtualElements.Clear();virtualFirst=virtualLast=-1;activePageCount=0;Staff.Children.Clear();naturalBarPositions.Clear();barVisuals.Clear();previewBarElements.Clear();barPreview=null;dragPreview=null;hits.Clear();PrepareEngraving();var measures=Measures();resolved=PitchRules.Resolve(score,measures);PrepareBeams(measures);bool adaptive=AdaptiveLayout;double layoutStart=99+score.KeyChanges.Values.Append(score.Key).Max(k=>Math.Abs(k))*11;var demandGroups=engravingEvents.Values.ToLookup(e=>e.Measure);var demands=adaptive?Enumerable.Range(0,measures.Count).Select(m=>EngravingLayout.MeasureDemand(score,demandGroups[m])).ToArray():Array.Empty<double>();var systems=adaptive?EngravingLayout.Systems(demands,778-layoutStart,score.SystemBreaks.Concat(score.PageBreaks).ToHashSet()):EngravingLayout.FixedSystems(score,measures.Count);displayedSystems=systems;adaptiveFinalBars.Clear();foreach(var system in systems)adaptiveFinalBars.Add(system[^1]);int rows=Math.Max(1,systems.Count); PrepareVerticalLayout(adaptive,systems,measures);systemRows=rows;barHits.Clear();measureHits.Clear();ghost=null;ghostLedgerLines.Clear();Staff.Height=rows*SystemHeight+35;PrepareEditorPages(rows);double layoutDone=renderClock.Elapsed.TotalMilliseconds;
 int incomplete=0,overflow=0;
 directDrawing=!printingVoices;drawingPens.Clear();
 try{
 for(int row=0;row<rows;row++){
 FlushDirectDrawing();
 var rowSet=systems[row].ToHashSet();
 string renderKey=printingVoices?string.Empty:SystemRenderKey(row,systems[row],measures,demands,adaptive);
 bool InRow(int index)=>engravingEvents.TryGetValue(index,out var ev)&&rowSet.Contains(ev.Measure);
 string selectionKey=$"{(InRow(selected)?selected:-1)}:{(InRow(dragIndex)?dragIndex:-1)}:{(InRow(playing)?playing:-1)}:{string.Join(",",multi.Where(InRow).OrderBy(i=>i))}";
 if(!printingVoices&&systemRenderCache.TryGetValue(row,out var cached)&&cached.SelectionKey==selectionKey&&cached.RenderKey==renderKey){
 foreach(var visual in cached.Visuals)Staff.Children.Add(visual);
 hits.AddRange(cached.Hits);measureHits.AddRange(cached.Measures);barHits.AddRange(cached.Bars);
 foreach(var entry in cached.Natural)naturalBarPositions[entry.Key]=entry.Value;
 foreach(var entry in cached.BarElements){barVisuals[entry.Key]=entry.Value;foreach(var visual in entry.Value)visual.Opacity=1;}
 incomplete+=cached.Incomplete;overflow+=cached.Overflow;reusedSystemCount++;TrackVirtualElements(Staff.Children.Count-cached.Visuals.Length,rowPageIndices[row]);continue;
 }
 int rowVisualStart=Staff.Children.Count,rowHitStart=hits.Count,rowMeasureStart=measureHits.Count,rowBarStart=barHits.Count,rowIncomplete=incomplete,rowOverflow=overflow;
 for(int staff=0;staff<score.StaffCount;staff++){
 double top=StaffTop(row)+SystemOrigin(row)+StaffOffset(row,staff),bottom=top+40;string clef=score.ClefAt(staff,systems[row][0]);
 if(score.StaffCount>1){Label(score.Staves[staff].Name,22,top-39,10);if(staff==0&&score.GrandStaff&&score.StaffCount==2){Line(17,top,17,top+StaffOffset(row,1)+40,null,2);Label("⎧",1,top+3,34);Label("⎩",1,top+StaffOffset(row,1),34);}}
 string kind=StaffKind(staff);int lineCount=InstrumentRules.IsTab(kind)?InstrumentRules.Tuning(kind).Length:5;for(int k=0;k<lineCount;k++)Line(22,top+k*10,778,top+k*10);
 if(InstrumentRules.IsTab(kind))Label("TAB",25,top+5,16);else if(kind=="Drums")Label("Ⅱ",25,top+5,25);else DrawClef(clef,23,top,51);
 int[] sharp=PitchRules.SignaturePositions(clef,true),flat=PitchRules.SignaturePositions(clef,false);
 int rowKey=score.KeyAt(systems[row][0]);for(int k=0;k<(kind=="Standard"?Math.Abs(rowKey):0);k++){int step=(rowKey>0?sharp:flat)[k];Label(rowKey>0?"♯":"♭",60+k*11,bottom-step*5-13,19);}
 double meterX=65+Math.Abs(rowKey)*11;
 var rowMeter=score.MeterAt(systems[row][0]);if(!rowMeter.Hidden){Label(rowMeter.Numerator.ToString(),meterX,top-3,20);Label(rowMeter.Denominator.ToString(),meterX,top+17,20);}
 double start=meterX+34,w=(778-start)/systems[row].Length;
 var rowMeasures=systems[row];var natural=adaptive?EngravingLayout.Boundaries(rowMeasures.Select(m=>demands[m]).ToArray(),start,778):Enumerable.Range(0,rowMeasures.Length+1).Select(i=>start+i*w).ToArray();
 for(int i=0;i<rowMeasures.Length;i++)naturalBarPositions[rowMeasures[i]]=natural[i+1];
 var boundaries=EngravingLayout.OffsetBoundaries(natural,rowMeasures,score.BarOffsets);
 for(int col=0;col<rowMeasures.Length;col++){
 int mi=rowMeasures[col];double left=boundaries[col];double right=boundaries[col+1];double width=right-left;FlushDirectDrawing();directDrawing=false;DrawTrackedBar(mi,right,top,bottom);directDrawing=!printingVoices;DrawEnding(mi,left,right,top);barHits.Add((mi,right,top));measureHits.Add((mi,left,right,top,staff));
 if(mi==0&&score.PickupTicks>0)Label("Anacrusa",left+3,top-28,11,ScoreMuted);else Label((mi+(score.PickupTicks>0?0:1)).ToString(),left+3,top-28,11,ScoreMuted);
 if(col>0&&kind=="Standard"&&score.ClefAt(staff,mi)!=score.ClefAt(staff,mi-1)){DrawClef(score.ClefAt(staff,mi),left+2,top,34);left+=25;}
 if(col>0&&kind=="Standard"&&score.KeyAt(mi)!=score.KeyAt(mi-1)){
 int key=score.KeyAt(mi),oldKey=score.KeyAt(mi-1);var currentClef=score.ClefAt(staff,mi);
 var signs=PitchRules.SignaturePositions(currentClef,key>=0);
 var oldSigns=PitchRules.SignaturePositions(currentClef,oldKey>=0);
 int cancel=key==0||Math.Sign(key)!=Math.Sign(oldKey)?Math.Abs(oldKey):Math.Max(0,Math.Abs(oldKey)-Math.Abs(key));
 for(int j=0;j<cancel;j++)Label("♮",left+2+j*9,bottom-oldSigns[Math.Abs(oldKey)-cancel+j]*5-13,17);
 left+=cancel*9;
 for(int j=0;j<Math.Abs(key);j++)Label(key>0?"♯":"♭",left+2+j*9,bottom-signs[j]*5-13,17);
 left+=Math.Abs(key)*9+5;
 }
 
 if(mi>=measures.Count)continue;
 if(col>0&&score.MeterChanges.TryGetValue(mi,out var change)&&!change.Hidden){Label(change.Numerator.ToString(),left+2,top-3,16);Label(change.Denominator.ToString(),left+2,top+17,16);left+=24;}
 var ids=measures[mi].Where(i=>score.Notes[i].StaffIndex==staff).ToList();decimal sum=ids.GroupBy(i=>score.Notes[i].Voice).Select(g=>g.Max(i=>engravingEvents[i].Start+engravingEvents[i].Duration)).DefaultIfEmpty(0).Max();
 if(sum<score.CapacityAt(mi)-0.00000001m && ids.Count>0)incomplete++;if(sum>score.CapacityAt(mi)+0.00000001m)overflow++;
 // Measure diagnostics remain in the inspector, outside the musical notation.
 if(staff==0&&(mi==0||score.TempoChanges.ContainsKey(mi))){double tempoY=top-48;foreach(int idx in ids){var note=score.Notes[idx];if(note.Rest)continue;int highest=note.Step+Math.Max(0,(note.Chord??Array.Empty<int>()).DefaultIfEmpty(0).Max());double clearance=note.TupletActual>1?72:StemUp(note)&&note.Duration!=1?53:22;tempoY=Math.Min(tempoY,bottom-highest*5-clearance);}Label("♩ = "+score.TempoAt(mi),left+3,Math.Min(top-72,tempoY-18),12,ScoreMuted);}
 var positions=VoicePositions(ids,mi,left,right);
 for(int j=0;j<ids.Count;j++){
 int i=ids[j];var n=score.Notes[i];double x=positions[j],y=n.Rest?top+20+(drawingPolyphonic?(n.Voice%2==0?12:-12):0):bottom-n.Step*5;
 Brush ink=printingVoices?Brushes.Black:i==playing?Brushes.MediumSeaGreen:(i==selected||multi.Contains(i))?SelectionInk:VoiceInk(n);if(!n.Rest&&InstrumentRules.IsTab(kind))y=top+(Math.Clamp(n.TabString,1,lineCount)-1)*10;else if(!n.Rest&&kind=="Drums")y=bottom-InstrumentRules.DrumStep(n.DrumPitch)*5;hits.Add((i,x,y));bool faded=!printingVoices&&i==dragIndex;if(faded){FlushDirectDrawing();directDrawing=false;}int firstVisual=Staff.Children.Count;
 if(!n.Rest&&n.LocalClef!=null&&(j==0||score.ClefOf(score.Notes[ids[j-1]])!=score.ClefOf(n)))DrawClef(n.LocalClef,x-22,top,34);
 if(n.Rest){if(n.Duration<=2)Rect(x-6,n.Duration==1?top+10:top+15,12,5,ink);else Label(n.Duration==4?"𝄽":n.Duration==8?"𝄾":n.Duration==16?"𝄿":n.Duration==32?"𝅀":"𝅁",x-8,y-22,30,ink,"Segoe UI Symbol");}
 else if(InstrumentRules.IsTab(kind)){Rect(x-8,y-8,16,16,ScorePaper);Label(n.Fret.ToString(),x-6,y-10,14,ink);if(n.Duration!=1&&!beamMembers.Contains(i)){Line(x+7,y,x+7,top-12,ink,1.2);for(int d=n.Duration,jj=0;d>=8;d/=2,jj++)Line(x+7,top-12+jj*5,x+15,top-4+jj*5,ink,1.3);}}
 else if(kind=="Drums"){if(n.Head!=null&&n.Head!=new NoteHeadSpec()){DrawStyledHead(n,0,x,y,12,8,ink);}else if(InstrumentRules.Cymbal(n.DrumPitch)){Line(x-5,y-4,x+5,y+4,ink,1.7);Line(x-5,y+4,x+5,y-4,ink,1.7);}else{DrawHead(x+.5,y,11,8,ink);}if(n.Duration!=1&&!beamMembers.Contains(i)){Line(x+5,y,x+5,y-32,ink,1.3);for(int d=n.Duration,jj=0;d>=8;d/=2,jj++)Line(x+5,y-32+jj*5,x+13,y-24+jj*5,ink,1.3);}}
 else {
 var chordSteps=(n.Chord??Array.Empty<int>()).Select(o=>n.Step+o).Append(n.Step).ToArray();
 for(int k=-2;k>=chordSteps.Min();k-=2)Line(x-10,bottom-k*5,x+10,bottom-k*5,ink);
 for(int k=10;k<=chordSteps.Max();k+=2)Line(x-10,bottom-k*5,x+10,bottom-k*5,ink);
 var accidentalColumns=EngravingLayout.AccidentalColumns((n.ChordAccidentals?.Keys??Enumerable.Empty<int>()).Select(o=>n.Step+o).Concat(n.Accidental!=0?new[]{n.Step}:Array.Empty<int>()));
 if(n.Accidental!=0)Label(PitchRules.Symbol(n.Accidental),x-19-11*accidentalColumns.GetValueOrDefault(n.Step),y-13,18,ink);
 bool headStemUp=EffectiveHeadStemUp(n,i);DrawStyledHead(n,0,x+ChordHeadShift(n,0,headStemUp),y,n.Grace?8:n.Duration==1?15:12,n.Grace?5:8,ink);
 foreach(int offset in n.Chord??Array.Empty<int>()){double cy=y-offset*5;if(n.ChordAccidentals!=null&&n.ChordAccidentals.TryGetValue(offset,out int ca))Label(PitchRules.Symbol(ca==0?2:ca==2?3:ca),x-20-11*accidentalColumns.GetValueOrDefault(n.Step+offset),cy-13,18,ink);DrawStyledHead(n,offset,x+ChordHeadShift(n,offset,headStemUp),cy,12,8,ink);}
 if(n.Duration!=1&&!beamMembers.Contains(i)){bool up=StemUp(n);var offsets=n.Chord??Array.Empty<int>();double high=y-5*Math.Max(0,offsets.DefaultIfEmpty(0).Max()),low=y-5*Math.Min(0,offsets.DefaultIfEmpty(0).Min());var contact=StemContact(n,x,y,up);double sx=contact.X,end=up?high-32:low+32;Line(sx,contact.Y,sx,end,ink,1.3);for(int flag=0,d=n.Duration;d>=8;d/=2,flag++)Line(sx,end+(up?flag*6:-flag*6),sx+10,end+(up?flag*6+10:-flag*6-10),ink,1.4);}
 }
 DrawAnnotations(n,x,y,top,ink);if(n.Dotted||n.DoubleDotted)Rect(x+9,y-1.5,3,3,ink);if(n.DoubleDotted)Rect(x+15,y-1.5,3,3,ink);if(n.Dynamic!="mf")Label(n.Dynamic,x-5,top+45,13,ink);if(n.Articulation=="Staccato")Rect(x-1,y+10,3,3,ink);else if(n.Articulation=="Tenuto")Line(x-5,y+11,x+5,y+11,ink);else if(n.Articulation=="Acento")Label(">",x-5,y+5,14,ink);
 if(n.Grace&&!n.Rest){Line(x-5,y-12,x+10,y-24,ink,1.2);}
 if(faded){for(int v=firstVisual;v<Staff.Children.Count;v++)Staff.Children[v].Opacity=.3;directDrawing=true;}
 }
 }
 }
 FlushDirectDrawing();
 TrackVirtualElements(rowVisualStart,rowPageIndices[row]);
 if(!printingVoices&&dragIndex<0)systemRenderCache[row]=new CachedSystem(Enumerable.Range(rowVisualStart,Staff.Children.Count-rowVisualStart).Select(k=>Staff.Children[k]).ToArray(),hits.Skip(rowHitStart).ToArray(),measureHits.Skip(rowMeasureStart).ToArray(),barHits.Skip(rowBarStart).ToArray(),rowSet.Where(naturalBarPositions.ContainsKey).ToDictionary(k=>k,k=>naturalBarPositions[k]),rowSet.Where(barVisuals.ContainsKey).ToDictionary(k=>k,k=>barVisuals[k]),incomplete-rowIncomplete,overflow-rowOverflow,selectionKey,renderKey);
 }foreach(int obsolete in systemRenderCache.Keys.Where(k=>k>=rows).ToArray())systemRenderCache.Remove(obsolete);FlushDirectDrawing();lastLayoutMs=layoutDone;lastSystemsMs=renderClock.Elapsed.TotalMilliseconds-layoutDone;directDrawing=false;DrawLegatoCurves();BuildHitIndex();directDrawing=!printingVoices;DrawBeams();DrawTuplets();
 }finally{FlushDirectDrawing();directDrawing=false;drawingPens.Clear();}
 RefreshEditorStatus();DrawPendingTuplet();
 MeasureInfo.Text=$"{measures.Count} compases usados\n{incomplete} incompletos\n{overflow} con exceso";
 SelectionInfo.Text=selected>=0 && selected<score.Notes.Count?$"Elemento {selected+1}\nFigura 1/{score.Notes[selected].Duration}\n"+(score.Notes[selected].Rest?"Silencio":$"Posición {score.Notes[selected].Step}"):"Sin selección";
 if(!printingVoices){lastOverlayMs=Math.Max(0,renderClock.Elapsed.TotalMilliseconds-lastLayoutMs-lastSystemsMs);lastVisualCount=Staff.Children.Count;fullDrawCount++;activePageCount=editorPageCount;double beforeViewport=renderClock.Elapsed.TotalMilliseconds;UpdateVirtualPages();lastDrawMilliseconds=renderClock.Elapsed.TotalMilliseconds;lastViewportMs=lastDrawMilliseconds-beforeViewport;UpdateRenderDiagnostics();}
 }
 int Acc()=>Accidental.SelectedIndex switch{1=>1,2=>-1,3=>2,4=>3,5=>-2,_=>0};
 Note Make(int step)=>new(step,duration,restMode,DotMode.IsChecked==true,Acc(),DoubleDotted:DoubleDotMode.IsChecked==true,Voice:activeVoice,StaffIndex:activeStaff,TabString:activeString,Fret:activeFret,DrumPitch:activeDrum,Head:CurrentNotehead());
 void Insert(int step){var n=Make(step);int m=VoiceTimeline.NextMeasure(score,activeVoice,n.Ticks,activeStaff);if(m>=AvailableMeasures||!VoiceTimeline.Fits(score,m,activeVoice,n.Ticks,activeStaff)){Status.Text="Confirmá y agregá otro pentagrama o revisá la duración.";return;}Remember();VoiceTimeline.Pin(score);score.Notes.Add(n with{Measure=m});selected=score.Notes.Count-1;Draw();}
 void InsertAtEnd(object s,RoutedEventArgs e)=>Insert(4);
 void StaffDown(object s,MouseButtonEventArgs e){CloseRadial();var p=e.GetPosition(Staff);if(directTupletButton!=null){EnterDirectTuplet(p);return;}if(linkMode!=0){PickLink(p);return;}if(insertMeasurePick&&!AdaptiveLayout){InsertMeasureInSystem(p);return;}if(insertMeasurePick){PlaceNewMeasure(p);return;}if(barPick){PlaceManualBar(p);return;}if(FindBar(p)<0&&ChordInput.IsChecked!=true&&!tupletPick&&!Keyboard.Modifiers.HasFlag(ModifierKeys.Control)&&selected>=0&&selected<score.Notes.Count&&hits.Any(h=>h.Index==selected&&(p-new Point(h.X,h.Y)).Length<=22)){multi.Clear();dragIndex=selected;dragStart=p;Staff.CaptureMouse();Draw();return;}var bar=FindBar(p);if(bar>=0){if(adaptiveFinalBars.Contains(bar)){Status.Text="La barra final del sistema es fija.";return;}BeginBarDrag(bar,p);return;}if(tupletPick){PickTuplet(p);return;}if(Keyboard.Modifiers.HasFlag(ModifierKeys.Control)){ToggleMulti(p);return;}multi.Clear();if(SelectMode.IsChecked==true){selected=-1;double best=22;foreach(var h in hits){double d=(p-new Point(h.X,h.Y)).Length;if(d<best){best=d;selected=h.Index;}}dragIndex=selected;dragStart=p;if(dragIndex>=0)Staff.CaptureMouse();Draw();return;}InsertAtPoint(p);}
 void StaffUp(object s,MouseButtonEventArgs e){if(dragBar>=0){int b=dragBar;dragBar=-1;if(Math.Abs(e.GetPosition(Staff).X-dragStart.X)>3)CommitBar(b,BarDragX(e.GetPosition(Staff)));Staff.ReleaseMouseCapture();Draw();return;}int index=dragIndex;if(index<0)return;dragIndex=-1;if(index>=0&&index<score.Notes.Count&&(e.GetPosition(Staff)-dragStart).Length>3){MoveAtPoint(index,e.GetPosition(Staff),dragStart);}Staff.ReleaseMouseCapture();Draw();}
 void LostCapture(object s,MouseEventArgs e){bool redraw=dragIndex>=0||dragBar>=0;dragIndex=-1;dragBar=-1;ClearDragPreview();ClearBarPreview();if(redraw)Draw();}
 void Duration(object s,RoutedEventArgs e){duration=int.Parse((string)((Button)s).Tag);ClearGhost();RefreshEditorStatus();}
 void ApplyNote(object s,RoutedEventArgs e){if(selected<0)return;var old=score.Notes[selected];var replacement=Make(old.Step) with {Chord=restMode?null:old.Chord,Head=old.Head,ChordHeads=restMode?null:old.ChordHeads,ChordAccidentals=restMode?null:old.ChordAccidentals,Dynamic=old.Dynamic,Articulation=old.Articulation,Tie=old.Tie,Slur=old.Slur,Lyric=old.Lyric,Harmony=old.Harmony,Ornament=old.Ornament,Fermata=old.Fermata,StemDirection=old.StemDirection,BeamMode=old.BeamMode,Voice=old.Voice,StaffIndex=old.StaffIndex,TabString=old.TabString,Fret=old.Fret,DrumPitch=old.DrumPitch,Measure=old.Measure,Horizontal=old.Horizontal,TupletActual=old.TupletActual,TupletNormal=old.TupletNormal,TupletGroup=old.TupletGroup};if(!TryReplaceNote(selected,replacement))return;Draw();}
 void DeleteSelected(object s,RoutedEventArgs e){DeleteNotes(multi.Count>0?multi.ToArray():new[]{selected});}
 void Transpose(object s,RoutedEventArgs e){Move(int.Parse((string)((Button)s).Tag));}
 void Move(int delta){if(selected<0||score.Notes[selected].Rest)return;Remember();var n=score.Notes[selected];score.Notes[selected]=n with{Step=Math.Clamp(n.Step+delta,-8,16)};Draw();}
 void Undo(object s,RoutedEventArgs e){if(undo.Count==0)return;redo.Push(Snapshot());TrimHistory(redo);Restore(undo.Pop());}
 void Redo(object s,RoutedEventArgs e){if(redo.Count==0)return;PushUndo();Restore(redo.Pop());}
 void TitleChanged(object s,TextChangedEventArgs e){if(!sync&&ScoreTitle!=null&&score.Title!=ScoreTitle.Text){Remember();score.Title=ScoreTitle.Text;if(editorPageTitle!=null)editorPageTitle.Text=score.Title;}}
 void ApplySettings(object s,RoutedEventArgs e){var m=Meter.Text.Split('/');if(m.Length!=2||!int.TryParse(m[0],out int n)||!int.TryParse(m[1],out int d)||n<1||n>32||!Durations.Contains(d)||!int.TryParse(KeySignature.Text,out int k)||Math.Abs((long)k)>7||!int.TryParse(Tempo.Text,out int t)||t<20||t>400){MessageBox.Show("Compás, armadura o tempo inválido.");return;}Remember();score.Numerator=n;score.Denominator=d;if(score.PickupTicks>=score.Capacity)score.PickupTicks=0;PickupBox.Text=(score.PickupTicks/64m).ToString();score.Key=k;score.Tempo=t;score.KeyChanges.Remove(0);score.TempoChanges.Remove(0);Draw();}
 bool Confirm(){if(!dirty)return true;var a=MessageBox.Show("¿Guardar los cambios?", "Notarium",MessageBoxButton.YesNoCancel);return a==MessageBoxResult.No||(a==MessageBoxResult.Yes&&Save(false));}
 void Reset(Score next,string? file){systemRenderCache.Clear();cachedScore=null;ClearRecovery();ResetEditState();activeVoice=1;if(VoiceSelector!=null)VoiceSelector.SelectedIndex=0;CloseRadial();StopPlayback();score=next;score.Staves??=new();activeStaff=0;score.ConfirmedSystems=Math.Max(1,score.ConfirmedSystems);score.BarOffsets??=new();score.BarStyles??=new();score.Endings??=new();score.RepeatCounts??=new();path=file;selected=-1;undo.Clear();redo.Clear();dirty=false;Sync();Draw();}
 void NewScore(object s,RoutedEventArgs e){if(Confirm())Reset(new(),null);}
 void OpenScore(object s,RoutedEventArgs e){if(!Confirm())return;var d=new OpenFileDialog{Filter="Partitura Notarium (*.notarium)|*.notarium"};if(d.ShowDialog()!=true)return;OpenScorePath(d.FileName);}
 internal void OpenScorePath(string file){try{var loaded=JsonSerializer.Deserialize<Score>(File.ReadAllText(file))??throw new InvalidDataException();ScoreValidation.Validate(loaded);Reset(loaded,file);}catch(Exception ex){MessageBox.Show(this,ex.Message,"Notarium",MessageBoxButton.OK,MessageBoxImage.Warning);}}
 bool Save(bool asNew){string? target=path;if(target==null||asNew){var d=new SaveFileDialog{Filter="Partitura Notarium (*.notarium)|*.notarium",DefaultExt=".notarium"};if(d.ShowDialog()!=true)return false;target=d.FileName;}try{ScoreValidation.Validate(score);WriteScoreAtomic(target);path=target;dirty=false;ClearRecovery();RefreshEditorStatus();return true;}catch(Exception ex){MessageBox.Show(ex.Message);return false;}}
 void SaveScore(object s,RoutedEventArgs e)=>Save(false);
 void SaveAs(object s,RoutedEventArgs e)=>Save(true);
 void ClosingWindow(object? s,System.ComponentModel.CancelEventArgs e){e.Cancel=!Confirm();if(!e.Cancel){recoveryTimer.Stop();ClearRecovery();recovery.Dispose();StopPlayback();ReleaseMidi();}}
 void ZoomChanged(object s,RoutedPropertyChangedEventArgs<double> e){if(PaperScale!=null){PaperScale.ScaleX=PaperScale.ScaleY=e.NewValue;QueueVirtualPages();}}
 void Keys(object s,KeyEventArgs e){if(e.Key==Key.Escape){CancelDirectTuplet();linkMode=0;linkStart=-1;insertMeasurePick=false;barPick=false;dragIndex=-1;dragBar=-1;ClearDragPreview();ClearBarPreview();Staff.ReleaseMouseCapture();multi.Clear();CloseRadial();tupletPick=false;tupletStart=-1;Draw();return;}if(Keyboard.Modifiers==ModifierKeys.Control){if(Keyboard.FocusedElement is TextBox && e.Key is Key.A or Key.C or Key.V)return;switch(e.Key){case Key.A:SelectAllNotes();break;case Key.C:CopyMulti();break;case Key.V:PasteMulti();break;case Key.S:Save(false);break;case Key.O:OpenScore(this,e);break;case Key.N:NewScore(this,e);break;case Key.Z:Undo(this,e);break;case Key.Y:Redo(this,e);break;default:return;}e.Handled=true;}else if(Keyboard.FocusedElement is not TextBox && Keyboard.FocusedElement is not ComboBox){switch(e.Key){case Key.Delete:DeleteSelected(this,e);break;case Key.Up:Move(1);break;case Key.Down:Move(-1);break;default:return;}e.Handled=true;}}
 void Theme(object s,RoutedEventArgs e){ApplyEditorialTheme(!dark);try{var file=ThemePath;System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(file)!);System.IO.File.WriteAllText(file,dark?"dark":"light");}catch(System.IO.IOException){}catch(UnauthorizedAccessException){}}
 string ThemePath=>System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Notarium","theme.txt");
 void LoadEditorialTheme(){bool preferred=true;try{if(System.IO.File.Exists(ThemePath))preferred=System.IO.File.ReadAllText(ThemePath).Trim()=="dark";}catch(System.IO.IOException){}catch(UnauthorizedAccessException){}ApplyEditorialTheme(preferred);}
 Brush SelectionInk=>(Brush)Resources["AccentBrush"];
 Brush ScoreInk=>printingVoices?Brushes.Black:(Brush)Resources["ScoreInkBrush"];
 Brush ScorePaper=>printingVoices?Brushes.White:(Brush)Resources["PaperBrush"];
 Brush ScoreMuted=>printingVoices?Brushes.DimGray:(Brush)Resources["MutedBrush"];
 readonly Dictionary<string,FontFamily> fontCache=new();
 FontFamily CachedFont(string name){if(!fontCache.TryGetValue(name,out var font))fontCache[name]=font=new FontFamily(name);return font;}
 void ApplyEditorialTheme(bool value){dark=value;SetBrush("WindowBrush",dark?"#151414":"#EDE8E0");SetBrush("TextBrush",dark?"#F0E5D6":"#29241F");SetBrush("HeaderBrush",dark?"#1B1918":"#F8F4ED");SetBrush("PanelBrush",dark?"#211E1C":"#F5F0E9");SetBrush("ButtonBrush",dark?"#2B2724":"#FFFCF7");SetBrush("BorderBrush",dark?"#4A4037":"#D8CFC3");SetBrush("AccentBrush",dark?"#F4A74B":"#A8580B");SetBrush("HoverBrush",dark?"#3C2D20":"#F9E5CD");SetBrush("PressedBrush",dark?"#5D3C21":"#F0CFA8");SetBrush("PaperBrush",dark?"#191817":"#FFFCF6");SetBrush("ScoreInkBrush",dark?"#F3E9D6":"#26211D");SetBrush("MutedBrush",dark?"#B8AB9A":"#776B5E");ThemeButton.Content=dark?"☀ Claro":"☾ Oscuro";Draw();}
 void SetBrush(string key,string color){Resources[key]=new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));}
 int playing=-1; bool paused=false; CancellationTokenSource? playback; MidiPlayer? midi; int resumeIndex;
 string? lastAudioFailure;
 MidiPlayer Audio(){var player=midi??=new MidiPlayer();lastAudioFailure=null;return player;}
 void ReportAudioFailure(Exception ex,bool explicitRequest){ReleaseMidi();bool first=lastAudioFailure==null;lastAudioFailure=ex.Message;Status.Text="Audio no disponible · Reproducir para reintentar";if(explicitRequest||first)MessageBox.Show(ex.Message,"Audio");}
 void ReleaseMidi(){var old=midi;midi=null;old?.Dispose();}
 CancellationTokenSource? previewSource;
 void CancelPreview(){var old=previewSource;previewSource=null;if(old!=null){old.Cancel();midi?.Silence();}}
 async Task PreviewNotes(int[] pitches,int velocity,int channel,int program,int volume,int milliseconds){if(lastAudioFailure!=null){Status.Text="Audio no disponible · Reproducir para reintentar";return;}CancelPreview();var source=new CancellationTokenSource();previewSource=source;try{var p=Audio();p.Program(program,channel);p.Volume(volume,channel);foreach(int pitch in pitches)p.On(pitch,velocity,channel);await Task.Delay(milliseconds,source.Token);if(ReferenceEquals(previewSource,source))foreach(int pitch in pitches)p.Off(pitch,channel);}catch(OperationCanceledException){}catch(Exception ex){ReportAudioFailure(ex,false);}finally{if(ReferenceEquals(previewSource,source))previewSource=null;source.Dispose();}}
 int Pitch(int step,int accidental){int baseD=PitchRules.Baseline(score.ClefAt(activeStaff));int d=baseD+step;int degree=((d%7)+7)%7;int octave=(int)Math.Floor(d/7.0);int[] semis={0,2,4,5,7,9,11};int[] sharp={3,0,4,1,5,2,6},flat={6,2,5,1,4,0,3};int shift=accidental!=0?PitchRules.Explicit(accidental):score.Key>0&&sharp.Take(score.Key).Contains(degree)?1:score.Key<0&&flat.Take(-score.Key).Contains(degree)?-1:0;return Math.Clamp(12+octave*12+semis[degree]+shift,0,127);}
 Dictionary<int,Dictionary<int,int>> resolved=new();
 int[] Pitches(Note n){if(n.Rest)return Array.Empty<int>();string kind=StaffKind(n.StaffIndex);if(InstrumentRules.IsTab(kind))return new[]{InstrumentRules.TabPitch(kind,n.TabString,n.Fret)};if(kind=="Drums")return new[]{n.DrumPitch};int index=noteReferenceIndices.GetValueOrDefault(n,-1);if(index>=0&&resolved.TryGetValue(index,out var p))return p.Select(v=>PitchRules.Midi(score.ClefOf(n),v.Key,v.Value)).Distinct().OrderBy(v=>v).ToArray();return n.Rest?Array.Empty<int>():new[]{Pitch(n.Step,n.Accidental)};}
 bool ValidTie(int a,int b)=>score.Notes[a].StaffIndex==score.Notes[b].StaffIndex&&score.Notes[a].Voice==score.Notes[b].Voice&&!score.Notes[a].Rest&&!score.Notes[b].Rest&&Pitches(score.Notes[a]).SequenceEqual(Pitches(score.Notes[b]));
 int Velocity(Note n)=>n.Dynamic switch{"pp"=>40,"p"=>55,"f"=>100,"ff"=>120,_=>80};
 async void Play(object s,RoutedEventArgs e){if(playback!=null)return;await PlayVoices();}
 void Pause(object s,RoutedEventArgs e){if(playback==null)return;paused=true;CapturePausePosition();playback.Cancel();playback=null;midi?.Silence();playing=-1;Draw();}
 void Stop(object s,RoutedEventArgs e){StopPlayback();Draw();}
 void StopPlayback(){CancelPreview();playback?.Cancel();playback=null;ReleaseMidi();playing=-1;paused=false;resumeIndex=0;polyResumeTime=0;playbackClock=null;}
 void ApplyChord(object s,RoutedEventArgs e){if(selected<0||score.Notes[selected].Rest)return;var values=ChordBox.Text.Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);var ints=new List<int>();foreach(string v in values){if(!int.TryParse(v,out int i)||i==0||i< -14||i>14||ints.Count>=8){MessageBox.Show("Usá hasta ocho intervalos entre -14 y 14, separados por comas.");return;}ints.Add(i);}Remember();score.Notes[selected]=ChordMelody.MelodyStem(score.Notes[selected]) with{Chord=ints.Distinct().ToArray(),ChordHeads=score.Notes[selected].ChordHeads?.Where(v=>ints.Contains(v.Key)).ToDictionary(v=>v.Key,v=>v.Value)};Draw();}
 void ClearChord(object s,RoutedEventArgs e){if(selected<0)return;Remember();score.Notes[selected]=score.Notes[selected] with{Chord=null,ChordHeads=null};Draw();}
 void ApplyExpression(object s,RoutedEventArgs e){if(selected<0)return;Remember();score.Notes[selected]=score.Notes[selected] with{Dynamic=((ComboBoxItem)DynamicBox.SelectedItem).Content.ToString()!,Articulation=((ComboBoxItem)ArticulationBox.SelectedItem).Content.ToString()!,Tie=TieBox.IsChecked==true,Slur=SlurBox.IsChecked==true};Draw();}
 void InsertBefore(object s,RoutedEventArgs e){if(selected<0)return;var old=score.Notes[selected];var ev=VoiceTimeline.Build(score).First(v=>v.Index==selected);var n=Make(old.Step) with{Voice=old.Voice,StaffIndex=old.StaffIndex,Measure=ev.Measure};if(!VoiceTimeline.Fits(score,ev.Measure,old.Voice,n.Ticks,old.StaffIndex))return;Remember();VoiceTimeline.Pin(score);score.Notes.Insert(selected,n);Draw();}
 void TogglePanels(object s,RoutedEventArgs e){var v=LeftPanel.Visibility==Visibility.Visible?Visibility.Collapsed:Visibility.Visible;LeftPanel.Visibility=RightPanel.Visibility=v;}
 void BuildPiano(){string[] names={"Do","Re","Mi","Fa","Sol","La","Si"};for(int d=28;d<42;d++){int step=d-(score.Clef=="Fa"?18:score.Clef=="Do"?24:30);int absolute=d;var b=new Button{Content=names[d%7]+(d/7),Width=48,Height=48,ToolTip="Insertar y escuchar"};b.Click+=async(_,_)=>{int relative=absolute-PitchRules.Baseline(score.ClefAt(activeStaff));if(relative< -8||relative>16)return;Insert(relative);try{int channel=score.StaffCount>1?(activeStaff>=9?activeStaff+1:activeStaff):activeVoice-1;int program=score.StaffCount>1?score.Staves[activeStaff].Program:VoiceProgram(activeVoice-1);int pitch=Pitch(relative,Acc());if(playback==null)await PreviewNotes(new[]{pitch},85,channel,program,VoiceVolume(activeVoice-1),180);}catch(Exception ex){MessageBox.Show(ex.Message,"Audio");}};Piano.Children.Add(b);}}
 bool restMode;
 readonly List<(System.Windows.Controls.Primitives.ToggleButton Button,int Duration,bool IsRest)> figureButtons=new();
 void BuildFigures(){
 string[] names={"Redonda","Blanca","Negra","Corchea","Semicorchea","Fusa","Semifusa"};
 for(int i=0;i<Durations.Length;i++){
 int d=Durations[i];
 foreach(bool rest in new[]{false,true}){
 var b=new System.Windows.Controls.Primitives.ToggleButton{Width=52,Height=40,Margin=new Thickness(2),Padding=new Thickness(3),ToolTip=(rest?"Silencio de ":"")+names[i].ToLowerInvariant()};
 System.Windows.Automation.AutomationProperties.SetName(b,(rest?"Silencio de ":"")+names[i]);
 b.SetResourceReference(Control.ForegroundProperty,"TextBrush");
 b.SetResourceReference(Control.BackgroundProperty,"ButtonBrush");
 b.Content=FigureIcon(d,rest);
 b.Click+=(_,_)=>{duration=d;restMode=rest;RefreshFigures();ClearGhost();RefreshEditorStatus();};
 figureButtons.Add((b,d,rest));FigurePalette.Children.Add(b);
 }}
 RefreshFigures();
 }
 void RefreshFigures(){foreach(var item in figureButtons)item.Button.IsChecked=item.Duration==duration&&item.IsRest==restMode;}
 FrameworkElement FigureIcon(int d,bool rest){
 var canvas=new Canvas{Width=36,Height=36};
 void AddOutline(Shape s){s.SetBinding(Shape.StrokeProperty,new System.Windows.Data.Binding("Foreground"){RelativeSource=new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.FindAncestor,typeof(System.Windows.Controls.Primitives.ToggleButton),1)});canvas.Children.Add(s);}
 void Stroke(double x,double y,double x2,double y2,double width=1.8){AddOutline(new Line{X1=x,Y1=y,X2=x2,Y2=y2,StrokeThickness=width,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round});}
 void FillShape(Shape s,double x,double y){s.SetBinding(Shape.FillProperty,new System.Windows.Data.Binding("Foreground"){RelativeSource=new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.FindAncestor,typeof(System.Windows.Controls.Primitives.ToggleButton),1)});Canvas.SetLeft(s,x);Canvas.SetTop(s,y);canvas.Children.Add(s);}
 if(!rest){
 var head=new Ellipse{Width=d==1?19:14,Height=9,StrokeThickness=2,RenderTransform=new RotateTransform(d==1?0:-18,7,4)};
 Canvas.SetLeft(head,d==1?8:6);Canvas.SetTop(head,d==1?14:24);
 if(d>=4)head.SetBinding(Shape.FillProperty,new System.Windows.Data.Binding("Foreground"){RelativeSource=new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.FindAncestor,typeof(System.Windows.Controls.Primitives.ToggleButton),1)});
 AddOutline(head);
 if(d!=1)Stroke(19,28,19,4);
 for(int j=0,n=d;n>=8;n/=2,j++){var geo=new PathGeometry();var fig=new PathFigure{StartPoint=new Point(19,4+j*5)};fig.Segments.Add(new BezierSegment(new Point(20,9+j*5),new Point(34,9+j*5),new Point(26,17+j*5),true));geo.Figures.Add(fig);AddOutline(new System.Windows.Shapes.Path{Data=geo,StrokeThickness=2});}
 }else if(d<=2){
 Stroke(4,16,32,16,1);
 FillShape(new Rectangle{Width=18,Height=6},9,d==1?16:10);
 }else if(d==4){
 var geo=Geometry.Parse("M 20,3 L 13,11 L 23,19 L 14,25 Q 10,29 19,33 Q 13,26 25,25 L 17,17 L 23,10 Z");
 var p=new System.Windows.Shapes.Path{Data=geo};FillShape(p,0,0);
 }else{
 int flags=0;for(int n=d;n>=8;n/=2)flags++;
 double top=flags==4?3:6;
 Stroke(25,top,14,33,2);
 for(int j=0;j<flags;j++){double y=top+j*6;FillShape(new Ellipse{Width=7,Height=7},8+j*1.5,y);var geo=new PathGeometry();var fig=new PathFigure{StartPoint=new Point(12+j*1.5,y+6)};fig.Segments.Add(new QuadraticBezierSegment(new Point(17+j,y+9),new Point(25-j*2,y+1),true));geo.Figures.Add(fig);AddOutline(new System.Windows.Shapes.Path{Data=geo,StrokeThickness=1.6});}
 }
 return canvas;
 }
}

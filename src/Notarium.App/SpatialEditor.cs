using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 int systemRows=1,dragBar=-1;
 readonly List<(int Index,double X,double Top)> barHits=new();
 readonly List<(int Index,double Left,double Right,double Top,int Staff)> measureHits=new();
 FrameworkElement? ghost;
 readonly List<Line> ghostLedgerLines=new();
 void ClearGhost(){if(ghost!=null){Staff.Children.Remove(ghost);ghost=null;}foreach(var line in ghostLedgerLines)Staff.Children.Remove(line);ghostLedgerLines.Clear();}
 void PreviewLedger(double x,double bottom,int step){
 void Add(int k){var line=new Line{X1=x-10,X2=x+10,Y1=bottom-k*5,Y2=bottom-k*5,Stroke=SelectionInk,StrokeThickness=1.2,Opacity=.65,IsHitTestVisible=false};ghostLedgerLines.Add(line);Staff.Children.Add(line);}
 for(int k=-2;k>=step;k-=2)Add(k);
 for(int k=10;k<=step;k+=2)Add(k);
 }
 double BarX(int i,double start,double w,int col,int count){if(col==count-1)return 778;double offset=score.BarOffsets.TryGetValue(i,out var v)&&double.IsFinite(v)?Math.Clamp(v,-w*.25,w*.25):0;return start+(col+1)*w+offset;}
 void DrawBar(int i,double x,double top,double bottom){
 string style=score.BarStyles.TryGetValue(i,out var v)?v:"Simple";
 if(style=="Discontinua"){for(double y=top;y<bottom;y+=8)Line(x,y,x,Math.Min(y+4,bottom));return;}
 if(style=="Simple"){Line(x,top,x,bottom,null,1.2);return;}
 bool left=style=="Fin repetición"||style=="Ambas repeticiones",right=style=="Inicio repetición"||style=="Ambas repeticiones";
 Line(x-3,top,x-3,bottom,null,right?3:1.2);Line(x+3,top,x+3,bottom,null,left||style=="Final"?3:1.2);
 foreach(double dx in new[]{-10.0,10.0})if(dx<0?left:right){foreach(double dy in new[]{15.0,25.0}){var dot=new Ellipse{Width=4,Height=4,Fill=ScoreInk,IsHitTestVisible=false};Canvas.SetLeft(dot,x+dx-2);Canvas.SetTop(dot,top+dy-2);Staff.Children.Add(dot);}}
 }
 int FindBar(Point p){foreach(var b in barHits)if(Math.Abs(p.X-b.X)<=7&&p.Y>=b.Top-5&&p.Y<=b.Top+45)return b.Index;return -1;}
 void CommitBar(int i,double x){if(adaptiveFinalBars.Contains(i))return;double offset=ConstrainBar(i,x)-naturalBarPositions[i];if(Math.Abs(score.BarOffsets.GetValueOrDefault(i)-offset)<.01)return;Remember();score.BarOffsets[i]=offset;}
 bool CanAppend(Note n){var ms=Measures();decimal sum=ms[^1].Sum(i=>score.Notes[i].Ticks);return n.Ticks<=score.CapacityAt(sum+n.Ticks>score.CapacityAt(ms.Count-1)+MeasureLayout.Epsilon?ms.Count:ms.Count-1)&&(ms.Count<AvailableMeasures||sum+n.Ticks<=score.CapacityAt(ms.Count-1)+MeasureLayout.Epsilon);}
 void AddSystem(object s,RoutedEventArgs e){
 int slots=AvailableMeasures;if(slots>=10001)return;Remember();
 int count=Math.Min(10001-slots,score.FixedMeasuresPerSystem);
 score.MinimumMeasures=slots+count;
 if(AdaptiveLayout){score.SystemBreaks.Add(slots);}else{score.ConfirmedSystems=systemRows+1;score.SystemMeasureCounts[systemRows]=count;}
 Draw();
 }
 bool Locate(Point p,out int measure,out int step){measure=-1;step=0;foreach(var m in measureHits){if(p.X<m.Left+10||p.X>m.Right-10||p.Y<m.Top-40||p.Y>m.Top+80)continue;measure=m.Index;activeStaff=m.Staff;step=(int)Math.Round((m.Top+40-p.Y)/5);return step>=-8&&step<=16;}return false;}
 void StaffMove(object s,MouseEventArgs e){var p=e.GetPosition(Staff);if(ghost!=null&&dragBar<0&&dragIndex<0&&!barPick&&!insertMeasurePick&&linkMode==0&&!tupletPick&&SelectMode.IsChecked!=true&&FindBar(p)<0&&Locate(p,out int sameMeasure,out int sameStep)){var same=measureHits.First(v=>v.Index==sameMeasure&&v.Staff==activeStaff);double yy=(restMode?same.Top+20:same.Top+40-sameStep*5)-4;if(Math.Abs(Canvas.GetTop(ghost)-yy)<.01){Canvas.SetLeft(ghost,p.X-6);foreach(var line in ghostLedgerLines){line.X1=p.X-10;line.X2=p.X+10;}return;}}ClearGhost();if(barPick||insertMeasurePick||linkMode!=0){Staff.Cursor=Cursors.Cross;return;}if(dragBar>=0){Staff.Cursor=Cursors.SizeWE;UpdateBarPreview(p);return;}if(dragIndex>=0){Staff.Cursor=Cursors.SizeAll;UpdateDragPreview(p);return;}if(FindBar(p)>=0){Staff.Cursor=Cursors.SizeWE;return;}Staff.Cursor=Cursors.Arrow;if(tupletPick||SelectMode.IsChecked==true||!Locate(p,out int measure,out int step))return;var m=measureHits.First(v=>v.Index==measure&&v.Staff==activeStaff);if(!restMode&&StaffKind(activeStaff)=="Standard")PreviewLedger(p.X,m.Top+40,step);var preview=Make(step) with{Measure=measure};ghost=restMode?new Ellipse{Width=12,Height=8,Fill=SelectionInk,IsHitTestVisible=false}:new ScoreDrawingHost(HeadDrawing(CurrentNotehead(),duration,6,4,12,8,SelectionInk,ScorePaper,NoteheadName(preview,0,CurrentNotehead())));ghost.Opacity=.45;Canvas.SetLeft(ghost,p.X-6);Canvas.SetTop(ghost,(restMode?m.Top+20:m.Top+40-step*5)-4);Staff.Children.Add(ghost);}
 void StaffLeave(object s,MouseEventArgs e){ClearGhost();Staff.Cursor=Cursors.Arrow;}
 void InsertAtPoint(Point p){if(!Locate(p,out int m,out int step))return;var region=measureHits.First(v=>v.Index==m&&v.Staff==activeStaff);if(ChordInput.IsChecked==true&&!restMode&&StaffKind(activeStaff)=="Standard"){var candidates=hits.Where(h=>Math.Abs(h.X-p.X)<=24&&engravingEvents.TryGetValue(h.Index,out var ev)&&ev.Measure==m&&ev.Staff==activeStaff&&ev.Voice==activeVoice&&!score.Notes[h.Index].Rest).OrderBy(h=>Math.Abs(h.X-p.X)).ToArray();int target=selected>=0&&engravingEvents.TryGetValue(selected,out var anchor)&&anchor.Measure==m&&anchor.Staff==activeStaff&&anchor.Voice==activeVoice&&!score.Notes[selected].Rest?selected:-1;if(target>=0||candidates.Length>0){int i=target>=0?target:candidates[0].Index;var old=score.Notes[i];var figure=Make(step);if(figure.Ticks!=old.Ticks||figure.Duration!=old.Duration||figure.Dotted!=old.Dotted||figure.DoubleDotted!=old.DoubleDotted){if(!ChordMelody.TryPlanHarmony(score,i,figure,new[]{step},out var harmony,out int existing)||harmony==null){Status.Text="No hay una voz libre o la armonía excede el compás.";return;}Remember();VoiceTimeline.Pin(score);score.Notes[i]=ChordMelody.MelodyStem(score.Notes[i]);if(existing>=0){var heads=new Dictionary<int,NoteHeadSpec>(harmony.ChordHeads??new());int interval=step-harmony.Step;if(interval!=0){heads[interval]=CurrentNotehead();var accs=new Dictionary<int,int>(harmony.ChordAccidentals??new());if(Acc()!=0)accs[interval]=PitchRules.Explicit(Acc());harmony=harmony with{ChordHeads=heads,ChordAccidentals=accs};}score.Notes[existing]=harmony;}else score.Notes.Add(harmony);selected=i;Draw();Status.Text="Melodía y armonía con duraciones independientes.";return;}int offset=step-old.Step;if(offset==0||(old.Chord??Array.Empty<int>()).Contains(offset)){Status.Text="Esa altura ya pertenece al acorde.";return;}if((old.Chord?.Length??0)>=8){Status.Text="Máximo de nueve alturas por acorde.";return;}var accidentals=old.ChordAccidentals==null?new Dictionary<int,int>():new Dictionary<int,int>(old.ChordAccidentals);if(Acc()!=0)accidentals[offset]=PitchRules.Explicit(Acc());Remember();score.Notes[i]=ChordMelody.MelodyStem(old) with{Chord=(old.Chord??Array.Empty<int>()).Append(offset).OrderBy(v=>v).ToArray(),ChordAccidentals=accidentals,ChordHeads=AddedChordHead(old,offset)};selected=i;Draw();Status.Text="Acorde: "+(score.Notes[i].Chord!.Length+1)+" alturas. Desactivá el modo para escribir la siguiente figura.";return;}}var n=Make(step) with{Measure=m,Horizontal=NormalizeX(p.X,region.Left,region.Right)};if(InstrumentRules.IsTab(StaffKind(activeStaff)))n=n with{TabString=Math.Clamp((int)Math.Round((p.Y-region.Top)/10)+1,1,InstrumentRules.Tuning(StaffKind(activeStaff)).Length)};if(!VoiceTimeline.Fits(score,m,activeVoice,n.Ticks,activeStaff)){Status.Text="No hay espacio rítmico en la voz activa de este compás.";return;}var ids=VoiceTimeline.Build(score).Where(v=>v.Measure==m&&v.Voice==activeVoice&&v.Staff==activeStaff).Select(v=>v.Index).ToArray();int index=ids.Length==0?score.Notes.Count:ids[^1]+1;foreach(int i in ids){if(p.X<hits.First(v=>v.Index==i).X-4){index=i;break;}}Remember();VoiceTimeline.Pin(score);score.Notes.Insert(index,n);StaffSelector.SelectedIndex=activeStaff;selected=index;Draw();}
 void RemoveMeasureFromSystem(int measure){
 int row=displayedSystems.FindIndex(a=>a.Contains(measure));if(row<0)return;
 if(measure==0&&score.PickupTicks>0){MessageBox.Show("No se puede eliminar la anacrusa con esta herramienta.");return;}
 if(!AdaptiveLayout&&displayedSystems[row].Length<=1){MessageBox.Show("Cada línea debe conservar al menos un compás.");return;}
 if(AvailableMeasures<=1)return;
 if(MessageBox.Show("¿Eliminar el compás y todas sus notas?","Eliminar compás",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes)return;
 Remember();score.MinimumMeasures=Math.Max(score.MinimumMeasures,AvailableMeasures);
 ScoreEdits.DeleteMeasure(score,measure);
 if(!AdaptiveLayout){score.SystemMeasureCounts[row]=displayedSystems[row].Length-1;score.ConfirmedSystems=displayedSystems.Count;}
 selected=-1;multi.Clear();Draw();
 }
 void ToggleLayoutBreak(int after,bool page){
 int next=after+1;if(next>=AvailableMeasures)return;
 var marks=page?score.PageBreaks:score.SystemBreaks;
 bool remove=marks.Contains(next);
 Remember();
 if(remove){marks.Remove(next);Draw();return;}
 if(!AdaptiveLayout){
 int row=displayedSystems.FindIndex(a=>a.Contains(after));if(row<0)return;
 var current=displayedSystems[row];int cut=Array.IndexOf(current,after)+1;
 if(cut<current.Length){
 var counts=displayedSystems.Select(a=>a.Length).ToList();
 counts[row]=cut;counts.Insert(row+1,current.Length-cut);
 score.SystemMeasureCounts=counts.Select((n,i)=>(n,i)).ToDictionary(v=>v.i,v=>v.n);
 score.ConfirmedSystems=counts.Count;score.BarOffsets.Clear();
 }
 }
 marks.Add(next);Draw();
 }
 void EditTempoAt(int measure){
 var panel=new StackPanel{Margin=new Thickness(16),Width=260};
 panel.Children.Add(new TextBlock{Text="Tempo (negras por minuto)"});
 var value=new TextBox{Text=score.TempoAt(measure).ToString()};panel.Children.Add(value);
 var w=ToolDialog("Cambio de tempo",panel);var apply=new Button{Content="Aplicar",Margin=new Thickness(0,8,0,0)};panel.Children.Add(apply);
 apply.Click+=(_,_)=>{if(!int.TryParse(value.Text,out int bpm)||bpm<20||bpm>400){MessageBox.Show("Ingresá un tempo entre 20 y 400.");return;}Remember();score.MinimumMeasures=Math.Max(score.MinimumMeasures,measure+1);score.TempoChanges[measure]=bpm;w.Close();Draw();};w.ShowDialog();
 }
 void AddMusicalChanges(ContextMenu menu,int measure){
 var key=new MenuItem{Header="Cambiar armadura desde el siguiente compás",IsEnabled=measure<AvailableMeasures};
 string[] names={"Do♭ mayor / La♭ menor","Sol♭ mayor / Mi♭ menor","Re♭ mayor / Si♭ menor","La♭ mayor / Fa menor","Mi♭ mayor / Do menor","Si♭ mayor / Sol menor","Fa mayor / Re menor","Do mayor / La menor","Sol mayor / Mi menor","Re mayor / Si menor","La mayor / Fa♯ menor","Mi mayor / Do♯ menor","Si mayor / Sol♯ menor","Fa♯ mayor / Re♯ menor","Do♯ mayor / La♯ menor"};
 for(int k=-7;k<=7;k++){int selectedKey=k;var item=new MenuItem{Header=names[k+7]};item.Click+=(_,_)=>{Remember();score.MinimumMeasures=Math.Max(score.MinimumMeasures,measure+1);score.KeyChanges[measure]=selectedKey;score.BarOffsets.Clear();Draw();};key.Items.Add(item);}menu.Items.Add(key);
 var tempo=new MenuItem{Header="Cambiar tempo desde el siguiente compás",IsEnabled=measure<AvailableMeasures};tempo.Click+=(_,_)=>EditTempoAt(measure);menu.Items.Add(tempo);
 if(score.KeyChanges.ContainsKey(measure)){var remove=new MenuItem{Header="Quitar cambio de armadura"};remove.Click+=(_,_)=>{Remember();score.KeyChanges.Remove(measure);score.BarOffsets.Clear();Draw();};menu.Items.Add(remove);}
 if(score.TempoChanges.ContainsKey(measure)){var remove=new MenuItem{Header="Quitar cambio de tempo"};remove.Click+=(_,_)=>{Remember();score.TempoChanges.Remove(measure);Draw();};menu.Items.Add(remove);}
 }
 bool OpenBarMenu(Point p){int i=FindBar(p);if(i<0)return false;var menu=new ContextMenu();AddMusicalChanges(menu,i+1);menu.Items.Add(new Separator());if(StaffKind(activeStaff)=="Standard"){int targetStaff=barHits.Where(h=>h.Index==i).OrderBy(h=>Math.Abs(p.Y-h.Top-20)).Select(h=>measureHits.First(m=>m.Index==i&&m.Top==h.Top).Staff).First();var change=new MenuItem{Header="Cambiar clave desde el siguiente compás",IsEnabled=i+1<AvailableMeasures};foreach(var d in ClefRules.All){var choice=new MenuItem{Header=d.Name};choice.Click+=(_,_)=>ChangeWrittenClef(targetStaff,i+1,d.Id);change.Items.Add(choice);}menu.Items.Add(change);menu.Items.Add(new Separator());}foreach(string style in new[]{"Simple","Doble","Final","Inicio repetición","Fin repetición","Ambas repeticiones","Discontinua"}){var item=new MenuItem{Header=style};item.Click+=(_,_)=>{Remember();score.BarStyles[i]=style;Draw();};menu.Items.Add(item);}menu.Items.Add(new Separator());foreach(int ending in new[]{0,1,2}){var item=new MenuItem{Header=ending==0?"Quitar casilla":$"Casilla {ending}.ª vez"};item.Click+=(_,_)=>{Remember();if(ending==0)score.Endings.Remove(i);else score.Endings[i]=ending;Draw();};menu.Items.Add(item);}foreach(int passes in new[]{2,3,4}){var item=new MenuItem{Header=$"Repetir {passes} veces"};item.Click+=(_,_)=>{Remember();score.RepeatCounts[i]=passes;Draw();};menu.Items.Add(item);}menu.Items.Add(new Separator());foreach(bool page in new[]{false,true}){
 var marks=page?score.PageBreaks:score.SystemBreaks;
 var item=new MenuItem{Header=(marks.Contains(i+1)?"Quitar ":"Insertar ")+(page?"salto de página":"salto de línea")+" después de esta barra",IsEnabled=i+1<AvailableMeasures};
 item.Click+=(_,_)=>ToggleLayoutBreak(i,page);menu.Items.Add(item);
 }
 menu.Items.Add(new Separator());var remove=new MenuItem{Header="Eliminar compás anterior a esta barra"};remove.Click+=(_,_)=>RemoveMeasureFromSystem(i);menu.Items.Add(remove);AddDeleteSystemItem(menu,i);menu.IsOpen=true;return true;}
}

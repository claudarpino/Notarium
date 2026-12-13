using System.Windows;
using System.Windows.Input;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 bool barPick,insertMeasurePick;
 void ResetEditState(){linkMode=0;linkStart=-1;insertMeasurePick=false;barPick=false;dragIndex=-1;dragBar=-1;tupletPick=false;tupletStart=-1;selected=-1;multi.Clear();CloseRadial();ClearDragPreview();if(Staff.IsMouseCaptured)Staff.ReleaseMouseCapture();}
 void DeleteNotes(IEnumerable<int> selection){var ids=ScoreEdits.DeletionSet(score,selection);if(ids.Length==0)return;int requested=selection.Distinct().Count(i=>i>=0&&i<score.Notes.Count);if(ids.Length>requested&&MessageBox.Show("La selección pertenece a un grupo irregular. ¿Eliminar el grupo completo?","Notarium",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;Remember();ScoreEdits.Delete(score,ids);ResetEditState();Draw();}
 void StartMeasureInsertion(object sender,RoutedEventArgs e){ResetEditState();insertMeasurePick=true;Staff.Cursor=Cursors.Cross;Status.Text="Elegí el compás después del cual insertar uno vacío. Esc cancela.";}
 void PlaceNewMeasure(Point p){var matches=measureHits.Where(m=>p.X>=m.Left&&p.X<=m.Right&&p.Y>=m.Top-25&&p.Y<=m.Top+65).OrderBy(m=>Math.Abs(p.Y-m.Top-20)).ToArray();if(matches.Length==0)return;int at=Math.Min(matches[0].Index+1,Measures().Count);if(Measures().Count>=10001)return;Remember();ScoreEdits.InsertMeasure(score,at);ResetEditState();Draw();}
 void StartBarPlacement(object sender,RoutedEventArgs e){ResetEditState();barPick=true;Status.Text="Elegí una posición dentro del pentagrama para mover la barra interna más cercana. Esc cancela.";Staff.Cursor=Cursors.Cross;}
 void PlaceManualBar(Point p){var candidates=measureHits.Where(m=>p.X>=m.Left&&p.X<=m.Right&&p.Y>=m.Top-25&&p.Y<=m.Top+65).ToArray();if(candidates.Length==0)return;var m=candidates.OrderBy(v=>Math.Abs(p.Y-v.Top-20)).First();int row=m.Index/3;var boundaries=barHits.Where(v=>v.Index/3==row&&v.Index%3!=2&&Math.Abs(v.Top-m.Top)<.1).OrderBy(v=>Math.Abs(v.X-p.X)).ToArray();if(boundaries.Length==0)return;barPick=false;CommitBar(boundaries[0].Index,p.X);Staff.Cursor=Cursors.Arrow;Draw();}
}

using System.Windows;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 bool TryReplaceNote(int index,Note replacement){if(!ScoreValidation.CanReplace(score,index,replacement)){Status.Text="La nueva figura excede la capacidad de la voz en este compás.";return false;}Remember();VoiceTimeline.Pin(score);score.Notes[index]=replacement with{Measure=score.Notes[index].Measure};return true;}
}

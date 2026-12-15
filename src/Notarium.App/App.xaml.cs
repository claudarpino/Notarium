using System.IO;
using System.Windows;
namespace Notarium.App;
public partial class App : Application {
 protected override void OnStartup(StartupEventArgs e){
 base.OnStartup(e);
 var window=new MainWindow();MainWindow=window;
 window.Show();
 if(e.Args.Length>0){try{var file=Path.GetFullPath(e.Args[0]);if(string.Equals(Path.GetExtension(file),".notarium",StringComparison.OrdinalIgnoreCase))window.OpenScorePath(file);}catch(Exception ex){MessageBox.Show(window,ex.Message,"Calderón Studio");}}
 }
}

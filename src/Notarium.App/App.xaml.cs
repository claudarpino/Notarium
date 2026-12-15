using System.IO;
using System.Windows;
namespace Notarium.App;
public partial class App : Application {
 protected override void OnStartup(StartupEventArgs e){
 base.OnStartup(e);
 if(e.Args.Length==0)return;
 string file=e.Args[0];
 if(!string.Equals(Path.GetExtension(file),".notarium",StringComparison.OrdinalIgnoreCase))return;
 StartupUri=null;
 var window=new MainWindow();MainWindow=window;
 window.Loaded+=(_,_)=>window.Dispatcher.BeginInvoke(new Action(()=>window.OpenScorePath(Path.GetFullPath(file))));
 window.Show();
 }
}

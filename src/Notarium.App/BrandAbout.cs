using System.Windows;
namespace Notarium.App;
public partial class MainWindow {
 void ShowBrandAbout(object sender,RoutedEventArgs e){
 MessageBox.Show(this,"Calderón Studio 1.1.1\nEditor de partituras\nLa música a tu tiempo.\n\nCompatible con partituras .notarium.\nEditor offline para Windows.","Acerca de Calderón Studio",MessageBoxButton.OK,MessageBoxImage.Information);
 }
}

using System.IO;
using System.Windows;
namespace Lab;
public partial class MainWindow:Window {
    int count;
    public MainWindow(){InitializeComponent();}
    void OnAdd(object sender,RoutedEventArgs e){CountText.Text=$"{++count}";}
    void OnSub(object sender,RoutedEventArgs e){CountText.Text=$"{--count}";}
    void OnReset(object sender,RoutedEventArgs e){count=0;CountText.Text="0";}
    public void Verify(){
        AddButton.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
        AddButton.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
        SubButton.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
        Check.That(CountText.Text=="1","XAML Click handlers update TextBlock");
        ResetButton.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
        Check.That(CountText.Text=="0","reset handler");
        var content=(FrameworkElement)Content;content.Measure(new Size(600,400));content.Arrange(new Rect(0,0,600,400));content.UpdateLayout();
        Check.That(CountText.ActualWidth>0 && AddButton.ActualWidth>0,"Grid/UniformGrid layout measured without showing a window");
    }
}
static class SelfTest {public static void Run(){var w=new MainWindow();w.Verify();w.Close();}}

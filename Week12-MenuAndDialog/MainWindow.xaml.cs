using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.Win32;
namespace Lab;
public partial class MainWindow:Window {
    public MainWindow(){InitializeComponent();DataContext=new MainViewModel(new MenuModel(),()=>{var vm=new GundamDialogViewModel();var dlg=new GundamDialog(vm){Owner=this};return dlg.ShowDialog()==true?vm.Result:null;});}
    void OnFileOpen(object sender,ExecutedRoutedEventArgs e){var dlg=new OpenFileDialog{Filter="텍스트 파일|*.txt|모든 파일|*.*"};if(dlg.ShowDialog(this)==true)((MainViewModel)DataContext).Result=System.IO.File.ReadAllText(dlg.FileName);}
}
static class SelfTest {
    public static void Run(){
        var vm=new GundamDialogViewModel();int notifications=0;vm.OkCommand.CanExecuteChanged+=(_,_)=>notifications++;
        Check.That(!vm.OkCommand.CanExecute(null),"empty dialog cannot confirm");
        vm.Name=" 건담 ";vm.Model=" RX-78-2 ";Check.That(vm.OkCommand.CanExecute(null)&&notifications>=2,"input change refreshes CanExecute");
        bool? accepted=null;vm.CloseRequested+=x=>accepted=x;vm.OkCommand.Execute(null);
        Check.That(accepted==true&&vm.Result?.Name=="건담","confirmation returns trimmed data");
        vm.CancelCommand.Execute(null);Check.That(accepted==false,"cancel event");
        var main=new MainViewModel(new MenuModel(),()=>vm.Result);main.SetColorCommand.Execute("Red");Check.That(main.IsRedSelected&&!main.IsWhiteSelected,"menu command parameter and check state");main.AddCommand.Execute(null);Check.That(main.Result.Contains("RX-78-2"),"dialog delegate result consumed");
        var cancel=new MainViewModel(new MenuModel(),()=>null);cancel.AddCommand.Execute(null);Check.That(cancel.Result=="","cancelled dialog adds nothing");
        var dlgVm=new GundamDialogViewModel();var dlg=new GundamDialog(dlgVm);dlg.Dispatcher.Invoke(()=>{},DispatcherPriority.DataBind);Check.That(!dlg.ConfirmEnabled,"XAML disabled confirmation binding");dlgVm.Name="a";dlgVm.Model="b";dlg.Dispatcher.Invoke(()=>{},DispatcherPriority.DataBind);Check.That(dlg.ConfirmEnabled,"XAML confirmation enabled after valid input");dlg.Close();
        var w=new MainWindow();Check.That(w.CommandBindings.Count==1,"ApplicationCommands.Open handler registered");w.Close();
    }
}

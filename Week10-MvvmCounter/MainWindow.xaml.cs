using System.IO;
using System.Windows;
using System.Windows.Threading;
namespace Lab;
public partial class MainWindow:Window {
    public MainWindow(){InitializeComponent();DataContext=new CounterViewModel(new CounterModel());}
    public string DisplayedCount=>CountText.Text;
}
static class SelfTest {
    public static void Run(){
        var w=new MainWindow();var vm=(CounterViewModel)w.DataContext;
        vm.DecrementCommand.Execute(null);Check.That(vm.Count==0,"counter lower bound");
        vm.IncrementCommand.Execute(null);vm.IncrementCommand.Execute(null);vm.DecrementCommand.Execute(null);
        w.Dispatcher.Invoke(()=>{},DispatcherPriority.DataBind);
        Check.That(vm.Count==1 && w.DisplayedCount=="1","generated commands and actual XAML binding");
        Check.That(new AlarmClock(new DogSound()).WakeUp()=="멍멍!" && new AlarmClock(new CatSound()).WakeUp()=="야옹!","DIP sound implementation substitution");w.Close();
    }
}

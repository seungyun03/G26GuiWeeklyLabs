using System.IO;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Media.Imaging;
namespace Lab;
public partial class MainWindow:Window {public MainWindow(){InitializeComponent();DataContext=new MainViewModel();}public int DisplayedCards=>CardsList.Items.Count;}
static class SelfTest {
    public static void Run(){
        var model=new CardModel();for(int i=0;i<100;i++){model.DealCards();Check.That(model.Cards.Count==5 && model.Cards.Distinct().Count()==5,$"unique deal {i}");}
        var vm=new MainViewModel();vm.Cards.DealCardsCommand.Execute(null);
        foreach(var file in vm.Cards.CardResource){var bitmap=new BitmapImage(new Uri(file));Check.That(bitmap.PixelWidth>0,"WPF card image decode");}
        vm.Songs.AddSongCommand.Execute(null);Check.That(vm.Songs.Result=="","reject empty song");
        vm.Songs.Title=" 노래 ";vm.Songs.Singer="가수";vm.Songs.AddSongCommand.Execute(null);Check.That(vm.Songs.Result.Contains("노래가"),"song command and Korean particle");
        Check.That(SongModel.HasJongsung("곡")&&!SongModel.HasJongsung("가")&&!SongModel.HasJongsung("A"),"Hangul final consonant boundaries");
        var w=new MainWindow();w.Dispatcher.Invoke(()=>{},DispatcherPriority.DataBind);Check.That(w.DisplayedCards==5,"ItemsControl binding");w.Close();
    }
}

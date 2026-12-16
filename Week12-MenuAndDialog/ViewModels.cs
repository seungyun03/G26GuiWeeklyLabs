using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Media;
namespace Lab;
public record Gundam(string Name,string Model,string Faction);
public partial class GundamDialogViewModel:ObservableObject {
    public string[] Factions {get;}=["연방군","지온군","기타"];
    [ObservableProperty][NotifyCanExecuteChangedFor(nameof(OkCommand))] private string _name="";
    [ObservableProperty][NotifyCanExecuteChangedFor(nameof(OkCommand))] private string _model="";
    [ObservableProperty] private string _faction="연방군";
    public Gundam? Result {get;private set;}
    public event Action<bool>? CloseRequested;
    bool CanOk()=>!string.IsNullOrWhiteSpace(Name)&&!string.IsNullOrWhiteSpace(Model);
    [RelayCommand(CanExecute=nameof(CanOk))] private void Ok(){Result=new(Name.Trim(),Model.Trim(),Faction);CloseRequested?.Invoke(true);}
    [RelayCommand] private void Cancel()=>CloseRequested?.Invoke(false);
}
public class MenuModel {
    public string Color {get;private set;}="White";
    public void SelectColor(string color){Color=color is "Red" or "Green" or "Blue"?color:"White";}
}
public partial class MainViewModel(MenuModel model,Func<Gundam?> showDialog):ObservableObject {
    [ObservableProperty] private Brush _backgroundBrush=Brushes.White;
    [ObservableProperty] private string _result="";
    [ObservableProperty][NotifyPropertyChangedFor(nameof(IsRedSelected))][NotifyPropertyChangedFor(nameof(IsGreenSelected))][NotifyPropertyChangedFor(nameof(IsBlueSelected))][NotifyPropertyChangedFor(nameof(IsWhiteSelected))] private string _selectedColor="White";
    public bool IsRedSelected=>SelectedColor=="Red";
    public bool IsGreenSelected=>SelectedColor=="Green";
    public bool IsBlueSelected=>SelectedColor=="Blue";
    public bool IsWhiteSelected=>SelectedColor=="White";
    [RelayCommand] private void SetColor(string color){model.SelectColor(color);SelectedColor=model.Color;BackgroundBrush=SelectedColor switch{"Red"=>Brushes.Red,"Green"=>Brushes.Lime,"Blue"=>Brushes.Blue,_=>Brushes.White};}
    [RelayCommand] private void Add(){if(showDialog() is {} item)Result+=$"{item.Faction}: {item.Model} {item.Name}\n";}
}

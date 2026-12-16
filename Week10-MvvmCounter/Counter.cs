using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Lab;
public class CounterModel {
    public int Count {get;private set;}
    public int Increment()=>++Count;
    public int Decrement(){if(Count>0)Count--;return Count;}
}
public partial class CounterViewModel(CounterModel model):ObservableObject {
    [ObservableProperty] private int _count=model.Count;
    [RelayCommand] private void Increment()=>Count=model.Increment();
    [RelayCommand] private void Decrement()=>Count=model.Decrement();
}
public interface IAlarmSound{string Play();}
public class DogSound:IAlarmSound{public string Play()=>"멍멍!";}
public class CatSound:IAlarmSound{public string Play()=>"야옹!";}
public class AlarmClock(IAlarmSound sound){public string WakeUp()=>sound.Play();}

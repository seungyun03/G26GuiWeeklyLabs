using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
namespace Lab;
public partial class CardViewModel(CardModel model):ObservableObject {
    public ObservableCollection<string> CardResource {get;}=new(Enumerable.Repeat(Path.Combine(AppContext.BaseDirectory,"Images","black_joker.png"),5));
    [RelayCommand] private void DealCards(){model.DealCards();for(int i=0;i<5;i++)CardResource[i]=Path.Combine(AppContext.BaseDirectory,"Images",model.Cards[i].ImageName);}
}
public record Song(string Title,string Singer,string Genre);
public class SongModel {
    public static string[] Genres {get;}=["발라드","힙합","트로트","댄스","팝","기타"];
    public List<Song> Songs {get;}=[];
    public Song? Add(string title,string singer,string genre){
        if(string.IsNullOrWhiteSpace(title)||string.IsNullOrWhiteSpace(singer))return null;
        var song=new Song(title.Trim(),singer.Trim(),genre);Songs.Add(song);return song;
    }
    public static bool HasJongsung(string s)=>!string.IsNullOrEmpty(s) && s[^1]>='가' && s[^1]<='힣' && (s[^1]-'가')%28!=0;
}
public partial class SongViewModel(SongModel model):ObservableObject {
    [ObservableProperty] private string _title="";
    [ObservableProperty] private string _singer="";
    [ObservableProperty] private string _genre=SongModel.Genres[0];
    [ObservableProperty] private string _result="";
    public string[] Genres=>SongModel.Genres;
    [RelayCommand] private void AddSong(){
        var song=model.Add(Title,Singer,Genre);if(song is null)return;
        Result=$"{song.Singer}{(SongModel.HasJongsung(song.Singer)?"이":"가")} 부른 {song.Genre} 장르의 {song.Title}{(SongModel.HasJongsung(song.Title)?"이":"가")} 추가됨\n"+Result;
    }
}
public class MainViewModel {
    public CardViewModel Cards {get;}=new(new CardModel());
    public SongViewModel Songs {get;}=new(new SongModel());
}

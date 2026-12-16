using System.IO;
using Microsoft.EntityFrameworkCore;
namespace Lab;
public record Song(string Title,string Artist,int Rating) {
    public int Id {get;set;}
    public override string ToString()=>$"{Title} - {Artist} (평점 {Rating})";
}
public class SongDb(string path):DbContext {
    public DbSet<Song> Songs=>Set<Song>();
    protected override void OnConfiguring(DbContextOptionsBuilder options)=>options.UseSqlite($"Data Source={path}");
}
public class SongStore(string path) {
    SongDb Open(){var db=new SongDb(path);db.Database.EnsureCreated();return db;}
    public void Add(string title,string artist,int rating) {
        if(string.IsNullOrWhiteSpace(title)||string.IsNullOrWhiteSpace(artist)||rating<1||rating>5) throw new ArgumentException("제목·가수와 1~5점 평점을 입력하세요.");
        using var db=Open();db.Songs.Add(new(title.Trim(),artist.Trim(),rating));db.SaveChanges();
    }
    public List<Song> Search(string keyword) {
        using var db=Open(); keyword=keyword.Trim().ToLower();
        return db.Songs.Where(s=>s.Title.ToLower().Contains(keyword)||s.Artist.ToLower().Contains(keyword)).OrderByDescending(s=>s.Rating).ThenBy(s=>s.Id).ToList();
    }
    public void Remove(int id){using var db=Open();var s=db.Songs.Find(id);if(s is null)return;db.Songs.Remove(s);db.SaveChanges();}
}
public class MainForm:Form {
    readonly TextBox title=new(){PlaceholderText="제목",Width=240}, artist=new(){PlaceholderText="가수",Width=240}, filter=new(){PlaceholderText="검색",Width=240};
    readonly NumericUpDown rating=new(){Minimum=1,Maximum=5,Value=3};
    readonly ListBox list=new(){Width=500,Height=260};
    readonly SongStore store;
    public MainForm(SongStore store){
        this.store=store;Text="7주차 - 노래 목록";ClientSize=new(560,520);
        var panel=new FlowLayoutPanel(){Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,Padding=new(16),WrapContents=false};
        var add=new Button(){Text="추가"};var remove=new Button(){Text="삭제"};
        panel.Controls.AddRange([title,artist,rating,add,filter,list,remove]);Controls.Add(panel);
        add.Click+=(_,_)=>{try{store.Add(title.Text,artist.Text,(int)rating.Value);Reload();}catch(ArgumentException ex){MessageBox.Show(this,ex.Message);}};
        filter.TextChanged+=(_,_)=>Reload();
        remove.Click+=(_,_)=>{if(list.SelectedItem is Song s && MessageBox.Show(this,"선택한 노래를 삭제할까요?","삭제",MessageBoxButtons.YesNo)==DialogResult.Yes){store.Remove(s.Id);Reload();}};
        Reload();
    }
    public void Reload(){list.DataSource=store.Search(filter.Text);}
}
static class Program {
    [STAThread] static int Main(string[] args){
        ApplicationConfiguration.Initialize();
        if(args.Contains("--self-test"))return Check.Run(SelfTest.Run,args);
        string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"G26GuiWeeklyLabs","Week07");Directory.CreateDirectory(dir);
        Application.Run(new MainForm(new SongStore(Path.Combine(dir,"songs.db"))));return 0;
    }
}
static class SelfTest {
    public static void Run(){
        string dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());Directory.CreateDirectory(dir);
        try{
            string path=Path.Combine(dir,"songs.db");var store=new SongStore(path);
            store.Add(" Hello "," Adele ",5);store.Add("Other","Artist",3);
            Check.That(new SongStore(path).Search("ADELE").Single().Title=="Hello","SQLite persistence, trim, case-insensitive search");
            Check.That(store.Search("").First().Rating==5,"rating descending order");
            bool rejected=false;try{store.Add(" ","a",6);}catch(ArgumentException){rejected=true;}
            Check.That(rejected && store.Search("").Count==2,"invalid input does not change DB");
            using(var form=new MainForm(store)){form.Reload();Check.That(form.Controls.Count==1,"WinForms controls and data binding initialized");}
            store.Remove(store.Search("Hello").Single().Id);
            Check.That(new SongStore(path).Search("").Count==1,"delete persists after reopen");
        }finally{Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();Directory.Delete(dir,true);}
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using System.Globalization;
using System.Threading.Tasks;
using Playnite.SDK;
using Playnite.SDK.Models;
using Playnite.SDK.Controls;
using Playnite.SDK.Plugins;

namespace GraphiteLocal {
 public sealed class Native:GenericPlugin {
  public override Guid Id{get{return new Guid("a618b260-548f-4254-981d-19c367410482");}}
  internal static IPlayniteAPI Api;
  public Native(IPlayniteAPI api):base(api){
   Api=api;
   Properties=new GenericPluginProperties{HasSettings=false};
   Searches=new List<SearchSupport>{
    new SearchSupport("tonight","Graphite completion times",new Tonight(
     id=>api.Database.Games.Get(id),
     id=>{api.MainView.SwitchToLibraryView();api.MainView.SelectGame(id);}))
   };
   AddCustomElementSupport(new AddCustomElementSupportArgs{SourceName="Graphite",ElementList=new List<string>{"Insights"}});
  }
  public override Control GetGameViewControl(GetGameViewControlArgs args){
   if(args.Name!="Insights")return null;
   try{return new InsightCard();}catch(Exception e){Log(e);return null;}
  }
  internal static void Log(Exception e){try{Playnite.SDK.LogManager.GetLogger().Error(e,"Graphite offline times");}catch{}}
  internal static async void Open(Game g){
   try{
    var data=await Index.Library.Value;
    Browser.Show(g,data);
   }catch(Exception e){Log(e);MessageBox.Show("The local index could not open. Check the offline extension data files.","Graphite");}
  }
  public override IEnumerable<GameMenuItem> GetGameMenuItems(GetGameMenuItemsArgs args){
   if(args.Games.Count()==1){var g=args.Games.First();yield return new GameMenuItem{Description="Look up completion times offline", Action=_=>Open(g)};}
  }
  public override IEnumerable<MainMenuItem> GetMainMenuItems(GetMainMenuItemsArgs args){
   yield return new MainMenuItem{Description="Offline completion times",Action=_=>Open(null)};
  }
 }
 internal sealed class Snapshot {
  internal readonly Dictionary<string,string[]> Records=new Dictionary<string,string[]>();
  // Library and archive builds can race. Publish one read-only map per completed snapshot.
  internal readonly Lazy<Dictionary<string,string[]>> Editions;
  internal Snapshot(){
   Editions=new Lazy<Dictionary<string,string[]>>(()=>Records.Values.Where(d=>d[6]!="")
    .GroupBy(d=>d[6],d=>Index.Normal(d[0]))
    .ToDictionary(g=>g.Key,g=>g.Distinct().Take(16).ToArray()));
  }
  internal string Notice="";
  internal bool Available {get{return Records.Count!=0;}}
  internal static Snapshot Read(string path,bool library){
   var data=new Snapshot();
   var conflicts=new HashSet<string>();
   int ignored=0;
   string name=Path.GetFileName(path);
   try{
    foreach(var line in File.ReadLines(path,new UTF8Encoding(false,true))){
     var d=line.Split('\t');
     if(d.Length!=(library?11:9)||String.IsNullOrWhiteSpace(d[0])||
        (d[6].Length==0?!library:!Index.Numeric(d[6]))){ignored++;continue;}
     string key=d[6];
     if(library){
      Guid guid;
      if(!Guid.TryParseExact(d[9],"D",out guid)||guid==Guid.Empty){ignored++;continue;}
      key=d[9]=guid.ToString();
     }
     // Never resolve two conflicting records by arbitrarily choosing the first.
     if(conflicts.Contains(key)){ignored++;continue;}
     if(data.Records.Remove(key)){conflicts.Add(key);ignored+=2;continue;}
     data.Records.Add(key,d);
    }
    if(!data.Available)data.Notice=name+" has no valid rows.";
    else if(ignored>0)data.Notice=name+" skipped "+ignored+" invalid or duplicate rows.";
   }catch(Exception ex){
    if(!(ex is IOException || ex is UnauthorizedAccessException || ex is DecoderFallbackException))throw;
    data.Records.Clear();
    data.Notice=name+" unavailable ("+ex.GetType().Name+").";
   }
   return data;
  }
 }
 internal class Index {
  public static object View(string name){using(var stream=typeof(Index).Assembly.GetManifestResourceStream(name))return XamlReader.Load(stream);}
  static string PathOf(string file){return Path.Combine(Path.GetDirectoryName(typeof(Index).Assembly.Location),file);}
  internal static bool Numeric(string id){return id.Length>0 && id.All(c=>c>='0'&&c<='9');}
  internal static readonly Lazy<Task<Snapshot>> Library=new Lazy<Task<Snapshot>>(
   ()=>Task.Run(()=>Snapshot.Read(PathOf("library.tsv"),true)));
  internal static readonly Lazy<Snapshot> Times=new Lazy<Snapshot>(()=>Snapshot.Read(PathOf("times.tsv"),false));
  // A GUID survives edits. Never attach a previous edition's estimate to a renamed game.
  internal static bool SameTitle(Game game,string exported){
   return game!=null && !String.IsNullOrWhiteSpace(exported) &&
    String.Equals((game.Name??"").Trim(),exported.Trim(),StringComparison.OrdinalIgnoreCase);
  }
  public static string[] Get(Game g,Snapshot data){
   bool changed;
   return Get(g,data,out changed);
  }
  internal static string[] Get(Game g,Snapshot data,out bool changed){
   changed=false;
   string[] row;
   if(g==null||!data.Records.TryGetValue(g.Id.ToString(),out row))return null;
   changed=!SameTitle(g,row[0]);
   return changed?null:row;
  }
  public static string Normal(string s){
   var b=new StringBuilder();
   foreach(char c in s.Normalize(NormalizationForm.FormD))if(char.IsLetterOrDigit(c))b.Append(char.ToLowerInvariant(c));
   return b.ToString();
  }
  public class Row{
   public string[] d;public string k,alt;
   public readonly int minutes;
   internal static int Minutes(string value) {
    if (String.IsNullOrWhiteSpace(value))return 0;
    int h=0,m=0;var parts=value.Trim().Split('h');
    if(parts.Length>2 || (parts.Length==2 && (!Int32.TryParse(parts[0],out h)||h<0||h>5000)))return 0;
    string tail=parts[parts.Length-1].Trim();
    if(tail!=""){
     if(!tail.EndsWith("m",StringComparison.Ordinal)||!Int32.TryParse(tail.Substring(0,tail.Length-1),out m)||m<0||(parts.Length==2&&m>59))return 0;
    }
    return m>300000?0:h*60+m;
   }
   public Row(string[] item){
    d=item;minutes=String.IsNullOrWhiteSpace(d[6])?0:Minutes(d[3]);k=Normal(d[0]);
    alt=d.Length>10?String.Join("\0",d[10].Split(new[]{" / "},StringSplitOptions.RemoveEmptyEntries).Select(Normal)):"";
   }
  }
  internal static Row[] Build(Snapshot source,Snapshot library){
   // A regional release may have a different title but the same verified duration ID.
   var names=library.Editions.Value;
   return source.Records.Values.Select(d=>{
    var r=new Row(d);
    string[] editions;
    if(d[6]!=""&&names.TryGetValue(d[6],out editions))foreach(var name in editions)if(name!=r.k)r.alt+="\0"+name;
    return r;
   }).ToArray();
  }
  public static readonly Lazy<Row[]> Archive=new Lazy<Row[]>(()=>Build(Times.Value,Library.Value.Result));
  public static readonly Lazy<Row[]> Games=new Lazy<Row[]>(()=>Build(Library.Value.Result,Library.Value.Result));
  public static IEnumerable<Row> Search(Row[] db,string text){
   return SearchIndex.Find(db,text);
  }
 }
 public sealed class InsightCard:PluginUserControl{
  FrameworkElement root;Game current;
  public InsightCard(){
   root=(FrameworkElement)Index.View("Stats");Content=root;
   HorizontalContentAlignment=HorizontalAlignment.Stretch;HorizontalAlignment=HorizontalAlignment.Stretch;
   ((Button)root.FindName("Lookup")).Click+=(s,e)=>{e.Handled=true;Native.Open(current);};
   Loaded+=delegate{Update(GameContext);};
  }
  public override void GameContextChanged(Game oldContext,Game newContext){Update(newContext);}
  void Set(string n,string value){((TextBlock)root.FindName(n)).Text=String.IsNullOrEmpty(value)?"—":value; if(n!="Source")((TextBlock)root.FindName(n)).Opacity=(String.IsNullOrEmpty(value)||value=="—")?0.45:1.0;}
  int revision;
  async void Update(Game g){
   current=g;if(root==null)return;Visibility=Visibility.Visible;
   try{
    int request=++revision;
    var task=Index.Library.Value;
    if(!task.IsCompleted){
     Set("Source","Loading times…");
     Set("Main","");Set("Extras","");Set("Complete","");
     Set("Critic",g==null?"":g.CriticScore.ToString());Set("Community",g==null?"":g.CommunityScore.ToString());
    }
    var data=await task;
    if(request!=revision)return;
    Present(g,data);
   }catch(Exception e){Native.Log(e);Visibility=Visibility.Collapsed;}
  }
  internal void Present(Game g,Snapshot data){
    bool changed;
    var r=Index.Get(g,data,out changed);
    bool empty=(g==null || (g.CriticScore==null && g.CommunityScore==null)) && (r==null || (r[6]=="" && !r[8].StartsWith("RA median")));
    foreach(string item in new string[]{"Ratings","Divider","Durations"})
       ((FrameworkElement)root.FindName(item)).Visibility=empty?Visibility.Collapsed:Visibility.Visible;
    ((FrameworkElement)root.FindName("Empty")).Visibility=empty?Visibility.Visible:Visibility.Collapsed;
    Set("EmptyTitle",data.Available?"No ratings or times for this edition":"Library times unavailable");
    Set("EmptyHelp",data.Available?"Search the offline archive by title or alternate name.":"Check library.tsv and restart Playnite.");
    Set("Critic",g==null?"":g.CriticScore.ToString());Set("Community",g==null?"":g.CommunityScore.ToString());
    Set("Main",r==null?"":r[3]);Set("Extras",r==null?"":r[4]);Set("Complete",r==null?"":r[5]);
    Set("Source",r!=null && r[6]!=""?"HLTB  #"+r[6]:r!=null && r[8].StartsWith("RA median")?r[8]:empty?"Offline archive":"No HLTB match");
    root.ToolTip=r!=null && r[6]!=""?"Snapshot checked "+r[7]+(r[8].StartsWith("RA median")?"   /   "+r[8]:""):"Local time index";
    if(changed){
     Set("Source",empty?"Archive search":"Title changed");
     Set("EmptyTitle","Title changed since export");
     Set("EmptyHelp","Search the archive or refresh the offline library.");
     root.ToolTip="The saved title differs. Refresh the offline export and restart Playnite.";
    }
    if(!data.Available)Set("Source",empty?"Archive search":"Library unavailable");
    if(data.Notice!="")root.ToolTip=data.Notice+" "+root.ToolTip;
  }
 }

}

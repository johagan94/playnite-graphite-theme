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
   AddCustomElementSupport(new AddCustomElementSupportArgs{SourceName="Graphite",ElementList=new List<string>{"Insights"}});
  }
  public override Control GetGameViewControl(GetGameViewControlArgs args){
   if(args.Name!="Insights")return null;
   try{return new InsightCard();}catch(Exception e){Log(e);return null;}
  }
  internal static void Log(Exception e){try{Playnite.SDK.LogManager.GetLogger().Error(e,"Graphite offline times");}catch{}}
  internal static void Open(Game g){try{Browser.Show(g);}catch(Exception e){Log(e);MessageBox.Show("The local index could not open. Check the offline extension data files.","Graphite");}}
  public override IEnumerable<GameMenuItem> GetGameMenuItems(GetGameMenuItemsArgs args){
   if(args.Games.Count()==1){var g=args.Games.First();yield return new GameMenuItem{Description="Look up completion times offline", Action=_=>Open(g)};}
  }
  public override IEnumerable<MainMenuItem> GetMainMenuItems(GetMainMenuItemsArgs args){
   yield return new MainMenuItem{Description="Offline completion times",Action=_=>Open(null)};
  }
 }
 internal class Index {
  public static object View(string name){using(var stream=typeof(Index).Assembly.GetManifestResourceStream(name))return XamlReader.Load(stream);}
  static string PathOf(string file){return Path.Combine(Path.GetDirectoryName(typeof(Index).Assembly.Location),file);}
  static IEnumerable<string[]> Load(string name,int fields){
   foreach(var line in File.ReadLines(PathOf(name),Encoding.UTF8)){
    var d=line.Split('\t');if(d.Length>=fields)yield return d;
   }
  }
  public static readonly Lazy<Dictionary<string,string[]>> Rows=new Lazy<Dictionary<string,string[]>>(()=>Load("library.tsv",11).ToDictionary(r=>r[9]));
  public static string[] Get(Game g){string[] d;return g!=null && Rows.Value.TryGetValue(g.Id.ToString(),out d)?d:null;}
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
    d=item;minutes=String.IsNullOrWhiteSpace(d[6])?0:Minutes(d[3]);k=Normal(d[0]);alt=d.Length>10?Normal(d[10]):"";
    if(k=="airbuster")alt+="aeroblasters";if(k=="aeroblasters")alt+="airbuster";
   }
  }
  public static readonly Lazy<Row[]> Archive=new Lazy<Row[]>(()=>Load("times.tsv",9).Select(x=>new Row(x)).ToArray());
  public static readonly Lazy<Row[]> Games=new Lazy<Row[]>(()=>Rows.Value.Values.Select(x=>new Row(x)).ToArray());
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
  void Update(Game g){
   current=g;if(root==null)return;Visibility=Visibility.Visible;
   try{
    var r=Index.Get(g);
    bool empty=(g==null || (g.CriticScore==null && g.CommunityScore==null)) && (r==null || (r[6]=="" && !r[8].StartsWith("RA median")));
    foreach(string item in new string[]{"Ratings","Divider","Durations"})
       ((FrameworkElement)root.FindName(item)).Visibility=empty?Visibility.Collapsed:Visibility.Visible;
    ((FrameworkElement)root.FindName("Empty")).Visibility=empty?Visibility.Visible:Visibility.Collapsed;
    Set("Critic",g==null?"":g.CriticScore.ToString());Set("Community",g==null?"":g.CommunityScore.ToString());
    Set("Main",r==null?"":r[3]);Set("Extras",r==null?"":r[4]);Set("Complete",r==null?"":r[5]);
    Set("Source",r!=null && r[6]!=""?"HLTB  #"+r[6]:r!=null && r[8].StartsWith("RA median")?r[8]:empty?"Offline archive":"No HLTB match");
    root.ToolTip=r!=null && r[6]!=""?"Snapshot checked "+r[7]+(r[8].StartsWith("RA median")?"   /   "+r[8]:""):"Local time index";
   }catch(Exception e){Native.Log(e);Visibility=Visibility.Collapsed;}
  }
 }

}

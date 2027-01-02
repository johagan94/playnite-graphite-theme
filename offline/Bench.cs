using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GraphiteLocal;
using Row=GraphiteLocal.Index.Row;
using Idx=GraphiteLocal.Index;

class Bench {
 static void WritePng(string path,int width,int height) {
  var image=BitmapSource.Create(width,height,96,96,PixelFormats.Bgra32,null,new byte[width*height*4],width*4);
  var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(image));
  using(var stream=File.Create(path))encoder.Save(stream);
 }
 static void CheckPreview(){
  string path=Path.Combine(Path.GetDirectoryName(typeof(Bench).Assembly.Location),Guid.NewGuid().ToString("N")+".png");
  try{
   if(CoverPreview.Load(path)!=null||CoverPreview.Load("https://example.invalid/test.jpg")!=null)
     throw new Exception("Missing or remote cover");
   WritePng(path,720,240);
   var stamp=File.GetLastWriteTimeUtc(path);
   var first=CoverPreview.Load(path);
   if(first.PixelWidth!=144||first.PixelHeight!=48||first!=CoverPreview.Load(path))
    throw new Exception("Landscape dimensions or cache miss");
   WritePng(path,20,30);File.SetLastWriteTimeUtc(path,stamp);
   var second=CoverPreview.Load(path);
   if(second.PixelWidth!=20||second.PixelHeight!=30||second==first)throw new Exception("Length invalidation or upscaling");
   File.SetLastWriteTimeUtc(path,stamp.AddMinutes(2));
   if(second==CoverPreview.Load(path))throw new Exception("Timestamp invalidation");
   Console.WriteLine("Preview bounds, no upscaling, cache hits, timestamp and length invalidation passed.");
  }finally{File.Delete(path);}
 }
 static void RenderFixture(Window win,int width,int height,string state){
  // Render only the artificial rows built by CheckResults into the isolated test directory.
  var area=(FrameworkElement)win.Content;
  var image=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
  var visual=new DrawingVisual();
  using(var dc=visual.RenderOpen()){
   dc.DrawRectangle(win.Background,null,new Rect(0,0,width,height));
   dc.DrawRectangle(new VisualBrush(area){AutoLayoutContent=false},null,new Rect(area.Margin.Left,area.Margin.Top,area.ActualWidth,area.ActualHeight));
  }
  image.Render(visual);
  var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(image));
  string file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"results-"+width+"-"+state+".png");
  using(var stream=File.Create(file))encoder.Save(stream);
 }
 static void CheckResults(Window win){
  // Exercise actual item containers without showing a window or opening a library.
  var area=(FrameworkElement)win.Content;
  var list=(ListBox)win.FindName("Results");
  var empty=(FrameworkElement)win.FindName("NoResults");
  var reset=(Button)win.FindName("ResetSearch");
  ((TextBlock)win.FindName("Context")).Text="From your library   /   Sample   ·   Console";
  var query=(TextBox)win.FindName("Query");
  ((Button)win.FindName("Linked")).Content="#123";
  if(AutomationProperties.GetName(list)==""||AutomationProperties.GetName((TextBox)win.FindName("Query"))=="")
   throw new Exception("Missing search labels");
  foreach(int width in new[]{830,1120}){
   int height=width==830?480:680;
   Browser.AdaptHeight(win,height);
   Action layout=delegate{
    area.Width=width-area.Margin.Left-area.Margin.Right;area.Height=height-area.Margin.Top-area.Margin.Bottom;
    area.Measure(new Size(width,height));area.Arrange(new Rect(0,0,width,height));area.UpdateLayout();
    if(Math.Abs(area.ActualWidth+area.Margin.Left+area.Margin.Right-width)>1 ||
       Math.Abs(area.ActualHeight+area.Margin.Top+area.Margin.Bottom-height)>1)throw new Exception("Wrong result viewport");
   };
   query.Text="Sample";
   empty.Visibility=Visibility.Collapsed;
   list.ItemsSource=new[]{new[]{"Sample","Console","1999","1h","2h","3h"}};
   ((TextBlock)win.FindName("Count")).Text="1 of 2 games   ·   All lengths";
   ((TextBlock)win.FindName("TitleLine")).Text="Sample   ·   Console   ·   1999";
   list.SelectedIndex=0;layout();
   RenderFixture(win,width,height,"selected");
   var row=(ListBoxItem)list.ItemContainerGenerator.ContainerFromIndex(0);
   if(row==null||AutomationProperties.GetName(row)!="Sample, Console. Main 1h, with extras 2h, completionist 3h")
    throw new Exception("Result accessible name: "+(row==null?"missing container":AutomationProperties.GetName(row)));
   if(((Border)row.Template.FindName("FocusRing",row)).Visibility!=Visibility.Collapsed)
    throw new Exception("Selection alone must not mark keyboard focus");
   list.ItemsSource=null;
   foreach(bool limited in new[]{true,false}){
    ((TextBlock)win.FindName("Count")).Text=limited?"0 of 2 games   ·   Main story up to 1 h":"0 of 2 games   ·   All lengths";
    ((TextBlock)win.FindName("TitleLine")).Text="";
    Browser.ShowEmpty(win,limited);layout();
    RenderFixture(win,width,height,limited?"limited":"empty");
    if(empty.Visibility!=Visibility.Visible||empty.ActualHeight>list.ActualHeight||empty.ActualWidth>list.ActualWidth||
       (string)reset.Content!=(limited?"Remove time limit":"Clear search"))
     throw new Exception("Empty results layout or action");
    int limit=limited?60:0;
    Browser.ResetEmpty(query,ref limit);
    if(limit!=0||query.Text!=(limited?"Sample":""))throw new Exception("Wrong empty state reset");
   }
  }
  Console.WriteLine("Result labels and both empty states passed at two widths.");
 }
 static void CheckTonight(){
  string title;int m;
  if(!Tonight.Parse(" 2H  Mario Kart ",out title,out m)||m!=120||title!="Mario Kart"||
    !Tonight.Parse("1942",out title,out m)||title!="1942"||m!=0||
    Tonight.Parse("0m",out title,out m)||Tonight.Parse("99999999999999h",out title,out m))
    throw new Exception("Tonight time token");
  var ids=new List<Guid>();
  var games=new Dictionary<Guid,Playnite.SDK.Models.Game>();
  var rows=new List<Row>();
  for(int i=0;i<35;i++){
   var id=Guid.NewGuid();ids.Add(id);
   string name=i==0?"Long Sample":i==1?"Sample":"Game "+i;
   var game=new Playnite.SDK.Models.Game{Name=name,IsInstalled=i!=2,Hidden=i==3};
   if(i!=4)games[id]=game;
   rows.Add(new Row(new[]{name,"Console","2001",i==0?"90m":i==1?"1h":i==5?"—":"2h",
     "—","—",i<2?"123":i==6?"":(200+i).ToString(),"","",id.ToString(),i==1?"Regional":""}));
  }
  var selected=new List<Guid>();
  var context=new Tonight(id=>games.ContainsKey(id)?games[id]:null,id=>selected.Add(id));
  var input=rows.ToArray();
  Func<string,Playnite.SDK.Plugins.SearchItem[]> find=q=>context.Results(
   q,System.Threading.CancellationToken.None,input).ToArray();
  var hits=find("90m sample");
  if(hits.Length!=2||hits[0].Name!="Sample"||hits[1].Name!="Long Sample"||
   !hits[0].PrimaryAction.CloseSearch||!hits[0].Description.Contains("Main 1h")||find("60m #123").Single().Name!="Sample"||
   find("59m #123").Single().PrimaryAction.Name!="Browse times"||
   find("1h regional").Single().Name!="Sample"||find("90m").First().Name!="Long Sample"||
   find("2h").Length!=25||find("2h").First().Name!="Game 7"||find("0m").Single().PrimaryAction.Name!="Browse times"||
   find("#").Single().PrimaryAction.Name!="Browse times")
   throw new Exception("Tonight ranking, edition or eligibility");
  hits[0].PrimaryAction.Action();hits[1].PrimaryAction.Action();
  if(!selected.SequenceEqual(new[]{ids[1],ids[0]}))throw new Exception("Wrong launcher selection");
  games[ids[1]].Name="Sample Remastered";
  if(find("1h regional").Single().PrimaryAction.Name!="Browse times")throw new Exception("Stale title");
  var canceled=new System.Threading.CancellationToken(true);
  if(context.Results("1h",canceled,input).Any())throw new Exception("Canceled launcher query");
  var absent=context.Results("1h",System.Threading.CancellationToken.None,new Row[0]);
  if(absent.Single().PrimaryAction.Name!="Browse times")throw new Exception("Missing export");
  Console.WriteLine("Tonight time limits, names, aliases, shared IDs, eligibility, selection and cancellation passed.");
 }
 static void RenderCard(InsightCard card,int width,string filename){
  card.Measure(new Size(width,170));card.Arrange(new Rect(0,0,width,card.DesiredSize.Height));card.UpdateLayout();
  var img=new RenderTargetBitmap(width,(int)Math.Ceiling(card.ActualHeight),96,96,PixelFormats.Pbgra32);
  img.Render(card);
  var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(img));
  using(var output=File.Create(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,filename)))enc.Save(output);
 }
 static void CheckSnapshots() {
  string path=Path.Combine(Path.GetDirectoryName(typeof(Bench).Assembly.Location),Guid.NewGuid().ToString("N")+".fixture");
  string one="#Test\tConsole\t2000\t15m\t—\t—\t123\t2000-01-02\tTest";
  string two=one.Replace("#Test","Regional").Replace("123","456");
  string first=one+"\t00000000-0000-0000-0000-00000000000A\tAlpha / Beta";
  string second=one.Replace("#Test","Edition")+"\t00000000-0000-0000-0000-00000000000B\t";
  var missing=Snapshot.Read(path,true);
  if(missing.Available||!missing.Notice.Contains("FileNotFoundException"))throw new Exception("Missing export");
  var card=new InsightCard();
  var content=(FrameworkElement)card.Content;
  card.Present(null,missing);
  if(((FrameworkElement)content.FindName("Empty")).Visibility!=Visibility.Visible||
     ((TextBlock)content.FindName("EmptyTitle")).Text!="Library times unavailable")
    throw new Exception("Missing export must remain distinguishable from an unmatched title");
  RenderCard(card,700,"unavailable.png");
  var rated=new Playnite.SDK.Models.Game{CriticScore=81};
  card.Present(rated,missing);
  if(((FrameworkElement)content.FindName("Ratings")).Visibility!=Visibility.Visible||
     ((TextBlock)content.FindName("Critic")).Text!="81"||
     ((TextBlock)content.FindName("Community")).Text!="—"||
     ((TextBlock)content.FindName("Source")).Text!="Library unavailable")
    throw new Exception("Missing export must preserve native scores");
  try{
   File.WriteAllLines(path,new[]{first,second,"bad",one+"\tinvalid\t"});
   var library=Snapshot.Read(path,true);
   if(library.Records.Count!=2||library.Notice==""||!library.Records.ContainsKey("00000000-0000-0000-0000-00000000000a"))
     throw new Exception("Partial library or GUID normalization");
   var renamed=new Playnite.SDK.Models.Game{Id=new Guid("00000000-0000-0000-0000-00000000000a"),Name="  #TEST  ",CriticScore=72};
   card.Present(renamed,library);
   if(((TextBlock)content.FindName("Main")).Text!="15m")throw new Exception("Case or outer whitespace");
   var linkedRow=Idx.Get(renamed,library);
   if(!Browser.Selectable(renamed,linkedRow)||Browser.Selectable(null,linkedRow)||
      Browser.Selectable(renamed,library.Records.Values.Single(x=>x[0]=="Edition")))
    throw new Exception("Browser game identity");
   renamed.Hidden=true;
   if(Browser.Selectable(renamed,linkedRow))throw new Exception("Hidden browser selection");
   renamed.Hidden=false;
   renamed.Name="#Test Remastered";
   if(Browser.Selectable(renamed,linkedRow))throw new Exception("Renamed browser selection");
   card.Present(renamed,library);
   RenderCard(card,700,"renamed-rated.png");
   if(Idx.Get(renamed,library)!=null||((TextBlock)content.FindName("Main")).Text!="—"||
      ((TextBlock)content.FindName("Critic")).Text!="72"||
      ((TextBlock)content.FindName("Source")).Text!="Title changed")
    throw new Exception("Renamed game inherited the wrong edition's time or lost its native rating");
   renamed.CriticScore=null;
   card.Present(renamed,library);
   RenderCard(card,700,"renamed-empty.png");
   RenderCard(card,1250,"renamed-wide.png");
   if(((FrameworkElement)content.FindName("Empty")).Visibility!=Visibility.Visible||
      ((TextBlock)content.FindName("EmptyTitle")).Text!="Title changed since export")
    throw new Exception("A stale title must be distinguishable from a missing link");
   renamed.Name="#Test";
   card.Present(renamed,library);
   if(((TextBlock)content.FindName("Main")).Text!="15m"||((TextBlock)content.FindName("Source")).Text!="HLTB  #123")
    throw new Exception("Restoring the exported title did not restore its time");
   File.WriteAllLines(path,new[]{first,first.ToLowerInvariant(),second});
   var duplicate=Snapshot.Read(path,true);
   if(duplicate.Records.Count!=1||duplicate.Records.Values.Single()[0]!="Edition")throw new Exception("Duplicate GUID");
   File.WriteAllLines(path,new[]{one,two,two,two});
   var archive=Snapshot.Read(path,false);
   if(archive.Records.Count!=1||archive.Notice=="")throw new Exception("Duplicate archive ID");
   var rows=Idx.Build(library,library);
   if(Idx.Search(rows,"#123").Count()!=2||Idx.Search(rows,"#1-23").Any()||
      Idx.Search(rows,"habeta").Any()||!Idx.Search(rows,"Beta").Any()||
      Idx.Search(Idx.Build(archive,missing),"#Test").Count()!=1||
      Idx.Search(Idx.Build(archive,library),"Edition").Count()!=1)
    throw new Exception("Archive fallback, hash title, linked edition or alias separator");
   File.WriteAllBytes(path,new byte[]{0x80});
   if(!Snapshot.Read(path,false).Notice.Contains("DecoderFallbackException"))throw new Exception("Bad UTF-8");
   File.WriteAllText(path,"");
   if(Snapshot.Read(path,false).Available)throw new Exception("Empty input");
   Console.WriteLine("Snapshot fallback, duplicate rejection, alias boundaries, regional editions and ID checks passed.");
  }finally{File.Delete(path);}
 }
 static IEnumerable<Row> Old(Row[] db,string text) {
   string q=Idx.Normal(text);
   if(text.TrimStart().StartsWith("#")){
    string id=text.TrimStart().Substring(1).Trim();
    if(Idx.Numeric(id))return db.Where(x=>x.d[6]==id);
    if(!id.Any(Char.IsLetter))return new Row[0];
   }
   if(q=="")return db;
   return db.Where(x=>x.k.Contains(q)||x.alt.Contains(q)).OrderBy(x=>x.k==q?0:x.k.StartsWith(q)?1:x.k.Contains(q)?2:3);
 }
 static double P(List<double> times,double value) {
  times.Sort();return times[(int)Math.Ceiling(value*times.Count)-1];
 }
 static void Test(Row[] rows) {
  string[] qs={"mario","mario kart","super mario world","air buster","Aero Blasters","kirby","#292","#5633","street fighter","super nintendo","galaga","zelda","unknown title no matches","mega man","x-men","pokemon","pokémon","metroid","silent hill","contra","animal crossing","fantasy","castlevania","zelda 2","Metal Slug 3","lion king","tetris","the","Mario Golf","Tatsujin"};
  var watch=Stopwatch.StartNew();Idx.Search(rows,qs[0]).ToList();watch.Stop();
  Console.WriteLine("{0} rows, first index + search {1:F2} ms",rows.Length,watch.Elapsed.TotalMilliseconds);
  foreach(var s in qs.Concat(new string[]{"","a","ab","#","  #99999999","1","The Legend of Zelda"}).Concat(rows.Where((r,j)=>j%233==0).Select(r=>r.d[0]))) {
   if(!Old(rows,s).SequenceEqual(Idx.Search(rows,s)))throw new Exception("Search differs for "+s);
  }
  var times=new[]{new List<double>(),new List<double>()};
  int found=0;
  for(int pass=0;pass<10;pass++)foreach(string q in qs)
    for(int test=0;test<2;test++) {
     int which=(test+pass)%2;
     watch.Restart();
     var results=(which==0?Old(rows,q):Idx.Search(rows,q)).Select(x=>x.d).ToList();
     watch.Stop();times[which].Add(watch.Elapsed.TotalMilliseconds);
     found+=results.Count;
    }
  if(found==0)throw new Exception("No results");
  foreach(var t in times)Console.WriteLine("{0} queries p50 {1:F4} p95 {2:F4} ms",t.Count,P(t,.5),P(t,.95));
  Console.WriteLine("Same results and order. Mean ratio {0:F1}x",times[0].Average()/times[1].Average());
 }
 // Each invocation starts a new CLR. The OS file cache is intentionally untouched.
 // Measure only the actual lazy snapshot, row construction and index paths.
 [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
 static void MeasureCollection(bool archive) {
  var timer=Stopwatch.StartNew();
  var rows=archive?Idx.Archive.Value:Idx.Games.Value;
  double load=timer.Elapsed.TotalMilliseconds;
  var hits=Idx.Search(rows,"mario").Select(r=>r.d).ToList();
  timer.Stop();
  var snapshot=archive?Idx.Times.Value:Idx.Library.Value.Result;
  if(!snapshot.Available||snapshot.Notice!=""||rows.Length==0||
     !Idx.Library.Value.Result.Available||Idx.Library.Value.Result.Notice!="")
    throw new Exception("Startup measurement requires clean, nonempty exports");
  Console.WriteLine(String.Format(System.Globalization.CultureInfo.InvariantCulture,
    "startup collection={0} rows={1} load_ms={2:F3} first_query_ms={3:F3} total_ms={4:F3} hits={5}",
    archive?"archive":"library",rows.Length,load,timer.Elapsed.TotalMilliseconds-load,
    timer.Elapsed.TotalMilliseconds,hits.Count));
 }
 static void MeasureStartup(bool archiveFirst) {
  Console.WriteLine("process_cold first={0} pointer_bytes={1}",archiveFirst?"archive":"library",IntPtr.Size);
  long baseline=GC.GetTotalMemory(true), before=baseline;
  foreach(bool archive in new[]{archiveFirst,!archiveFirst}){
   MeasureCollection(archive);
   // Collect outside the timer after the temporary result list has gone out of scope.
   long current=GC.GetTotalMemory(true);
   Console.WriteLine("retained collection={0} incremental_bytes={1} cumulative_bytes={2}",
     archive?"archive":"library",current-before,current-baseline);
   before=current;
  }
 }
 [STAThread] public static void Main(string[] args) {
  try {
   if(args.Length==1&&(args[0]=="--archive-first"||args[0]=="--library-first")){
    MeasureStartup(args[0]=="--archive-first");
    return;
   }
   CheckTonight();
   CheckSnapshots();
   CheckPreview();
   var root=(FrameworkElement)Idx.View("Stats");var win=(Window)Idx.View("View");
   foreach(var n in new string[]{"Query","Clear","All","Library","Results","Detail","Count","Linked","Context"})if(win.FindName(n)==null)throw new Exception(n);
   foreach(var n in new string[]{"Source","Critic","Community","Main","Extras","Complete","Lookup","EmptyTitle","EmptyHelp"})if(root.FindName(n)==null)throw new Exception(n);
   foreach(double w in new[]{780d,1050d,1500d}) {
    root.Measure(new Size(w,150));root.Arrange(new Rect(0,0,w,root.DesiredSize.Height));
    if(root.DesiredSize.Width>w+1)throw new Exception("Card too wide");
   }
   Console.WriteLine("WPF templates loaded and required controls resolved.");
   foreach(var n in new string[]{"Band0","Band1","Band2","Band3","SelectGame","Cover","TitleLine"})
      if(win.FindName(n)==null)throw new Exception(n);
   if(Row.Minutes("1h 02m")!=62 || Row.Minutes("58m")!=58 || Row.Minutes("—")!=0 ||
      Row.Minutes("3h 60m")!=0 || Row.Minutes("-1h 59m")!=0 || Row.Minutes("2h")!=120 ||
      Browser.Fits(0,60) || !Browser.Fits(60,60) || Browser.Fits(61,60) || !Browser.Fits(181,480))
       throw new Exception("Duration boundary");
   var readTimer=Stopwatch.StartNew();
   var snapshot=Idx.Library.Value.Result;
   Console.WriteLine("Library load and validation {0:F2}ms",readTimer.Elapsed.TotalMilliseconds);
   if(!snapshot.Available||snapshot.Notice!="")throw new Exception("Check library export: "+snapshot.Notice);
   if(!Idx.Times.Value.Available||Idx.Times.Value.Notice!="")throw new Exception("Check archive export: "+Idx.Times.Value.Notice);
   foreach(var collection in new[]{Idx.Games,Idx.Archive}){
    readTimer.Restart();
    var data=collection.Value;
    Console.WriteLine("{0} rows built in {1:F2} ms",data.Length,readTimer.Elapsed.TotalMilliseconds);
    int previous=0;
    foreach(int n in new[]{60,180,480}){
     var group=data.Where(x=>Browser.Fits(x.minutes,n)).ToList();
     if(group.Count<previous||group.Any(x=>x.d[6]==""||x.d[3]=="—"))throw new Exception("Wrong bucket");
     previous=group.Count;
     Console.WriteLine("{0} rows, {1} minutes, {2} hits",data.Length,n,previous);
    }
   }
   if(args.Length>0){
    var inputs=Directory.GetFiles(args[0]).Where(x=>new[]{".jpg",".jpeg",".png"}.Contains(Path.GetExtension(x))).Take(45).ToArray();
    if(inputs.Length<45)throw new Exception("Supply at least 45 local cover files");
    var sw=Stopwatch.StartNew();
    foreach(string f in inputs){
     var image=CoverPreview.Load(f);if(image==null||!image.IsFrozen||image.PixelHeight>144||image.PixelWidth>144)throw new Exception("Preview decode");
    }
    Console.WriteLine("Cold preview, {0} covers in {1:F2}ms",inputs.Length,sw.Elapsed.TotalMilliseconds);
    if(CoverPreview.Size!=32)throw new Exception("Preview cache limit");
    sw.Restart();foreach(string f in inputs.Skip(inputs.Length-32))CoverPreview.Load(f);
    Console.WriteLine("Cached 32 covers in {0:F2}ms",sw.Elapsed.TotalMilliseconds);
   }
   Test(Idx.Games.Value);Test(Idx.Archive.Value);
   CheckResults(win);
   var groups=Idx.Games.Value.Where(r=>r.d[6]!="").GroupBy(r=>r.d[6]).ToArray();
   foreach(var g in groups)if(!g.SequenceEqual(Idx.Search(Idx.Games.Value,"#"+g.Key)))throw new Exception("Edition mismatch");
   Console.WriteLine("Verified all {0} linked IDs, including {1} shared by multiple games",groups.Length,groups.Count(g=>g.Count()>1));
  } catch(Exception e){Console.WriteLine(e.ToString());Environment.ExitCode=1;}
 }
}

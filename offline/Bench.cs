using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using GraphiteLocal;
using Row=GraphiteLocal.Index.Row;
using Idx=GraphiteLocal.Index;

class Bench {
 static IEnumerable<Row> Old(Row[] db,string text) {
   string q=Idx.Normal(text);
   if(text.TrimStart().StartsWith("#"))return db.Where(x=>x.d[6]==q && q!="");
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
 [STAThread] public static void Main(string[] args) {
  try {
   var root=(FrameworkElement)Idx.View("Stats");var win=(Window)Idx.View("View");
   foreach(var n in new string[]{"Query","Clear","All","Library","Results","Detail","Count","Linked","Context"})if(win.FindName(n)==null)throw new Exception(n);
   foreach(var n in new string[]{"Source","Critic","Community","Main","Extras","Complete","Lookup"})if(root.FindName(n)==null)throw new Exception(n);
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
   foreach(var data in new[]{Idx.Games.Value,Idx.Archive.Value}){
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
     var image=CoverPreview.Load(f);if(image==null||!image.IsFrozen||image.PixelHeight>144)throw new Exception("Preview decode");
    }
    Console.WriteLine("Cold preview, {0} covers in {1:F2}ms",inputs.Length,sw.Elapsed.TotalMilliseconds);
    if(CoverPreview.Size!=32)throw new Exception("Preview cache limit");
    sw.Restart();foreach(string f in inputs.Skip(inputs.Length-32))CoverPreview.Load(f);
    Console.WriteLine("Cached 32 covers in {0:F2}ms",sw.Elapsed.TotalMilliseconds);
   }
   Test(Idx.Games.Value);Test(Idx.Archive.Value);
   var groups=Idx.Games.Value.Where(r=>r.d[6]!="").GroupBy(r=>r.d[6]).ToArray();
   foreach(var g in groups)if(!g.SequenceEqual(Idx.Search(Idx.Games.Value,"#"+g.Key)))throw new Exception("Edition mismatch");
   Console.WriteLine("Verified all {0} linked IDs, including {1} shared by multiple games",groups.Length,groups.Count(g=>g.Count()>1));
  } catch(Exception e){Console.WriteLine(e.ToString());Environment.ExitCode=1;}
 }
}

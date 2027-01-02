using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Playnite.SDK.Models;
namespace GraphiteLocal {
 internal static class CoverPreview {
  const int Limit=32;
  static readonly Dictionary<string,BitmapSource> images=new Dictionary<string,BitmapSource>();
  static readonly LinkedList<string> recent=new LinkedList<string>();
  internal static int Size { get {lock(images)return images.Count;} }
  internal static BitmapSource Load(string path) {
   if(String.IsNullOrWhiteSpace(path)||path.StartsWith(@"\\")||!Path.IsPathRooted(path))return null;
   var f=new FileInfo(path);
   if(!f.Exists || f.Length>16*1024*1024)return null;
   string key=f.FullName+"|"+f.LastWriteTimeUtc.Ticks+"|"+f.Length;
   lock(images) {
    BitmapSource existing;
    if(images.TryGetValue(key,out existing)) {
     recent.Remove(key);recent.AddFirst(key);return existing;
    }
   }
   var bitmap=new BitmapImage();
   using(var stream=File.OpenRead(path)){
    // A tiny file can still be huge when decoded. Read dimensions before allocating pixels.
    var frame=BitmapDecoder.Create(stream,BitmapCreateOptions.DelayCreation,BitmapCacheOption.None).Frames[0];
    int w=frame.PixelWidth,h=frame.PixelHeight;
    if(w<=0||h<=0||(long)w*h>32000000||Math.Max(w,h)>16384)return null;
    stream.Position=0;
    bitmap.BeginInit();
    if(w>h)bitmap.DecodePixelWidth=Math.Min(w,144);
    else bitmap.DecodePixelHeight=Math.Min(h,144);
    bitmap.CacheOption=BitmapCacheOption.OnLoad;
    bitmap.StreamSource=stream;bitmap.EndInit();bitmap.Freeze();
   }
   lock(images) {
    if(!images.ContainsKey(key)){
     images.Add(key,bitmap);recent.AddFirst(key);
     if(images.Count>Limit){images.Remove(recent.Last.Value);recent.RemoveLast();}
    }
   }
   return bitmap;
  }
 }
 class Browser {
  static Window active;
  internal static readonly int[] Limits={0,60,180,480};
  internal static bool Fits(int mins,int limit){return limit==0 || (mins>0 && mins<=limit);}
  internal static void ResetEmpty(TextBox query,ref int limit){
   if(limit!=0)limit=0;else query.Clear();
  }
  internal static void AdaptHeight(Window win,double height){
   bool compact=height<640;
   ((TextBlock)win.FindName("Eyebrow")).Visibility=compact?Visibility.Collapsed:Visibility.Visible;
   ((TextBlock)win.FindName("Heading")).FontSize=compact?20:30;
  }
  internal static void ShowEmpty(Window win,bool limited){
   ((TextBlock)win.FindName("NoResultsTitle")).Text=limited?"No matches within this time limit":"No matching games";
   ((TextBlock)win.FindName("NoResultsHelp")).Text=limited?
    "Games without a main story estimate are excluded.":"Try a shorter title, a regional name or an exact #HLTB ID.";
   ((Button)win.FindName("ResetSearch")).Content=limited?"Remove time limit":"Clear search";
   ((FrameworkElement)win.FindName("NoResults")).Visibility=Visibility.Visible;
  }
  internal static bool Selectable(Game game,string[] row){
   Guid id;
   return game!=null && !game.Hidden && row!=null && row.Length==11 &&
    Guid.TryParse(row[9],out id) && game.Id==id && Index.SameTitle(game,row[0]);
  }
  public static void Show(Game game,Snapshot data){
   if(active!=null)active.Close();
   var win=(Window)Index.View("View");active=win;
   win.Title="Graphite  •  Completion times";
   win.Owner=Application.Current.MainWindow;win.WindowStartupLocation=WindowStartupLocation.CenterOwner;
   var query=(TextBox)win.FindName("Query");var list=(ListBox)win.FindName("Results");
   var detail=(TextBlock)win.FindName("Detail");var count=(TextBlock)win.FindName("Count");
   var title=(TextBlock)win.FindName("TitleLine");var ctx=(TextBlock)win.FindName("Context");
   var view=(Button)win.FindName("SelectGame");var preview=(Image)win.FindName("Cover");
   var linked=(Button)win.FindName("Linked");var library=(Button)win.FindName("Library");
   var archive=(Button)win.FindName("All");
   var bands=Limits.Select((x,i)=>(Button)win.FindName("Band"+i)).ToArray();
   var seed=Index.Get(game,data);
   bool all=!data.Available || (game!=null && (seed==null || seed[6]==""));
   string prompt=game==null?"Find a game by title, alias or #HLTB ID.":"From your library   /   "+game.Name+(seed==null?"":"   ·   "+seed[1]);
   ctx.Text=data.Notice==""?prompt:data.Notice;
   query.Text=game==null?"":game.Name;
   linked.Visibility=seed!=null&&seed[6]!=""?Visibility.Visible:Visibility.Collapsed;
   linked.Content=seed==null?"":"#"+seed[6];
   var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(80)};
   var on=new SolidColorBrush(Color.FromRgb(65,70,78));
   var off=new SolidColorBrush(Color.FromRgb(34,37,42));
   int generation=0,selection=0,limit=0;bool closed=false,ready=false;Guid? target=null;
   string editionId=null;
   Action invalidate=delegate {
    ((FrameworkElement)win.FindName("NoResults")).Visibility=Visibility.Collapsed;
    ready=false;selection++;target=null;editionId=null;
    view.IsEnabled=false;list.IsEnabled=false;
   };
   Action refresh=async delegate {
    timer.Stop();
    int request=++generation;
    try{
     archive.Background=all?on:off;library.Background=all?off:on;
     for(int i=0;i<bands.Length;i++)bands[i].Background=Limits[i]==limit?on:off;
     bool mode=all;int max=limit;string term=query.Text;count.Text="Searching offline…";
     invalidate();
     var db=await Task.Run(()=>mode?Index.Archive.Value:Index.Games.Value);
     if(closed||request!=generation)return;
     var source=mode?Index.Times.Value:data;
     ctx.Text=source.Notice!=""?source.Notice:data.Notice!=""?data.Notice:prompt;
     if(!source.Available){
      list.ItemsSource=null;
      count.Text=mode?"Archive unavailable":"Library times unavailable";
      title.Text=source.Notice;
      detail.Text="Check the export and restart Playnite. You can still try the other collection.";
      return;
     }
     var result=await Task.Run(()=>Index.Search(db,term).Where(r=>Fits(r.minutes,max)).Select(x=>x.d).ToList());
     if(closed||request!=generation)return;
     list.SelectedIndex=-1;
     ready=true;list.IsEnabled=true;
     list.ItemsSource=result;
     count.Text=result.Count.ToString("N0")+" of "+db.Length.ToString("N0")+(mode?" archive entries":" games")+"   ·   "+(max==0?"All lengths":"Main story up to "+(max/60)+" h");
     if(result.Count>0) {
      list.SelectedIndex=Math.Max(0,seed==null?-1:result.FindIndex(r=>mode?r[6]==seed[6]&&r[6]!="":r==seed));
      list.ScrollIntoView(list.SelectedItem);
     }else{title.Text=detail.Text="";ShowEmpty(win,max!=0);}
    }catch(Exception ex){if(closed||request!=generation)return;Native.Log(ex);list.ItemsSource=null;count.Text="Index unavailable";detail.Text="Check the local data files.";}
   };
   list.SelectionChanged+=async delegate {
    int request=++selection;
    target=null;preview.Source=null;preview.Visibility=Visibility.Collapsed;view.IsEnabled=false;
    var row=list.SelectedItem as string[];
    editionId=null;view.Content=all?"Find library editions":"Show in library";
    view.ToolTip=all?"Show local games linked to the same HLTB ID":"Select this game in Playnite without launching it";
    if(row==null||!ready){detail.ToolTip=null;title.Text=detail.Text="";return;}
    title.Text=row[0]+"   ·   "+row[1]+(row[2]==""?"":"   ·   "+row[2]);
    detail.Text=(row[6]==""?"No linked time":"HLTB #"+row[6]+"   ·   Checked "+row[7])+
     (row[8].StartsWith("RA median")?"   ·   "+row[8]:"");
    if(row.Length>10 && row[10]!=""){
     var aliases=row[10].Split(new[]{" / "},StringSplitOptions.RemoveEmptyEntries).Where(s=>s!=row[0]);
     string extra=String.Join(" / ",aliases);
     if(extra!="")detail.Text+="\n"+extra;
    }
    detail.ToolTip=detail.Text;
    Guid id;
    if(all){
     if(!data.Available){view.Content="Library unavailable";return;}
     if(row[6]=="")return;
     try{
      int editions=await Task.Run(()=>Index.Search(Index.Games.Value,"#"+row[6]).Count());
      if(closed||request!=selection)return;
      if(editions>0){editionId=row[6];view.IsEnabled=true;view.Content="My library ("+editions+")";}
      else view.Content="No linked editions";
     }catch(Exception ex){Native.Log(ex);}
     return;
    }
    if(row.Length<10||!Guid.TryParse(row[9],out id)||Native.Api==null)return;
    try{
     var selected=Native.Api.Database.Games.Get(id);
     if(!Selectable(selected,row)){
      view.Content="Snapshot only";
      view.ToolTip="This snapshot entry changed or is unavailable. Refresh the export and restart Playnite.";
      detail.Text="Snapshot only   ·   This edition changed or is unavailable.";
      detail.ToolTip=view.ToolTip;
      return;
     }
     target=id;view.IsEnabled=true;
     var cover=selected.CoverImage;
     if(String.IsNullOrWhiteSpace(cover)||cover.Contains(":")||cover.Contains("..")||Path.IsPathRooted(cover))return;
     await Task.Delay(90);if(closed||request!=selection)return;
     var full=Native.Api.Database.GetFullFilePath(cover);
     var img=await Task.Run(()=>CoverPreview.Load(full));
     if(closed||request!=selection||img==null)return;
     preview.Source=img;preview.Visibility=Visibility.Visible;
    }catch(IOException){}catch(UnauthorizedAccessException){}catch(FileFormatException){}catch(NotSupportedException){}catch(Exception ex){Native.Log(ex);}
   };
   Action select=delegate {
    if(closed||!ready||!view.IsEnabled)return;
    if(all){
     if(editionId!=null){all=false;limit=0;query.Text="#"+editionId;refresh();}
     return;
    }
    if(!target.HasValue)return;
    try{
     var g=Native.Api.Database.Games.Get(target.Value);
     if(!Selectable(g,list.SelectedItem as string[])){
      selection++;target=null;view.IsEnabled=false;
      preview.Source=null;preview.Visibility=Visibility.Collapsed;
      view.Content="Snapshot only";
      detail.Text="This edition changed. Refresh the offline export and restart Playnite.";
      view.ToolTip=detail.Text;
      detail.ToolTip=detail.Text;
      return;
     }
     Native.Api.MainView.SwitchToLibraryView();Native.Api.MainView.SelectGame(g.Id);win.Close();
    }catch(Exception ex){Native.Log(ex);detail.Text="Unable to select this game. Check the current library filters.";}
   };
   view.Click+=delegate{select();};
   linked.Click+=delegate{if(seed!=null){all=true;limit=0;query.Text="#"+seed[6];refresh();}};
   query.TextChanged+=delegate{generation++;invalidate();timer.Stop();timer.Start();};
   timer.Tick+=delegate{refresh();};
   library.Click+=delegate{all=false;refresh();};
   archive.Click+=delegate{all=true;refresh();};
   foreach(var btn in bands){var b=btn;b.Click+=delegate{limit=Limits[Array.IndexOf(bands,b)];refresh();};}
   ((Button)win.FindName("Clear")).Click+=delegate{limit=0;query.Clear();query.Focus();refresh();};
   ((Button)win.FindName("ResetSearch")).Click+=delegate{
    ResetEmpty(query,ref limit);
    query.Focus();refresh();
   };
   win.SizeChanged+=delegate{AdaptHeight(win,win.ActualHeight);};
   win.Loaded+=delegate{refresh();query.Focus();query.SelectAll();};
   win.PreviewKeyDown+=(s,e)=>{
    if(e.Key==Key.Escape){e.Handled=true;win.Close();}
    else if(e.Key==Key.F && Keyboard.Modifiers==ModifierKeys.Control){e.Handled=true;query.Focus();query.SelectAll();}
    else if(e.Key==Key.Down && query.IsKeyboardFocusWithin && ready && list.SelectedIndex>=0){
     e.Handled=true;var item=list.ItemContainerGenerator.ContainerFromIndex(list.SelectedIndex) as ListBoxItem;
     if(item!=null)item.Focus();else list.Focus();
    }
    else if(e.Key==Key.Enter && list.IsKeyboardFocusWithin){e.Handled=true;select();}
   };
   win.Closed+=delegate{closed=true;generation++;selection++;timer.Stop();active=null;};
   win.Show();
  }
 }
}

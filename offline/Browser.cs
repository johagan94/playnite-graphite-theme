using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Playnite.SDK.Models;
namespace GraphiteLocal {
 class Browser {
  static Window active;
  public static void Show(Game g){
   if(active!=null)active.Close();
   var win=(Window)Index.View("View");active=win;
   win.Title="Graphite 2.2  •  Offline times";
   win.Owner=Application.Current.MainWindow;win.WindowStartupLocation=WindowStartupLocation.CenterOwner;
   var q=(TextBox)win.FindName("Query");var list=(ListBox)win.FindName("Results");
   var detail=(TextBlock)win.FindName("Detail");var count=(TextBlock)win.FindName("Count");var ctx=(TextBlock)win.FindName("Context");
   var seed=Index.Get(g);bool all=g!=null && (seed==null||seed[6]=="");
   ctx.Text=g==null?"Search by title or #HLTB ID. Use the archive to compare other editions.":"Opened from   /   "+g.Name+(seed==null?"":"   /   "+seed[1]+"   /   "+seed[8]+(seed[6]==""?"":"   /   HLTB #"+seed[6]));
   q.Text=g==null?"":g.Name;
   var match=(Button)win.FindName("Linked");
   match.Visibility=seed!=null && seed[6]!=""?Visibility.Visible:Visibility.Collapsed;
   match.Content=seed==null?"":"#"+seed[6];
   var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(80)};
   int generation=0; bool closed=false; Action refresh=async delegate{
    timer.Stop();
    try{
     var l=(Button)win.FindName("Library");var a=(Button)win.FindName("All");
     var on=new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(72,82,97));
     var off=new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(34,38,45));
     a.Background=all?on:off;l.Background=all?off:on;
     int request=++generation; bool archive=all; string term=q.Text; count.Text="Searching offline…"; var db=await System.Threading.Tasks.Task.Run(()=>archive?Index.Archive.Value:Index.Games.Value); if(closed || request!=generation || term!=q.Text)return;
     var matches=await System.Threading.Tasks.Task.Run(()=>Index.Search(db,term).Select(x=>x.d).ToList()); if(closed || request!=generation || term!=q.Text)return;
     list.ItemsSource=matches;
     count.Text=(all?"HLTB archive":"My library")+"    /    "+matches.Count.ToString("N0")+" of "+db.Length.ToString("N0")+"    /    Offline snapshot. Verify the edition before using a time.";
     if(matches.Count>0){
      list.SelectedIndex=Math.Max(0,seed==null?-1:matches.FindIndex(r=>all?r[6]==seed[6]&&r[6]!="":r==seed));
      list.ScrollIntoView(list.SelectedItem);
     }else detail.Text="No results. Try a shorter title or switch collections.";
    }catch(Exception ex){Native.Log(ex);count.Text="Local data unavailable";list.ItemsSource=null;}
   };
   list.SelectionChanged+=delegate{
    var r=list.SelectedItem as string[];detail.Text=r==null?"":r[0]+"   ·   "+r[1]+"   "+r[2]+"\n"+r[8]+(r[6]!=""?"   /   HLTB #"+r[6]+"   /   "+r[7]:"")+(r.Length>10&&r[10]!=""?"   /   "+r[10]:"");
   };
   match.Click+=delegate{if(seed!=null){all=true;q.Text="#"+seed[6];refresh();}};
   q.TextChanged+=delegate{generation++;timer.Stop();timer.Start();};timer.Tick+=delegate{refresh();};
   ((Button)win.FindName("Library")).Click+=delegate{all=false;refresh();};
   ((Button)win.FindName("All")).Click+=delegate{all=true;refresh();};
   ((Button)win.FindName("Clear")).Click+=delegate{q.Clear();q.Focus();};
   win.Loaded+=delegate{refresh();q.Focus();q.SelectAll();};
   win.PreviewKeyDown+=(s,e)=>{if(e.Key==System.Windows.Input.Key.Escape){e.Handled=true;win.Close();}};
   win.Closed+=delegate{closed=true;generation++;timer.Stop();active=null;};
   win.Show();
  }
 }
}

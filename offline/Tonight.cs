using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Playnite.SDK.Models;
using Playnite.SDK.Plugins;

namespace GraphiteLocal {
 // An explicit Desktop launcher context. The ordinary title search stays untouched.
 internal sealed class Tonight : SearchContext {
  const int Limit=25;
  readonly Func<Guid,Game> resolve;
  readonly Action<Guid> select;
  internal Tonight(Func<Guid,Game> resolve,Action<Guid> select){
   this.resolve=resolve;
   this.select=select;
   Label="Tonight";
   Description="Find installed games by main story time";
   Hint="Try 90m, 2h mario or #292. Enter selects a game in your library.";
   UseAutoSearch=false;
   Delay=140;
  }

  // Only a leading, whole time token is special. Preserve numbered titles and exact IDs.
  internal static bool Parse(string input,out string title,out int minutes){
   title=(input??"").Trim();minutes=0;
   var parts=title.Split((char[])null,2,StringSplitOptions.RemoveEmptyEntries);
   if(parts.Length==0)return true;
   string token=parts[0].ToLowerInvariant();
   if(token.Length<2 || !(token.EndsWith("h")||token.EndsWith("m")))return true;
   string number=token.Substring(0,token.Length-1);
   if(!number.All(c=>c>='0'&&c<='9'))return true;
   int n,scale=token.EndsWith("h")?60:1;
   if(!Int32.TryParse(number,NumberStyles.None,CultureInfo.InvariantCulture,out n)||n<1||n>300000/scale)return false;
   minutes=n*scale;
   title=parts.Length==2?parts[1].Trim():"";
   return true;
  }

  Game Available(Guid id,string title){
   Game game=resolve(id);
   if(game==null || game.Hidden || !game.IsInstalled)return null;
   // An old export can survive a rename or an edition correction.
   return String.Equals((game.Name??"").Trim(),title.Trim(),StringComparison.OrdinalIgnoreCase)?game:null;
  }
  void Choose(Guid id,string title){
   try{
    if(Available(id,title)!=null)select(id);
    else Native.Api.Dialogs.ShowMessage("This edition changed or is no longer available. Check the library and refresh the export.","Tonight");
   }catch(Exception ex){Native.Log(ex);}
  }
  static SearchItem Help(string message,string detail){
   return new SearchItem(message,"Browse times",()=>Native.Open(null)){Description=detail};
  }
  public override IEnumerable<SearchItem> GetSearchResults(GetSearchResultsArgs args){
   if(args.CancelToken.IsCancellationRequested)return new SearchItem[0];
   try{
    return Results(args.SearchTerm,args.CancelToken,Index.Games.Value);
   }catch(Exception ex){
    Native.Log(ex);
    return new[]{Help("Unable to read completion times","Check the offline extension log and exports.")};
   }
  }
  internal IEnumerable<SearchItem> Results(string term,System.Threading.CancellationToken token,Index.Row[] rows){
   string title;int budget;
   if(token.IsCancellationRequested)return new SearchItem[0];
   if(!Parse(term,out title,out budget))
    return new[]{Help("Choose a positive time limit",Hint)};
   if(rows.Length==0)return new[]{Help("No library times available","Check library.tsv and restart Playnite.")};
   if(title==""&&budget==0)return new[]{Help("How much time do you have?",Hint)};
   if(title!=""&&Index.Normal(title)=="")return new[]{Help("Enter a title or a complete #ID",Hint)};
   var matches=Index.Search(rows,title).Where(r=>r.minutes>0 && (budget==0||r.minutes<=budget));
   // With no title, prefer games closest to the budget. Otherwise retain exact-title ranking.
   if(title=="")matches=matches.OrderByDescending(r=>r.minutes);
   var result=new List<SearchItem>();
   foreach(var row in matches){
    if(token.IsCancellationRequested)return new SearchItem[0];
    Guid id;
    if(!Guid.TryParse(row.d[9],out id))continue;
    var game=Available(id,row.d[0]);
    if(game==null)continue;
    string description=row.d[1]+"   ·   Main "+row.d[3]+"   ·   HLTB #"+row.d[6];
    result.Add(new SearchItem(game.Name,"Show in library",()=>Choose(id,row.d[0])){Description=description});
    if(result.Count==Limit)break;
   }
   if(token.IsCancellationRequested)return new SearchItem[0];
   if(result.Count==0)result.Add(Help("No installed games match","Try another title or a longer limit. A main story estimate is required."));
   return result;
  }
 }
}

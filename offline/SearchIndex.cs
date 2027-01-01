using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace GraphiteLocal {
 internal static class SearchIndex {
  // One immutable table per library or archive. Do not retain obsolete revisions.
  static readonly ConditionalWeakTable<Index.Row[], Table> tables =
      new ConditionalWeakTable<Index.Row[], Table>();

  internal static IEnumerable<Index.Row> Find(Index.Row[] rows, string query) {
   string raw=query.Trim();
   bool marker=raw.StartsWith("#",StringComparison.Ordinal);
   bool id=marker && Index.Numeric(raw.Substring(1).Trim());
   // A leading hash also occurs in titles. Never remove punctuation to form an ID.
   if(marker && !id && !raw.Any(Char.IsLetter))return new Index.Row[0];
   string term = Index.Normal(query);
   if (term.Length==0) return id ? new Index.Row[0] : rows;
   Table t = tables.GetValue(rows, r => new Table(r));
   return t.Lookup(term, id);
  }

  sealed class Table {
   const int Mask = 16383;
   readonly List<Index.Row>[] postings = new List<Index.Row>[Mask+1];
   readonly Dictionary<string,Index.Row> first;
   readonly Dictionary<string,List<Index.Row>> shared = new Dictionary<string,List<Index.Row>>();
   readonly Index.Row[] rows;
   static int Bucket(string key,int pos) {
    return ((key[pos]*131 + key[pos+1])*131+key[pos+2]) & Mask;
   }
   void Add(string key, Index.Row row) {
    for (int i=0;i+2<key.Length;i++) {
     int n=Bucket(key,i);
     var bucket=postings[n] ?? (postings[n]=new List<Index.Row>());
     if (bucket.Count==0 || bucket[bucket.Count-1]!=row) bucket.Add(row);
    }
   }
   internal Table(Index.Row[] input) {
    rows=input;
    first=new Dictionary<string,Index.Row>(input.Length);
    foreach (var row in input) {
     Add(row.k,row); Add(row.alt,row);
     if (row.d[6].Length==0) continue;
     // Most IDs identify just one row. Only allocate a list for shared editions.
     Index.Row original;
     if (!first.TryGetValue(row.d[6],out original)) {
      first.Add(row.d[6],row);
      continue;
     }
     List<Index.Row> values;
     if (!shared.TryGetValue(row.d[6],out values))
       shared.Add(row.d[6],values=new List<Index.Row>{original});
     values.Add(row);
    }
   }
   internal IEnumerable<Index.Row> Lookup(string q,bool id) {
    if (id) {
     List<Index.Row> matches;
     if (shared.TryGetValue(q,out matches)) return matches;
     Index.Row single;
     if (first.TryGetValue(q,out single)) return new[]{single};
     return new Index.Row[0];
    }
    // Smallest posting list is a superset. Verify each candidate to exclude collisions.
    IList<Index.Row> candidates=rows;
    for (int i=0;i+2<q.Length;i++) {
     var bucket=postings[Bucket(q,i)];
     if (bucket==null) return new Index.Row[0];
     if (bucket.Count<candidates.Count) candidates=bucket;
    }
    var exact=new List<Index.Row>();
    var prefix=new List<Index.Row>();
    var body=new List<Index.Row>();
    var aliases=new List<Index.Row>();
    foreach (var row in candidates) {
     int pos=row.k.IndexOf(q,StringComparison.Ordinal);
     if (pos==0 && q.Length==row.k.Length) exact.Add(row);
     else if (pos==0) prefix.Add(row);
     else if (pos>0) body.Add(row);
     else if (row.alt.IndexOf(q,StringComparison.Ordinal)>=0) aliases.Add(row);
    }
    exact.AddRange(prefix); exact.AddRange(body); exact.AddRange(aliases);
    return exact;
   }
  }
 }
}

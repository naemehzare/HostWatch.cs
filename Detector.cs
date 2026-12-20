using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Security.Cryptography;

// Each observation uses only older observations for lag and trailing average.
public sealed class Detector {
 public const int Need=1440, Window=6;
 const int FitCount=Need*3/4;
 readonly Queue<double[]> past=new Queue<double[]>(); readonly List<double[]> train=new List<double[]>();
 double[] center,scale; public double Limit; public int Streak, Count; public bool Ready { get{return center!=null;} }
 static double Q(IEnumerable<double> values,double q){var a=values.OrderBy(v=>v).ToArray();return a[(int)Math.Ceiling((a.Length-1)*q)];}
 double Distance(double[] x){return Math.Sqrt(x.Select((v,j)=>Math.Pow((v-center[j])/scale[j],2)).Average());}
 // v2: two-hour baseline, 5-second cadence, 5 input channels, lag + trailing mean, 15 fitted axes.
 const int Magic=0x325748; const int Payload=4+31*8;
 public void Save(string path){
  if(!Ready)throw new InvalidOperationException("Incomplete model");
  Directory.CreateDirectory(Path.GetDirectoryName(path));string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{using(var buf=new MemoryStream())using(var writer=new BinaryWriter(buf))using(var hash=SHA256.Create()){
   writer.Write(Magic);writer.Write(Limit);foreach(var v in center)writer.Write(v);foreach(var v in scale)writer.Write(v);writer.Flush();var bytes=buf.ToArray();
   using(var f=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.Write(bytes,0,bytes.Length);var digest=hash.ComputeHash(bytes);f.Write(digest,0,digest.Length);f.Flush(true);}
   if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
  }}finally{if(File.Exists(tmp))File.Delete(tmp);}
 }
 public void Restore(string path){
  using(var f=File.OpenRead(path))using(var r=new BinaryReader(f))using(var hash=SHA256.Create()){
   if(f.Length!=Payload+32)throw new InvalidDataException();var bytes=r.ReadBytes(Payload);if(!hash.ComputeHash(bytes).SequenceEqual(r.ReadBytes(32)))throw new InvalidDataException();
   using(var b=new BinaryReader(new MemoryStream(bytes))){if(b.ReadInt32()!=Magic)throw new InvalidDataException();double limit=b.ReadDouble();var c=new double[15];var s=new double[15];for(int i=0;i<15;i++)c[i]=b.ReadDouble();for(int i=0;i<15;i++)s[i]=b.ReadDouble();
   if(c.Concat(s).Concat(new[]{limit}).Any(v=>double.IsNaN(v)||double.IsInfinity(v))||limit<1||s.Any(v=>v<=0))throw new InvalidDataException();
   Gap();train.Clear();center=c;scale=s;Limit=limit;Count=Need;}
  }
 }
 public double DisplayBaseline(int i){if(!Ready)throw new InvalidOperationException();return i<3?center[i]:(Math.Exp(center[i])-1)/1024;}
 public void Gap(){past.Clear(); Streak=0;}
 public double? Add(double[] x){if(x.Length!=5||x.Any(v=>double.IsNaN(v)||double.IsInfinity(v)))throw new ArgumentException();
 double[] vector=null;if(past.Count==Window){var prev=past.Last();vector=x.Concat(x.Select((v,i)=>v-prev[i])).Concat(x.Select((v,i)=>v-past.Average(r=>r[i]))).ToArray();past.Dequeue();} past.Enqueue((double[])x.Clone());if(vector==null)return null;
 if(!Ready){train.Add(vector);Count=train.Count;if(Count==Need){var fit=train.Take(FitCount).ToList();center=new double[15];scale=new double[15];double[] floors={2,1,0.3,0.35,0.35};for(int i=0;i<15;i++){int j=i;center[i]=Q(fit.Select(v=>v[j]),.5);scale[i]=Math.Max(floors[i%5],1.4826*Q(fit.Select(v=>Math.Abs(v[j]-center[j])),.5));} Limit=Math.Max(1,Q(train.Skip(FitCount).Select(Distance),.95));train.Clear();}return null;}
 double score=Distance(vector);Streak=score>Limit?Streak+1:0;return score;}
}

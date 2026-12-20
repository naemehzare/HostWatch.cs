using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

// Independent scales: percent tiles use 0..100, traffic tiles use their own rolling peak.
sealed class MetricTile : Panel {
 readonly string title, unit; readonly Color accent; readonly List<double> values=new List<double>();
 public MetricBand Band;public string Caption{get{return title;}}public string Unit{get{return unit;}}
 readonly Font number=new Font("Segoe UI",17,FontStyle.Bold);
 public MetricTile(string title,string unit,Color accent){this.title=title;this.unit=unit;this.accent=accent;DoubleBuffered=true;Dock=DockStyle.Fill;Margin=new Padding(3);BackColor=Color.FromArgb(24,36,56);}
 public void Push(double v){if(values.Count==120)values.RemoveAt(0);values.Add(v);Invalidate();}
 public void ResetSeries(){if(Band!=null)Band.Gap();values.Clear();Invalidate();}
 protected override void Dispose(bool disposing){if(disposing)number.Dispose();base.Dispose(disposing);}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;int w=Width,h=Height;if(w<32||h<66)return;
 TextRenderer.DrawText(g,title,Font,new Rectangle(8,5,w-16,25),Color.LightSteelBlue,TextFormatFlags.Right|TextFormatFlags.RightToLeft|TextFormatFlags.EndEllipsis);
 string value=values.Count==0?"—":values.Last().ToString("0.#")+" "+unit;
 TextRenderer.DrawText(g,value,number,new Rectangle(6,30,w-12,39),Band!=null&&Band.Side!=0?Color.Salmon:Color.WhiteSmoke,TextFormatFlags.HorizontalCenter|TextFormatFlags.EndEllipsis);
 if(values.Count==0)return;float left=9,right=w-9,top=72,bottom=h-10;if(bottom<=top)return;double max=Math.Max(unit=="%"?100:Math.Max(1,values.Max()*1.08),Band==null?0:Band.High*1.05);
 if(Band!=null){Func<double,float> y=v=>bottom-(float)(v/max)*(bottom-top);using(var bg=new SolidBrush(Color.FromArgb(32,Color.MediumSeaGreen)))using(var edge=new Pen(Color.Orange,1))using(var mid=new Pen(Color.LightSteelBlue,1)){mid.DashStyle=DashStyle.Dot;g.FillRectangle(bg,left,y(Band.High),right-left,y(Band.Low)-y(Band.High));g.DrawLine(mid,left,y(Band.Mid),right,y(Band.Mid));g.DrawLine(edge,left,y(Band.High),right,y(Band.High));g.DrawLine(edge,left,y(Band.Low),right,y(Band.Low));}}
 using(var grid=new Pen(Color.FromArgb(46,63,83)))g.DrawLine(grid,left,bottom,right,bottom);
 var pts=values.Select((v,i)=>new PointF(right-(values.Count-1-i)*(right-left)/119f,bottom-(float)(v/max)*(bottom-top))).ToArray();
 using(var line=new Pen(accent,2))using(var fill=new SolidBrush(Color.FromArgb(40,accent)))using(var dot=new SolidBrush(accent)){if(pts.Length>1){g.FillPolygon(fill,pts.Concat(new[]{new PointF(right,bottom),new PointF(pts[0].X,bottom)}).ToArray());g.DrawLines(line,pts);}var last=pts.Last();g.FillEllipse(dot,last.X-3,last.Y-3,6,6);}}
}

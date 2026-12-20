// Equality belongs to the band. First outside sample after start/gap is an entry.
public sealed class MetricBand {
 public readonly double Mid, Low, High;
 public int Side {get;private set;}
 public MetricBand(double mid){Mid=mid;Low=mid-mid*0.15;High=mid+mid*0.15;}
 public bool Update(double value){int next=value<Low?-1:value>High?1:0;bool entry=next!=0&&next!=Side;Side=next;return entry;}
 public void Gap(){Side=0;}
}

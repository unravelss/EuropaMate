using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

// Read vanilla stats from the selected installation. Never cache game XML on disk.
internal sealed class LocalStats {
 internal readonly Dictionary<string,string> Ores=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
 internal readonly List<string[]> Pages=new List<string[]>();
 static string Attr(XElement x,string name,string fallback=""){
  var a=x.Attributes().FirstOrDefault(y=>y.Name.LocalName.Equals(name,StringComparison.OrdinalIgnoreCase));
  return a==null?fallback:a.Value;
 }
 static bool Is(XElement x,string name){return x.Name.LocalName.Equals(name,StringComparison.OrdinalIgnoreCase);}
 static XElement Read(string path){
  using(var r=XmlReader.Create(path,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=24000000}))return XElement.Load(r);
 }
 static LocalStats current;
 internal static LocalStats From(string dir){return current??(current=new LocalStats(dir));}
 internal int WeaponCount,AmmoCount;
 void Group(string cat,string title,List<string> lines,int count,string note){
  int width=Math.Max(1,(lines.Count+count-1)/count);
  for(int i=0;i<lines.Count;i+=width)
   Pages.Add(new[]{cat,title+" "+(i/width+1),note+"\n\n"+string.Join("\n\n",lines.Skip(i).Take(width))});
 }
 LocalStats(string dir){
  var names=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
  Func<string,string> label=id=>names.ContainsKey(id)?names[id]:id;
  var guns=new List<string>();var hits=new List<string>();var rates=new List<string>();var ore=new List<string>();
  var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  try{
   foreach(string xml in Directory.GetFiles(Path.Combine(dir,"Content","Texts",Install.English?"English":"SimplifiedChinese"),"*Vanilla*.xml")){
    foreach(var e in Read(xml).Elements()){
     var key=e.Name.LocalName;
     if(key.StartsWith("entityname.",StringComparison.OrdinalIgnoreCase))names[key.Substring(11)]=e.Value.Trim();
    }
   }
   foreach(var file in Read(Path.Combine(dir,"Content","ContentPackages","Vanilla.xml")).Elements().Where(x=>Is(x,"Item"))){
    var rel=Attr(file,"file").Replace('\\','/');
    if(!rel.StartsWith("Content/Items/",StringComparison.OrdinalIgnoreCase)||rel.Contains("..")||rel.Contains(":"))continue;
    var path=Path.Combine(dir,rel);
    if(!File.Exists(path))continue;
    XElement root;try{root=Read(path);}catch(XmlException){continue;}
    foreach(var item in (Is(root,"Item")?new[]{root}:root.Elements()).Where(x=>Is(x,"Item"))){
     string id=Attr(item,"identifier");if(id==""||!seen.Add(id))continue;
     string title=label(id)+" ["+id+"]  ";
     if(Attr(item,"tags").Split(',').Any(t=>t.Trim().Equals("ore",StringComparison.OrdinalIgnoreCase))||id=="paralyxis"){
      var price=item.Elements().FirstOrDefault(x=>Is(x,"Price"));
      string value=price==null?"—":Attr(price,"baseprice","—");
      var parts=item.Elements().Where(x=>Is(x,"Deconstruct")).SelectMany(x=>x.Elements()).Where(x=>Is(x,"Item")&&Attr(x,"identifier")!="").GroupBy(x=>Attr(x,"identifier")).Select(g=>label(g.Key)+" × "+g.Sum(x=>{int n;return int.TryParse(Attr(x,"amount"),out n)?n:1;})).ToArray();
      var info=value+" MK"+(parts.Length==0?"":" · "+string.Join(", ",parts));
      ore.Add(title+info);Ores[label(id)]=Ores[id]=label(id)+" "+value+" MK"+(parts.Length>0?" · "+parts[0]:"");
     }
     foreach(var gun in item.Elements().Where(x=>Is(x,"RangedWeapon"))){
      string delay=Attr(gun,"reload","—");double sec;
      string rpm=double.TryParse(delay,NumberStyles.Float,CultureInfo.InvariantCulture,out sec)&&sec>0?(60/sec).ToString("0.##",CultureInfo.InvariantCulture):"—";
      var tags=item.Descendants().Where(x=>Is(x,"Containable")).Select(x=>Attr(x,"items")).Where(x=>x!="").Distinct();
      guns.Add(title+delay+" s   "+string.Join(", ",tags));
      rates.Add(title+rpm+" / min   penetration "+Attr(gun,"penetration","—")+"   multiplier "+Attr(gun,"damagemultiplier","—"));
     }
     foreach(var proj in item.Elements().Where(x=>Is(x,"Projectile"))){
      var effects=proj.Descendants().Where(x=>Is(x,"Affliction")&&Attr(x,"identifier")!="").Select(x=>Attr(x,"identifier")+" "+Attr(x,"strength","—")+(Attr(x,"probability")==""?"":" × "+Attr(x,"probability"))).ToArray();
      if(effects.Length>0)hits.Add(title+string.Join(", ",effects));
     }
    }
   }
  }catch(IOException){}catch(UnauthorizedAccessException){}catch(XmlException){}
  WeaponCount=guns.Count;AmmoCount=hits.Count;
  const string note="本机原版直接定义，未计技能、装甲和弹匣。容纳标签可能包含配件。";
  Group("武器对比","射击间隔与容纳标签",guns,3,note);
  Group("武器对比","弹药效果",hits,7,note);
  Group("武器对比","理论射速",rates,3,note);
  Group("矿物指南","矿物指南",ore,4,"本机基础价格与分解物，实际交易和产量以游戏为准。");
 }
}

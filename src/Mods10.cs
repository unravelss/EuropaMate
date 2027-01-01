using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Windows.Forms;
using System.Drawing;
partial class Dive{
 class Pack10{
  public string title,id,version,target,path;public bool enabled,unknown;
  public List<string> rows=new List<string>(),warnings=new List<string>();
  public Dictionary<string,XElement> defs=new Dictionary<string,XElement>(StringComparer.OrdinalIgnoreCase);
  public Dictionary<string,string> words=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
  public string Name(string id){string n;return words.TryGetValue("entityname."+id,out n)?n:id;}
  public override string ToString(){return (unknown?"[状态未知] ":enabled?"[配置已启用] ":"[已安装] ")+title+"  "+version;}
 }
 List<Pack10> packs10=new List<Pack10>();List<string> errors10=new List<string>();bool scanned10;
 static XElement ReadXml10(string file){
  using(var r=XmlReader.Create(file,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=24000000}))return XElement.Load(r);
 }
 static string Safe10(string folder,string name){
  name=name.Replace('/','\\');if(name.StartsWith("%ModDir%\\",StringComparison.OrdinalIgnoreCase))name=name.Substring(9);
  if(name.Contains(":")||name.Contains("..")||Path.IsPathRooted(name)||name.Contains("%"))return null;
  var p=Path.GetFullPath(folder);foreach(string part in name.Split('\\')){
   if(string.IsNullOrWhiteSpace(part)||part==".")continue;
   p=Path.Combine(p,part);if((File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)return null;
  }
  return p;
 }
 void Scan10(){
  var steam=Path.GetFullPath(Path.Combine(dir,@"..\..\workshop\content\602960"));
  var installed=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"Daedalic Entertainment GmbH\Barotrauma\WorkshopMods\Installed");
  ScanRoots10(new[]{installed,Path.Combine(dir,"LocalMods"),steam},Path.Combine(dir,"config_player.xml"));
 }
 void ScanRoots10(string[] roots,string config){
  packs10.Clear();errors10.Clear();scanned10=true;
  bool configOk=true;var enabled=new List<string>();try{
   enabled=ReadXml10(config).Descendants().Where(x=>x.Ancestors().Any(z=>z.Name.LocalName.Equals("contentpackages",StringComparison.OrdinalIgnoreCase))).Select(x=>Attr(x,"path").Replace('\\','/').ToLowerInvariant()).ToList();
  }catch{configOk=false;errors10.Add("无法读取游戏配置，启用状态未知。");}
  var known=new Dictionary<string,Pack10>(StringComparer.OrdinalIgnoreCase);
  foreach(var root in roots){
   string[] dirs;try{dirs=Directory.GetDirectories(root);}catch(DirectoryNotFoundException){continue;}catch{errors10.Add("不能读取 "+Path.GetFileName(root));continue;}
   foreach(string folder in dirs)try{
    if((File.GetAttributes(folder)&FileAttributes.ReparsePoint)!=0)continue;
    var file=Path.Combine(folder,"filelist.xml");if(!File.Exists(file))continue;
    var doc=ReadXml10(Safe10(folder,"filelist.xml"));
    string id=Attr(doc,"steamworkshopid"),title=Attr(doc,"name"),leaf=Path.GetFileName(folder);
    string slug=leaf.ToLowerInvariant();
    bool local=Path.GetFileName(root).Equals("LocalMods",StringComparison.OrdinalIgnoreCase);
    bool active=enabled.Any(x=>x.TrimStart('.','/').Equals((local?"localmods/":"workshopmods/installed/")+slug+"/filelist.xml")||x.Equals(file.Replace('\\','/'),StringComparison.OrdinalIgnoreCase)||(!local&&(x.EndsWith("/workshopmods/installed/"+slug+"/filelist.xml")||x.EndsWith("/workshop/content/602960/"+slug+"/filelist.xml")))||x==slug+"/filelist.xml");
    string unique=!local&&id!=""&&id!="0"?"steam"+id:folder;
    Pack10 previous;
    if(known.TryGetValue(unique,out previous)){
     if(!active||previous.enabled){if(previous.version!=Attr(doc,"modversion"))previous.warnings.Add("本机另有版本 "+Attr(doc,"modversion"));continue;}
     packs10.Remove(previous);
    }
    var p=new Pack10{path=leaf,id=id,title=title==""?leaf:title,target=Attr(doc,"gameversion"),version=Attr(doc,"modversion"),enabled=active,unknown=!configOk};known[unique]=p;
    packs10.Add(p);
    foreach(var entry in doc.Elements()){
     string type=entry.Name.LocalName.ToLowerInvariant(),rel=Attr(entry,"file");
     if(rel=="")continue;
     try{
      var path=Safe10(folder,rel);
      if(path==null||!File.Exists(path)){p.warnings.Add("外部引用或缺失  "+Path.GetFileName(rel));continue;}
      if(type=="submarine"){p.rows.Add("潜艇文件    "+Path.GetFileName(path));continue;}
      if(type=="character")p.rows.Add("生物定义    "+rel);
      if(!path.EndsWith(".xml",StringComparison.OrdinalIgnoreCase)||type!="item"&&type!="text")continue;
      var x=ReadXml10(path);
      if(type=="text"){
       string lang=(Attr(x,"language")+" "+rel).ToLowerInvariant().Replace(" ","").Replace("_","").Replace("-","");if(lang.Contains("simplifiedchinese")||lang.Contains("chinesesimplified")||lang.Contains("zhcn")||lang.Contains("简体"))foreach(var word in x.Elements())p.words[word.Name.LocalName]=word.Value;
      }else foreach(var item in x.DescendantsAndSelf().Where(o=>o.Name.LocalName.Equals("item",StringComparison.OrdinalIgnoreCase)&&!o.Ancestors().Any(k=>k.Name.LocalName.Equals("item",StringComparison.OrdinalIgnoreCase)))){
       string key=Attr(item,"identifier");if(key!=""){if(p.defs.ContainsKey(key))p.warnings.Add("包内重复标识符 "+key);p.defs[key]=item;}
      }
     }catch{p.warnings.Add("无法解析  "+rel);}
    }
    foreach(var kv in p.defs){
     string text=p.Name(kv.Key)+"    "+kv.Key+"   "+Attr(kv.Value,"category");
     foreach(var recipe in Kids80(kv.Value,"Fabricate"))text+="\r\n    配方    "+string.Join("、",Kids80(recipe,"RequiredItem").Select(m=>p.Name(Attr(m,"identifier")!=""?Attr(m,"identifier"):Attr(m,"tag"))+" ×"+Math.Max(1,Num(Attr(m,"amount")))));
     p.rows.Add(text);
    }
   }catch{errors10.Add("清单读取失败  "+Path.GetFileName(folder));}
  }
  foreach(var g in packs10.SelectMany(p=>p.defs.Keys.Select(id=>new{p,id})).GroupBy(x=>x.id,StringComparer.OrdinalIgnoreCase).Where(g=>g.Count()>1))
    foreach(var entry in g)entry.p.warnings.Add("重复标识符 "+g.Key+"    "+string.Join(" / ",g.Select(x=>x.p.title)));
 }
 Action refreshMods11;void ModPage10(Control p){
  var list=Add80(p,new ListBox{IntegralHeight=false},14,60,250,352);
  var detail=Box80(p,278,60,557,352);var search=Add80(p,new TextBox(),14,16,250,30);
  Txt(p,"筛选名称、物品或文件名。启用状态取自本机配置。",279,10,546,40,Gray,9);
  Action show=delegate{
   var m=list.SelectedItem as Pack10;
   string info=m==null?"没有匹配的模组。":m+"\r\n声明游戏版本    "+m.target+"    工坊 ID    "+m.id+"\r\n"+m.path+"\r\n\r\n"+string.Join("\r\n",m.warnings.Take(30))+"\r\n"+string.Join("\r\n",m.rows.Where(s=>search.Text==""||(m.title+" "+m.id).IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0||s.IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0));
   detail.Text=info+"\r\n\r\n"+string.Join("\r\n",errors10);
  };
  Action fill=delegate{list.Items.Clear();foreach(var m in packs10)if((m.title+" "+m.id).IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0||m.rows.Any(s=>s.IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0))list.Items.Add(m);if(list.Items.Count>0)list.SelectedIndex=0;show();};
  list.SelectedIndexChanged+=delegate{show();};search.TextChanged+=delegate{fill();};
  B80(p,"重新扫描",14,427,250,()=>{Scan10();fill();});
  Txt(p,"只读清单。实际可生成的物品以本局清单为准。",278,421,551,39,Gold,9);
  refreshMods11=()=>{search.Clear();fill();};if(!scanned10)Scan10();fill();
 }
}



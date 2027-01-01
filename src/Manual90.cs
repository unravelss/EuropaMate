using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;

partial class Manual : Form {
 class Entry { public string code;
  public string cat,title,body,search;
  public override string ToString(){return title;}
 }
 List<Entry> entries=new List<Entry>();
 Dictionary<string,string> words=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
 TextBox query=new TextBox();
 ComboBox filter=new ComboBox();
 ListBox list=new ListBox();
 RichTextBox body=new RichTextBox();
 Label title=new Label(),count=new Label();
 Color ink=Color.FromArgb(25,26,30),panel=Color.FromArgb(38,40,46),mint=Color.FromArgb(255,186,70),soft=Color.FromArgb(223,224,228);
 int size=12;
 void Add(string c,string t,string b,string alias=""){
  b=b.Replace("~~","~").Replace("~","\n\n").Replace("\\n","\n");
  entries.Add(new Entry{code=alias,cat=c,title=t,body=b,search=(c+" "+t+" "+b+" "+alias).ToLowerInvariant()});
 }
 static string A(XElement x,string k,string alt=""){
  var a=x.Attributes().FirstOrDefault(z=>z.Name.LocalName.Equals(k,StringComparison.OrdinalIgnoreCase));return a==null?alt:a.Value;
 }
 static IEnumerable<XElement> Kids(XElement e,string n){
  return e.Elements().Where(x=>x.Name.LocalName.Equals(n,StringComparison.OrdinalIgnoreCase));
 }
 string Word(string k,string alt=""){string s;return words.TryGetValue(k,out s)?s:alt;}
 string NameOf(string id){
 if(id=="outpostoxygenerator"||id=="shuttleoxygenerator")return "制氧机";
 if(id=="oxygentankshelf2")return "氧气罐架";
 if(id=="largeturrethardpoint")return "大型炮塔安装点";
 return Word("entityname."+id,id);
}
 string Parts(XElement x){
  string id=A(x,"identifier");
  string text=id.Length>0?NameOf(id):"标签 "+A(x,"tag",A(x,"requiredtag","见游戏"));
  if(id.Length==0)text=Word(A(x,"description"),text);string min=A(x,"mincondition");string max=A(x,"maxcondition");
  return text+" ×"+A(x,"amount","1")+(min!=""&&min!="0"?"（最低状态 "+min+"）":"")+(max!=""&&max!="1"?"（最高状态 "+max+"）":"")+(A(x,"usecondition")=="true"?"〔按耐久消耗〕":"");
 }
 string Recipe(XElement x){
  var skills=Kids(x,"RequiredSkill").Select(z=>Word("skillname."+A(z,"identifier"),A(z,"identifier"))+" "+A(z,"level"));
  var pieces=Kids(x,"RequiredItem").Select(Parts).ToArray();
  string where=string.Join(" / ",A(x,"suitablefabricators","fabricator").Split(',').Select(z=>NameOf(z.Trim())));
  return "加工设备   "+where+"\n材料   "+(pieces.Length==0?"见加工台":string.Join("、",pieces))+
   (skills.Any()?"\n技能   "+string.Join("、",skills):"")+
   (A(x,"requiredtime")!=""?"\n基础耗时   "+A(x,"requiredtime")+" 秒":"")+
   (A(x,"requiresrecipe").Equals("true",StringComparison.OrdinalIgnoreCase)?"\n需先解锁配方":"");
 }
 void LoadIndex(string dir){
  string root=Path.Combine(dir,"Content");
  string textdir=Path.Combine(root,"Texts",Install.English?"English":"SimplifiedChinese");
  foreach(string f in Directory.GetFiles(textdir,"*.xml")){
   try{foreach(var e in XElement.Load(f).Elements()){
    string n=e.Name.LocalName;
    if(n.StartsWith("upgrade")||n.StartsWith("roomname.")||n.StartsWith("talent")||n.StartsWith("character.")||n.StartsWith("jobname.")||n.StartsWith("submarine.name.")||n.StartsWith("fabricationdescription.",StringComparison.OrdinalIgnoreCase)||n.StartsWith("entity",StringComparison.OrdinalIgnoreCase)||n.StartsWith("skillname",StringComparison.OrdinalIgnoreCase))words[n]=e.Value.Trim();
   }}catch(System.Xml.XmlException){}
  }
  var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  var manifest=XElement.Load(Path.Combine(root,"ContentPackages","Vanilla.xml"));
  try{Catalog(dir,manifest);}catch(Exception err){Add("使用帮助","图鉴加载异常",err.Message);}foreach(var file in Kids(manifest,"Item")){
   string rel=A(file,"file").Replace('/','\\');
   if(!rel.StartsWith("Content\\Items\\",StringComparison.OrdinalIgnoreCase)||rel.Contains(".."))continue;
   string f=Path.Combine(dir,rel);
   if(!File.Exists(f))continue;
   XElement doc;try{doc=XElement.Load(f);}catch(System.Xml.XmlException){continue;}
   foreach(var e in (doc.Name.LocalName.Equals("Items",StringComparison.OrdinalIgnoreCase)?doc.Elements():new XElement[]{doc})){
    string id=A(e,"identifier"),key=A(e,"nameidentifier",id);
    if(id==""||seen.Contains(id))continue;
    string n=Word("entityname."+id,Word("entityname."+key));
    if(n==""||n.StartsWith("[")||id.EndsWith("wrecked"))continue;
    var desc=Word("entitydescription."+key,Word("entitydescription."+id));
    var recipes=Kids(e,"Fabricate").Select(Recipe).ToArray();
    var breakdown=Kids(e,"Deconstruct").SelectMany(x=>Kids(x,"Item")).Where(z=>A(z,"identifier")!="").Select(Parts).ToArray();
    if(desc==""&&recipes.Length==0&&breakdown.Length==0)continue;
    string b=desc;
    if(recipes.Length>0)b+="~~【加工配方】~"+string.Join("~~或使用以下配方~",recipes);
    if(breakdown.Length>0)b+="~~【可能的分解产物】~"+string.Join("、",breakdown);
    b+="~~【资料来源】~本机原版物品文件   "+Path.GetFileName(f)+"\n物品标识   "+id+"\n仅列直接定义的资料。变体、解锁、品质和随机产物请以游戏界面为准。";
    seen.Add(id);Add(recipes.Length>0?"物品与配方":"物品说明",n,b.TrimStart('~'),id);IndexItem(e,id);
   }
  }
 }
 string Talent(string id){
  if(id.StartsWith("apprenticeship_")){
   string k=id.Substring("apprenticeship_".Length);
   return "学徒 · "+Word("jobname."+(k=="doctor"?"medicaldoctor":k=="security"?"securityofficer":k),k);
  }
  return Word("talentname."+id,id);
 }
 void Catalog(string dir,XElement manifest){
  foreach(var tree in XElement.Load(Path.Combine(dir,"Content","Talents","TalentTrees.xml")).Elements()){
   string job=Word("jobname."+A(tree,"jobidentifier"),A(tree,"jobidentifier"));
   foreach(var branch in Kids(tree,"SubTree")){
    string b=Word(A(branch,"nameidentifier","talenttree."+A(branch,"identifier")),A(branch,"identifier"));
    var levels=Kids(branch,"TalentOptions").Select((row,i)=>"第 "+(i+1)+" 层   "+string.Join("  /  ",row.Descendants().Where(t=>t.Name.LocalName=="TalentOption").Select(t=>Talent(A(t,"identifier")))));
    var block=A(branch,"blocks").Split(',').Where(x=>x!="").Select(x=>Word("talenttree."+x.Trim(),x));
    Add("职业天赋树",job+" · "+b,string.Join("~",levels)+(block.Any()?"~互斥分支   "+string.Join("、",block):"")+"~同一层列出可选项。解锁数量和前置条件请看角色面板。搜索「"+job+" 路线」看搭配思路。~本机原版 TalentTrees.xml",A(branch,"identifier"));
   }
  }
  foreach(var f in Kids(manifest,"Character")){
   string path=A(f,"file").Replace('\\','/');
   if(!path.StartsWith("Content/Characters/")||path.Contains("..")||!File.Exists(Path.Combine(dir,path)))continue;
   var e=XElement.Load(Path.Combine(dir,path));string id=A(e,"speciesname");var health=Kids(e,"health").FirstOrDefault();
   if(health==null||A(health,"vitality")==""||id.ToLowerInvariant()=="human")continue;
   string n=Word("character."+id,id);
   Add("生物资料",n+" · "+id,"基础生命值   "+A(health,"vitality")+"~流血机制   "+(A(health,"doesbleed").ToLowerInvariant()=="false"?"不流血":A(health,"doesbleed").ToLowerInvariant()=="true"?"会流血":"未单列")+"~只列原版文件直接定义的数据。装甲、命中部位、变体与难度会影响实战。切到「怪物应对」查打法。~"+path,id);
  }
  foreach(var f in Kids(manifest,"Submarine")){
   string path=A(f,"file").Replace('\\','/');
   if(!path.StartsWith("Content/Submarines/")||path.Contains("..")||!File.Exists(Path.Combine(dir,path)))continue;
   XElement e;using(var stream=new System.IO.Compression.GZipStream(File.OpenRead(Path.Combine(dir,path)),System.IO.Compression.CompressionMode.Decompress))e=XElement.Load(stream);
   if(A(e,"type")!="Player")continue;
   string id=Path.GetFileNameWithoutExtension(path),cls=A(e,"class");if(id.EndsWith("Drone"))cls="附属无人艇";if(cls=="Shuttle")cls="穿梭艇";
   BoatData(e,id,cls);string[] allow={"coilgun","pulselaser","railgun","flakcannon","doublecoilgun","chaingun","turrethardpoint","fabricator","medicalfabricator","deconstructor","divingsuitlocker","reactor1","oxygenerator","outpostoxygenerator","shuttleoxygenerator","largeturrethardpoint","navterminal","supercapacitor","battery"};
   var items=Kids(e,"Item").Select(x=>A(x,"identifier")).Where(x=>allow.Contains(x)).GroupBy(x=>x).Select(gr=>NameOf(gr.Key)+" ×"+gr.Count());
   Add("原版潜艇",Word("submarine.name."+id,id)+" · "+id,"T"+A(e,"tier")+"   "+(cls=="Attack"?"攻击":cls=="Transport"?"运输":cls=="Scout"?"侦察":cls)+"   建议 "+A(e,"recommendedcrewsizemin")+"–"+A(e,"recommendedcrewsizemax")+" 人~基础价格   "+A(e,"price")+" MK~部分原装设备与挂点~"+string.Join("、",items)+"~空挂点需要另装武器。这里按原始艇文件统计，不反映当前改装、库存和商店折扣。~"+path,id);
  }
 }
 Button star;
 List<string> fav=new List<string>(),recent=new List<string>();
 string store=Path.Combine(Install.Data,"reading.txt");
 string Id(Entry e){return e.cat+"|"+e.title+"|"+e.code;}
 void ReadMarks(){
  try{if(File.Exists(store))foreach(var s in File.ReadAllLines(store))if(s.Length>1)(s[0]=='*'?fav:recent).Add(s.Substring(1));}catch{count.Text="无法读取记录";}
 }
 void SaveMarks(){
  try{File.WriteAllLines(store,fav.Select(x=>"*"+x).Concat(recent.Select(x=>">"+x)),Encoding.UTF8);}
  catch{count.Text="本次有效，目录不可写";}
 }
 void Mark(){
  var e=list.SelectedItem as Entry;if(e==null)return;
  fav.Clear();recent.Clear();ReadMarks();if(!fav.Remove(Id(e)))fav.Insert(0,Id(e));SaveMarks();
  if(filter.Text=="我的收藏")Search();else RefreshStar();
 }
 void RefreshStar(){var e=list.SelectedItem as Entry;star.Enabled=e!=null;star.Text=e!=null&&fav.Contains(Id(e))?"★ 已收藏":"☆ 收藏";}
 void Visit(){
  var e=list.SelectedItem as Entry;if(e==null)return;
  fav.Clear();recent.Clear();ReadMarks();recent.Remove(Id(e));recent.Insert(0,Id(e));if(recent.Count>40)recent.RemoveRange(40,recent.Count-40);SaveMarks();
 }
 public void Lookup(string word){if(home!=null)Remember();filter.SelectedIndex=0;query.Text=word;Search();FindText();}

 void Read(string dir){
  using(var sr=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("guide"),Encoding.UTF8)){
   string line;
   while((line=sr.ReadLine())!=null){
    if(string.IsNullOrWhiteSpace(line))continue;
    var p=line.Split('|');Add(p[0],p[1],p[2],p.Length>3?p[3]:"");
   }
  }
  try{LoadIndex(dir);foreach(var page in LocalStats.From(dir).Pages)Add(page[0],page[1],page[2]);MakeWiki(dir);}catch(Exception e){Add("使用帮助","物品库未完整载入","请检查原版安装目录。~"+e.Message);}
 }
 void Put(Control c,int x,int y,int w,int h,AnchorStyles extra=0){
  c.Bounds=new Rectangle(x,y,w,h);c.Anchor=AnchorStyles.Top|AnchorStyles.Left|extra;c.BackColor=panel;c.ForeColor=soft;Controls.Add(c);
 }
 Button Btn(string t,int x,int w,Action action){
  Button b=new Button{Text=t,FlatStyle=FlatStyle.Flat};b.FlatAppearance.BorderSize=0;
  Put(b,x,16,w,33);b.Click+=delegate{action();};return b;
 }
 public Manual(string dir){Icon=new Icon(typeof(Manual).Assembly.GetManifestResourceStream("dive.ico"));
  Text="潜渊症百科 13.0   /   单人战役";Font=new Font("Microsoft YaHei UI",10);BackColor=ink;
  StartPosition=FormStartPosition.CenterScreen;AutoScaleMode=AutoScaleMode.None;
  ClientSize=new Size(912,623);MinimumSize=new Size(930,615);KeyPreview=true;
  Read(dir);foreach(var lesson in Guide11.Lessons)Add("图解学堂",lesson[0],string.Join("  →  ",lesson.Skip(1).Take(4))+"~~"+lesson[5]+"~~"+lesson[6]);ReadMarks();
  filter.DropDownStyle=ComboBoxStyle.DropDownList;filter.Items.Add("全部分类");filter.Items.Add("儒艮级入门");filter.Items.Add("换船指南");filter.Items.Add("换艇笔记");filter.Items.Add("原版潜艇");
  foreach(string cat in entries.Select(x=>x.cat).Distinct())if(!filter.Items.Contains(cat))filter.Items.Add(cat);
  filter.Items.Add("我的收藏");filter.Items.Add("最近阅读");filter.SelectedIndex=0;Put(filter,16,19,148,30);
  Put(query,176,19,200,30);
  query.AutoCompleteMode=AutoCompleteMode.Suggest;query.AutoCompleteSource=AutoCompleteSource.CustomSource;
  query.AutoCompleteCustomSource.AddRange(entries.Select(x=>x.title).Distinct().ToArray());
  list.Click+=delegate{Visit();};list.KeyUp+=delegate{Visit();};body.Enter+=delegate{Visit();};
  Btn("清空",382,54,delegate{filter.SelectedIndex=0;query.Clear();Search();FindText();});
  Btn("A−",442,38,delegate{SetSize(size-1);});Btn("A+",486,38,delegate{SetSize(size+1);});
  var pin=new CheckBox{Text="置顶"};Put(pin,534,16,65,33);Btn("儒艮级",600,70,delegate{Lookup("儒艮级入门");}).ForeColor=mint;Btn("选艇换船",676,108,OpenShips).ForeColor=mint;pin.CheckedChanged+=delegate{TopMost=pin.Checked;};
  Put(count,16,60,260,33);count.BackColor=ink;count.ForeColor=mint;count.TextAlign=ContentAlignment.MiddleLeft;
  Put(title,294,60,599,33,AnchorStyles.Right);title.BackColor=ink;title.ForeColor=mint;title.Font=new Font(Font.FontFamily,13,FontStyle.Bold);title.AutoEllipsis=true;
  Put(list,16,101,260,473,AnchorStyles.Bottom);list.IntegralHeight=false;list.BorderStyle=BorderStyle.None;list.HorizontalScrollbar=true;
  Put(body,290,101,605,473,AnchorStyles.Bottom|AnchorStyles.Right);body.ReadOnly=true;body.BorderStyle=BorderStyle.None;body.DetectUrls=false;body.ScrollBars=RichTextBoxScrollBars.Vertical;
  SetSize(12);
  var help=new Label{Text="Ctrl + F  搜索名称或正文    ·    空格分词    ·    回车读首条    ·    Ctrl + Enter  查询选中文字    ·    Esc  返回"};
  Put(help,16,586,875,28);help.Anchor=AnchorStyles.Left|AnchorStyles.Bottom|AnchorStyles.Right;help.BackColor=ink;
  star=Btn("☆ 收藏",790,105,Mark);star.ForeColor=mint;
  query.TextChanged+=delegate{Search();};filter.SelectedIndexChanged+=delegate{Search();};list.SelectedIndexChanged+=delegate{ShowEntry();};
  KeyDown+=delegate(object s,KeyEventArgs e){
   if(e.KeyCode==Keys.Escape){if(Application.OpenForms.Count==1)Close();else Hide();}
   else if(e.Control&&e.KeyCode==Keys.F)FindText();
   else if(e.Control&&e.KeyCode==Keys.Enter&&body.SelectedText.Trim().Length>0){
    var t=body.SelectedText.Trim();Lookup(t);
   }else if(query.Focused&&e.KeyCode==Keys.Enter){list.Focus();Visit();}
   else return;e.SuppressKeyPress=true;
  };
  Search();WikiUI();WindowFit102.FitPanel102(this);Shown+=delegate{if(onHome)DisplayHome(true);};
 }
 void SetSize(int n){size=Math.Min(20,Math.Max(10,n));body.Font=new Font("Microsoft YaHei UI",size);}
 public void FindText(){query.Focus();query.SelectAll();}
 void Search(){if(home!=null&&onHome)DisplayHome(false);
  string str=query.Text.Trim().ToLowerInvariant();string[] terms=str.Split(new[]{' ','　'},StringSplitOptions.RemoveEmptyEntries);
    for(int j=0;j<terms.Length;j++){
   if(Install.English){if(terms[j]=="welder")terms[j]="welding";if(terms[j]=="o2")terms[j]="oxygen";if(terms[j]=="radar")terms[j]="sonar";continue;}switch(terms[j]){
    case "氧气瓶":terms[j]="氧气罐";break;
    case "儒艮级别":case "儒艮号":case "儒艮級":case "儒良级":case "儒艮级别的":terms[j]="儒艮级";break;case "声纳":terms[j]="声呐";break;
    case "焊枪":terms[j]="焊接工具";break;
    case "潜水衣":terms[j]="潜水服";break;
    case "雷达":terms[j]="声呐";break;
   }
  }
  str=string.Join(" ",terms);
    if(filter.Text=="我的收藏"||filter.Text=="最近阅读"){fav.Clear();recent.Clear();ReadMarks();}var set=filter.Text=="我的收藏"?fav:filter.Text=="最近阅读"?recent:null;
  var matches=entries.Where(x=>(set!=null?set.Contains(Id(x)):filter.SelectedIndex==0||x.cat==filter.Text)&&terms.All(s=>x.search.Contains(s)));
  if(set!=null)matches=matches.OrderBy(x=>set.IndexOf(Id(x)));
  if(str!="")matches=matches.OrderBy(x=>x.title.ToLowerInvariant()==str?0:terms.All(t=>x.title.ToLowerInvariant().Contains(t))?1:x.cat.StartsWith("物品")?3:2);
  list.BeginUpdate();list.Items.Clear();list.Items.AddRange(matches.Cast<object>().ToArray());list.EndUpdate();
  count.Text="找到 "+list.Items.Count+" 条   /   共 "+entries.Count+" 条";
  if(list.Items.Count>0)list.SelectedIndex=0;else ShowEntry();
 }
 void ShowEntry(){
  var e=list.SelectedItem as Entry;
  Related(e);RefreshStar();title.Text=e==null?"没有匹配条目":e.title;
  body.Text=e==null?filter.Text=="我的收藏"?"打开条目后点右上角收藏。":filter.Text=="最近阅读"?"点击列表条目或在搜索框回车，记录最近 40 条。":"试试「清空」，然后搜 进水、声呐、氧气罐 或 断电。":"\n"+e.cat+"\n\n"+e.body+"\n";
  body.SelectAll();body.SelectionIndent=14;body.SelectionRightIndent=14;body.Select(0,0);body.ScrollToCaret();
 }
}





















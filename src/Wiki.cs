using System;
using System.IO;
using System.Xml.Linq;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
partial class Manual {
 bool onHome;
 void DisplayHome(bool on){
  onHome=on;
  foreach(Control c in Controls)if(c.Top>=100&&c!=home)c.Visible=!on;
  home.Visible=on;
  star.Enabled=!on&&list.SelectedItem!=null;
  if(on)home.BringToFront();
 }
 Panel home;
 Button back;
 FlowLayoutPanel links;
 Dictionary<string,List<string>> recipes=new Dictionary<string,List<string>>(StringComparer.OrdinalIgnoreCase);
 Dictionary<string,Entry> items=new Dictionary<string,Entry>(StringComparer.OrdinalIgnoreCase);
 Stack<Tuple<int,string,Entry>> trail=new Stack<Tuple<int,string,Entry>>();
 void IndexItem(XElement e,string id){
  items[id]=entries.Last();
  var uses=Kids(e,"Fabricate").SelectMany(f=>Kids(f,"RequiredItem")).Select(x=>A(x,"identifier")).Where(x=>x!="").Distinct().ToList();
  recipes[id]=uses;
 }
 void MakeWiki(string dir){
  foreach(var pair in items){
   string key=pair.Key;
   var products=recipes.Where(p=>p.Value.Contains(key)).Select(p=>NameOf(p.Key)).Distinct().ToArray();
   if(products.Length>0)pair.Value.body+="\n\n【可用于制造】\n"+string.Join("、",products)+"\n只列直接指定该材料的配方。";
  }
  var path=Path.Combine(dir,"Content","Upgrades","UpgradeModules.xml");
  if(!File.Exists(path))return;
  foreach(var u in Kids(XElement.Load(path),"UpgradeModule")){
   var id=A(u,"identifier");var name=Word("upgradename."+id,id);
   var price=Kids(u,"Price").FirstOrDefault();
   string text=Word("upgradedescription."+id,"参照船坞实际效果。");
   text+="~【船坞资料】~基础最高等级   "+A(u,"maxlevel","见船坞")+(price==null?"":"\n起始基价   "+A(price,"baseprice","—")+" MK");
   foreach(var cap in Kids(u,"MaxLevel"))text+="\nT"+A(cap,"tier","?")+" 等级上限   "+A(cap,"level","—");
   foreach(var part in Kids(u,"ResourceCost"))text+="~等级 "+A(part,"levels","全部")+"   "+NameOf(A(part,"item"))+" ×"+A(part,"amount","1");
   text+="~价格、材料替代及实际可升等级以当前船坞为准。资料取自本机 UpgradeModules.xml。";
   Add("船坞升级",name,text,id);
  }
 }
 void Remember(){
  if(onHome)return;
  trail.Push(Tuple.Create(filter.SelectedIndex,query.Text,list.SelectedItem as Entry));back.Enabled=true;
 }
 void ReturnPage(){
  if(trail.Count==0){Home();return;}
  var entry=trail.Pop();filter.SelectedIndex=entry.Item1;query.Text=entry.Item2;Search();
  if(entry.Item3!=null&&list.Items.Contains(entry.Item3))list.SelectedItem=entry.Item3;
  back.Enabled=trail.Count>0;
 }
 void Home(){
  filter.SelectedIndex=0;query.Clear();trail.Clear();back.Enabled=false;DisplayHome(true);query.Focus();
 }
 void Browse(string category){
  query.Clear();filter.SelectedItem=category;Search();list.Focus();
 }
 void Related(Entry e){
  if(links==null)return;
  while(links.Controls.Count>0)links.Controls[0].Dispose();
  if(e==null)return;
  var candidates=new List<Entry>();
  if(items.ContainsKey(e.code)){
   foreach(var id in recipes[e.code])if(items.ContainsKey(id))candidates.Add(items[id]);
   candidates.AddRange(recipes.Where(p=>p.Value.Contains(e.code)).Select(p=>items[p.Key]));
  }
  candidates.AddRange(entries.Where(x=>x!=e&&x.title.Length>=2&&e.body.Contains(x.title)).OrderByDescending(x=>x.title.Length).Take(4));
  string token=e.title.Split('｜','·',' ')[0];
  if(token.Length>=2)candidates.AddRange(entries.Where(x=>x!=e&&x.search.Contains(token.ToLowerInvariant())).Take(3));
  candidates.AddRange(entries.Where(x=>x.cat==e.cat&&x!=e).SkipWhile(x=>entries.IndexOf(x)<entries.IndexOf(e)).Take(2));
  foreach(var other in candidates.Where(x=>x!=e).Distinct().Take(12)){
   var b=new Button{AutoSize=true,Height=29,FlatStyle=FlatStyle.Flat,BackColor=panel,ForeColor=mint,Text=other.title,Cursor=Cursors.Hand};
   b.FlatAppearance.BorderSize=0;b.Click+=delegate{Remember();filter.SelectedIndex=0;query.Clear();Search();list.SelectedItem=other;Visit();};links.Controls.Add(b);
  }
 }
 void WikiUI(){
  home=new Panel{BackColor=ink,Bounds=new Rectangle(0,100,ClientSize.Width,ClientSize.Height-100),Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right,AutoScroll=true};Controls.Add(home);
  foreach(Control c in new Control[]{count,title,list,body})c.Top+=43;
  body.Height-=88;list.Height-=43;
  links=new FlowLayoutPanel{AutoScroll=true,WrapContents=false,Bounds=new Rectangle(290,535,606,51),Anchor=AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right,BackColor=ink};Controls.Add(links);
  var top=Btn("百科首页",16,108,Home);top.Top=58;top.ForeColor=mint;
  back=Btn("← 返回",132,86,ReturnPage);back.Top=58;
  int x=226;
  foreach(var name in new[]{"我的收藏","最近阅读","船坞升级","加速升级","红色警报","物品与配方"}){
   var b=Btn(name,x,103,delegate{Remember();Browse(name);});b.Top=58;x+=112;
   if(name=="红色警报")b.ForeColor=Color.Salmon;
  }
  var head=new Label{Text="潜渊症百科    /    单人战役",ForeColor=mint,Font=new Font(Font.FontFamily,18,FontStyle.Bold),Bounds=new Rectangle(16,8,493,40)};home.Controls.Add(head);
  home.Controls.Add(new Label{Text=entries.Count+" 条资料    ·    "+items.Count+" 种物品    ·    "+fleet.Count+" 艘主艇",TextAlign=ContentAlignment.MiddleRight,ForeColor=soft,Bounds=new Rectangle(522,9,372,34)});
  home.Controls.Add(new Label{Text="从主题进入，或在上方输入名称。正文下方可点击关联条目，Alt + ← 返回上一页。",Bounds=new Rectangle(18,51,870,26),ForeColor=soft});
  string[] sets={"开局路线,操作速查,儒艮级入门","驾驶声呐,原版潜艇,换船指南","船坞升级,选艇升级,换艇笔记","物品说明,物品与配方,制造回收","武器选择,作战策略,工具装备","怪物应对,生物资料,外勤路线","医疗分诊,医疗常识,红色警报","职业路线,职业天赋树,经营赚钱","接线实训,电力维修,任务探索","加速升级,练习与助手,我的收藏"};
  string[] titles={"01   第一次出航","02   驾驶与潜艇","03   船坞与改装","04   物品与制作","05   武器与战斗","06   生物与探索","07   医疗与险情","08   船员与经营","09   电路与任务","10   助手与成就"};
  for(int i=0;i<sets.Length;i++){
   var p=new Panel{Bounds=new Rectangle(16+i%2*445,79+i/2*79,432,72),BackColor=panel};
   home.Controls.Add(p);
   p.Controls.Add(new Label{Text=titles[i],Font=new Font(Font.FontFamily,11,FontStyle.Bold),ForeColor=i==6?Color.Salmon:mint,Bounds=new Rectangle(12,6,390,26)});
   int pos=8;foreach(var name in sets[i].Split(',')){
    var b=new Button{Text=name,TextAlign=ContentAlignment.MiddleLeft,FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(pos,33,133,33),Cursor=Cursors.Hand,ForeColor=soft};
    b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=Color.FromArgb(39,78,99);b.Click+=delegate{Browse(name);};p.Controls.Add(b);pos+=141;
   }
  }
  KeyDown+=delegate(object sender,KeyEventArgs e){if(e.Alt&&e.KeyCode==Keys.Left){ReturnPage();e.SuppressKeyPress=true;}};
  Home();
 }
}






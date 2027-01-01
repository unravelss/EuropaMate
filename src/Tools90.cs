
using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml.Linq;
using System.Windows.Forms;
partial class Dive {
 class Entry {
  public string id,name,cat,pack,desc,parts; public bool quality;
  public Entry(string[] f){id=f[0];name=f[1];cat=f[2];pack=f[3];quality=f[4]=="1";desc=f[5];parts=f[6];}
  public override string ToString(){return name==id?id:name+"   ·   "+id;}
  public bool Match(int index){
   var s=(id+" "+cat+" "+parts).ToLowerInvariant();
   string[] tags={"","","diving,suit,wearable,clothing,oxygen,scooter","ammo,magazine,round,shell,projectile,spear,harpoon,bullet,torpedo","weapon,gun,rifle,grenade","component,electrical,wire,signal,circuit","material,mineral,resource","medical,medicine,drug,bandage","tool,mechanical,battery,fuel,repair"};
   return index<2||tags[index].Split(',').Any(x=>s.Contains(x));
  }
 }
 List<Entry> basic,items;HashSet<string> stars=new HashSet<string>();
 string starFile=Path.Combine(Install.Data,"favorites.txt");
 string[][] kits={
 new[]{"出舱勘探","divingsuit","oxygentank","oxygentank","underwaterscooter","batterycell","flashlight","batterycell","plasmacutter","oxygentank"},
 new[]{"医疗补给","antibleeding1","antibleeding1","antibleeding1","antibloodloss1","antibloodloss1","antidama1"},new[]{"抢修破口","weldingtool","weldingfueltank","weldingfueltank","wrench","screwdriver","wire","wire"},
 new[]{"逻辑接线","screwdriver","relaycomponent","andcomponent","wire","wire","wire","wire"},
 new[]{"加工原料","steel","steel","aluminium","aluminium","titanium","uranium"},
 new[]{"电磁炮补给","coilgunammobox","coilgunammoboxpiercing","coilgunammoboxexplosive"},
 new[]{"近身防卫","smg","smgmagazine","smgmagazine","smgmagazine"},
 new[]{"深海出舱","abyssdivingsuit","oxygentank","oxygentank","oxygentank","underwaterscooter","batterycell","batterycell"}};
 Form depot; ListBox results;TextBox search;ComboBox filter,quality,dest,kit;NumericUpDown qty,dur;
 Button give,star,stop,giveKit,hudBtn; Label countLabel,itemTitle,details,report,kitText;
 int version,seen,ignoreThrough;bool live,hud; string keyword="";
 static string Attr(XElement e,string k){return (string)e.Attributes().FirstOrDefault(a=>a.Name.LocalName.Equals(k,StringComparison.OrdinalIgnoreCase))??"";}
 List<Entry> LocalItems(){
  var words=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
  var list=new Dictionary<string,Entry>();
  string root=Path.Combine(dir,"Content");
  foreach(var path in Directory.GetFiles(Path.Combine(root,"Texts",Install.English?"English":"SimplifiedChinese"),"*.xml")){
   try{foreach(var e in XElement.Load(path).Elements())if(e.Name.LocalName.StartsWith("entity",StringComparison.OrdinalIgnoreCase))words[e.Name.LocalName]=e.Value.Trim();}catch{}
  }
  foreach(var file in XElement.Load(Path.Combine(root,"ContentPackages","Vanilla.xml")).Elements().Where(e=>e.Name.LocalName.ToLowerInvariant()=="item")){
   string rel=Attr(file,"file").Replace('/','\\');if(!rel.StartsWith("Content\\Items\\",StringComparison.OrdinalIgnoreCase)||rel.Contains(".."))continue;
   try{
    var doc=XElement.Load(Path.Combine(dir,rel));
    foreach(var e in doc.Name.LocalName.ToLowerInvariant()=="items"?doc.Elements():new[]{doc}){
     var parts=e.Elements().Select(t=>t.Name.LocalName.ToLowerInvariant()).ToArray();
     string id=Attr(e,"identifier"),key=Attr(e,"nameidentifier"),name,desc;
     if(id==""||!parts.Contains("body")||!parts.Intersect(new[]{"holdable","wearable","meleeweapon","pickable","throwable"}).Any())continue;
     if(!words.TryGetValue("entityname."+id,out name)&&!words.TryGetValue("entityname."+key,out name))name=id;
     if(!words.TryGetValue("entitydescription."+id,out desc)&&!words.TryGetValue("entitydescription."+key,out desc))desc="";
     iconBase11[id]=Path.GetDirectoryName(Path.Combine(dir,rel));defs[id]=e;list[id]=new Entry(new[]{id,name,Attr(e,"category"),"原版",parts.Contains("quality")?"1":"0",desc,string.Join(",",parts)});
    }
   }catch{}
  }
  return list.Values.ToList();
 }
 void SetupTools(){tray.ContextMenu.MenuItems.Add("画面标记开关   Ctrl+Alt+T",delegate{visible90=!visible90;menu90=false;});tray.ContextMenu.MenuItems.Add("副舰长   Ctrl+Alt+V",delegate{Open80();});LoadLayout();Btn("调整悬浮窗",528,662,128,EditHud);tray.ContextMenu.MenuItems.Add("调整悬浮窗   Ctrl+Alt+M",delegate{EditHud();});
  Btn("物品库   Ctrl+Alt+I",24,662,152,ToggleDepot).ForeColor=Mint;
  hudBtn=Btn("悬浮助手   Ctrl+Alt+H",184,662,172,ToggleHud);
  Btn("目标百科   Ctrl+Alt+J",364,662,156,ReadTarget).ForeColor=Gold;
 }
 bool[] toolKeys=new bool[3];
 void RegisterTools(){hot80=RegisterHotKey(Handle,24,0x4003,0x56);editHot=RegisterHotKey(Handle,23,0x4003,0x4D);
  for(int i=0;i<3;i++)toolKeys[i]=RegisterHotKey(Handle,19+i,0x4003,(uint)"IHJ"[i]);
  if(!hot80||!editHot||toolKeys.Any(b=>!b))tray.ShowBalloonTip(4500,"快捷键冲突","部分组合键不可用，请用面板底部按钮。",ToolTipIcon.Info);
 }
 void ToolKey(int id){if(id==24)Open80();if(id==23)EditHud();if(id==22)ToggleCenter();if(id==19)ToggleDepot();if(id==20)ToggleHud();if(id==21)ReadTarget();}
 void CloseTools(){if(quick10!=null)quick10.Dispose();if(desk10!=null)desk10.Dispose();if(hot80)UnregisterHotKey(Handle,24);if(crew80!=null)crew80.Dispose();if(ops!=null)ops.Dispose();if(editHot)UnregisterHotKey(Handle,23);if(editor!=null)editor.Dispose();for(int i=0;i<3;i++)if(toolKeys[i])UnregisterHotKey(Handle,19+i);if(depot!=null)depot.Dispose();if(card!=null)card.Dispose();}
 void ResetTools(){version=seen=ignoreThrough=0;keyword="";live=false;if(card!=null&&!card.IsDisposed)card.Hide();if(depot!=null&&!depot.IsDisposed){items=basic;Refilter(true);report.Text="离线预览  ·  通过助手启动并进入单人战役后可生成";}}
 void ToggleDepot(){
  if(depot==null)BuildDepot();
  if(depot.Visible&&depot.WindowState!=FormWindowState.Minimized){depot.Hide();return;}
  depot.Show();depot.WindowState=FormWindowState.Normal;depot.Activate();search.Focus();search.SelectAll();
 }
 T Put<T>(T c,int x,int y,int w,int h) where T:Control{c.Bounds=new Rectangle(x,y,w,h);depot.Controls.Add(c);return c;}
 Button ActionButton(string label,int x,int y,int w,Action act){
  var b=new MarineButton{Text=label,FlatStyle=FlatStyle.Flat,BackColor=Pane,ForeColor=Color.White,Cursor=Cursors.Hand};b.FlatAppearance.BorderSize=0;
  b.Click+=delegate{try{act();}catch(Exception ex){report.Text=ex.Message;}};return Put(b,x,y,w,36);
 }
 ComboBox Choice(int x,int y,int w,params string[] labels){
  var b=Put(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},x,y,w,30);b.Items.AddRange(labels);b.SelectedIndex=0;return b;
 }
 void BuildDepot(){
  depot=new Form{Text="潜航助手   /   物品库     Ctrl + Alt + I",ClientSize=new Size(864,598),AutoScaleMode=AutoScaleMode.None,BackColor=Ink,Font=new Font("Microsoft YaHei UI",10),StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedSingle,MaximizeBox=false,KeyPreview=true};
  depot.FormClosing+=(s,e)=>{if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;depot.Hide();}};
  depot.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)depot.Hide();};
  try{if(File.Exists(starFile))stars.UnionWith(File.ReadAllLines(starFile));}catch{}
  try{basic=LocalItems();}catch{basic=new List<Entry>();}
  items=basic;
  Txt(depot,"物品库",22,13,105,40,Mint,17,true);countLabel=Txt(depot,"",137,16,260,36,Gray);
  search=Put(new TextBox(),24,64,225,29);filter=Choice(260,64,130,"全部分类","我的收藏","潜水与穿戴","炮弹与弹药","武器","接线与模块","资源材料","医疗","工具与能源");
  Txt(depot,"输入中文名、标识符或模组名   ·   空格分词",24,94,372,28,Gray,9);
  results=Put(new ListBox{BorderStyle=BorderStyle.None,BackColor=Pane,ForeColor=Color.White,HorizontalScrollbar=true,IntegralHeight=false,Font=new Font("Microsoft YaHei UI",11)},24,130,366,393);
  itemTitle=Txt(depot,"",418,13,300,43,Color.White,14,true);itemTitle.AutoEllipsis=true;
  star=ActionButton("收藏",727,18,113,FlipStar);
  details=Txt(depot,"",418,59,422,126,Gray);details.TextAlign=ContentAlignment.TopLeft;details.AutoEllipsis=true;
  Txt(depot,"数量",418,190,70,26,Gray);Txt(depot,"品质",505,190,100,26,Gray);Txt(depot,"耐久 %",640,190,82,26,Gray);Txt(depot,"放置",728,190,110,26,Gray);
  qty=Put(new NumericUpDown{Minimum=1,Maximum=20,Value=1},418,220,72,28);
  quality=Choice(505,220,120,"普通","良好","优秀","杰作");
  dur=Put(new NumericUpDown{Minimum=1,Maximum=100,Value=100},640,220,74,28);
  dest=Choice(728,220,112,"优先背包","角色脚下");
  give=ActionButton("生成所选物品",418,263,260,()=>Submit(Enumerable.Repeat(Current.id,(int)qty.Value).ToArray()));
  give.BackColor=Mint;give.ForeColor=Ink;
  ActionButton("查询百科",690,263,150,()=>{if(Current!=null){OpenManual();book.Lookup(Current.name);}});
  Txt(depot,"补给套装",418,318,117,35,Gold,12,true);
  kit=Choice(544,322,296,kits.Select(k=>k[0]).ToArray());kitText=Txt(depot,"",418,359,422,67,Gray);kitText.AutoEllipsis=true;
  giveKit=ActionButton("生成一套",418,433,260,()=>Submit(kits[kit.SelectedIndex].Skip(1).ToArray()));
  stop=ActionButton("取消排队",690,433,150,()=>{if(v!=null&&v.ReadInt32(140)>0)v.Write(140,-1);});
  Txt(depot,"套装沿用品质、耐久和放置设置。无品质的物品忽略品质。\n背包放不下的会落在脚下。生成会随战役保存，建议先备份。",418,476,427,52,Gold,9);
  report=Txt(depot,"离线预览  ·  通过助手启动并进入单人战役后可生成",24,538,814,43,Mint,10,true);
  WindowFit102.FitPanel102(depot);StyleList(results);SearchField(search,24,58,225);report.BackColor=Sea;report.Padding=new Padding(12,0,0,0);results.SelectedIndexChanged+=delegate{Describe();};kit.SelectedIndexChanged+=delegate{Describe();};
  filter.SelectedIndexChanged+=delegate{Refilter();};search.TextChanged+=delegate{Refilter();};Refilter();
 }
 Entry Current{get{return results.SelectedItem as Entry;}}
 void FlipStar(){
  if(Current==null)return;
  if(!stars.Remove(Current.id))stars.Add(Current.id);
  Refilter();try{File.WriteAllLines(starFile,stars);}catch(IOException){report.Text="收藏仅在本次会话生效";}catch(UnauthorizedAccessException){report.Text="收藏仅在本次会话生效";}
 }
 void Refilter(bool preserve=false){
  string keep=Current==null?"":Current.id;
  string[] terms=search.Text.ToLowerInvariant().Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
  var list=items.Where(a=>a.Match(filter.SelectedIndex)&&(filter.SelectedIndex!=1||stars.Contains(a.id))&&terms.All(t=>(a.name+" "+a.id+" "+a.pack).ToLowerInvariant().Contains(t))).OrderBy(a=>a.name).ToArray();
  results.BeginUpdate();results.Items.Clear();results.Items.AddRange(list);
  if(list.Length>0){int match=Array.FindIndex(list,a=>a.id==keep);results.SelectedIndex=preserve?match:Math.Max(0,match);}
  results.EndUpdate();countLabel.Text=(live?"本局":"原版预览")+"    "+list.Length+" / "+items.Count;Describe();
 }
 string[] missing;
 void Describe(){
  var a=Current;itemTitle.Text=a==null?"未选中物品":a.name;star.Enabled=a!=null;star.Text=a!=null&&stars.Contains(a.id)?"取消收藏":"收藏";
  details.Text=a==null?"试试缩短关键词，或切回全部分类。":a.pack+"  /  "+a.id+(a.quality?"  ·  支持品质":"  ·  固定品质")+"\n"+Tip(a.id,a.cat,a.desc)+"\n"+a.desc;
  var requests=kits[kit.SelectedIndex].Skip(1).GroupBy(x=>x).ToArray();
  missing=requests.Select(g=>g.Key).Except(items.Select(i=>i.id)).ToArray();
  kitText.Text=missing.Length>0?"缺少  "+string.Join("、",missing):string.Join("、",requests.Select(g=>items.First(i=>i.id==g.Key).name+(g.Count()>1?" ×"+g.Count():"")));
  Buttons();
 }
 void Buttons(){bool busy=v!=null&&v.ReadInt32(140)!=0;bool can=live&&!busy&&v!=null&&v.ReadInt32(132)==version&&v.ReadInt32(128)>0&&v.ReadInt32(0)==3&&v.ReadInt32(156)>0&&v.ReadInt32(52)==0&&v.ReadInt32(8)!=16;give.Enabled=can&&Current!=null;giveKit.Enabled=can&&missing.Length==0;stop.Enabled=busy&&v.ReadInt32(140)>0;}
 bool Submit(string[] ids){
  if(ids==null||v==null)return false;int who=v.ReadInt32(156),catalog=version;
  if(!live||v==null||v.ReadInt32(52)!=0||v.ReadInt32(8)==16||v.ReadInt32(0)!=3||v.ReadInt32(132)!=version||v.ReadInt32(128)<=0||v.ReadInt32(156)<=0||v.ReadInt32(140)!=0||ids.Length<1||ids.Length>20||ids.Any(x=>!items.Any(i=>i.id==x)))return false;
  byte[] raw=Encoding.UTF8.GetBytes(string.Join("\n",ids));if(raw.Length>3840){report.Text="本批标识符过长，请分批生成";return false;}
  if(who<=0||who!=v.ReadInt32(156)||catalog!=v.ReadInt32(132)||v.ReadInt32(140)!=0)return false;
  v.WriteArray(256,raw,0,raw.Length);v.Write(148,who);v.Write(252,catalog);v.Write(152,Environment.TickCount);
  v.Write(172,quality.SelectedIndex);v.Write(176,(int)dur.Value);v.Write(180,dest.SelectedIndex==0?1:0);
  v.Write(160,0);v.Write(168,0);v.Write(164,ids.Length);v.Write(144,1);v.Write(200,0);if(who!=v.ReadInt32(156)||catalog!=v.ReadInt32(132)||v.ReadInt32(0)!=3||v.ReadInt32(52)!=0){v.Write(144,-1);return false;}
  v.Write(140,raw.Length);recent11.Insert(0,DateTime.Now.ToString("HH:mm")+"  "+string.Join("、",ids.GroupBy(x=>x).Select(g=>Item80(g.Key)+" ×"+g.Count())));if(recent11.Count>15)recent11.RemoveAt(15);Buttons();return true;
 }
 string ReadBlock(int offset,int size,int max){
  if(size<=0||size>max||size+offset>v.Capacity)return "";
  byte[] bytes=new byte[size];v.ReadArray(offset,bytes,0,size);return Encoding.UTF8.GetString(bytes);
 }
  string OrderLine(){
  int code=v.ReadInt32(144),done=v.ReadInt32(160),total=v.ReadInt32(164),bag=v.ReadInt32(168),reason=v.ReadInt32(200);
  string counts=done+" / "+total+" 件";
  if(v.ReadInt32(140)<0)return "正在取消剩余请求…";
  if(code==1)return v.ReadInt32(196)==1?"暂停中  "+counts+"   请切回游戏，点「回到游戏」继续":"正在生成  "+counts;
  if(code==2)return "已生成 "+done+" 件    ·    背包 "+bag+"    ·    脚下 "+(done-bag);
  if(code==-2)return (reason==1?"面板连接中断":reason==2?"游戏场景变化":reason==3?"角色或生成器变化":reason==4?"已全部关闭":"已取消")+"，已确认 "+counts+"。重试前请清点";
  return code==-1?"请求过期、清单或角色已变化，请重选":code==-3?"生成中断，确认 "+counts+"，未确认 "+Math.Max(0,total-done)+" 件。请先清点":"已连接单人战役    ·    每批最多 20 件";
 }
 void UpdateDepot(){
  int n=v.ReadInt32(128),serial=v.ReadInt32(132);
  if(n<=0){if(live)ResetTools();report.Text=n==-2?"本局无可识别的可携带物品":n<0?"物品清单读取失败":"正在读取本局物品清单…";return;}
  if(serial!=version||!live){
   string data=ReadBlock(16384,n,4194304-16384);
   if(v.ReadInt32(132)!=serial||n!=v.ReadInt32(128))return;
   items=data.Split('\n').Select(s=>s.Split('\t')).Where(f=>f.Length==7).Select(f=>new Entry(f)).ToList();
   version=serial;live=items.Count>0;Refilter(true);
  }
  report.Text=v.ReadInt32(156)<=0?"正在等待可控制的角色":!live?"未读取到可生成的物品":OrderLine();
  if(live&&v.Capacity>=5308944&&v.ReadInt32(5308932)>0&&v.ReadInt32(140)==0)report.Text+="  ·  容量限制，未列出 "+v.ReadInt32(5308932)+" 件";
  Buttons();
 }
 class Overlay:Form{
  [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetLayeredWindowAttributes(IntPtr hwnd,uint key,byte opacity,uint flags);
  int level=92;
  public void Fade(int a){level=a;if(IsHandleCreated)SetLayeredWindowAttributes(Handle,0,(byte)Math.Round(a*2.55),2);}
  protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);Fade(level);}

  protected override bool ShowWithoutActivation{get{return true;}}
  protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ExStyle|=0x08080020;return p;}}
 }
 Overlay card;Label heading,advice,context,gear;
 void ToggleHud(){
  hud=!hud;ignoreThrough=v==null?0:v.ReadInt32(188);hudBtn.Text=hud?"关闭悬浮   Ctrl+Alt+H":"悬浮助手   Ctrl+Alt+H";hudBtn.ForeColor=hud?Mint:Color.White;
  if(!hud){seen=0;keyword="";if(card!=null&&!card.IsDisposed)card.Hide();return;}
  if(card!=null)return;
  card=new Overlay{AutoScaleMode=AutoScaleMode.None,StartPosition=FormStartPosition.Manual,FormBorderStyle=FormBorderStyle.None,ShowInTaskbar=false,TopMost=true,BackColor=Ink,ClientSize=new Size(378,249)};
  card.Fade(alpha);heading=Txt(card,"等待目标",16,8,346,32,Mint,11,true);
  advice=Txt(card,"",16,44,346,74,Color.White);
  context=Txt(card,"",16,121,346,46,Gold,9);
  gear=Txt(card,"",16,169,346,42,Gray,9);
  Style80();foreach(var l in new[]{heading,advice,context,gear})l.AutoEllipsis=true;
  Txt(card,"Ctrl+Alt   ·   J 查百科    H 隐藏    M 调整",16,215,346,25,Mint,9);
 }
 string Target11(){
  if(v!=null&&v.ReadInt32(0)==3){
   int n=v.ReadInt32(136),seq=v.ReadInt32(188);
   if(n>0&&n<=12288){
    var f=ReadBlock(4096,n,12288).Split('\t');
    if(f.Length==12&&n==v.ReadInt32(136)&&seq==v.ReadInt32(188)&&f[0]!="航行"&&f[2]!="")
      return f[0]=="生物"?Monster(f[1],f[2])[2]:f[2];
   }
   if(n>0&&hud&&seen==seq&&keyword!="")return keyword;
  }
  return topic==""?"航行提示":topic;
 }
 void ReadTarget(){Lookup80(Target11());}
 static string Tip(string id,string cat,string desc){
  id=id.ToLowerInvariant();
  if(id.Contains("divingsuit")||id=="slipsuit")return "先装氧气罐，穿好后查看剩余氧气和耐压深度。另带备用罐，再开气闸。";
  if(id.Contains("oxygentank"))return "放进潜水服或面罩的气瓶槽。空罐放回通电的制氧机补充。";
  if(id.Contains("weldingfuel"))return "装进焊接工具。不要装在呼吸装备里。";
  if(id.Contains("weldingtool"))return "装焊接燃料，瞄准破口持续使用，沿裂缝移动。检查相邻舱段是否还在进水。";
  if(id.Contains("plasmacutter"))return "需要氧气罐。切开外壳前穿潜水服，确认另一侧有无水压和队友。";
  if(id.Contains("scooter"))return "装电池后朝目标方向推进。返程留电，记住气闸在艇的哪一侧。";
  if(id=="screwdriver"||id=="wrench")return id=="wrench"?"靠近损坏的水泵或引擎，选择维修。电气设备通常用螺丝刀。":"用于电器维修和接线。先检查设备供电，接线前记下原端口。";
  if(id.Contains("component")||id=="wire")return "用螺丝刀打开接线面板，拿电线连接输出和输入。先核对信号端口与电源端口。";
  if(id.Contains("reactor"))return "先检查燃料棒和自动控制，再看输出是否跟上负载。温度过高时不要盲目加棒。";
  if(id.Contains("navterminal")||id.Contains("sonar"))return "先用自动驾驶保持位置，观察声呐和地形。靠站时对齐对接口再缓慢接近。";
  if(id.Contains("pump"))return "先看电源、损坏和流向。排水仍追不上时查船壳破口，压载舱正常会有水。";
  if(id.Contains("ammobox")||id.Contains("railgunshell"))return "搬到对应炮塔的装弹器。炮不响时再查超级电容、装弹器和潜望镜。";
  if(id.Contains("magazine")||id.Contains("round"))return "核对武器口径和弹药槽。把兼容弹药放进武器，留一组备用。";
  if(id.Contains("battery"))return "装进兼容的便携设备，没电后取出放进通电的充电器。";
  if(id.StartsWith("antibleeding"))return "按 H 打开健康面板，选流血部位使用。止血后再检查失血程度。";if(id.StartsWith("antibloodloss"))return "用于补充血容量。先控制出血，再按健康面板检查失血状态。";if(cat.ToLowerInvariant().Contains("medical"))return "先打开角色健康面板，查看伤情与物品说明，再选择对应部位。";
  if(cat.ToLowerInvariant().Contains("material"))return "在加工台查看配方，也可在百科查材料来源和拆解产物。";
  return desc==""?"可按 Ctrl+Alt+J 查询相关条目。模组物品可能没有本地攻略。":"";
 }
 static string Plan(string s){
  if(s.Contains("赚钱")||s.Contains("为潜艇获取物资"))return "在哨站找带对话标记的人接任务。离站前检查燃料棒、焊接燃料和弹药。";if(s.Contains("打捞")||s.Contains("沉船"))return "在目标附近悬停，带切割器和备用氧气，留人守艇。取回任务指定物品后核对进度。";
  if(s.Contains("货")||s.Contains("运输"))return "查任务要求和目的地，保护货箱，避免拆解或消耗任务物资。";
  if(s.Contains("采矿")||s.Contains("矿石"))return "带切割器、备用氧气和收纳箱。确认矿种和所需数量，返艇后核对任务进度。";
  if(s.Contains("猎杀")||s.Contains("消灭"))return "检查装弹器和超级电容，安排炮手，尽量让目标保持在炮塔射界内。";
  return "悬停背包物品或靠近可交互目标查看用法。出舱前检查气瓶、耐压与返程路线。";
 }
 void ShowInfo(string[] f){
  if(f.Length!=12)return;
  bool travel=f[0]=="航行",person=f[0]=="人物"||f[0]=="生物";
  keyword=travel?(topic!=""?topic:f[7].Contains("打捞")?"打捞":"航行提示"):f[2];
  heading.Text=travel?f[11]+"  /  "+f[6]:f[0]+"  ·  "+f[2]+(person?"  "+f[3]:"    "+f[5]+"%");
  var tip=Tip(f[1],f[4],f[3]);
  advice.Text=travel?Plan(f[7]):person?(f[0]=="生物"?"先与目标拉开距离，关门隔离。查看百科了解常见威胁，避免误伤队友。":"先看人物状态和阵营。需要救援时移到安全的有氧舱，再检查伤情。"):tip==""?f[3]:tip;
  context.Text=topic!=""?coach.Text:f[7]==""?"未读取到任务或引导目标":"任务  ·  "+f[7];
  if(v!=null&&topic==""){
   int code=v.ReadInt32(144);
   if(code==1||v.ReadInt32(140)!=0)context.Text=OrderLine();
   else if(v.ReadInt32(196)==1)context.Text="已暂停  ·  显示暂停前的目标。点「回到游戏」继续";
   else if(code!=0&&DateTime.UtcNow<orderUntil)context.Text=OrderLine();
  }
  if(travel&&next70!=""){advice.Text=next70;keyword=focus70;}
  if(f[0]=="生物"){var species=Monster(f[1],f[2]);advice.Text=f[3]=="已死亡"?"目标已死亡。先检查附近其他生物，再决定是否靠近。":species[1];keyword=species[2];}
  if(alert70!=""&&alert70!=advice.Text&&topic==""&&v!=null&&v.ReadInt32(196)==0&&v.ReadInt32(140)==0&&DateTime.UtcNow>=orderUntil)context.Text=alert70;
  gear.Text="随身有余量  ·  氧气罐 "+f[9]+"    焊接燃料 "+f[10]+"\n"+(f[8]!=""?"状态  "+f[8]:f[9]=="0"?"未检测到常规氧气罐，出舱前请检查。":f[6]+"    ·    "+f[11]);
 }
 int lastOrder;DateTime orderUntil; void ToolsTick(bool ready,bool foreground){WatchTick(ready);State10(ready);if(ready)QuickTick10();else if(quick10!=null&&quick10.Visible)quick10.Hide();Tick80(ready,foreground);Tick90(ready,foreground);CheckReturn103(ready,foreground);
  if(!ready){if(live||seen!=0)ResetTools();if(depot!=null&&!depot.IsDisposed&&v!=null){int phase=v.ReadInt32(0);if(phase==7||phase==5)report.Text="读档或角色切换中，等待游戏画面和物品栏出现后再生成";else if(!live)report.Text="离线预览  ·  等待单人战役连接";}if(v!=null)ignoreThrough=v.ReadInt32(188);if(card!=null&&card.Visible)card.Hide();return;}
  if(lastOrder!=v.ReadInt32(144)){lastOrder=v.ReadInt32(144);orderUntil=DateTime.UtcNow.AddSeconds(7);} v.Write(184,hud||visible90&&foreground?1:0);
  if(depot!=null&&depot.Visible){v.Write(192,1);UpdateDepot();}
  if(editor!=null||!hud||!foreground){if(card!=null&&card.Visible)card.Hide();return;}
  int n=v.ReadInt32(136),serial=v.ReadInt32(188);
  if(n<0){seen=0;card.Hide();keyword="";return;}
  if(serial==ignoreThrough)return;if(n>0&&serial!=seen){
   var data=ReadBlock(4096,n,12288);if(data==""||serial!=v.ReadInt32(188)||n!=v.ReadInt32(136))return;
   ShowInfo(data.Split('\t'));seen=serial;
  }
  if(seen!=0&&!card.Visible){card.Location=HudPosition();card.Show();card.Fade(alpha);}
 }
}


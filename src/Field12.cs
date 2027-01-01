using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Linq;
using System.Collections.Generic;
using System.IO.Compression;
partial class Dive{
 string Word12(string k,string alt){string name;return names12.TryGetValue(k,out name)&&name!=""?name:alt;}
 void Atlas12(){
  book12=new List<Card12>();var folder=Path.Combine(dir,"Content");
  foreach(var f in Directory.GetFiles(Path.Combine(folder,"Texts",Install.English?"English":"SimplifiedChinese"),"*Vanilla*.xml"))try{
   foreach(var e in XElement.Load(f).Elements()){var k=e.Name.LocalName;if(k.StartsWith("submarine.")||k.StartsWith("character.")||k.StartsWith("entityname."))names12[k]=e.Value.Trim();}
  }catch{}
  var manifest=XElement.Load(Path.Combine(folder,"ContentPackages","Vanilla.xml"));
  foreach(var node in manifest.Elements().Where(e=>e.Name.LocalName=="Character"))try{
   string rel=Attr(node,"file");if(!rel.StartsWith("Content/Characters/")||rel.Contains(".."))continue;
   var path=Path.Combine(dir,rel);var e=XElement.Load(path);string id=Attr(e,"speciesname").ToLowerInvariant();
   if(id==""||id=="human"||book12.Any(x=>x.id==id))continue;
   var parent=Attr(e,"inherit").ToLowerInvariant();var title=Word12("character."+id,Word12("character."+Attr(e,"speciestranslationoverride"),id));
   var health=e.Elements().FirstOrDefault(x=>x.Name.LocalName.ToLowerInvariant()=="health");
   var vita=health==null?"":Attr(health,"vitality");
   var card=new Card12{title=title,id=id,key=id,term=title,tag=id+" "+parent,extra=parent,body=vita};
   book12.Add(card);
   string own=Path.GetDirectoryName(path),ragDir=Path.Combine(own,"Ragdolls");string file=Directory.Exists(ragDir)?Directory.GetFiles(ragDir,"*.xml").FirstOrDefault():Directory.GetFiles(own,id=="humanhusk"?"Huskappendage.xml":"*ragdoll*.xml").FirstOrDefault();if(file==null)continue;
   var rag=XElement.Load(file);
   var limbs=rag.Elements().Where(x=>x.Name.LocalName.ToLowerInvariant()=="limb").OrderByDescending(x=>Attr(x,"type").ToLowerInvariant()=="head");
   foreach(var limb in limbs){
    var spr=limb.Elements().FirstOrDefault(x=>x.Name.LocalName.ToLowerInvariant().EndsWith("sprite")&&Attr(x,"sourcerect")!="");if(spr==null)continue;
    string tex=Attr(spr,"texture");if(tex=="")tex=Attr(rag,"texture");if(!tex.StartsWith("Content/",StringComparison.OrdinalIgnoreCase)||tex.Contains("..")||tex.Contains(":")||!tex.EndsWith(".png",StringComparison.OrdinalIgnoreCase)||!File.Exists(Path.Combine(dir,tex)))continue;
    card.art=Path.Combine(dir,tex);card.row=Attr(spr,"sourcerect").Split(',');break;
   }
  }catch{}
  foreach(var c in book12){
   if(c.id.StartsWith("legacy"))c.title+=" · 旧版";
   if(c.id.Contains("_")){
    string suffix=c.id.Substring(c.id.IndexOf("_")+1);
    string[] keys={"pet","hatchling","veteran","passive","unarmored","large","m","mnamed","giant","emp","morbusine","prowler","exosuit","chimera"};
    string[] cn={"宠物","幼体","老练","被动","无甲","大型","任务变体","特殊个体","巨型","电磁","感染变体","潜伏者","外骨骼","嵌合体"};
    int n=Array.IndexOf(keys,suffix);c.title+=" · "+(n<0?suffix:cn[n]);
   }
   if(c.art==""&&c.extra!=""){var original=book12.FirstOrDefault(b=>b.id==c.extra);if(original!=null){c.art=original.art;c.row=original.row;}}
  }
  foreach(var g in book12.GroupBy(x=>x.title).Where(g=>g.Count()>1).ToList())foreach(var b in g)b.title+=" · "+b.id;
  book12=book12.OrderBy(b=>b.title).ToList();
 }
 void LoadPortrait12(Card12 c){
  if(c.art=="")return;
  try{using(var b=new Bitmap(c.art)){var a=c.row.Select(Num).ToArray();var rect=new Rectangle(a[0],a[1],a[2],a[3]);rect.Intersect(new Rectangle(Point.Empty,b.Size));if(rect.Width>0&&rect.Height>0)img12=b.Clone(rect,b.PixelFormat);}}catch{}
 }
 string Beast12(Card12 c){
  var tactic=Monster(c.id,c.title);
  var local=Ready80()?Rows("B",9).Where(x=>x[1].Equals(c.id,StringComparison.OrdinalIgnoreCase)).OrderBy(x=>Num(x[5])).ToList():new List<string[]>();
  var detail=string.Join("\r\n",local.Take(8).Select(x=>(x[6]=="1"?"敌对":"未标记敌对")+"   "+(x[7]=="1"?"已入艇":x[3])+"   距角色 "+x[5]+" m   距艇心 "+x[4]+" m"));
  return "物种  "+c.id+"    "+(c.extra!=""?"变体来源  "+c.extra:"基础生命  "+(c.body==""?"未知":c.body))+"\r\n"+(detail==""?"当前未扫描到该物种":detail)+"\r\n\r\n遇到它怎么办\r\n"+tactic[1]+"\r\n\r\n先核对敌对标记。变体沿用物种建议，实际行为可能不同。图片取自本机原版部位，部分变体共用母种图示，已遇记录按扫描结果跨航次保存。";
 }
 string Port12(string name){
  switch(name.ToLowerInvariant()){
   case "shutdown":return "停堆控制";case "meltdown_warning":return "熔毁警报";case "temperature_out":return "温度读数";case "power_value_out":return "发电读数";case "load_value_out":return "负载读数";case "position_in":return "瞄准输入";case "position_out":return "瞄准输出";case "power_in":return "电力输入";case "power_out":return "电力输出";case "power":return "电力总线";
   case "toggle_state":return "翻转开关";case "set_state":return "设定开关";case "state_out":return "开关状态";
   case "set_speed":return "设定速度";case "set_targetlevel":return "目标水位";case "velocity_x_out":return "水平操舵";case "velocity_y_out":return "垂直操舵";
   case "water_%":return "积水比例";case "water_detector":return "水浸信号";case "trigger_out":return "开火信号";
  }
  return name.StartsWith("signal_in")?"信号输入":name.StartsWith("signal_out")?"信号输出":name;
 }
 string Voltage12(string[] a){return a.Length>10&&a[10]!=""?"电压比 "+a[10]+"%   ":"";}
 void Boats12(){
  var menu=new ContextMenuStrip();var now=menu.Items.Add("本局主艇   /   自动跟随",null,delegate{factoryMode12=false;find12.Clear();Page12(2);});now.Enabled=Ready80();
  foreach(string id in new[]{"Dugong","Barsuk","Orca","Orca2","Humpback","Camel","Azimuth","Herja","Typhon","Typhon2","Kastrull","Berilia","Winterhalter","R-29","Remora"}){
   if(!File.Exists(Path.Combine(dir,"Content","Submarines",id+".sub")))continue;
   string name=id=="Dugong"?"儒艮级":Word12("submarine."+id,id);string selected=id;
   menu.Items.Add("原厂   /   "+name,null,delegate{boat12=selected;boatTitle12=name;factory12=null;factoryMode12=true;find12.Clear();list12.ClearSelected();Page12(2);});
  }
  menu.Closed+=delegate{menu.Dispose();};menu.Show(right12,0,right12.Height);
 }
 List<string[]> Factory12(){
  using(var src=File.OpenRead(Path.Combine(dir,"Content","Submarines",boat12+".sub")))using(var stream=new GZipStream(src,CompressionMode.Decompress)){
   var root=XElement.Load(stream);
   var pairs=new Dictionary<string,List<string>>();var rows=new List<string[]>();
   foreach(var item in root.Elements("Item")){
    string id=Attr(item,"ID"),type=Attr(item,"identifier");
    foreach(var port in item.Elements("ConnectionPanel").Elements().Where(x=>x.Name.LocalName=="input"||x.Name.LocalName=="output")){
     string name=Attr(port,"name");var wires=port.Elements("link").Select(x=>Attr(x,"w")).Where(x=>x!="").ToArray();
     foreach(string k in wires){if(!pairs.ContainsKey(k))pairs[k]=new List<string>();pairs[k].Add(id+":"+name);}
     rows.Add(new[]{"W",id,type,Word12("entityname."+type,type.StartsWith("light")?"照明灯":type.StartsWith("oxygentankshelf")?"氧气罐架":type),boatTitle12+"原厂","—",name,name.StartsWith("power")?"1":"0",port.Name.LocalName=="output"?"1":"0",string.Join(",",wires)});
    }
   }
   foreach(var r in rows)r[9]=string.Join(",",r[9].Split(',').Where(k=>pairs.ContainsKey(k)).SelectMany(k=>pairs[k]).Where(p=>p!=r[1]+":"+r[6]).Distinct());
   return rows;
  }
 }
 void BuildWires12(bool ok,ref string label){
  bool example=!ok||factoryMode12;
  var data=example?(factory12??(factory12=Factory12())):Rows("W",10).ToList();
  var devices=data.GroupBy(x=>x[1]).ToDictionary(x=>x.Key,x=>x.ToArray());
  label=(example?boatTitle12+"原厂图 · 非本局":"本局主艇"+(Rows("X",2).Any()?" · 部分数据":""))+"   /   "+devices.Count+" 台设备";
  foreach(var group in devices.Values.OrderByDescending(x=>x[0][2].Contains("reactor")).ThenBy(x=>x[0][3])){
   var a=group[0];var links=new List<string>();var lines=new List<string>();
   bool hurt=!example&&Num(a[5])<50;
   foreach(var w in group){
    var ends=w[9].Split(',').Where(x=>x.Contains(":")).Select(x=>x.Split(':')).ToList();
    string line=(w[7]=="1"?"电力":"信号")+"    "+w[6]+(Port12(w[6])==w[6]?"":"   "+Port12(w[6]))+"   "+(w[8]=="1"?"输出":"输入");
    if(ends.Count==0)line+="    未见连接";
    foreach(var end in ends){
     string[] other=devices.ContainsKey(end[0])?devices[end[0]][0]:null;
     bool weak=other!=null&&!example&&Num(other[5])<50;hurt|=weak;
     line+="\r\n       "+(w[8]=="1"?"→":"←")+"  #"+end[0]+"  "+(other==null?"未知":other[3])+"  "+end[1]+(weak?"   检查耐久":"");
     if(other!=null)links.Add(end[0]);
    }
    lines.Add(line);
   }
   bool noPower=group.Any(w=>w[6]=="power_in"&&w[9]=="");
   var c=Add12((hurt?"! ":"")+a[3]+"  #"+a[1],a[4]+"    "+a[2]+(example?"":"   耐久 "+a[5]+"%   "+Voltage12(a))+"\r\n"+(a.Length>10&&a[10]=="0"&&group.Any(p=>p[6]=="power_in")?"电压比为零，检查开关、上游电源和负载。":"")+(hurt?"本机或直连设备耐久低，先定位维修。":"")+(noPower?"未见电源输入连接，检查是否另有供电。":"")+"\r\n"+string.Join("\r\n\r\n",lines)+"\r\n\r\n空接口可能是预留。连通不代表有电，信号方向按接口定义显示。这里只读主艇内部连接，不自动接线。",a[3],a[1]);
   c.body=SupplyPath13(a,devices)+c.body;c.row=a;c.tag=a[2]+" "+a[4]+" "+string.Join(" ",group.Select(x=>x[6]+" "+Port12(x[6])));c.extra=string.Join(",",links.Distinct());
  }
  if(data.Count==0)Add12("没有可读的设备接口","请等下一轮扫描，或切换儒艮原厂图了解走线。","接线盒");
 }
 void Jump12(Card12 c){if(!wasFactory12&&!Ready80()){Page12(2);return;}
  var targets=c.extra.Split(',').Select(x=>cards12.FirstOrDefault(b=>b.key==x)).Where(x=>x!=null).ToArray();
  if(targets.Length==0){state12.Text="此设备未找到直连目标";return;}
  var scope=wasFactory12;var ship12=boat12;var menu=new ContextMenuStrip();foreach(var t in targets){var other=t;menu.Items.Add(other.title,null,delegate{if(tab12!=2||wasFactory12!=scope||ship12!=boat12||!scope&&!Ready80()){state12.Text="线路来源已变化，请重新选择";return;}find12.Clear();var dest=cards12.FirstOrDefault(z=>z.key==other.key&&z.title==other.title);if(dest!=null)list12.SelectedItem=dest;else state12.Text="线路已更新，请重新选择";});}
  menu.Closed+=delegate{menu.Dispose();};menu.Show(left12,0,left12.Height);
 }
 void Lessons12(){
  foreach(var s in new[]{
   "先认识接口|螺丝刀|电线|端口|拿好螺丝刀，选中电线，靠近设备打开接线界面。先选一端，再走到另一台设备选匹配接口。确认两端都有连接。原厂线先截图，别随手拆掉驾驶和供电线路。",
   "电力与信号|POWER_OUT|接线盒 POWER|POWER_IN|电力负责供能，信号负责下指令。设备有电却不动，先查控制端和开关。只在备用设备练习，先确认负载与可用供电。",
   "引擎为什么不动|导航终端|VELOCITY_X_OUT|SET_SPEED|先排除仍对接、停电和损坏。核对水平输出到引擎速度输入的线路，可能经过中间元件。不要把速度线接到电力口。",
   "压载舱如何升降|导航终端|VELOCITY_Y_OUT|SET_TARGETLEVEL|检查导航终端垂直输出和压载水泵目标水位。压载舱正常工作时会有水，不要把它改成常开排水。",
   "水浸报警器|水探测器|SIGNAL_OUT|SET_STATE|探测器遇水输出 1，干燥时设为 0。将信号接到警报器开关端，检查设备供电。手动验证湿和干两种状态。",
   "自动排水|水探测器|SET_STATE|普通排水泵|先确认是普通舱。手动把水泵调成排水，再以探测器的 1 和 0 控制启停。压载水泵不要照搬。",
   "门与按钮|按钮|SIGNAL_OUT|TOGGLE_STATE|按钮发一次脉冲翻转门的开关。持续状态接 SET_STATE。自动门可用运动传感器持续输出 1 或 0，先在内部普通门练习。",
   "逻辑门|两个输入|AND / OR|SIGNAL_OUT|AND 要求两个条件同时成立，OR 任一成立即可。NOT 反转信号。检查假值是否输出 0，空输出和持续的 0 有区别。",
   "备用电源|蓄电池|继电器|优先设备|先查看原船电池充放电路径，确认继电器状态、功率上限和负载，再检查关键设备供电。避免将输出回接到自己的充电端。",
   "低氧提醒|氧气检测器|比较器|警报器|把阈值送入大于元件的第一个输入，当前读数送入第二个。阈值高于读数时输出 1，否则 0，连接警报器 SET_STATE，测试两种结果。",
   "炮塔不工作|潜望镜|控制线路|炮塔|把瞄准与开火信号分开检查，再核对超级电容充电和装弹器。装弹器的关联与实际信号线是两件事。",
   "按图排查|故障设备|直连设备|电源或控制端|到电路追踪页搜索设备，按编号区分同名设备。沿线路跳转可以选择另一端。先查设备耐久和电源，再逐个检查控制端。"
  }){var p=s.Split('|');var c=Add12(p[0],p[4]+"\r\n\r\n"+string.Join("\r\n",p.Skip(1).Take(3).Select(k=>k+"    "+Port12(k.ToLowerInvariant())))+"\r\n\r\n这是原理示意。实际名称和可接端口以设备面板为准。","接线盒");c.tag=s;c.row=p.Skip(1).Take(3).ToArray();}
 }

 void Map12(bool ok){
  if(!ok){Add12("等待主艇数据","进入单人战役后，按舱室查看积水、氧气、接线设备与物资。搜索物品名可筛选相关舱室。","儒艮级入门");return;}
  foreach(var h in Rows("H",11)){
   string room=h[1];var devices=Rows("W",10).Where(w=>w[4]==room).Select(w=>w[3]+" #"+w[1]).Distinct();
   var cargo=Rows("I",9).Where(x=>x[3]==room).Select(x=>x[2]+"   "+x[4]+" ×"+x[6]);
   var card=Add12(room+"   "+h[6]+"% 水","舱氧 "+h[7]+"%    火源 "+h[8]+"    "+(h[10]=="1"?"有破口":"未见破口")+"\r\n\r\n接线设备\r\n"+string.Join("  ·  ",devices)+"\r\n\r\n物品及位置\r\n"+string.Join("\r\n",cargo)+"\r\n\r\n同名舱室的清单合并显示。亮框为所选舱室，按艇内相对位置绘制，非通行路线。",room,h[2]+","+h[3]);card.row=h;card.tag=card.body;
  }
 }
 string Mission12(string s){
  if(s.Contains("信标"))return "准备燃料、扳手、螺丝刀和焊接工具。接近站点后先清威胁，修破口和供电，检查声呐与任务状态。";
  if(s.Contains("矿"))return "带切割器和备用氧气。按任务标记找到矿脉，留意背包空间，采集后核对任务计数。";
  if(s.Contains("沉船")||s.Contains("打捞"))return "备好切割器、照明和氧气。稳住主艇，清理外围，再按目标找物品，原路返艇并确认任务状态。";
  if(s.Contains("遗迹"))return "准备氧气、武器与照明。记录入口和岔路，检查任务要求，保留返程余量。";
  if(s.Contains("巢")||s.Contains("猎")||s.Contains("击杀")||s.Contains("消灭"))return "先查装弹器并安排炮手。保持射界，按目标确认击杀或巢穴情况，结束后排查破口。";
  if(s.Contains("运")||s.Contains("护送"))return "核对目的地与任务货物或人员。避免分解任务物品，途中检查货舱和氧气，到站后确认交付。";
  return "先看任务日志和声呐标记。按任务原文核对目标与交付方式，必要时返艇补给。";
 }
 void Team12(bool ok){
  if(ok){
   Tasks13();foreach(var m in Rows("M",4).Where(z=>!Rows("Q",9).Any(q=>q[2]==z[1])))Add12(m[1],m[3]+"   ·   "+m[2]+" MK\r\n\r\n"+Mission12(m[1])+"\r\n\r\n按任务名推荐，实际步骤以游戏任务栏为准。",m[1]);
   var crew=Rows("T",7).Where(t=>t[6].Split(',').Length==5).ToList();
   var tasks=new[]{"驾驶","炮台","机械抢修","电气维修","医疗"};var plan=new List<string>();
   for(int i=0;i<5&&crew.Count>0;i++){var best=crew.OrderByDescending(t=>Num(t[6].Split(',')[i])).First();plan.Add(tasks[i]+"   "+best[1]+"    技能 "+best[6].Split(',')[i]);}
   Add12("分工建议",string.Join("\r\n",plan)+"\r\n\r\n按已读取技能逐项推荐，若同一人重复入选，驾驶和堵漏优先。使用游戏内命令界面自行分配。缺少技能时到下一站优先补员。","船员");
   foreach(var c in Rows("C",11)){var t=crew.FirstOrDefault(q=>q[1]==c[1]);Add12(c[1]+"  ·  "+c[8],c[2]+"   "+c[6]+"\r\n"+Role80(c[8])+"\r\n"+Doctor11(c)+(t==null?"":"\r\n可用天赋点  "+t[2]),"天赋");}
  }
  foreach(string s in new[]{"沉船打捞","矿物采集","运输与护送","猎杀与巢穴","信标站","遗迹探索"})Add12("教学  ·  "+s,Mission12(s),s);
 }
 string[] loadout12={"divingsuit,oxygentank,oxygentank,flashlight,batterycell,plasmacutter,underwaterscooter","weldingtool,weldingfueltank,weldingfueltank,wrench,screwdriver","fuelrod,fuelrod,oxygentank,oxygentank,batterycell,antibleeding1,antibleeding1,wrench,screwdriver,weldingtool,weldingfueltank"};
 void Stock12(bool ok){
  var bag=ok?Rows("G",5).ToList():new List<string[]>();
  string check=ok?"随身检查   "+(bag.Any(g=>targets[6][2].Split(',').Contains(g[1])&&g[4]=="1"&&Num(g[3])>0)?"已穿服装，核对耐压":"核对潜水服")+"   "+(bag.Any(g=>g[1]=="oxygentank"&&Num(g[3])>0)?"携带有余量的氧气罐":"检查氧气罐")+"\r\n"+string.Join("   ",bag.Select(g=>g[2]+" "+g[3]+"%")):"离线清单，进入战役后显示随身装备和库存差额。";
  var stock=Inventory10();var titles=new[]{"出艇探索","艇内抢修","新手出航"};
  for(int i=0;i<3;i++){
   var ids=loadout12[i].Split(',');
   var c=Add12(titles[i],check+"\r\n\r\n建议清单    /    目标数与采购差额\r\n"+string.Join("\r\n",ids.GroupBy(x=>x).Select(g=>Item80(g.Key)+"    × "+g.Count()+(ok?"     缺 "+Math.Max(0,g.Count()-(stock.ContainsKey(g.Key)?stock[g.Key]:0)):"")))+"\r\n\r\n整备只填入待确认清单。正耐久物品含船员携带和已装备部分，不等于满罐，出艇前检查供氧、耐压和照明。","潜水服");
   c.extra=loadout12[i];
  }
  if(ok)foreach(var s in this.stock.OrderBy(x=>x.rank))Add12(s.title,s.detail,s.term);
 }
 void Prepare12(Card12 c){
  if(c.extra==""){Lookup80(c.term);return;}if(Ready80()){v.Write(192,1);UpdateDepot();}
  if(hub11==null||hub11.IsDisposed)Build11();
  var grouped=c.extra.Split(',').GroupBy(x=>x).ToArray();
  var missing=grouped.Where(q=>!items.Any(x=>x.id==q.Key&&Matches11(x,"原版"))).Select(q=>q.Key).ToArray();
  if(missing.Length>0){state12.Text="当前清单不含原版  "+string.Join(" ",missing);return;}
  if(kit11.Count>0&&MessageBox.Show(pilot12,"替换正在编辑的清单？已保存的套装不受影响。","整备",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
  kit11=grouped.ToDictionary(q=>q.Key,q=>q.Count());sources11=grouped.ToDictionary(q=>q.Key,q=>"原版");
  Open11();nav11.SelectedIndex=1;RefreshSupply11(Ready80());feedback11.Text="已载入整备清单，尚未生成。请核对后选择补齐或整套生成。";
 }
 string Category12(string id){
  if(targets.Any(x=>x[2].Split(',').Contains(id)))return "建议保留";
  if(id.Contains("explosive")||id.Contains("grenade")||id.Contains("detonator"))return "注意爆炸风险";
  if(id.Contains("mission"))return "先核对任务";
  if(id.Contains("ammo")||id.Contains("magazine"))return "核对武器型号";
  return "先查配方再出售";
 }
 Dictionary<string,List<string>> reverse12;
 string Recipe12(Card12 c){
  if(reverse12==null){
   reverse12=new Dictionary<string,List<string>>();
   foreach(var d in defs)foreach(var x in Kids80(d.Value,"Fabricate").SelectMany(f=>Kids80(f,"RequiredItem"))){var k=Attr(x,"identifier");if(k=="")continue;if(!reverse12.ContainsKey(k))reverse12[k]=new List<string>();reverse12[k].Add(Item80(d.Key));}
  }
  var lines=new List<string>{Category12(c.id)+"    /    "+c.id,c.body,Explain11(c.id,""),""};
  if(defs.ContainsKey(c.id))foreach(var f in Kids80(defs[c.id],"Fabricate"))lines.Add("制作  "+Attr(f,"suitablefabricators")+"\r\n"+string.Join("、",Kids80(f,"RequiredItem").Select(x=>(Attr(x,"identifier")==""?Attr(x,"tag"):Item80(Attr(x,"identifier")))+" ×"+Math.Max(1,Num(Attr(x,"amount"))))));
  if(reverse12.ContainsKey(c.id))lines.Add("直接用途  "+string.Join("、",reverse12[c.id].Distinct()));
  if(Ready80())lines.Add(Locations(Rows("I",9).Where(x=>x[1]==c.id)));
  lines.Add("原版静态配方。标签替代品、变体和解锁条件请在加工台核对。");return string.Join("\r\n",lines);
 }
 void Road12(){
  foreach(var s in new[]{"01  认识儒艮|找到气闸、制氧机、反应堆、导航终端和水泵。|儒艮级入门","02  驾驶与对接|先在近距离练习转向、减速和对接，再接运输任务。|驾驶","03  破口抢修|准备焊接工具、燃料罐和潜水服，练习指派维修。|进水沉底","04  供电排查|沿引擎电力端找接线盒，分别确认供电和操舵信号。|接线盒","05  出艇训练|到整备页准备气瓶和照明，短距离离艇并找到回程气闸。|出艇","06  防守与炮位|摸清本艇射界盲区，认识炮台弹药，安排炮手和维修员。|炮台","07  医疗和分工|检查每名船员的健康、技能和天赋，确定替补岗位。|医疗","08  采矿和制造|按配方收集一套材料，练习加工与分解。|矿物","09  换艇评估|按艇员数、炮位、加工台、航线深度比较潜艇，换船前清点个人物品。|换船","10  深海远航|核对下一段深度、船壳升级、备用电源、燃料和撤离路线。|深渊"}){
   var p=s.Split('|');Add12((done12.Contains(p[0])?"✓ ":"")+p[0],p[1]+"\r\n\r\n已完成 "+done12.Count+" / 10。按右下按钮手动记录，进度保存在本机，不读取或修改任务完成标记。",p[2],p[0]);
  }
 }
 void Draw12(Graphics g){
  var c=current12;if(c==null)return;
  using(var title=new Font("Microsoft YaHei UI",15,FontStyle.Bold))using(var text=new Font("Microsoft YaHei UI",10)){
   Action<string,Rectangle,Color,Font> put=(s,b,col,f)=>TextRenderer.DrawText(g,s,f,b,col,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix);
   if(tab12==4&&c.row!=null){
    var rooms=Rows("H",11).ToList();if(rooms.Count==0)return;
    float x0=rooms.Min(r=>Num(r[2])-Num(r[4])/2f),y0=rooms.Min(r=>-Num(r[3])-Num(r[5])/2f);
    float z=Math.Min(598/Math.Max(1,rooms.Max(r=>Num(r[2])+Num(r[4])/2f)-x0),142/Math.Max(1,rooms.Max(r=>-Num(r[3])+Num(r[5])/2f)-y0));
    foreach(var h in rooms){var rect=new Rectangle(15+(int)((Num(h[2])-Num(h[4])/2f-x0)*z),15+(int)((-Num(h[3])-Num(h[5])/2f-y0)*z),Math.Max(1,(int)(Num(h[4])*z)),Math.Max(1,(int)(Num(h[5])*z)));g.FillRectangle(c.key==h[2]+","+h[3]?Brushes.Orange:Num(h[8])>0||h[10]=="1"?Brushes.IndianRed:Brushes.SlateGray,rect);g.DrawRectangle(Pens.Black,rect);if(rect.Width>49&&rect.Height>22)put(h[1],rect,Ink,text);}
    return;
   }
   put(c.title,new Rectangle(17,9,596,42),Mint,title);
   if(tab12==2||tab12==3){
    var boxes=tab12==3?c.row:new[]{"选择直连设备",c.title,"查看下方接口"};
    if(tab12==2){var targets=c.extra.Split(',').Select(x=>cards12.FirstOrDefault(b=>b.key==x)).Where(x=>x!=null).ToArray();boxes=new[]{targets.Length>0?targets[0].title:"未见连接",c.title,targets.Length>1?targets[1].title:""};}
    for(int i=0;i<3;i++){if(boxes[i]=="")continue;int x=17+211*i;var rect=new Rectangle(x,68,178,60);g.FillRectangle(i==1?Brushes.DarkGoldenrod:Brushes.DarkSlateGray,rect);put(boxes[i],rect,Color.White,text);if(i>0)put(tab12==3?"→":"─",new Rectangle(x-31,70,30,55),Gold,title);}
    put(tab12==3?"连接示意   /   先查设备端口，再对照下方步骤":"直连示意   /   最多展示两端，完整列表及方向见下方",new Rectangle(17,133,610,35),Gray,text);return;
   }
   Image image=tab12==1?img12:tab12==7?Icon11(basic.FirstOrDefault(b=>b.id==c.id)):null;
   if(image!=null){float z=Math.Min(150f/image.Width,108f/image.Height);g.DrawImage(image,19,55,(int)(image.Width*z),(int)(image.Height*z));}
   int l=image==null?18:183;
   put(tab12==1?(seen12.Contains(c.id)?"已遭遇":"尚未记录")+"    /    "+c.id:titles12[tab12]+"    /    "+(tab12==7?Category12(c.id):"原版单人战役"),new Rectangle(l,55,620-l,37),Color.White,text);
   var hint=tab12==1?Monster(c.id,c.title)[1]:tab12==7?c.id:tab12==0&&Ready80()?Prompt12():"选择左侧条目阅读，滚动下方正文查看更多。";
   TextRenderer.DrawText(g,hint,text,new Rectangle(l,98,620-l,72),Gray,TextFormatFlags.WordBreak|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
  }
 }
}




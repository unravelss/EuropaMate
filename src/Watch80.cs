using System;
using System.Linq;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
partial class Dive {
 class Note{
  public string key,title,detail,term,radar;
  public int rank;
  public Note(string id,string name,string body,string word,int priority=10,string brief=""){key=id;title=name;detail=body;term=word;rank=priority;radar=brief;}
  public override string ToString(){return title;}
 }
 static string[] Monster(string species,string name){
  string id=species.ToLowerInvariant();
  if(id.Contains("mudraptor_pet")||id=="peanut"||id=="orangeboy"||id=="psilotoad")return new[]{"宠物","先核对阵营和敌对标记，友方宠物不要开火。查看饲养需求，远离危险舱室。","宠物"};
  if(id.Contains("mudraptor_unarmored"))return new[]{"无甲泥偶迅猛龙","不要按有甲变体绕射。维持距离，优先处理进入舱室的威胁。","泥偶迅猛龙"};
  if(id.Contains("husk"))return new[]{"丘脑感染","保持距离，避免近身撕咬。受伤后检查感染症状，优先撤回气闸隔离处理。","丘脑"};
  if(id.Contains("mudraptor"))return new[]{"泥偶迅猛龙","避开正面硬甲，让炮手从侧后方集火。入舱后关门分隔，撤出近战范围。","泥偶迅猛龙"};
  if(id.Contains("crawler"))return new[]{"爬行者","防成群绕到炮塔盲区。先清理贴壳个体，封住进水舱，确认安全再出舱。","爬行者"};
  if(id.Contains("moloch"))return new[]{"摩螺克","不要持续射击硬壳。改变艇位，让炮塔从下方命中柔软组织，留出转向空间。","摩螺克"};
  if(id.Contains("hammerhead"))return new[]{"锤头煞","预留避让距离，撞击前横移。集火冲锋路径，撞击后检查外壳与进水。","锤头"};
  if(id.Contains("spineling"))return new[]{"棘虫","利用射程先清掉远处射刺的个体。不要站在无掩护的舱外，受伤后检查出血。","棘虫"};
  if(id.Contains("tigerthresher")||id.Contains("bonethresher"))return new[]{id.Contains("bone")?"骨尾煞":"虎尾煞","别下水追逐。让目标经过炮塔交叉射界，防止高速绕到艇尾或盲区。","虎尾煞"};
  if(id.Contains("latcher"))return new[]{"捕钩兽","留意拖拽和深度变化。集中火力打断拖拽，设法脱离深渊，安排专人堵漏。","捕钩兽"};
  if(id.Contains("endworm")||id.Contains("charybdis"))return new[]{id.Contains("endworm")?"末日蠕虫":"卡律布狄斯","优先撤离深渊，避免直线硬碰。重炮抓住接近窗口，留人处理连续破口。","末日蠕虫"};
  if(id.Contains("guardianrepairbot")||id.Contains("defensebot"))return new[]{"机械单位","先判断阵营，观察周围其他机械单位。敌对时利用掩体，避免在狭窄入口交战。","遗迹"};
  if(id.Contains("mantis"))return new[]{"近身威胁","拉开距离，关门隔开近身目标。受伤后退回有氧舱，检查出血。","战斗"};
  if(id.Contains("cyborgworm")||id.Contains("doomworm"))return new[]{"大型目标","先确认撤退路线，保持舱内抢修人手，避免在开放水域单独交战。","深渊"};
  if(id.Contains("guardian"))return new[]{"遗迹守卫","利用遗迹通道转角做掩护，确认退路和氧气余量。远距离处理，别孤身深入。","遗迹"};
  if(id.Contains("watcher"))return new[]{"独目哨兵","留意周围其他生物。先确保炮塔覆盖和撤离路线，避免盲目追击。","watcher"};
  return new[]{name==""?species:name,"暂缺该物种的专属战术。先确认是否有敌意，留在掩体后观察，别误伤友方。",species};
 }
 static string[] Remedy(string id){
  if(id=="fire")return new[]{"撤人并隔离起火舱。带灭火器靠近，灭火后检查过热设备和供电。","失火"};
  if(id=="air")return new[]{"先撤到有氧舱或戴好接有氧气罐的面罩。检查制氧机供电、通风口和积水。","喘不上气"};
  if(id=="breach")return new[]{"穿好带氧气的潜水服，用装有焊接燃料的焊接工具沿裂缝修补。确认相邻舱室也已止水。","进水沉底"};
  if(id=="water")return new[]{"先看外壳和相邻舱门有无漏水。止水后检查水泵供电、损坏和流向。","水泵"};
  if(id.Contains("reactor"))return new[]{"确认温度安全，检查燃料棒、自动控制和负载。用维修交互检查所需工具，留意失电。","反应堆"};
  if(id.Contains("pump")||id.Contains("engine"))return new[]{"带扳手靠近，选择维修或派机械师。修好后核对电力与控制信号。",id.Contains("pump")?"水泵":"引擎"};
  if(id.Contains("junction")||id.Contains("relay")||id.Contains("battery")||id.Contains("capacitor"))return new[]{"安排电工携带螺丝刀维修，检查上游过载与供电，避免盲目重新接线。","电力"};
  if(id.Contains("oxygen"))return new[]{"先备好呼吸装备，维修制氧设备，再检查供电和各舱通风口。","制氧机"};
  return new[]{"按设备交互面板提示带上对应工具，选择维修或派人处理。修复后复查电力、输入信号与耗材。","维修"};
 }
 static string[][] targets={
 new[]{"反应堆燃料棒","2","fuelrod,thoriumfuelrod,fulguriumfuelrod,fulguriumfuelrodvolatile,volatilefulguriumfuelrod","燃料棒","留一根备用，别把所有棒同时塞入反应堆。"},
 new[]{"焊接燃料","2","weldingfueltank,incendiumfueltank","焊接燃料","焊接工具要配燃料罐，空罐不算储备。"},
 new[]{"呼吸气罐","4","oxygentank,oxygenitetank","氧气罐","用通电的制氧机给空罐补气。出舱时另带备用。"},
 new[]{"焊接工具","1","weldingtool","焊接工具","指定修理人员并装入焊接燃料。"},
 new[]{"便携电池","2","batterycell,fulguriumbatterycell","电池","空电池放入充电器，出发前给推进器和手电装好。"},
 new[]{"止血用品","3","antibleeding1,antibleeding2,antibleeding3","绷带","医疗柜与出舱小队都应留有止血用品。"},
 new[]{"潜水服","1","divingsuit,abyssdivingsuit,combatdivingsuit,slipsuit,pucs","潜水服","按船员人数准备，检查耐压和氧气。"},
 new[]{"扳手","1","wrench","扳手","安排机械师携带，方便抢修水泵和引擎。"},
 new[]{"螺丝刀","1","screwdriver","螺丝刀","安排电工携带，方便维修接线盒。"}};
 static int Num(string s){int i;return int.TryParse(s,out i)?i:0;}
 List<Note> guide=new List<Note>(),stock=new List<Note>(),faults=new List<Note>(),beasts=new List<Note>();
 string summary70="等待单人战役",next70="",focus70="",alert70="";
 int sweepId,shortages;
 static string Locations(IEnumerable<string[]> a){
  return string.Join("\r\n",a.OrderBy(x=>x[5]).ThenBy(x=>x[3]).Select(x=>x[3]+(x[4]==""?"":" / "+x[4])+"    "+x[7]+" 可用 / "+x[6]+" 件    平均 "+(Num(x[8])/Math.Max(1,Num(x[6])))+"%"));
 }
 void ParseWatch(string data){
  var rows=data.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).Select(x=>x.Split('\t')).ToArray();
  radar=rows;var session=rows.First(x=>x[0]=="S"&&x.Length>=9);
  var boxes=rows.Where(x=>x[0]=="I"&&x.Length==9).ToList();
  bool docked=session[1]=="1";int crew=Math.Max(1,Num(session[2]));
  var supplies=new List<Note>();var issues=new List<Note>();var enemies=new List<Note>();var route=new List<Note>();
  foreach(var row in targets){
   var set=row[2].Split(',');var match=boxes.Where(x=>set.Contains(x[1])).ToArray();
   int ready=match.Sum(x=>Num(x[7])),aboard=match.Where(x=>x[5]=="0").Sum(x=>Num(x[7])),want=row[0]=="潜水服"?crew:Num(row[1]);
   bool low=ready<want;
   supplies.Add(new Note(row[0],(low?"缺  ":"备  ")+row[0]+"    "+ready+" / "+want,
   "主艇可用 "+aboard+" 件    船员随身 "+(ready-aboard)+" 件\r\n建议至少 "+want+" 件    "+(low?"还差 "+(want-ready)+" 件":"达到建议值")+"\r\n"+row[4]+"\r\n\r\n"+Locations(match)+"\r\n\r\n有余量即计一件，包含设备内耗材和离艇船员随身物品。仅匹配常见原版标识符。",row[3],low?0:1));
  }
    int loaderNumber=0;
  foreach(var l in rows.Where(x=>x[0]=="L"&&x.Length==5)){
   bool empty=Num(l[4])==0;
   string ammo=l[1]=="railgunloader"?"轨道炮弹":l[1]=="chaingunloader"?"连射炮弹药箱":l[1]=="flakcannonloader"?"破片弹箱":l[1]=="pulselaserloader"?"脉冲激光燃料盒":"电磁炮弹药箱";
   var reserve=boxes.Where(x=>x[1].StartsWith(l[1].Replace("loader","ammobox"))&&!x[1].Contains("blueprint")||(l[1]=="railgunloader"&&x[1].Contains("railgunshell")&&!x[1].Contains("rack"))||(l[1]=="coilgunloader"&&x[1]=="physicoriumammobox")).ToArray();
   supplies.Add(new Note("loader"+loaderNumber++,(empty?"空  ":"装  ")+l[2]+" · "+l[3]+"  "+l[4],l[2]+"  /  "+l[3]+"\r\n当前检测到有余量的装载物 "+l[4]+" 件。\r\n"+(empty?"搬运对应弹药到装弹器，再检查超级电容和炮塔供电。":"装载数量不等于可发射次数。再检查炮塔供电和电容。")+"\r\n\r\n同类物资位置（含已装填）\r\n"+Locations(reserve),ammo,empty?0:1));
  }
  foreach(var g in boxes.GroupBy(x=>x[1])){
   var n=g.First()[2];supplies.Add(new Note("i"+g.Key,n+"  × "+g.Sum(x=>Num(x[6])),"标识符    "+g.Key+"\r\n\r\n"+Locations(g),n,2));
  }
  foreach(var f in rows.Where(x=>x[0]=="F"&&x.Length==5)){
   string id=f[1],where=f[2],label=f[3];int value=Num(f[4]);var tip=Remedy(id);
   int rank=id=="fire"?0:id=="breach"?1:id=="air"?2:id=="water"?3:value<=0?4:value<40?5:6;
   string state=id=="fire"?value+" 处":id=="breach"?"开口 "+value+"%":rank<=3?value+"%":"耐久 "+value+"%";
   issues.Add(new Note(id+where+issues.Count,where+"  ·  "+label+"  "+state,where+"    "+label+"    "+state+"\r\n\r\n"+tip[0]+"\r\n\r\n设备耐久低于 80% 列入检查，不代表已停机。积水和低氧不统计湿舱。",tip[1],rank,where+" · "+label+"    "+tip[0]));
  }
  foreach(var m in rows.Where(x=>x[0]=="B"&&x.Length==9)){
   var tip=Monster(m[1],m[2]);bool inside=m[7]=="1",enemy=m[6]=="1";
   var title=(inside?"艇内 "+m[3]:"距艇心约 "+m[4]+" 米")+"  ·  "+tip[0];
   enemies.Add(new Note(m[1]+enemies.Count,title,m[2]+"    "+m[1]+"\r\n距角色约 "+m[5]+" 米    "+(enemy?"游戏标记为敌对":"敌意未确认")+"\r\n\r\n"+tip[1]+"\r\n\r\n扫描范围为主艇中心约 120 米或你周围约 60 米，另含艇内与指向目标。距离为直线估计，可能隔墙。",tip[2],(inside&&enemy?0:enemy?1:2)*10000+Num(m[5]),title+"。"+tip[1]));
  }
  faults=issues.OrderBy(n=>n.rank).ToList();beasts=enemies.OrderBy(n=>n.rank).ToList();stock=supplies.OrderBy(n=>n.rank).ToList();
  shortages=stock.Count(n=>n.rank==0);alert70="";
  if(topic!="")route.Add(new Note("urgent","先处理险情",coach.Text,topic,0,coach.Text));
  if(beasts.Any(n=>n.rank<20000)){var danger=beasts[0];route.Add(danger);alert70=danger.radar;}
  if(faults.Any(n=>n.rank<=5)){var danger=faults[0];route.Add(danger);if(alert70==""||danger.rank<3)alert70=danger.radar;}
    if(shortages>0&&!docked)route.Add(new Note("atsea","航行中补给不足","先到物资盘点查船员和容器。把冗余耗材集中到岗位附近，在下一站补足。不要为了补给盲目离艇。","补给",2,"航行中建议检查"+stock[0].term+"，先查随身与柜内余量。"));
  if(docked){
   if(session[3]=="")route.Add(new Note("mission","在哨站接任务","如果停在哨站，找带对话标记的委托人。优先接同方向货运，在地图核对目的地。若正在对接其他艇，先确认对接口情况。","任务",1,"停靠中。找带对话标记的委托人，优先接同方向货运。"));
   if(shortages>0)route.Add(new Note("low","离站前补给",string.Join("\r\n",stock.Where(n=>n.rank==0).Select(n=>n.title))+"\r\n\r\n在「物资盘点」查存放位置。先补燃料、氧气和堵漏工具，再检查武器对应的装弹器。","补给",2,"建议补给 "+shortages+" 项，优先检查"+stock[0].term+"。"));
   route.Add(new Note("leave","检查船员并离站","确认全员回艇、气闸关闭、反应堆正常，安排驾驶、修理和炮手。到导航终端打开地图，核对航线和任务后离站。","离站",3,"确认人员到齐和供电正常，到导航终端核对航线。"));
  }else{
   route.Add(new Note("helm","航行与接近目标","在导航终端确认目的地，前方不明时减速或保持位置。查看声呐与艇体下方，接近目标前检查炮塔和潜水装备。","声呐",2,"观察声呐和航线，接近目标前先减速，避免撞底。"));
  }
  string tasks=session[3]+" "+session[4];
  if(tasks.Trim()!=""){
   string plan=Plan(tasks);if(session[3]!=""&&plan.StartsWith("悬停"))plan="查看任务说明和地图目标，准备对应装备，核对返航路线。";
   if(session[3]==""&&tasks.Contains("获取物资")&&!tasks.Contains("赚钱")&&shortages>0)plan="先核对"+stock[0].term+"。在航行中心的物资盘点查容器和船员，缺少时去哨站补给。";route.Insert(route.TakeWhile(n=>n.rank<1||issues.Contains(n)||enemies.Contains(n)).Count(),new Note("goals","当前目标",tasks.Trim()+"\r\n\r\n"+plan,"任务",1,plan));
  }
  if(topic==""&&faults.Count>0&&faults[0].rank<3&&route.Remove(faults[0]))route.Insert(0,faults[0]);guide=route;next70=route[0].radar;focus70=route[0].term;
  var injured80=Rows("C",11).FirstOrDefault(r=>r[3]=="1");if(injured80!=null&&topic==""&&!faults.Any(n=>n.rank<2)){next70=injured80[1]+" 昏迷。"+Care(injured80);focus70="医疗";}summary70=(docked?"已对接":"未对接")+"   ·   "+crew+" 名船员   ·   建议补给 "+shortages+" 项   ·   待检查 "+issues.Count+" 项   ·   生物 "+beasts.Count+"   "+(session[7]=="1"?"暂停中":"");
 }
}








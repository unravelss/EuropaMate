using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
partial class Dive{
 bool auto13;int actor13=-1,scan13=-1;
 string hazard13="",next13="",signature13="",warn13="";
 DateTime again13,paint13;
 Dictionary<string,Tuple<string,DateTime>> stalled13=new Dictionary<string,Tuple<string,DateTime>>();
 static string Job13(string value){
  var id=value.ToLowerInvariant().Replace("aiobjective","");
  switch(id){
   case "extinguishfires":case "extinguishfire":return "灭火";
   case "fixleaks":case "fixleak":return "修补破口";
   case "rescue":case "rescueall":return "救援";
   case "repairsystems":case "repairitems":case "repairitem":return "维修设备";
   case "fightintruders":case "combat":return "抵御入侵";
   case "operateweapons":case "operateitem":return "操作设备";
   case "operatereactor":return "操作反应堆";
   case "getdivinggear":return "寻找潜水装备";
   case "findsafety":return "寻找安全地点";
   case "goto":return "移动或等待";case "getitem":return "取物品";
   case "idle":return "空闲";case "wait":return "待命";case "follow":return "跟随";case "":return "未读取到";
   default:return value.Replace("AIObjective","");
  }
 }
 string Danger13(string[] x){
  if(x[14]=="1")return "昏迷，立即检查供氧和伤势";
  if(Num(x[10])<30)return "缺氧，检查气瓶和舱室";
  if(Num(x[13])>0&&Num(x[12])*3<Num(x[13]))return "生命垂危，安排救援";
  if(Num(x[11])>=25)return "严重失血，优先止血";
  if(x[15]=="1")return "身处火场，检查撤离路线";
  return "";
 }
 string Why13(string[] x){
  var hints=new List<string>();var warn=Danger13(x);if(warn!="")hints.Add(warn);
  if(x[4]=="玩家")hints.Add("你正在控制该角色。");
  else if(x[5]!="1")hints.Add("不在主艇舱内，不会自动派工。");
  else if(x[16]!="1")hints.Add("角色未激活。");
  else if(x[6]!=""&&x[8]!="1")hints.Add("已有独立指令，助手会保留岗位。");
  else if(x[6]=="")hints.Add("没有指定岗位，可能在自主行动。");
  var gear=x[9].Split(',');
  if(x[6].Contains("fixleak")){
   if(!gear.Contains("weldingtool"))hints.Add("没扫描到随身焊接工具，检查工具柜是否可达。");
   if(!gear.Any(k=>k.Contains("fueltank")))hints.Add("检查焊接燃料和罐体余量。");
  }
  if(x[6].Contains("repair")&&(!gear.Contains("wrench")||!gear.Contains("screwdriver")))hints.Add("维修需要相应工具，请核对扳手与螺丝刀。");
  if(x[6].Contains("extinguish")&&!gear.Contains("extinguisher"))hints.Add("未见随身灭火器，检查附近存放点。");
  if(x[7].Contains("DivingGear"))hints.Add("检查空闲潜水服、耐压和可用气瓶。");
  if(x[7].Contains("Safety"))hints.Add("AI 正在避险，先处理舱室危险。");
  Tuple<string,DateTime> timer;
  if(x[6]!=""&&x[6]!="wait"&&stalled13.TryGetValue(x[1],out timer)&&(DateTime.UtcNow-timer.Item2).TotalSeconds>=45)hints.Add("同一舱室和动作已持续 45 秒以上。可能仍在作业，请核对进展、舱门和工具。");
  if(hints.Count==0)hints.Add("暂未发现明确阻碍。接单不等于已完成。");
  return string.Join("\r\n",hints);
 }
 string TaskStep13(string[] q){
  if(q[3]!="进行中")return q[2]+" · "+q[3];
  string type=(q[2]+" "+q[4]).ToLowerInvariant();
  string kind=type.Contains("wreck")||type.Contains("salvage")?"沉船":type.Contains("mining")?"矿":type.Contains("beacon")?"信标":type.Contains("ruin")?"遗迹":type.Contains("monster")||type.Contains("nest")?"猎杀":type.Contains("cargo")||type.Contains("escort")?"运输":q[2];
  string label=q[6]==""?q[2]:q[6];
  if(q[7]!=""&&Num(q[7])>120)return label+"  "+q[7]+" m  ·  核对声呐方向，接近前减速";
  if((kind.Contains("沉船")||kind.Contains("矿")||kind.Contains("遗迹")||kind.Contains("信标"))&&Rows("S",9).Any(s=>s[8]=="0"))return label+"  ·  已离艇，留意气瓶和气闸方向";
  if(kind.Contains("猎")&&Rows("L",5).Any(l=>Num(l[4])==0))return "先检查空装弹器，安排炮手并留出撤退路线";
  return label+"  ·  "+Mission12(kind).Split('。')[0];
 }
 void Tasks13(){
  foreach(var q in Rows("Q",9).OrderBy(x=>x[3]!="进行中")){
   var c=Add12("任务   "+q[2],q[3]+"    阶段编号 "+q[5]+(q[7]!=""?"    最近声呐目标  "+q[6]+"  距你 "+q[7]+" m":"    未见声呐标记")+"\r\n\r\n下一步建议\r\n"+TaskStep13(q)+"\r\n\r\n"+q[8]+"\r\n\r\n阶段编号来自游戏，不代表完成百分比。建议结合距离和任务类别推断，请核对日志。",q[2],"mission"+q[1]+q[2]);c.tag=q[4];
  }
  foreach(var x in Rows("N",17).OrderByDescending(x=>Danger13(x)!="").ThenByDescending(x=>x[4]=="NPC")){
   string job=x[6]==""?"无指定指令":string.Join("、",x[6].Split(',').Select(Job13));
   Add12((Danger13(x)!=""?"!  ":"")+x[2]+"  ·  "+job,x[4]+"   "+x[3]+"   氧气 "+x[10]+"   生命 "+x[12]+"/"+x[13]+"   失血 "+x[11]+"\r\n\r\n接到的指令     "+job+(x[8]=="1"?"   /   助手分配":"")+"\r\n当前 AI 动作   "+Job13(x[7])+"\r\n\r\n排查建议\r\n"+Why13(x)+"\r\n\r\n关键随身装备\r\n"+(x[9]==""?"未扫描到":string.Join("、",x[9].Split(',').Select(Item80)))+"\r\n只统计部分有耐久的工具。找工具、移动与安全行为都有可能打断指令。","船员","npc"+x[1]);
  }
 }
 void ToggleAuto13(){
  if(auto13){StopAuto13();CrewFeedback12("自动分工已暂停，已派任务保留。");return;}
  if(!Ready80()||v.ReadInt32(156)<=0)return;
  actor13=v.ReadInt32(156);auto13=true;signature13="";again13=evaluate13=DateTime.MinValue;scan13=-1;Tick13(true);
 }
 void Tick13(bool ready){
  bool valid=ready&&Ready80();int who=valid?v.ReadInt32(156):0;
  if(!valid||who<=0||who!=actor13){
   if(auto13){StopAuto13();CrewFeedback12("角色或战役状态变化，自动分工已暂停。");}
   actor13=who;hazard13=next13=warn13="";stalled13.Clear();scan13=-1;signature13="";
  }
  if(valid&&scan13!=sweepId){
   scan13=sweepId;var team=Rows("N",17).ToList();var risks=new List<string>();
   foreach(var id in stalled13.Keys.Where(id=>!team.Any(z=>z[1]==id)).ToList())stalled13.Remove(id);foreach(var x in team.OrderBy(z=>z[14]=="1"?0:Num(z[10])<30?1:Num(z[12])*3<Num(z[13])?2:Num(z[11])>=25?3:4)){
    string status=x[3]+"/"+x[6]+"/"+x[7];Tuple<string,DateTime> old;
    if(!stalled13.TryGetValue(x[1],out old)||old.Item1!=status)stalled13[x[1]]=Tuple.Create(status,DateTime.UtcNow);
    string danger=Danger13(x);if(danger!="")risks.Add(x[2]+" · "+danger);
   }
   hazard13=risks.Count==0?"":risks[0]+(risks.Count>1?"  另 "+(risks.Count-1)+" 人":"");
   if(hazard13!=""&&warn13!=hazard13&&alerts.Checked)Notice90(hazard13);warn13=hazard13;
   var mission=Rows("Q",9).FirstOrDefault(q=>q[3]=="进行中");next13=mission==null?"":TaskStep13(mission);
  }
  if(auto13&&valid&&who>0&&(DateTime.UtcNow>=evaluate13||scan13!=checked13)&&!awaiting12&&DateTime.UtcNow>=again13&&v.ReadInt32(196)==0&&v.ReadInt32(52)==0&&v.ReadInt32(8)==0){
   evaluate13=DateTime.UtcNow.AddSeconds(1);checked13=scan13;var members=Rows("N",17).Where(x=>x[4]=="NPC"&&x[5]=="1"&&x[16]=="1"&&x[14]!="1"&&Num(x[10])>=30&&Num(x[11])<25&&Num(x[12])>=Num(x[13])*.33&&(x[6]==""||x[8]=="1")).ToList();
   string signs=(Rows("F",5).Any(x=>x[1]=="fire")?"F":"")+(Rows("F",5).Any(x=>x[1]=="breach")?"B":"")+(Rows("Z",2).Any(x=>x[1]=="intruder")||Rows("B",9).Any(x=>x[6]=="1"&&x[7]=="1")?"I":"")+(Rows("C",11).Any(x=>x[3]=="1"||Num(x[5])>10||Num(x[9])<Num(x[10])*.65)?"M":"");
   string signature=signs+"|"+string.Join(",",members.Select(x=>x[1]).OrderBy(x=>x));
   if(members.Count>0&&(signature!=signature13||members.Any(x=>x[6]=="")&&DateTime.UtcNow>=retry13)){
    Issue13(7);if(awaiting12){signature13=signature;again13=DateTime.UtcNow.AddSeconds(7);retry13=DateTime.UtcNow.AddSeconds(35);}
   }else if(members.Count==0){signature13="";if(!awaiting12)feedbackCrew12="当前没有可调度的空闲船员。请检查岗位、伤情和所在舱室。";}
  }
  if(DateTime.UtcNow>=paint13){paint13=DateTime.UtcNow.AddMilliseconds(400);Refresh13();}
 }
 DateTime retry13,evaluate13;int checked13=-1;
 string SupplyPath13(string[] start,Dictionary<string,string[][]> devices){
  if(!devices[start[1]].Any(x=>x[7]=="1"))return "";
  var pending=new Queue<string>();var path=new Dictionary<string,string>();var seen=new HashSet<string>();
  pending.Enqueue(start[1]);seen.Add(start[1]);path[start[1]]=start[3]+" #"+start[1];
  var notes=new List<string>();string source="";
  while(pending.Count>0&&seen.Count<=256){
   string id=pending.Dequeue();var ports=devices[id];var device=ports[0];
   if(id!=start[1]&&device[5]!="—"&&Num(device[5])<50&&notes.Count<3)notes.Add("低耐久  "+device[3]+" #"+id+"  "+device[5]+"%");
   if(id!=start[1]&&(device[2].Contains("reactor")||device[2].Contains("battery")||device[2].Contains("supercapacitor"))){if(source=="")source=path[id];continue;}
   foreach(var port in ports.Where(w=>w[7]=="1"&&w[6]!="power_out"&&w[8]!="1"||w[7]=="1"&&w[6]=="power")){
    foreach(string link in port[9].Split(',')){
     var pair=link.Split(':');if(pair.Length<2||!devices.ContainsKey(pair[0]))continue;
     var peer=devices[pair[0]].FirstOrDefault(t=>t[6]==pair[1]&&t[7]=="1");if(peer==null||!seen.Add(peer[1]))continue;
     if(peer[6]=="power_in"&&peer[8]!="1")continue;
     path[peer[1]]=path[id]+"  ←  "+peer[3]+" #"+peer[1];pending.Enqueue(peer[1]);
    }
   }
  }
  return (source!=""?"可能供电路径\r\n"+source+"\r\n":start[2].Contains("reactor")?"电源端，检查燃料与自动控制。\r\n":"未追到已知电源，可能有自定义端口或数据不完整。\r\n")+(notes.Count>0?string.Join("\r\n",notes)+"\r\n":"")+"按连接推断，不能证明实际电流或继电器通断。\r\n\r\n";
 }
}

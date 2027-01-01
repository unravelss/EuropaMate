using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Xml.Linq;
using System.IO.Compression;
partial class Dive{
 class Card12{
  public string title,body,key,tag,art="",extra="",term="",id="";
  public string[] row;public override string ToString(){return title;}
 }
 int mode12=3,tab12=-1,last12=-1;
 string root12=Path.Combine(Install.Data,"pilot13");
 HashSet<string> seen12=new HashSet<string>(),done12=new HashSet<string>();
 Form pilot12;ListBox list12;TextBox text12,find12;Label state12;Panel picture12;Button left12,right12,modeBtn12;
 string[] titles12={"新手陪玩","怪物图鉴","电路追踪","接线入门","艇内定位","任务船员","整备采购","原版物资","战役成长"};
 string[] modes12={"关闭讲解","仅险情","普通","新手详解"};
 List<Card12> cards12=new List<Card12>();List<Button> nav12=new List<Button>();Card12 current12;
 Dictionary<string,string> names12=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
 List<Card12> book12;List<string[]> factory12;bool factoryMode12,busy12;string boat12="Dugong";string boatTitle12="儒艮级";bool wasFactory12;
 DateTime due12;Image img12;
 void Load12(){
  try{string journal=Path.Combine(root12,"journal.txt");if(!File.Exists(journal)&&Path.GetFileName(root12)=="pilot13")journal=Path.Combine(Path.GetDirectoryName(root12),"pilot12","journal.txt");foreach(var s in File.ReadAllLines(journal)){
    if(s.StartsWith("s "))seen12.Add(s.Substring(2));if(s.StartsWith("d "))done12.Add(s.Substring(2));if(s.StartsWith("m ")&&Num(s.Substring(2))>=0&&Num(s.Substring(2))<=3)mode12=Num(s.Substring(2));
  }}catch{}
 }
 void Save12(){try{Directory.CreateDirectory(root12);File.WriteAllLines(Path.Combine(root12,"journal.txt"),new[]{"m "+mode12}.Concat(seen12.Select(x=>"s "+x)).Concat(done12.Select(x=>"d "+x)));}catch{Receipt103("未能保存陪玩设置");}}
 void Close12(){if(pilot12!=null)pilot12.Dispose();if(img12!=null)img12.Dispose();}
 string Step12(){if(Ready80()&&hazard13!="")return "先检查供氧与伤势，船员管理可查具体原因";
  var mission=Rows("M",4).FirstOrDefault(m=>m[3]=="进行中");
  if(faults.Any(x=>x.rank<=2))return "先处理险情，再继续任务。舰桥工作台可查故障位置";
  if(Rows("B",9).Any(b=>b[6]=="1"&&Num(b[5])<60))return "先对付贴艇目标，确认无威胁再出艇";
  if(Ready80()&&next13!="")return next13;if(mission!=null)return "任务  "+mission[1]+"  ·  "+Mission12(mission[1]).Split('。')[0];
  return Rows("S",9).Any(s=>s[1]=="1")?"对接中  ·  清点燃料、维修工具和氧气，再离港":"按 Ctrl+Alt+J 查指向目标，先看清航路再加速";
 }
 string Prompt12(){
  if(frame.Length>0&&frame[0].Length>4&&Num(frame[0][4])<35)return "缺氧！检查气瓶与面罩，先撤到干燥有氧舱";
  var f=faults.Where(x=>x.rank<=2).OrderBy(x=>x.rank).FirstOrDefault();if(f!=null)return f.title+"  ·  "+f.detail.Split('。')[0];
  var b=Rows("B",9).Where(x=>x[6]=="1").OrderByDescending(x=>x[7]=="1").ThenBy(x=>Num(x[5])).FirstOrDefault();
  if(b!=null&&(b[7]=="1"||Num(b[5])<=60))return (b[7]=="1"?"入艇 ":"警戒 ")+b[2]+" "+b[5]+"m  "+Monster(b[1],b[2])[1].Split('。')[0];
  if(hazard13!="")return hazard13;if(Rows("C",11).Any(x=>x[3]=="1"||Num(x[4])<30))return "船员昏迷或缺氧，先检查所在舱室和供氧";if(mode12==1)return "暂无紧急提示";
  if(Rows("S",9).Any(s=>s[8]=="0"))return "离艇中  ·  检查气瓶余量与返艇方向，别追进盲区";
  if(!Rows("P",3).Any(p=>Num(p[2])>0))return "未发现可用原版堆芯燃料，核对反应堆与供电";
  if(Rows("L",5).Any(l=>Num(l[4])==0))return "发现空装弹器，先核对炮型和匹配弹药";
  return mode12==3?"先核对声呐航点，低速接近目标，留出制动距离":Step12();
 }
 string Describe12(string id,string fallback){
  int focus=Ready80()&&v.Capacity>=5310064&&v.ReadInt32(188)==hoverSeq?v.ReadInt32(5310060):0;var w=Rows("W",10).Where(x=>x[2]==id&&focus>0&&x[1]==focus.ToString()).Take(32).ToList();
  var use=Explain11(id,fallback);if(string.IsNullOrWhiteSpace(use))use="按 Ctrl+Alt+J 查看百科";
  string info="";
  if(w.Count>0&&w.Select(x=>x[1]).Distinct().Count()==1)info="#"+focus+"  "+Voltage12(w[0])+string.Join("、",w.Select(x=>Port12(x[6])).Distinct().Take(3));
  else if(basic!=null){var b=basic.FirstOrDefault(x=>x.id==id);if(b!=null)info=Category12(id)+"   "+b.desc;}
  return use.Split('。')[0]+"。\n"+info;
 }
  Panel command12;TextBox reply12;bool awaiting12;DateTime issued12,tryKey12;
 bool[] dispatchKeys12=new bool[3];
 string feedbackCrew12="只调度主艇内空闲 NPC，保留手动岗位。按一次分工一次，待命可能中断助手刚派出的抢修。";
 void BindDispatch12(bool active){
  if(active&&DateTime.UtcNow<tryKey12)return;
  tryKey12=active?DateTime.UtcNow.AddSeconds(3):DateTime.MinValue;
  for(int i=0;i<3;i++){
   if(!active){if(dispatchKeys12[i])UnregisterHotKey(Handle,71+i);dispatchKeys12[i]=false;}
   else if(!dispatchKeys12[i])dispatchKeys12[i]=RegisterHotKey(Handle,71+i,0x4003,(uint)"DWX"[i]);
  }
 }
 void CrewFeedback12(string text){
  feedbackCrew12=text;if(reply12!=null&&!reply12.IsDisposed)reply12.Text=text;
  Notice90(text.Split('\r','\n')[0]);
 }
 int manual13,owner13;DateTime until13;bool pendingAuto13;
 void StopAuto13(){
  auto13=false;manual13=0;
  if(awaiting12&&pendingAuto13&&v!=null&&v.Capacity>=5315000)v.Write(5310092,1);
 }
 void Dispatch12(int code){
  StopAuto13();
  if(awaiting12&&pendingAuto13&&Ready80()&&v.ReadInt32(156)==owner13){
   manual13=code;until13=DateTime.UtcNow.AddSeconds(3);CrewFeedback12("正在停止自动分工，随后执行手动指令");PollCrew12(true);return;
  }
  Issue13(code);
 } void Issue13(int code){
  if(!Ready80()||v.Capacity<5315000||v.ReadInt32(156)<=0||v.ReadInt32(52)!=0||v.ReadInt32(8)==16){CrewFeedback12("请等待单人战役和当前角色同步");return;}
  if(awaiting12||v.ReadInt32(5310072)!=0){CrewFeedback12("上次指令尚未回执，请稍候");return;}
  v.Write(5310084,0);v.Write(5310076,v.ReadInt32(156));v.Write(5310080,Environment.TickCount);
  pendingAuto13=code==7;manual13=0;owner13=v.ReadInt32(5310076);if(pendingAuto13)v.Write(5310092,0);issued12=DateTime.UtcNow;awaiting12=true;v.Write(5310072,code);CrewFeedback12("指令已提交，等待船员回执");
 }
 void PollCrew12(bool ready){
  if(!awaiting12)return;
  if(!ready||v==null){StopAuto13();awaiting12=false;CrewFeedback12("战役或角色已变化，请检查船员当前任务");return;}
  if(v.ReadInt32(5310072)!=0){
   if((DateTime.UtcNow-issued12).TotalSeconds<5)return;
   if(pendingAuto13){StopAuto13();signature13="";}v.Write(5310072,0);awaiting12=false;CrewFeedback12("指令超时，请核对游戏内岗位");return;
  }
  awaiting12=false;
  if(manual13!=0){
   int next=manual13;manual13=0;
   if(DateTime.UtcNow<=until13&&owner13==v.ReadInt32(156))Issue13(next);
   else CrewFeedback12("角色变化或等待超时，手动指令已取消");
   return;
  }
  if(pendingAuto13&&!auto13)return;
  var s=ReadBlock(5310100,v.ReadInt32(5310084),3800);
  if(pendingAuto13&&s.StartsWith("已取消"))signature13="";CrewFeedback12(s==""?"未收到有效回执":s+"\r\n回执仅代表岗位变化，完成情况请看实际险情。");
 }
 void Pulse12(bool ready){
  PollCrew12(ready);
  if(DateTime.UtcNow<due12)return;due12=DateTime.UtcNow.AddMilliseconds(700);
  bool ok=ready&&Ready80();int token=ok?sweepId:-1;
  if(token==last12)return;last12=token;if(!ok){feedbackCrew12="等待单人战役同步。分工只处理空闲船员和助手岗位。";if(reply12!=null&&!reply12.IsDisposed)reply12.Text=feedbackCrew12;}else if(feedbackCrew12.StartsWith("等待单人战役同步")){feedbackCrew12="已连接。按一次分工一次，待命将替换助手刚派出的任务。";if(reply12!=null&&!reply12.IsDisposed)reply12.Text=feedbackCrew12;}
  if(ok){bool change=false;foreach(var x in Rows("B",9))if(x[1]!="")change|=seen12.Add(x[1].ToLowerInvariant());if(change)Save12();}
  if(pilot12!=null&&pilot12.Visible&&tab12!=3&&tab12!=8){if(tab12==7){if(ok){v.Write(192,1);UpdateDepot();}Show12();state12.Text=(ok?"单人战役":"离线教学")+"   /   原版便携物品 "+cards12.Count+"   ·   左上可筛选";}else Page12(tab12);}
 }
 void Open12(){
  if(pilot12==null||pilot12.IsDisposed)Build12();
  Page12(Math.Max(0,tab12));pilot12.Show();pilot12.WindowState=FormWindowState.Normal;pilot12.Activate();
 }
 void Build12(){
  if(depot==null||depot.IsDisposed)BuildDepot();
  if(book12==null)Atlas12();
  var p=pilot12=new Form{Text="潜航助手 13.0    /    木卫二领航员",Icon=Icon,Font=new Font("Microsoft YaHei UI",10),BackColor=Ink,ClientSize=new Size(968,650),StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedSingle,MaximizeBox=false,AutoScaleMode=AutoScaleMode.None};
  p.FormClosing+=(o,e)=>{if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;p.Hide();}};
  Txt(p,"木卫二领航员",20,9,233,44,Color.White,17,true);
  state12=Txt(p,"",258,10,489,40,Gray,9);state12.AutoEllipsis=true;
  modeBtn12=Action11(p,"陪玩  /  "+modes12[mode12],758,13,190,()=>{mode12=(mode12+1)%4;modeBtn12.Text="陪玩  /  "+modes12[mode12];if(mode12>0)visible90=true;Save12();Page12(tab12);},true);
  nav12.Clear();for(int j=0;j<titles12.Length;j++){int k=j;nav12.Add(Action11(p,titles12[j],20+j*104,63,97,()=>Page12(k)));}
  find12=Add80(p,new TextBox(),20,118,273,30);find12.TextChanged+=delegate{if(!busy12)Filter12(null);};
  list12=Add80(p,new ListBox{IntegralHeight=false},20,156,273,472);StyleList(list12);
  list12.SelectedIndexChanged+=delegate{if(!busy12)Show12();};
  picture12=Add80(p,new Panel(),311,116,637,177);picture12.Paint+=(o,e)=>Draw12(e.Graphics);
  command12=Add80(p,new Panel(),311,116,637,177);
  Action11(command12,"按险情分工   Ctrl+Alt+D",8,8,205,()=>Dispatch12(1),true);
  Action11(command12,"原地待命   Ctrl+Alt+W",217,8,200,()=>Dispatch12(2));
  Action11(command12,"撤回助手指令   Ctrl+Alt+X",421,8,208,()=>Dispatch12(3));
  reply12=Box80(command12,12,54,610,110);reply12.Text=feedbackCrew12;
  text12=Box80(p,311,304,637,268);text12.Font=new Font("Microsoft YaHei UI",11);
  left12=Action11(p,"",311,592,204,Primary12,true);right12=Action11(p,"",526,592,204,Secondary12);
  Action11(p,"舰桥工作台",741,592,207,Open11);
  WindowFit102.FitPanel102(p);Page12(0);
 }
 Card12 Add12(string title,string body,string term,string key=null){
  var c=new Card12{title=title,body=body,term=term,key=key??title,tag=""};cards12.Add(c);return c;
 }
 void Page12(int n){
  command12.Visible=n==5;picture12.Visible=n!=5;bool change=tab12!=n;var old=change||current12==null?null:current12.key;tab12=n;busy12=true;
  if(change){find12.Clear();current12=null;}for(int i=0;i<nav12.Count;i++){nav12[i].BackColor=i==n?Mint:Pane;nav12[i].ForeColor=i==n?Ink:Gray;}
  cards12.Clear();bool ok=Ready80();string label=ok?"单人战役":"离线教学";
  string l="查询百科",r="刷新本页";
  try{
   if(n==0){
    Add12("先做什么", (ok?Prompt12()+"\r\n"+Step12():"从儒艮级开始，先弄清反应堆、导航终端和气闸的位置。进入单人战役后，这里会自动列出当前险情。")+"\r\n\r\n右上按钮轮换详解、关闭、仅险情、普通。详解会把下一步写到游戏状态栏，鼠标指向物品时显示用途。Ctrl+Alt+T 隐藏整个标记层，Ctrl+Alt+J 查目标百科。旧 H 卡片开启时优先显示旧卡。\r\n\r\n陪玩提供提示，自动分工需要另外开启。左栏上方可搜索当前页。","儒艮级入门");
    if(ok)foreach(var f in faults)Add12(f.title,f.detail,f.term);
    foreach(var a in Guide11.Lessons)Add12(a[0],string.Join("   →   ",a.Skip(1).Take(4))+"\r\n\r\n"+a[5]+"\r\n\r\n"+a[6],a[7]);
    r="出航体检";
   }else if(n==1){
    var near=ok?Rows("B",9).ToList():new List<string[]>();
    foreach(var c in book12.OrderByDescending(b=>near.Any(x=>x[1].Equals(b.id,StringComparison.OrdinalIgnoreCase))).ThenByDescending(b=>seen12.Contains(b.id)))cards12.Add(c);
    label+="   /   原版 "+book12.Count+" 种    已遇 "+book12.Count(x=>seen12.Contains(x.id));r="只看已遇";
   }else if(n==2){bool useFactory=!ok||factoryMode12;if(wasFactory12!=useFactory){old=null;find12.Clear();}wasFactory12=useFactory;BuildWires12(ok,ref label);l="沿线路跳转";r="切换潜艇 / 本局";}
   else if(n==3)Lessons12();
   else if(n==4){Map12(ok);r="故障诊断";}
   else if(n==5){Team12(ok);label+=ok?"   /   只调度空闲船员和本助手已接管的岗位":"   /   连接单人战役后可下达指令";}
   else if(n==6){Stock12(ok);l="整备到清单";r="打开补给清单";}
   else if(n==7){foreach(var b in basic.OrderBy(x=>x.name)){var c=Add12(b.name,b.desc,b.name,b.id);c.id=b.id;c.tag=b.id+" "+Category12(b.id);}label+="  /  原版便携物品 "+cards12.Count;r="追踪此物";}
   else if(n==8){Road12();r="完成 / 撤销";}
  }catch(Exception ex){Add12("资料未能读取",ex.Message,"航行提示");}
  left12.Text=l;right12.Text=r;state12.Text=label+"    ·    左上可筛选";busy12=false;Filter12(old);
 }
 void Filter12(string key){
  busy12=true;int top=list12.TopIndex;list12.BeginUpdate();list12.Items.Clear();string q=find12.Text.Trim();
  foreach(var c in cards12)if((c.title+" "+c.tag+" "+c.term+" "+(tab12==1&&seen12.Contains(c.id)?"已遇":"")).IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0)list12.Items.Add(c);
  int idx=key==null?-1:list12.Items.Cast<Card12>().ToList().FindIndex(c=>c.key==key);
  if(list12.Items.Count>0)list12.SelectedIndex=Math.Max(0,idx);
  if(idx>=0&&top>=0&&top<list12.Items.Count)list12.TopIndex=top;
  list12.EndUpdate();busy12=false;Show12();
 }
 void Show12(){
  var c=list12.SelectedItem as Card12;bool changed=current12==null||c==null||current12.key!=c.key;current12=c;
  string s=c==null?"没有匹配项，清空左上搜索框再试。":c.body;
  if(changed&&img12!=null){img12.Dispose();img12=null;}
  if(c!=null&&tab12==1){if(changed)LoadPortrait12(c);s=Beast12(c);}
  if(c!=null&&tab12==7)s=Recipe12(c);if(c!=null&&tab12==5)s+="\r\n\r\n按险情分工依次考虑灭火、防御入侵、救治、堵漏，剩余船员巡检。待命会替换本助手的任务。仅撤回本次连接中仍由助手独立管理的指令。无法接收指令时检查耳机和通信距离。";
  if(changed){text12.Text=s;text12.Select(0,0);}else ReportText11(text12,s);
  left12.Enabled=c!=null;left12.Text=tab12==6&&c!=null&&c.extra==""?"查询百科":tab12==6?"整备到清单":left12.Text;if(tab12==7)right12.Enabled=c!=null;else right12.Enabled=true;if(tab12==1)right12.Text=find12.Text=="已遇"?"查看全部":"只看已遇";picture12.Invalidate();
 }
 void Primary12(){
  var c=current12;if(c==null)return;
  if(tab12==2){Jump12(c);return;}
  if(tab12==6){Prepare12(c);return;}
  Lookup80(string.IsNullOrEmpty(c.term)?c.title:c.term);
 }
 void Secondary12(){
  if(tab12==0){Page12(6);return;}
  if(tab12==1){find12.Text=find12.Text=="已遇"?"":"已遇";return;}
  if(tab12==2){Boats12();return;}
  if(tab12==4||tab12==6){Open11();nav11.SelectedIndex=tab12==4?0:1;return;}
  if(tab12==7&&current12!=null){
   if(Ready80()){v.Write(192,1);UpdateDepot();}if(!Ready80()||!live||version!=v.ReadInt32(132)||v.ReadInt32(128)<=0||v.ReadInt32(156)<=0||!items.Any(x=>x.id==current12.id&&Matches11(x,"原版"))){state12.Text="等待本局原版清单，请先打开舰桥物资页";return;}
   visible90=true;Track90(current12.id,current12.title);state12.Text="已追踪  "+current12.title;return;
  }
  if(tab12==8&&current12!=null){if(!done12.Add(current12.key))done12.Remove(current12.key);Save12();}
  Page12(tab12);
 }
}


using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
partial class Dive {
 int mode103=1,limit103=12,range103=0,scale103=100,opacity103=94;
 string file103=Path.Combine(Install.Data,"labels130.txt");
 Font font103;
 Rectangle[] drawn103=new Rectangle[0];
 void Load103(){
  try{var a=File.ReadAllText(Inherit11(file103,"labels120.txt")).Split(',').Select(int.Parse).ToArray();
   if(a.Length!=5||a[0]<0||a[0]>2||a[1]<4||a[1]>24||a[2]<0||a[2]>1000||a[3]<80||a[3]>135||a[4]<35||a[4]>100)return;
   mode103=a[0];limit103=a[1];range103=a[2];scale103=a[3];opacity103=a[4];
  }catch{}
 }
 void Save103(){
  first901=next901=0;painted10=-1;
  if(font103!=null){font103.Dispose();font103=null;}
  try{Directory.CreateDirectory(Path.GetDirectoryName(file103));File.WriteAllText(file103,string.Join(",",mode103,limit103,range103,scale103,opacity103));}catch{Notice90("标签设置保存失败");}
 }
 void Panel103(Control p){
  Txt(p,"透视标签",22,10,250,43,Mint,15,true);
  Button mode=null;
  Action sync=()=>{mode.Text="当前："+new[]{"极简","标准","详细"}[mode103]+"    ·    点击切换";};
  mode=B80(p,"",24,56,245,()=>{mode103=(mode103+1)%3;Save103();sync();});sync();
  p.VisibleChanged+=delegate{if(p.Visible)sync();};
  Txt(p,"极简和标准会合并邻近的同名物资。指向标签或目标点，在底部看详情。",289,52,541,45,Gray,10);
  Action<int,string,int,int,int,Action<int>> number=(y,title,min,max,val,apply)=>{
   Txt(p,title,25,y,265,34,Gray);
   var input=Add80(p,new NumericUpDown{Minimum=min,Maximum=max,Value=val},305,y+4,120,28);
   input.ValueChanged+=delegate{apply((int)input.Value);Save103();};
  };
  number(120,"每页最多显示（4 至 24）",4,24,limit103,x=>limit103=x);
  number(174,"显示距离（米，0 为不限）",0,1000,range103,x=>range103=x);
  number(228,"标签字号（80% 至 135%）",80,135,scale103,x=>scale103=x);
  number(282,"标记层不透明度（35% 至 100%）",35,100,opacity103,x=>opacity103=x);
  Txt(p,"距离限制作用于所有目标。追踪优先显示，超过每页上限时可翻页。\n\n透明度同时影响快捷菜单，状态栏和地图在「画面与性能」单独设置。",466,115,346,192,Gray,10);
  var notice=Box80(p,22,338,806,104);
  Action refresh=()=>{string s="游戏内菜单   Ctrl+Alt+"+menuKey103+"     搜索   Ctrl+Alt+"+findKey103+"     翻页   Ctrl+Alt+"+pageKey103+"\r\n"+(shortcuts.Checked?lastConflict103:"热键未启用")+"\r\n"+lastResult103;if(notice.Text!=s)notice.Text=s;};
  refreshReceipt103=refresh;notice.Disposed+=delegate{if(refreshReceipt103==refresh)refreshReceipt103=null;};refresh();p.VisibleChanged+=delegate{if(p.Visible)refresh();};
 }
 string menuKey103="空格",findKey103="F",pageKey103="P";string lastConflict103="游戏在前台时检测快捷键，以上为默认按键。",lastResult103="等待本次操作反馈";
 List<string[]> Group103(IEnumerable<string[]> source,int w,int h,int rw,int rh){
  var output=new List<string[]>();var groups=new List<string[]>();var counts=new Dictionary<string[],int>();
  foreach(var r in source){
   if(range103>0&&Num(r[3])>range103)continue;
   if(mode103==2||(r[0]!="16"&&r[0]!="64")){output.Add(r);continue;}
   var name=r[5];int qty=1,i=name.LastIndexOf(" ×",StringComparison.Ordinal);
   if(i>0&&Num(name.Substring(i+2))>0){qty=Num(name.Substring(i+2));name=name.Substring(0,i);}
   var prev=groups.FirstOrDefault(a=>a[0]==r[0]&&a[5]==name&&Math.Abs((double)Num(a[1])-Num(r[1]))*w/rw<54&&Math.Abs((double)Num(a[2])-Num(r[2]))*h/rh<36&&Math.Abs((long)Num(a[3])-Num(r[3]))<=4);
   if(prev!=null){counts[prev]+=qty;continue;}
   var row=(string[])r.Clone();row[5]=name;groups.Add(row);counts[row]=qty;output.Add(row);
  }
  foreach(var a in groups)if(counts[a]>1)a[5]+=" ×"+counts[a];
  return output;
 }
 string Tag103(int t,string[] r,string arrow,bool hover,int hp){
  string name=r[5];int i=name.LastIndexOf(" ×",StringComparison.Ordinal);
  string qty=i>0?name.Substring(i):"";
  if(!hover&&mode103<2&&t!=16&&t!=4&&(mode103==0||Num(r[3])>=40))
   return arrow+(t==1?"▲":t==2?"友":t==8?"◆":t==64?"矿":"●")+qty;
  if(t==64)name=Ore10(i>0?name.Substring(0,i):name)+qty;
  if(t==16&&i>0)name=qty.Trim()+"  "+name.Substring(0,i);
  return arrow+name+"   "+r[3]+"m"+(hp>=0?"  "+hp+"%":"");
 }
 int Hover103(List<Rectangle> labels,List<Point> points,Point mouse){
  int index=labels.FindIndex(r=>r.Contains(mouse));if(index>=0)return index;
  double best=24*24;
  for(int j=0;j<points.Count;j++){double x=(double)points[j].X-mouse.X,y=(double)points[j].Y-mouse.Y,d=x*x+y*y;if(d<best){best=d;index=j;}}
  return index;
 }
 Action refreshReceipt103;
 void Receipt103(string result){
  lastResult103=result;Notice90(result);
  if(response80!=null&&!response80.IsDisposed)response80.Text=result;
  if(refreshReceipt103!=null)refreshReceipt103();
 }
 string Result103(int k){
  if(k<0)return (k>=-40?names[-k-1]:k==-44?"组合救援":"操作")+"请求过期或已取消，未执行";
  if(v.Capacity>=5310048&&v.ReadInt32(5310040)!=0&&v.ReadInt32(5310040)!=v.ReadInt32(156))return "已切换角色，忽略上一角色的回执";
  int receivedFlags=v.Capacity>=5310048&&v.ReadInt32(5310040)!=0?v.ReadInt32(5310044):v.ReadInt32(12);
  var parts=new List<string>();
  if(v.Capacity>=5310040){
   int mask=k==44?v.ReadInt32(5310020):0;
   if(k==4||(mask&1)!=0)parts.Add("修复船体 "+v.ReadInt32(5310008)+" 段");
   if(k==41||(mask&2)!=0||k==5&&(receivedFlags&16)!=0)parts.Add("修复设备 "+v.ReadInt32(5310004)+" 台");
   if((mask&4)!=0||k==22&&(receivedFlags&(1<<21))!=0)parts.Add("灭火 "+v.ReadInt32(5310016)+" 处");
   if(k==3||k==14||(mask&8)!=0)parts.Add("伤病减少 "+v.ReadInt32(5310012)+" 人");
   if(k==8||(mask&16)!=0)parts.Add("排空 "+v.ReadInt32(5310000)+" 舱");
   if(k==1)parts.Add("角色保护标记 "+(v.ReadInt32(5310024)==1?"开":"关"));
   if(k==2)parts.Add("主艇保护标记 "+(v.ReadInt32(5310028)==1?"开":"关"));
   if(k==13||k==15)parts.Add("保护标记 "+v.ReadInt32(5310032)+" / "+v.ReadInt32(5310036)+" 人");
  }
  if(k==42)parts.Add("补满弹药箱 "+v.ReadInt32(220)+" 件");
  if(parts.Count>0)return string.Join("  ·  ",parts);
  if(k>=33&&k<=40){int n=v.ReadInt32(108);if(n!=1)return n==2?"升级已排队，等待游戏结算":n==-1?"请在艇内离港后重试":n==-2?"当前不可升级":n==-4?"已达上限":n==-5?"请检查推进方向和航速":"本次操作未完成";}
  if((k==31||k==32)&&v.ReadInt32(76)<0)return "没有有效角色或已达到上限";
  return k==43?"已应用方案":k>=1&&k<=names.Length?"游戏已响应  ·  "+names[k-1]:"已收到游戏响应";
 }

 bool returnPending103,wasPaused103,watchPause103;
 int ReturnDecision103(bool held,bool expired,bool owns,bool valid){
  if(held)return expired?2:0;
  return owns&&valid?1:3;
 }
 DateTime releaseUntil103,pauseUntil103,ignoreSearch103,focusDeadline103;
 bool verifying103;
 int FocusCheck103(bool restored,bool owns,bool expired){return restored?1:!owns?3:expired?2:0;}
 string PauseHint103(bool before,bool after){
  return !after?"":before?"搜索前游戏已暂停，保留原状态":"游戏已暂停，请在游戏内选择继续";
 }
 void Return10(){
  if(quick10==null||quick10.IsDisposed||!quick10.Visible||returnPending103)return;
  returnPending103=true;releaseUntil103=DateTime.UtcNow.AddMilliseconds(1200);
 }
 void CheckReturn103(bool ready,bool foreground){
  var now=DateTime.UtcNow;
  if(!ready){returnPending103=watchPause103=verifying103=false;return;}
  if(verifying103){
   if(quick10==null||quick10.IsDisposed||!quick10.Visible||v.ReadInt32(156)!=person10){verifying103=returnPending103=false;return;}
   var active=GetForegroundWindow();
   int result=FocusCheck103(active==back10&&foreground,active==quick10.Handle||active==IntPtr.Zero||active==back10,now>=focusDeadline103);
   if(result==0)return;
   verifying103=returnPending103=false;
   if(result==2){quickState.Text="切回失败，请手动切回游戏或再次点返回";return;}
   quick10.Hide();watchPause103=result==1;pauseUntil103=now.AddSeconds(3);ignoreSearch103=now.AddMilliseconds(350);return;
  }
  if(returnPending103){
   if(quick10==null||quick10.IsDisposed||!quick10.Visible||v.ReadInt32(156)!=person10){returnPending103=false;return;}
   bool held=Held(27)||Held(13)||Held(1)||Held(32)||Held(18)||Held(17);

   returnPending103=false;

   bool owns=GetForegroundWindow()==quick10.Handle;
   uint pid;GetWindowThreadProcessId(back10,out pid);
   bool valid=game!=null&&pid==game.Id;
   int decision=ReturnDecision103(held,now>=releaseUntil103,owns,valid);
   if(decision==0){returnPending103=true;return;}
   if(decision==2){quickState.Text="请松开按键后再返回游戏";return;}
   if(decision==1){SetForegroundWindow(back10);verifying103=returnPending103=true;focusDeadline103=now.AddMilliseconds(450);return;}if(owns&&!valid){
    quickState.Text="切回失败，请手动切回游戏或再次点返回";return;
   }
   quick10.Hide();watchPause103=valid&&GetForegroundWindow()==back10;pauseUntil103=now.AddSeconds(3);ignoreSearch103=now.AddMilliseconds(350);
   return;
  }
  if(!watchPause103)return;if(v.ReadInt32(156)!=person10){watchPause103=false;return;}
  if(now>pauseUntil103){watchPause103=false;return;}
  if(!foreground||now<pauseUntil103.AddMilliseconds(-2450))return;
  string tip=PauseHint103(wasPaused103,v.ReadInt32(196)==1);
  if(tip!=""){Notice90(tip);watchPause103=false;}
 }
 bool pick103;int pickAt103,pickSerial103;Entry[] choices103=new Entry[0];
 void OpenPick103(){
  if(depot==null)BuildDepot();v.Write(192,1);UpdateDepot();
  if(!live||v.ReadInt32(128)<=0){Notice90("正在读取物品，请稍后再试");return;}
  choices103=items.Where(e=>stars.Contains(e.id)||new[]{"oxygentank","weldingfueltank","divingsuit","wrench","screwdriver","weldingtool","batterycell","flashlight","underwaterscooter","plasmacutter"}.Contains(e.id)).OrderByDescending(e=>stars.Contains(e.id)).ThenBy(e=>e.name).ToArray();
  if(choices103.Length==0){Notice90("没有可追踪的收藏或常用品");return;}
  pickAt103=0;pickSerial103=version;pick103=true;armed=-1;
 }
 void PickKey103(int id){
  if(id==52||id==53)pickAt103=(pickAt103+choices103.Length+(id==52?-1:1))%choices103.Length;
  if(id==54){
   pick103=false;menu90=false;var e=choices103[pickAt103];
   if(!Ready80()||v.ReadInt32(128)<=0||v.ReadInt32(132)!=pickSerial103||!items.Contains(e)){Notice90("物品清单已变化，请重新打开");return;}
   Track90(e.id,e.name);
  }
 }
}




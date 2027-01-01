using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
partial class Dive {
 const int G131=5373952;
 Form grow131; Panel edit131;Button member131;int selected131=-1;
 Label rateLabel131,info131,reply131,shield131;Label[] skills131=new Label[5];
 NumericUpDown[] set131=new NumericUpDown[5];NumericUpDown xp131,point131,factor131;
 readonly int[] lastInput131=new int[5];
 int shownRate131=-1,epochUI131,wait131,request131,previous131=-1,watch131;string verb131;
 Button teamShield131;Timer clock131;
 class Member131 {
  public int token,xp,points,mask,level; public bool god; public string name;public float[] skills=new float[5];
  public override string ToString(){return name;}
 }
 List<Member131> crew131=new List<Member131>();
 NumericUpDown Num131(int x,int y,int w,int min,int max,int val){
  var n=new NumericUpDown{Minimum=min,Maximum=max,Value=val,Bounds=new Rectangle(x,y,w,30),Font=new Font("Segoe UI",12),BackColor=Ink,ForeColor=Color.White,TextAlign=HorizontalAlignment.Center};
  edit131.Controls.Add(n);return n;
 }
 void Open131(){
  if(grow131==null||grow131.IsDisposed)Build131();
  Refresh131();if(!grow131.Visible)grow131.Show(this);grow131.Activate();clock131.Start();
 }
 void Build131(){
  var f=grow131=new Form{Text="EuropaMate   /   船员成长",BackColor=Ink,ClientSize=new Size(824,590),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,StartPosition=FormStartPosition.CenterParent,Font=Font,Icon=Icon,AutoScaleMode=AutoScaleMode.None};
  WindowFit102.FitPanel102(f);
  Txt(f,"船员成长",19,10,175,40,Color.White,15,true);
  shield131=Txt(f,"",200,12,603,36,Mint,10,true);shield131.AutoEllipsis=true;
  var p=edit131=new Panel{Bounds=new Rectangle(16,58,792,456),BackColor=Pane};f.Controls.Add(p);
  p.Controls.Add(new Panel{Bounds=new Rectangle(387,16,1,423),BackColor=LineBlue});
  selected131=-1;
  member131=Action11(p,"—",16,12,351,()=>{
   var menu=new ContextMenuStrip{Font=Font,ShowImageMargin=false,MaximumSize=new Size(560,480)};
   foreach(var row in crew131){
    int id=row.token;
    menu.Items.Add(row.name.Replace("&","&&"),null,delegate{Select131(id);});
   }
   menu.Closed+=delegate{if(!f.IsDisposed&&f.IsHandleCreated)f.BeginInvoke((Action)(()=>menu.Dispose()));else menu.Dispose();};
   menu.Show(member131,new Point(0,member131.Height));
  });
  info131=Txt(p,"",16,50,355,34,Mint,9,true);info131.AutoEllipsis=true;
  string[] names={"驾驶","武器","机械","电气","医疗"};
  for(int i=0;i<5;i++){
   int k=i,y=89+i*45;Txt(p,names[i],16,y,103,34,Gray,10);
   skills131[i]=Txt(p,"—",121,y,57,34,Color.White,10,true);set131[i]=Num131(181,y+4,82,0,100,0);
   Action11(p,"应用",275,y,92,()=>Ask131(1,false,k,(int)set131[k].Value));
  }
  Action11(p,"个人五项 100",16,321,169,()=>Ask131(2,false));
  Action11(p,"恢复个人数值",196,321,171,()=>Ask131(6,false));
  Action11(p,"解锁此人职业天赋…",16,367,351,()=>Ask131(7,false));
  Txt(p,"数值首次修改前自动备份，仅本次连接有效。",16,410,358,32,Muted,9);
  Txt(p,"成长奖励",410,10,144,39,Color.White,12,true);
  Txt(p,"选中船员",567,13,102,33,Gray,9,true);Txt(p,"全队",693,13,80,33,Gray,9,true);
  xp131=Num131(410,58,130,1,10000,500);point131=Num131(410,105,130,1,100,1);
  for(int j=0;j<2;j++){
   bool all=j==1;int x=551+j*118;
   Action11(p,"加经验",x,54,108,()=>Ask131(3,all,0,(int)xp131.Value));
   Action11(p,"加天赋点",x,101,108,()=>Ask131(5,all,0,(int)point131.Value));
   Action11(p,"升一级",x,148,108,()=>Ask131(4,all));
  }
  Txt(p,"直接升级",410,149,132,34,Gray);
  rateLabel131=Txt(p,"",410,199,363,35,Mint,10,true);
  factor131=Num131(410,238,130,1,20,1);factor131.DecimalPlaces=1;factor131.Increment=.5m;
  Action11(p,"设置倍率",551,234,108,()=>Ask131(8,true,0,(int)(factor131.Value*10)));
  Action11(p,"回到 1×",669,234,108,()=>Ask131(8,true,0,10));
  Txt(p,"只补发新获得的经验，手动加点不翻倍。",410,272,367,40,Muted,9);
  Action11(p,"全员五项 100",410,322,177,()=>Ask131(2,true),true);
  Action11(p,"恢复全队数值",599,322,178,()=>Ask131(6,true));
  teamShield131=Action11(p,"全员保护",410,370,177,()=>SendAction(13));
  Action11(p,"全部停止",599,370,178,()=>SendAction(16)).ForeColor=Color.Salmon;
  Txt(p,"停止不会恢复已修改的数值。",410,410,367,32,Muted,9);
  reply131=Txt(f,"连接单人战役后可编辑。请先备份游戏存档。",20,519,785,61,Gray,10);
  reply131.AutoEllipsis=true;p.Enabled=false;previous131=-1;shownRate131=-1;crew131.Clear();
  var timer=clock131=new Timer{Interval=350};timer.Tick+=delegate{if(f.Visible)Refresh131();};f.FormClosed+=delegate{timer.Dispose();};
 }
 void Select131(int token){int i=crew131.FindIndex(x=>x.token==token);if(i>=0){selected131=i;Show131();}}
 void Show131(){
  int i=selected131;bool chosen=i>=0&&i<crew131.Count;
  foreach(Control control in edit131.Controls){
   if(control==member131||!(control is Button||control is NumericUpDown))continue;
   if(control.Left<387||control.Left==551&&control.Top<190)control.Enabled=chosen;
  }
  if(!chosen){
   member131.Text="请选择船员";info131.Text="";previous131=-1;
   foreach(var l in skills131)l.Text="—";foreach(var n in set131)n.Value=0;
   return;
  }
  var a=crew131[i];
  string name=a.name;
  int marker=name.LastIndexOf(" #",StringComparison.Ordinal);
  if(marker>0){
   string tail=name.Substring(marker);string prefix=name.Substring(0,marker);
   while(prefix.Length>0&&TextRenderer.MeasureText("▾   "+prefix+"…"+tail,member131.Font).Width>member131.Width-16)prefix=prefix.Substring(0,prefix.Length-1);
   if(prefix.Length<marker)name=prefix.TrimEnd()+"…"+tail;
  }
  member131.Text="▾   "+name;
  info131.Text="Lv. "+a.level+"    XP "+a.xp+(en?"    Points ":"    天赋点 ")+a.points+(a.god?"    ◆":"")+(a.mask!=0?"    ↶":"");
  for(int j=0;j<5;j++){
   skills131[j].Text=a.skills[j].ToString("0.#");
   int live=Math.Max(0,Math.Min(100,(int)a.skills[j]));
   if(previous131!=a.token||(!set131[j].Focused&&set131[j].Value==lastInput131[j])){set131[j].Value=live;lastInput131[j]=live;}
  }
  previous131=a.token;
 }
 void Refresh131(){
  if(grow131==null||grow131.IsDisposed)return;
  int b=G131;
  if(!Ready80()||v.Capacity<b+65536||v.ReadInt32(b+44)<=0){
   edit131.Enabled=false;shield131.Text="未连接单人战役";selected131=-1;member131.Text="—";crew131.Clear();previous131=-1;wait131=0;shownRate131=-1;info131.Text=rateLabel131.Text="";reply131.Text="连接单人战役后可编辑。请先备份游戏存档。";reply131.ForeColor=Gray;
   foreach(var l in skills131)l.Text="—";return;
  }
  int seq=v.ReadInt32(b+48);if((seq&1)!=0)return;System.Threading.Thread.MemoryBarrier();
  int count=v.ReadInt32(b+44),epoch=v.ReadInt32(b+52),rate=v.ReadInt32(b+40);
  var next=new List<Member131>();if(count<1||count>320||rate<10||rate>200){edit131.Enabled=false;return;}
  for(int i=0;i<count;i++){
   int p=b+128+i*192,len=v.ReadInt32(p+44);if(len<0||len>139){edit131.Enabled=false;return;}var bytes=new byte[len];v.ReadArray(p+48,bytes,0,len);
   var a=new Member131{token=v.ReadInt32(p),xp=v.ReadInt32(p+4),points=v.ReadInt32(p+8),mask=v.ReadInt32(p+12),god=v.ReadInt32(p+16)!=0,level=v.ReadInt32(p+20),name=System.Text.Encoding.UTF8.GetString(bytes)};
   for(int j=0;j<5;j++){a.skills[j]=v.ReadSingle(p+24+4*j);if(float.IsNaN(a.skills[j])||float.IsInfinity(a.skills[j])){edit131.Enabled=false;return;}}next.Add(a);
  }
  System.Threading.Thread.MemoryBarrier();if(seq!=v.ReadInt32(b+48))return;
  if(shownRate131!=rate){
   if(shownRate131<0){reply131.Text="左侧只修改选中船员。右侧全队操作会影响你自己和同队存活的人类船员。";reply131.ForeColor=Gray;}
   factor131.Value=Math.Max(1m,Math.Min(20m,rate/10m));shownRate131=rate;
  }
  int chosen=selected131>=0?crew131[selected131].token:-1;
  if(epochUI131!=epoch||!crew131.Select(x=>x.token).SequenceEqual(next.Select(x=>x.token))){
   bool first=crew131.Count==0;
   crew131=next;selected131=first?0:next.FindIndex(x=>x.token==chosen);epochUI131=epoch;
   if(selected131<0){reply131.Text="原船员已离队或职业已变，请重新选择。";reply131.ForeColor=Color.Salmon;}
  }else crew131=next;
  Show131();
  shield131.Text=(en?"◆ Protected ":"◆ 无敌生效 ")+next.Count(x=>x.god)+" / "+count+(en?"      ↶ Backups ":"      ↶ 数值备份 ")+next.Count(x=>x.mask!=0);
  rateLabel131.Text=(en?"Team XP  ":"全队经验倍率 ")+(rate/10m).ToString("0.#")+"×    (1–20×)";
  teamShield131.Text=(v.ReadInt32(12)&4096)!=0?"关闭全员保护":"开启全员保护";
  if(wait131!=0&&v.ReadInt32(b)==0&&v.ReadInt32(b+32)==wait131){
   int ok=v.ReadInt32(b+36),bad=v.ReadInt32(b+56);wait131=0;Show131();
   reply131.ForeColor=ok<1||bad>0?Color.Salmon:Mint;
   reply131.Text=verb131+"   ·   "+(ok<0?"请求过期或队伍已变动，请重试。":ok==0&&bad==0?"没有可恢复的数值或目标已离队。":(en?"Done ":"成功 ")+ok+(en?"   Failed ":"   失败 ")+bad+(bad>0?"   请核对数值上限、天赋或存档。":""));
   if(bad>0&&v.ReadInt32(b+60)>0)reply131.Text=verb131+"   ·   "+(en?"Restored ":"已恢复 ")+ok+"   ·   "+bad+" "+ "人未完整恢复。天赋已变化，经验和点数保留。";
  }
  if(wait131!=0&&unchecked((uint)(Environment.TickCount-watch131))>4000){wait131=0;reply131.Text="未收到回执，先核对数值再重试。";}
  edit131.Enabled=wait131==0&&v.ReadInt32(b)==0;
 }
 void Ask131(int op,bool all,int slot=0,int val=0){
  if(!edit131.Enabled||(!all&&selected131<0)||!Ready80())return;if(op==8&&val==10)factor131.Value=1;
  var owner=v;int epoch=epochUI131;var target=all?null:crew131[selected131];
  string[] steps={"","设置技能","五项技能提升至 100","增加经验","升一级","增加天赋点","恢复数值","解锁原版职业全部天赋","设置经验倍率"};
  string what=steps[op]+(op==8?"  "+(val/10m)+"×":op==1?"  "+new[]{"驾驶","武器","机械","电气","医疗"}[slot]+" → "+val:op==3||op==5?" +"+val:"");
  if(op!=8||val!=10){
   string who=all?(en?"Entire team ":"全队 ")+crew131.Count:target.name;
   string note=op==7?"无法撤销。会同时解锁互斥天赋，可能触发永久效果或影响可用点数。请先备份存档。":op==6?"恢复首次修改前的数值，之后的成长可能丢失。无法撤销已解锁的天赋。":"可能影响战役存档，请先备份。";
   if(MessageBox.Show(grow131,who+"\n\n"+what+"\n\n"+note,"EuropaMate",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.OK)return;
  }
  if(!Ready80()||v!=owner||v.ReadInt32(G131+52)!=epoch||v.ReadInt32(G131+44)!=crew131.Count||(!all&&(selected131<0||target.token!=crew131[selected131].token))||v.ReadInt32(G131)!=0||v.ReadInt32(52)!=0||wait131!=0){reply131.Text="状态已变化，请重新确认。";return;}
  verb131=(all?(en?"Team":"全队"):("#"+target.name.Split('#').Last()))+"  "+what;watch131=Environment.TickCount;wait131=++request131;
  v.Write(G131+4,all?0:target.token);v.Write(G131+8,watch131);v.Write(G131+12,slot);v.Write(G131+16,val);v.Write(G131+20,epoch);v.Write(G131+24,wait131);
  System.Threading.Thread.MemoryBarrier();v.Write(G131,op);edit131.Enabled=false;reply131.Text="正在等待游戏回执…";
 }
}


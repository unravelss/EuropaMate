using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
partial class Dive{
 static string Inherit11(string file,string old){
  if(File.Exists(file))return file;
  return Path.Combine(Path.GetDirectoryName(file),old);
 }
 void Export11(){
  if(!Ready80()||start10==null){liveLabel11.Text="等待新的战役数据后再导出";return;}
  using(var dlg=new SaveFileDialog{Filter="文本报告|*.txt",FileName="航行报告-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt",OverwritePrompt=true}){
   if(dlg.ShowDialog(hub11)!=DialogResult.OK||!Ready80())return;
   File.WriteAllText(dlg.FileName,"航行记录  /  "+DateTime.Now.ToString("yyyy-MM-dd HH:mm")+"\r\n"+Log10()+"\r\n\r\n待处理\r\n"+string.Join("\r\n",faults.Select(x=>x.title))+"\r\n"+Threat11()+"\r\n\r\n物资变化包含交易、生成和转移，不能用来推算真实利润。",System.Text.Encoding.UTF8);
  }
 }
 static void PaintSub11(object sender,PaintEventArgs e){
  var g=e.Graphics;float z=((Control)sender).Width/182f;g.ScaleTransform(z,z);g.SmoothingMode=SmoothingMode.AntiAlias;
  using(var gold=new Pen(Mint,1.6f))using(var grid=new Pen(Color.FromArgb(54,56,63)))using(var fill=new SolidBrush(Color.FromArgb(68,56,38))){
   for(int i=0;i<4;i++)g.DrawArc(grid,98-i*11,49-i*11,47+i*22,47+i*22,-48,93);
   for(int x=18;x<166;x+=7)g.DrawLine(grid,x,111,x,x%2==0?104:108);
   Point[] hull={new Point(27,78),new Point(22,66),new Point(31,66),new Point(40,75),new Point(61,70),new Point(76,70),new Point(78,61),new Point(93,61),new Point(99,70),new Point(132,70),new Point(144,75),new Point(148,81),new Point(143,87),new Point(126,91),new Point(62,91),new Point(39,85),new Point(28,91),new Point(23,91),new Point(27,84)};
   g.FillPolygon(fill,hull);g.DrawPolygon(gold,hull);g.DrawLines(gold,new[]{new Point(83,60),new Point(83,52),new Point(89,52)});
   g.DrawLine(gold,18,76,18,86);g.DrawLine(gold,18,81,27,81);g.DrawLine(gold,46,80,110,80);
   for(int x=117;x<140;x+=8)g.DrawEllipse(gold,x,78,3,3);
   g.DrawLine(grid,18,551,164,551);
  }
 }
 static void NavSymbol11(Graphics g,int i,Color color,int cy){
  var state=g.Save();g.TranslateTransform(23,cy);using(var p=new Pen(color,1.6f)){
   if(i==0){g.DrawEllipse(p,-8,-8,16,16);g.DrawLine(p,-3,3,3,-3);g.DrawLine(p,-6,-6,-9,-9);g.DrawLine(p,6,-6,9,-9);}
   if(i==1){g.DrawRectangle(p,-8,-5,16,12);g.DrawLine(p,-4,-8,4,-8);g.DrawLine(p,0,-2,0,4);g.DrawLine(p,-3,1,3,1);}
   if(i==2){g.DrawEllipse(p,-9,-5,18,10);g.DrawEllipse(p,-3,-3,6,6);}
   if(i==3){g.DrawEllipse(p,-4,-9,8,8);g.DrawArc(p,-8,2,16,12,180,180);}
   if(i==4)for(int j=-1;j<2;j+=2)g.DrawLines(p,new[]{new Point(j*4-3,-6),new Point(j*4+3,0),new Point(j*4-3,6)});
   if(i==5){g.DrawEllipse(p,-8,-8,16,16);g.DrawLine(p,0,0,7,-8);g.DrawArc(p,-4,-4,8,8,0,270);}
   if(i==6){g.DrawRectangle(p,-8,-6,16,11);g.DrawLine(p,-5,8,0,5);g.DrawLine(p,-4,-1,4,-1);}
   if(i==7){g.DrawRectangle(p,-8,-7,16,14);g.DrawLine(p,0,-7,0,7);}
   if(i==8)for(int y=-5;y<=5;y+=10){g.DrawLine(p,-8,y,8,y);g.DrawEllipse(p,y/2-2,y-2,4,4);}
  }g.Restore(state);
 }
 string cfg11=Path.Combine(Install.Data,"bridge13.txt");
 int zoom11=180,limit11=12,sonar11=150,ui11=100,letter11=100,reading11=11;
 bool scene11=true;
 Form hub11;DateTime next11;TextBox diag11,crew11,packsReport11;ListBox active11;
 class Sections11:Panel{
  public Panel[] TabPages;public int TabCount{get{return TabPages.Length;}}
  int chosen=-1;
  public event EventHandler SelectedIndexChanged;
  public int SelectedIndex{get{return chosen;}set{
   if(value<0||value>=TabCount||value==chosen)return;chosen=value;
   for(int j=0;j<TabCount;j++)TabPages[j].Visible=j==chosen;
   if(SelectedIndexChanged!=null)SelectedIndexChanged(this,EventArgs.Empty);
  }}
  public Sections11(string[] names){
   BackColor=Ink;Bounds=new Rectangle(22,107,918,514);
   TabPages=names.Select(s=>new Panel{Text=s,BackColor=Ink,Bounds=ClientRectangle}).ToArray();Controls.AddRange(TabPages);SelectedIndex=0;
  }
 }
 Sections11 nav11;
 class Active11{public int id;public string text;public override string ToString(){return text;}}
 void Load11(){
  try{var a=File.ReadAllText(Inherit11(cfg11,"bridge12.txt")).Split(',').Select(int.Parse).ToArray();
   if(a.Length!=7||a[0]<100||a[0]>300||a[1]<1||a[1]>12||a[2]<100||a[2]>250||a[3]<90||a[3]>150||a[4]<90||a[4]>110||a[5]<10||a[5]>18)return;
   zoom11=a[0];limit11=a[1];sonar11=a[2];ui11=a[3];letter11=a[4];reading11=a[5];scene11=a[6]==1;
  }catch{}
 }
 void Save11(){try{Directory.CreateDirectory(Path.GetDirectoryName(cfg11));File.WriteAllText(cfg11,string.Join(",",new[]{zoom11,limit11,sonar11,ui11,letter11,reading11,scene11?1:0}));}catch{Receipt103("设置保存失败，请检查配置目录");}}
 void InitScale11(){
  FormBorderStyle=FormBorderStyle.Sizable;MaximizeBox=true;AutoScroll=true;
  if(ui11!=100||letter11!=100){
   float ratio=ui11/100f;Scale(new SizeF(ratio,ratio));
   var fonts=new Dictionary<Font,Font>();
   Action<Control> enlarge=null;enlarge=c=>{foreach(Control child in c.Controls){enlarge(child);var f=child.Font;if(!fonts.ContainsKey(f))fonts[f]=new Font(f.FontFamily,f.Size*ratio*letter11/100f,f.Style);child.Font=fonts[f];}};enlarge(this);
  }
  AutoScrollMinSize=new Size((int)Math.Ceiling(902*ui11/100.0),(int)Math.Ceiling(660*ui11/100.0));
  MinimumSize=new Size(530,360);
 }
 void Close11(){if(hub11!=null)hub11.Dispose();foreach(var b in icons11.Values)if(b!=null)b.Dispose();icons11.Clear();if(atlas11!=null)atlas11.Dispose();}
 void Open11(){
  if(hub11==null||hub11.IsDisposed)Build11();
  if(!hub11.Visible)hub11.Show();hub11.WindowState=FormWindowState.Normal;hub11.Activate();next11=DateTime.MinValue;
 }
 Button Action11(Control p,string text,int x,int y,int w,Action a,bool bright=false){
  var b=new MarineButton{Text=text,Cursor=Cursors.Hand,BackColor=bright?Mint:LineBlue,ForeColor=bright?Ink:Color.White,FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(x,y,w,36)};
  b.Click+=delegate{try{a();}catch(Exception ex){MessageBox.Show(hub11,ex.Message,"舰桥工作台");}};p.Controls.Add(b);return b;
 }
 void Build11(){
  if(depot==null||depot.IsDisposed)BuildDepot();lastBits11=-2;
  hub11=new Form{Icon=Icon,Text="潜航助手 13.0    /    舰桥工作台",ClientSize=new Size(962,642),BackColor=Ink,Font=new Font("Microsoft YaHei UI",10),AutoScaleMode=AutoScaleMode.None,StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedSingle,MaximizeBox=false};
  hub11.FormClosing+=(o,e)=>{if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;hub11.Hide();}};
  Txt(hub11,"舰桥工作台",22,9,195,46,Color.White,18,true);
  liveLabel11=Txt(hub11,"离线预览",226,11,700,40,Mint);
  nav11=new Sections11(new[]{"航行诊断","物资与套装","船员健康","已开启","驾驶调校","模组体检","图解学堂"});hub11.Controls.Add(nav11);  for(int i=0;i<7;i++){
   int k=i;
   var navButton=Action11(hub11,nav11.TabPages[k].Text,22+131*i,62,126,()=>nav11.SelectedIndex=k);
   Action highlight=()=>{navButton.BackColor=nav11.SelectedIndex==k?Mint:Pane;navButton.ForeColor=nav11.SelectedIndex==k?Ink:Gray;};
   nav11.SelectedIndexChanged+=delegate{highlight();};highlight();
  }
  var p=nav11.TabPages[0];diag11=Box80(p,15,14,886,437);Action11(p,"航行中心",15,466,162,ToggleCenter);Action11(p,"智能副舰长",190,466,162,Open80);Action11(p,"航行设置",366,466,162,Desk10);Action11(p,"导出航行报告",542,466,166,Export11);Action11(p,"出航补给",722,466,179,()=>nav11.SelectedIndex=1,true);
  SupplyPane11(nav11.TabPages[1]);
  p=nav11.TabPages[2];crew11=Box80(p,15,14,886,437);Action11(p,"查医疗手册",15,466,182,()=>Lookup80("医疗"));Txt(p,"仅供游戏参考，医疗模组可能改变药品和伤病规则。",218,464,670,38,Gold);
  p=nav11.TabPages[3];active11=Add80(p,new ListBox{IntegralHeight=false},18,16,877,390);StyleList(active11);
  Txt(p,"仅列出当前持续生效的功能。停止不会撤回已执行的单次操作。",18,411,867,38,Gray);
  Action11(p,"关闭选中项",18,464,172,()=>{var a=active11.SelectedItem as Active11;if(a==null){liveLabel11.Text="请先选择要停止的功能";return;}if(Running11(a.id)&&queue.Count==0&&v.ReadInt32(8)==0)SendAction(a.id+1);else liveLabel11.Text="操作尚未完成或状态已变化，请稍后再试";},true);
  Action11(p,"全部关闭",202,464,150,()=>SendAction(16));
  Tuning11(nav11.TabPages[4]);
  p=nav11.TabPages[5];packsReport11=Box80(p,15,14,886,433);Action11(p,"重新扫描",15,465,160,ScanReport11,true);Action11(p,"查看模组中心",187,465,178,()=>{Desk10();desk10.Controls.OfType<TabControl>().Single().SelectedIndex=1;if(refreshMods11!=null)refreshMods11();});
  p=nav11.TabPages[6];Guide11.Build(p,Lookup80);
  nav11.SelectedIndexChanged+=delegate{next11=DateTime.MinValue;if(nav11.SelectedIndex==5)ScanReport11();if(nav11.SelectedIndex==1)RefreshSupply11(Ready80());};
  WindowFit102.FitPanel102(hub11);
 }
 int lastBits11=-2,lastCruise11=-2;Label liveLabel11;
 NumericUpDown n11;void Tuning11(Control p){
  n11=null;Action<int,string,int,int,int,Action<int>,string> knob=(pos,name,min,max,value,apply,note)=>{
   int y=16+pos*53;Txt(p,name,20,y,212,36,Color.White,10,true);
   var n=Add80(p,new NumericUpDown{Minimum=min,Maximum=max,Value=value},238,y+6,99,32);
   if(pos==3)n11=n;n.ValueChanged+=delegate{apply((int)n.Value);Save11();};Txt(p,note,361,y,535,40,Gray,9);
  };
  knob(0,"广角倍率  %",100,300,zoom11,x=>zoom11=x,"开启「舰艇广角」后生效。100 为原倍率，关闭后恢复原始镜头。");
  knob(1,"巡航水平限速  m/s",1,12,limit11,x=>limit11=x,"巡航助推时限制水平速度，一键加速不会超过此值。");
  knob(2,"声呐倍率  %",100,250,sonar11,x=>sonar11=x,"开启「远距声呐」后生效，部分自定义声呐可能不支持。");
  knob(3,"助推强度  × 0.1",5,30,boost80,x=>{boost80=x;if(power80!=null&&!power80.IsDisposed)power80.Value=x/10m;Save80();},"10 是默认推进强度。与副舰长的推进设置同步。");
  knob(4,"主面板缩放  %",90,150,ui11,x=>ui11=x,"重启助手后生效。小屏可滚动查看。");
  knob(5,"主面板字号  %",90,110,letter11,x=>letter11=x,"重启助手后生效。");
  knob(6,"诊断与船员字号",10,18,reading11,x=>{reading11=x;ReadSize11();},"调整航行诊断、船员健康、模组报告的文字大小。");
  p.VisibleChanged+=delegate{if(p.Visible&&n11!=null)n11.Value=boost80;};var sw=Add80(p,new CheckBox{Text="按场景自动调整透视图层",Checked=scene11},21,396,326,40);sw.CheckedChanged+=delegate{scene11=sw.Checked;Save11();};
  Txt(p,"自动叠加战斗、抢险和探索相关目标，回到正常航行后恢复手动图层。",21,445,870,49,Gray);p.VisibleChanged+=delegate{if(p.Visible)ReadSize11();};
 }
 void ReadSize11(){foreach(var t in new[]{diag11,crew11,packsReport11})if(t!=null&&!t.IsDisposed&&Math.Abs(t.Font.Size-reading11)>.1f)t.Font=new Font("Microsoft YaHei UI",reading11);}
 void ScanReport11(){
  Scan10();var lines=new List<string>{"模组检查    /    "+packs10.Count+" 个包，配置启用 "+packs10.Count(x=>x.enabled),"只读检查，版本差异不一定代表不兼容。不执行脚本，不调整加载顺序。",""};
  lines.AddRange(errors10);
  foreach(var p in packs10){lines.Add(p.ToString());if(!string.IsNullOrEmpty(p.target)&&p.target!="1.15.41.0")lines.Add("   声明游戏版本 "+p.target+"，请核对当前版本");lines.AddRange(p.warnings.Select(x=>"   "+x));lines.Add("");}
  packsReport11.Text=string.Join("\r\n",lines);
 }
 bool Running11(int i){return v!=null&&v.ReadInt32(0)==3&&(i==32?v.ReadInt32(100)==1:i>=0&&i<30&&(v.ReadInt32(12)&(7987|0x3fff0000)&(1<<i))!=0);}
 int Layer11(int original){
  if(!scene11||!Ready80())return original;
  bool danger=Rows("B",9).Any(b=>b[6]=="1"&&(Num(b[5])<50||b[7]=="1"));
  bool leak=faults.Any(x=>x.rank<=2);bool outside=Rows("S",9).Any(x=>x[8]=="0");
  return original|(danger?1:0)|(leak?4|512:0)|(outside?8:0);
 }
 string Threat11(){
  var group=Rows("B",9).Where(x=>x[6]=="1").OrderByDescending(x=>x[7]=="1").ThenBy(x=>Num(x[5])).ToList();
  if(group.Count==0)return "";
  var b=group[0];var m=Monster(b[1],b[2]);var dir11=Rows("D",7).Where(d=>d[1]==b[2]&&d[6]=="1").ToList();string bearing="";if(dir11.Count==1){var d=dir11[0];int deg=(int)Math.Round(Math.Atan2(Num(d[2]),Num(d[3]))*180/Math.PI);bearing="  舰心 "+((deg+360)%360)+"°";}return (b[7]=="1"?"已入艇":Num(b[5])<=20?"近距离":"警戒")+"  "+b[2]+"  "+b[5]+" m"+bearing+"   共 "+group.Count+" 个敌对目标    "+m[1];
 }
 string Doctor11(string[] c){
  var ids=c[7].ToLowerInvariant();var list=new List<string>();
  if(Num(c[4])<35||ids.Contains("oxygendeprivation"))list.Add("优先恢复供氧，检查面罩和气瓶");
  if(ids.Contains("bleeding"))list.Add("出血部位用绷带或抗生素绷带止血");
  if(Num(c[5])>10||ids.Contains("bloodloss"))list.Add("止血后检查失血，考虑生理盐水或血袋");
  if(ids.Contains("burn"))list.Add("烧伤可查绷带、抗生素绷带和塑料密封剂");
  if(ids.Contains("husk"))list.Add("隔离并查询丘脑感染与卡利克斯抗生素");
  if(ids.Contains("internaldamage")||ids.Contains("blunttrauma"))list.Add("检查内伤，使用游戏内吗啡前核对供氧与过量风险");
  return string.Join("；",list.Distinct());
 }
 string Explain11(string id,string fallback){
  if(string.IsNullOrEmpty(id))return fallback;
  if(id.Contains("navigation")||id.Contains("sonar"))return "导航终端：先选航点。主动声呐能探测周围，也会暴露位置。";
  if(id=="wire"||id.EndsWith("wire"))return "先拿螺丝刀，确认两个接口的用途。电力线供电，信号线下指令。";
  if(id.Contains("relaycomponent"))return "继电器负责转接。核对输入、输出、开关状态和负载上限。";
  if(id.Contains("waterdetector"))return "水探测器检测积水。检查输出的 1 和 0，再查警报器或普通排水泵。";
  if(id.Contains("motiondetector"))return "运动传感器可控制门。先核对感应方向、范围和目标类型。";
  if(id.Contains("periscope"))return "潜望镜控制炮位。先检查弹箱和超级电容，再核对瞄准与开火信号。";
  if(id.Contains("battery")&&!id.Contains("cell"))return "查看蓄电池剩余电量，核对充电速率、输出线路与负载。";
  if(id.Contains("loader"))return "装弹器：检查弹药型号、余量和炮台所连超级电容。";
  if(id.Contains("deconstructor"))return "分解台可回收材料。核对物品和容器内容后再开始分解。";if(id.Contains("fabricator"))return "加工台：先选配方，核对技能、材料和电力，再开始制作。";
  if(id.Contains("pump")||id.Contains("reactor")||id.Contains("junction")||id.Contains("engine")||id.Contains("oxygen")&&!id.Contains("tank")||id.Contains("capacitor"))return Remedy(id)[0];
  return fallback;
 }
  [System.Runtime.InteropServices.DllImport("user32.dll",EntryPoint="SendMessageW")]
 static extern IntPtr ScrollMsg11(IntPtr w,int msg,IntPtr a,IntPtr b);
 static void ReportText11(TextBox t,string value){
  if(t.Text==value)return;
  if(!t.IsHandleCreated){t.Text=value;return;}
  int line=ScrollMsg11(t.Handle,0xCE,IntPtr.Zero,IntPtr.Zero).ToInt32(),start=t.SelectionStart,len=t.SelectionLength;
  t.Text=value;start=Math.Min(start,value.Length);t.Select(start,Math.Min(len,value.Length-start));
  int after=ScrollMsg11(t.Handle,0xCE,IntPtr.Zero,IntPtr.Zero).ToInt32();
  if(line!=after)ScrollMsg11(t.Handle,0xB6,IntPtr.Zero,new IntPtr(line-after));
 }
 void Pulse11(bool ready){
  if(ready&&v.Capacity>=5310060){v.Write(5310048,limit11);v.Write(5310052,zoom11);v.Write(5310056,sonar11);}
  if(hub11==null||hub11.IsDisposed||!hub11.Visible||DateTime.UtcNow<next11)return;next11=DateTime.UtcNow.AddMilliseconds(650);
  ReadSize11();bool valid=ready&&Ready80();liveLabel11.Text=valid?"单人战役已连接     /     "+Scene10()+"     /     "+v.ReadInt32(16).ToString("N0")+" MK":"离线或等待同步    /    可以查阅图解、配置套装与驾驶参数";
  if(ready&&nav11.SelectedIndex==1){v.Write(192,1);UpdateDepot();}
  if(nav11.SelectedIndex==1)RefreshSupply11(valid);
  if(nav11.SelectedIndex==3){
   var a=active11.SelectedItem as Active11;int bits=ready?v.ReadInt32(12):-1,cr=ready?v.ReadInt32(100):-1;if(bits==lastBits11&&cr==lastCruise11)return;lastBits11=bits;lastCruise11=cr;active11.Items.Clear();
   if(ready)for(int i=0;i<=32;i++)if(Running11(i)){var row=new Active11{id=i,text=names[i]+"     /     "+tips[i]};active11.Items.Add(row);if(a!=null&&a.id==i)active11.SelectedItem=row;}
  }
  if(!valid){diag11.Text="连接单人战役后自动分析舱室、设备和敌对目标。\r\n\r\n先开「图解学堂」学习抢修、航行与供电。";crew11.Text="等待战役船员数据";return;}
  if(nav11.SelectedIndex==0){
      var lines=new List<string>{"当前建议    /    "+Advice10(),"",Threat11(),""};
   if(!Rows("P",3).Any())lines.Add("没有检测到原版堆内燃料棒。若全船失电，先确认反应堆类型、燃料和自动控制。");
   if(Rows("L",5).Any(l=>Num(l[4])==0))lines.Add("有空装弹器。核对弹药规格、装填位置和超级电容电量。");
   if(Rows("S",9).Any(x=>x[1]=="1"))lines.Add("当前已对接。起航前核对气闸、船员和补给，再解除对接。");
   if(Rows("C",11).Any(c=>c[3]=="1"||Num(c[4])<35))lines.Add("有昏迷或低氧船员，请打开船员健康页核对位置，优先检查供氧。");
   lines.Add("待处理    "+faults.Count+" 项");
   lines.AddRange(faults.Select(x=>x.title+"\r\n"+x.detail));lines.Add("装弹器与补给");lines.AddRange(stock.Where(x=>x.rank==0).Select(x=>x.title));lines.Add("当前指向    "+hintTitle+"    "+Explain11(curId,hint90));
   string s=string.Join("\r\n",lines);ReportText11(diag11,s);
  }
  if(nav11.SelectedIndex==2){string s=string.Join("\r\n\r\n",Rows("C",11).OrderByDescending(c=>c[3]=="1").ThenBy(c=>Num(c[4])).Select(c=>c[1]+"    "+c[2]+"    生命 "+c[9]+"/"+c[10]+"    氧气 "+c[4]+"    失血 "+c[5]+"\r\n"+c[6]+"\r\n"+Care(c)+"    "+Doctor11(c)+"\r\n"+Role80(c[8])));ReportText11(crew11,s);}
 }
}



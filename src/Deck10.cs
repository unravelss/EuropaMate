using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Collections.Generic;
partial class Dive{
 class Layout10{
  public int[] x={1,99,1},y={2,2,85},zoom={100,100,100},alpha={94,94,90};public int mask=397;
  public IEnumerable<int> Data(){return x.Concat(y).Concat(zoom).Concat(alpha).Concat(new[]{mask});}
 }
 Layout10[] layouts={new Layout10(),new Layout10{mask=903},new Layout10{mask=393}};
 int profile10,rescue10=15;bool low10,auto10=true;
 string path10=Path.Combine(Install.Data,"final13.txt");
 Form desk10;string scene10="航行";int lastScan10=-1;
 Sky90[] tiles10=new Sky90[3];
 void Save10(){
  layouts[profile10].mask=layers&911;
  try{Directory.CreateDirectory(Path.GetDirectoryName(path10));File.WriteAllText(path10,string.Join(",",new[]{profile10,rescue10,low10?1:0,auto10?1:0}.Concat(layouts.SelectMany(z=>z.Data()))));}
  catch{Notice90("设置未写入磁盘");}
 }
 void Load10(){
  try{
   var a=File.ReadAllText(Inherit11(path10,"final12.txt")).Split(',').Select(int.Parse).ToArray();
   if(a.Length!=43||a[0]<0||a[0]>2||a[1]<1||a[1]>31)return;
   for(int i=0;i<3;i++){
    var r=a.Skip(4+i*13).Take(13).ToArray();
    if(r.Take(6).Any(n=>n<0||n>100)||r.Skip(6).Take(3).Any(n=>n<70||n>135)||r.Skip(9).Take(3).Any(n=>n<30||n>100))return;
   }
   for(int i=0;i<3;i++){var q=a.Skip(4+i*13);layouts[i]=new Layout10{x=q.Take(3).ToArray(),y=q.Skip(3).Take(3).ToArray(),zoom=q.Skip(6).Take(3).ToArray(),alpha=q.Skip(9).Take(3).ToArray(),mask=q.Skip(12).First()&911};}
   profile10=a[0];rescue10=a[1];low10=a[2]==1;auto10=a[3]==1;layers=layouts[profile10].mask;
  }catch{}
 }
 static string RescueText(int mask){return string.Join("、",new[]{"补船","修设备","灭火","治疗","排水"}.Where((s,i)=>(mask&(1<<i))!=0));}
 void Rescue10(int mask){
  if(!Ready80()||queue.Count!=0||v.ReadInt32(8)!=0||v.ReadInt32(52)!=0||v.ReadInt32(56)!=0){Notice90("等待单人战役或上一项操作完成");return;}
  v.Write(248,mask);SendAction(44);menu90=false;armed=-1;Notice90("已请求  "+RescueText(mask));
 }
 void Desk10(){
  if(desk10!=null&&!desk10.IsDisposed){desk10.Show();desk10.WindowState=FormWindowState.Normal;desk10.Activate();return;}
  BuildDesk102();desk10.Show();} void BuildDesk102(){desk10=new Form{Text="潜航助手 13.1   /   航行设置",ClientSize=new Size(896,584),AutoScaleMode=AutoScaleMode.None,Font=Font,BackColor=Ink,StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedSingle,MaximizeBox=false};
  Txt(desk10,"航行设置",20,9,172,48,Mint,17,true);Txt(desk10,"快速搜索、菜单实际按键与最近一次操作回执见「透视与反馈」",235,12,627,40,Gray);
  var tabs=Add80(desk10,new TabControl{SizeMode=TabSizeMode.Fixed,ItemSize=new Size(168,36)},18,62,860,508);
  foreach(var title in new[]{"画面与性能","模组中心","组合救援","航行记录与资料","透视与反馈"})tabs.TabPages.Add(new TabPage(title){BackColor=Ink,ForeColor=Color.White});
  LayoutPage10(tabs.TabPages[0]);ModPage10(tabs.TabPages[1]);
  var p=tabs.TabPages[2];
  Txt(p,"选择组合救援要执行的单次操作",24,17,780,46,Mint,14,true);
  var opts=new[]{"修补主艇船体破口","修复主艇设备","扑灭主艇火情","治疗存活的同队人类船员","排空主艇积水（包含压载舱，会影响浮力）"};
  for(int i=0;i<5;i++){
   int bit=1<<i;var b=Add80(p,new CheckBox{Checked=(rescue10&bit)!=0,Text="   "+opts[i]},25,74+52*i,795,43);
   b.CheckedChanged+=delegate{if(!b.Checked&&rescue10==bit){b.Checked=true;return;}rescue10=b.Checked?rescue10|bit:rescue10&~bit;Save10();};
  }
  Txt(p,"游戏内快捷菜单选「组合救援」后再次确认。单次操作可能写入存档。",25,339,795,42,Gold);
  B80(p,"立即组合救援",25,395,246,()=>{if(!Ready80()){MessageBox.Show(desk10,"请先连接单人战役。");return;}if(MessageBox.Show(desk10,"将执行 "+RescueText(rescue10)+"，确认继续？","组合救援",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes)Rescue10(rescue10);});
  p=tabs.TabPages[3];var log=Box80(p,16,15,816,314);
  Action refresh=delegate{log.Text=Log10();};refresh();tabs.SelectedIndexChanged+=delegate{if(tabs.SelectedIndex==3)refresh();};
  B80(p,"刷新记录",16,342,150,refresh);B80(p,"存档时间轴",181,342,150,()=>{if(center==null||!center.Visible)ToggleCenter();Page70(4);center.Activate();});
  B80(p,"武器对比",346,342,150,()=>Lookup80("武器对比"));B80(p,"天赋培养",511,342,150,()=>Lookup80("培养路线"));B80(p,"矿物指南",676,342,155,()=>Lookup80("矿物指南"));
  Txt(p,"仅比较本次连接起点与当前数据，交易、生成、转移等都会改变统计结果。",16,399,810,42,Gray);
  Panel103(tabs.TabPages[4]);WindowFit102.FitPanel102(desk10);
 }
 void LayoutPage10(Control p){
  var choose=Pick80(p,14,14,203,new[]{"布局一 · 航行","布局二 · 抢修","布局三 · 探索"});choose.SelectedIndex=profile10;
  var low=Add80(p,new CheckBox{Text="低负载模式",Checked=low10},235,13,162,32);
  var auto=Add80(p,new CheckBox{Text="自动场景提示",Checked=auto10},411,13,170,32);
  var sel=Pick80(p,604,14,229,new[]{"航行状态","物品提示","舱室地图"});
  var field=Add80(p,new Panel(),14,60,818,268);field.BackColor=Color.FromArgb(9,18,28);
  var sizes=new Label[3];bool update=false;
  var z=Add80(p,new NumericUpDown{Minimum=70,Maximum=135,Increment=5},145,352,100,35);
  var a=Add80(p,new NumericUpDown{Minimum=30,Maximum=100,Increment=5},423,352,100,35);
  Txt(p,"组件缩放 %",16,348,120,38,Gray);Txt(p,"不透明度 %",288,348,130,38,Gray);
  Action sync=delegate{
   update=true;var l=layouts[profile10];int current=sel.SelectedIndex;z.Value=l.zoom[current];a.Value=l.alpha[current];
   for(int i=0;i<3;i++){var rect=TileRect10(i,field.ClientSize,true);sizes[i].Bounds=rect;sizes[i].ForeColor=current==i?Mint:Gray;}
   sizes[current].BringToFront();update=false;
  };
  for(int n=0;n<3;n++){
   int i=n;var b=sizes[i]=Txt(field,sel.Items[i].ToString(),0,0,130,46,Mint,10,true);b.TextAlign=ContentAlignment.MiddleCenter;b.BackColor=Pane;b.Cursor=Cursors.SizeAll;
   Point offset=Point.Empty;
   b.MouseDown+=(o,e)=>{if(e.Button==MouseButtons.Left){sel.SelectedIndex=i;offset=e.Location;b.Capture=true;}};
   b.MouseMove+=(o,e)=>{if(!b.Capture||e.Button!=MouseButtons.Left)return;var l=layouts[profile10];l.x[i]=Math.Max(0,Math.Min(100,100*(b.Left+e.X-offset.X)/Math.Max(1,field.Width-b.Width)));l.y[i]=Math.Max(0,Math.Min(100,100*(b.Top+e.Y-offset.Y)/Math.Max(1,field.Height-b.Height)));sync();};
   b.MouseUp+=delegate{b.Capture=false;Save10();};
  }
  sel.SelectedIndexChanged+=delegate{sync();};
  choose.SelectedIndexChanged+=delegate{Save10();profile10=choose.SelectedIndex;layers=layouts[profile10].mask|(layers&16);sync();Save10();};
  z.ValueChanged+=delegate{if(update)return;layouts[profile10].zoom[sel.SelectedIndex]=(int)z.Value;sync();Save10();};
  a.ValueChanged+=delegate{if(update)return;layouts[profile10].alpha[sel.SelectedIndex]=(int)a.Value;Save10();};
  auto.CheckedChanged+=delegate{auto10=auto.Checked;Save10();};low.CheckedChanged+=delegate{low10=low.Checked;Save10();};
  B80(p,"重置当前布局",609,347,224,()=>{layouts[profile10]=new Layout10();layers=397|(layers&16);sync();Save10();});
  Txt(p,"拖动预览中的三个组件，设置自动保存。各图层可在游戏菜单中开关。低负载模式降低标记刷新频率。",15,397,816,54,Gray,9);sync();
 }
 Rectangle TileRect10(int i,Size sz,bool preview){
  var l=layouts[profile10];double scale=l.zoom[i]/100.0*(preview?.48:1);
  int w=Math.Min(sz.Width,(int)(new[]{406,344,266}[i]*scale)),h=Math.Min(sz.Height,(int)(new[]{112,108,128}[i]*scale));
  return new Rectangle((sz.Width-w)*l.x[i]/100,(sz.Height-h)*l.y[i]/100,w,h);
 }
 Dictionary<string,int> start10;int money10;DateTime began10;
 Dictionary<string,int> Inventory10(){return Rows("I",9).GroupBy(r=>r[1]).ToDictionary(g=>g.Key,g=>g.Sum(r=>Num(r[7])));}
 string Log10(){
  if(!Ready80()||start10==null)return "等待单人战役，进入战役后自动记录本次起点。";
  var current=Inventory10();var notes=new List<string>{"从 "+began10.ToString("HH:mm:ss")+" 到现在    资金净变化 "+(v.ReadInt32(16)-money10).ToString("+#,0;-#,0;0")+" MK","","物品可用数量变化（含随身、设备及库存）"};
  foreach(var key in start10.Keys.Union(current.Keys).OrderBy(x=>x)){
   int n=(current.ContainsKey(key)?current[key]:0)-(start10.ContainsKey(key)?start10[key]:0);
   if(n!=0)notes.Add((basic==null?key:Item80(key))+"    "+n.ToString("+#;-#"));
  }
  notes.InsertRange(2,new[]{"任务标示报酬（不等于实际入账）"}.Concat(Rows("M",4).Select(r=>r[1]+"    "+r[3]+"    "+r[2]+" MK")).Concat(new[]{"","船员成长    技能依次为驾驶、武器、机械、电气、医疗"}).Concat(Rows("T",7).Select(r=>r[1]+"   "+r[5]+"   可用天赋 "+r[2]+"    经验 "+r[3]+" / "+r[4]+"\r\n"+r[6].Replace(",","  /  ")+"    "+Role80(r[5]))).Concat(new[]{""}));
  return string.Join("\r\n",notes);
 }
 void State10(bool ready){
  if(!ready){if(v==null||v.ReadInt32(0)==2||v.ReadInt32(0)==7)start10=null;lastScan10=-1;return;}
  if(sweepId==0||lastScan10==sweepId)return;lastScan10=sweepId;
  if(depot==null)BuildDepot();if(start10==null){start10=Inventory10();money10=v.ReadInt32(16);began10=DateTime.Now;}
 }
}






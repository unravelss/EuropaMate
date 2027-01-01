using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Xml.Linq;
partial class Manual{
 public string Candidates(int cash,int people,int tier){
  var q=fleet.Where(b=>b.price<=cash&&b.min<=people&&b.tier>=tier).OrderBy(b=>b.tier).ThenBy(b=>b.max<people).ThenBy(b=>b.price);
  return string.Join("\r\n",q.Take(6).Select(b=>b.Summary()+(b.max<people?"  偏挤":"")));
 }
}
partial class Dive{
 Form ops; TabControl deck;PictureBox chart;CheckBox closeRange;
 TextBox roster,brief,contacts,plan80;Label line80;
 ComboBox region;bool hot80;string[][] radar=new string[0][];
 IEnumerable<string[]> Rows(string key,int length){return radar.Where(r=>r.Length>=length&&r[0]==key);}
 T Add80<T>(Control p,T c,int x,int y,int w,int h)where T:Control{
  c.Bounds=new Rectangle(x,y,w,h);c.BackColor=Pane;c.ForeColor=Color.White;p.Controls.Add(c);return c;
 }
 Button B80(Control p,string s,int x,int y,int w,Action a){
  var b=Add80(p,p==quick10?(Button)new MarineButton{Text=s,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand}:new Button{Text=s,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand},x,y,w,37);
  b.FlatAppearance.BorderSize=0;b.ForeColor=Mint;b.Click+=delegate{try{a();}catch(Exception ex){MessageBox.Show(ops,ex.Message,"副舰长");}};return b;
 }
 TextBox Box80(Control p,int x,int y,int w,int h){return Add80(p,new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BorderStyle=BorderStyle.None,Font=new Font("Microsoft YaHei UI",10)},x,y,w,h);}
 ComboBox Pick80(Control p,int x,int y,int w,string[] choices){
  var b=Add80(p,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},x,y,w,32);b.Items.AddRange(choices);b.SelectedIndex=0;return b;
 }
 void Open80(){
  if(ops!=null&&!ops.IsDisposed){if(ops.Visible&&ops.WindowState!=FormWindowState.Minimized)ops.Hide();else{ops.Show();ops.WindowState=FormWindowState.Normal;ops.Activate();Refresh80();}return;}
  BuildOps102();ops.Show();Refresh80();} void BuildOps102(){ops=new Form{Text="潜航助手 13.1   /   智能副舰长",ClientSize=new Size(914,586),Font=Font,AutoScaleMode=AutoScaleMode.None,BackColor=Ink,FormBorderStyle=FormBorderStyle.FixedSingle,StartPosition=FormStartPosition.CenterScreen,MaximizeBox=false};
  ops.FormClosing+=(o,e)=>{if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;ops.Hide();}};
  Txt(ops,"副舰长",18,7,126,51,Mint,18,true);line80=Txt(ops,"",148,9,658,47,Gray,9);line80.AutoEllipsis=true;
  var pin=Add80(ops,new CheckBox{Text="置顶"},813,16,80,30);pin.CheckedChanged+=delegate{ops.TopMost=pin.Checked;};
  deck=Add80(ops,new TabControl{SizeMode=TabSizeMode.Fixed,ItemSize=new Size(143,36)},16,62,882,508);
  foreach(var title in new[]{"战术图","船员与医疗","出航与任务","装备工坊","应急操作","方案与热键"})deck.TabPages.Add(new TabPage(title){BackColor=Ink,ForeColor=Color.White});
  var p=deck.TabPages[0];
  closeRange=Add80(p,new CheckBox{Text="舱室模式",Checked=true},12,12,105,32);closeRange.CheckedChanged+=delegate{chart.Invalidate();};
  Txt(p,"红 火灾 / 破口    蓝 积水    黄 低氧    绿 正常",130,12,404,32,Gray,9);
  chart=Add80(p,new PictureBox(),12,54,518,391);chart.Paint+=Paint80;
  contacts=Box80(p,544,14,316,430);
  p=deck.TabPages[1];roster=Box80(p,15,16,842,374);
  B80(p,"医疗百科",15,405,177,()=>Lookup80("医疗"));B80(p,"船员培养",204,405,177,()=>Lookup80("培养路线"));B80(p,"切换船员悬浮栏",395,405,214,ToggleCrew80);
  Txt(p,"仅游戏前台显示 · 再点关闭",621,403,244,39,Gray,9);
  p=deck.TabPages[2];brief=Box80(p,15,16,413,378);plan80=Box80(p,442,16,415,378);
  boatText901=Box80(p,442,16,415,378);boatText901.Visible=false;
  B80(p,"返回任务",300,406,128,()=>SelectBoat901(false));
  B80(p,"定位物资",15,406,130,()=>{if(center==null||!center.Visible)ToggleCenter();Page70(1);center.Activate();});
  B80(p,"战役路线",157,406,132,()=>Lookup80("战役路线"));
  region=Pick80(p,443,409,202,new[]{"前期  ·  T1 起","中期  ·  T2 起","后期  ·  T3"});region.SelectedIndexChanged+=delegate{if(boatMode901)Recommend80();};
  B80(p,"按资金和人数选艇",656,405,200,Recommend80);
  p=deck.TabPages[4];Txt(p,"单次操作    /    完成后无法用「全部关闭」撤销",21,14,810,42,Gold,12,true);
  int[] actions={41,4,8,14,42,44,34,35,16};
  string[] labels={"修复主艇设备","修补船体破口","排水（含压载舱）","治疗全体船员","补满已装弹药箱","扑灭主艇火源","水平加速","水平刹车","关闭持续修改"};
  for(int i=0;i<actions.Length;i++){int j=i;B80(p,labels[i],21+i%3*278,69+i/3*52,265,()=>Act80(actions[j]));}
  Txt(p,"助推增量倍率",22,235,168,37,Mint,11,true);
  power80=Add80(p,new NumericUpDown{Minimum=0.5M,Maximum=3,DecimalPlaces=1,Increment=0.1M,Value=boost80/10M},200,238,100,36);
  power80.ValueChanged+=delegate{boost80=(int)(power80.Value*10);if(n11!=null&&!n11.IsDisposed&&n11.Value!=boost80)n11.Value=boost80;Save80();};
  Txt(p,"影响巡航和单次加速的水平增量，保留原安全速度上限。",320,231,538,46,Gray,10);
  Txt(p,"补弹只恢复主艇原版电磁炮、连射炮、破片炮和脉冲激光装弹器内匹配的弹药箱耐久。\n空槽和轨道炮需到物品库取弹，手动装入。排水会改变浮力，先检查上方空间。",22,293,822,81,Gray);
  response80=Txt(p,"",22,382,820,59,Gold);
  SetupShop(deck.TabPages[3]);Options80(deck.TabPages[5]);
  deck.SelectedIndexChanged+=delegate{Refresh80();};WindowFit102.FitPanel102(ops);
 }
 Label response80;NumericUpDown power80;int boost80=10;
 bool Ready80(){return v!=null&&v.ReadInt32(0)==3&&sweepId!=0&&(v.Capacity<5310068||v.ReadInt32(5310064)==0||v.ReadInt32(5310064)==v.ReadInt32(156))&&(DateTime.UtcNow-scanAt).TotalSeconds<5;}
 void Act80(int k){if(k==44){Rescue10(4);response80.Text=note90;return;}
  if(k==16){SendAction(k);return;}
  if(!Ready80()||queue.Count!=0||v.ReadInt32(8)!=0||v.ReadInt32(52)!=0){response80.Text="等待单人战役就绪，或等上一条操作结束。";return;}
  SendAction(k);response80.Text="已请求操作，等待游戏回执。";
 }
 void Lookup80(string term){OpenManual();book.Lookup(term);}
 TextBox boatText901;bool boatMode901;
 void SelectBoat901(bool on){
  boatMode901=on;plan80.Visible=!on;boatText901.Visible=on;
  if(on)boatText901.BringToFront();else plan80.BringToFront();
 }
 void Recommend80(){
  SelectBoat901(true);
  if(!Ready80()){boatText901.Text="请连接单人战役后再按当前资金选艇。";return;}
  if(book==null||book.IsDisposed)book=new Manual(dir);
  int money=v.ReadInt32(16),crew=Num(Rows("S",3).First()[2]);
  string text=book.Candidates(money,crew,region.SelectedIndex+1);
  boatText901.Text="预算 "+money+" MK    同队 "+crew+" 人\r\n静态基础价，不含折扣、声望和哨站供应限制。\r\n\r\n"+(text==""?"当前条件没有匹配。考虑增加船员或资金。":text)+"\r\n\r\n换艇前确认深度、武器、物资转移和人员岗位。";
 }
 static string Care(string[] a){
  var s=a[7].ToLowerInvariant();var list=new List<string>();
  if(Num(a[4])<40||a[3]=="1")list.Add("先撤至有氧处，检查氧源和呼吸，必要时急救复苏");
  if(s.Contains("bleed"))list.Add("定位出血肢体，先用绷带止血");
  if(Num(a[5])>8)list.Add("止血后检查失血，按游戏提示补生理盐水或血袋");
  if(s.Contains("burn"))list.Add("处理烧伤，查看抗生素软膏说明");
  if(s.Contains("husk"))list.Add("隔离并检查感染阶段，查萼形虫净");
  if(s.Contains("damage")||s.Contains("trauma")||s.Contains("wound"))list.Add("检查受伤部位，核对吗啡适用性及过量风险");
  return string.Join("。",list.ToArray());
 }
 static string Role80(string job){
  if(job.Contains("医"))return "先稳住医疗技能，兼顾远征急救";
  if(job.Contains("电"))return "优先电气维修和供电管理";
  if(job.Contains("机"))return "机械维修、制造和打捞";
  if(job.Contains("安全")||job.Contains("安保"))return "炮术与登艇防御";
  if(job.Contains("长"))return "驾驶、指挥与船员增益";
  return "补齐缺员岗位，先练维修和急救";
 }
 static string Steps80(string t){
  if(t.Contains("矿"))return "① 备切割器、氧气和收纳箱\r\n② 稳艇后按标记出舱，确认矿种再切割\r\n③ 带回要求数量并检查任务计数";
  if(t.Contains("沉船")||t.Contains("打捞")||t.Contains("遗迹"))return "① 备潜水服、备用氧和武器\r\n② 停在外围留人看艇，标记入口再探索\r\n③ 按目标取回物资或记录，清点后返航";
  if(t.Contains("信标"))return "① 携燃料棒和维修工具登站\r\n② 修复破损、供电与声呐，确认信标启动\r\n③ 留意来袭生物，撤离时保持站点运作";
  if(t.Contains("猎")||t.Contains("杀")||t.Contains("巢"))return "① 检查弹药与电容，安排修理手\r\n② 让目标进入交叉火力，保持距离\r\n③ 核实击杀或巢穴目标再撤离";
  if(t.Contains("运输")||t.Contains("护送"))return "① 核对乘客和货物位置\r\n② 保持舱氧，保护货舱，避免拆封\r\n③ 到任务指定地点对接并查看结算";
  return "① 核对任务说明、地图和目的地\r\n② 检查潜水服、供电和武器，再解除对接\r\n③ 完成后核对任务状态再进站";
 }
 static string Bearing80(string[] r){
  double x=Num(r[2]),y=Num(r[3]);int deg=(int)Math.Round(Math.Atan2(x,y)*180/Math.PI);
  return r[1]+"  "+((deg+360)%360)+"°  "+Math.Round(Math.Sqrt(x*x+y*y)/100,1)+" m"+(r[0]=="D"?"    HP "+r[4]+"/"+r[5]:"");
 }
 void Refresh80(){
  if(ops==null||ops.IsDisposed||!ops.Visible)return;
  line80.Text=summary70;
  var a=Rows("S",9).FirstOrDefault();
  chart.Invalidate();
  if(a==null){SelectBoat901(false);boatText901.Clear();task80="";if(craft80!=null)Craft80(false);contacts.Text=roster.Text=brief.Text=plan80.Text="等待单人战役数据。";return;}
  contacts.Text="艇心为原点   上 0°   右 90°\r\n红点 敌对   黄点 生物   青点 资源 / 地标\r\n\r\n"+string.Join("\r\n",Rows("D",7).Concat(Rows("R",4)).OrderBy(r=>Math.Abs((long)Num(r[2]))+Math.Abs((long)Num(r[3]))).Select(Bearing80));
  var crew=Rows("C",11).OrderByDescending(c=>c[3]=="1").ThenBy(c=>Num(c[9])).ToArray();
  var people=string.Join("\r\n\r\n",crew.Select(c=>c[1]+"    "+c[8]+"    "+c[2]+"    HP "+c[9]+"/"+c[10]+"    氧 "+c[4]+"    失血 "+c[5]+(c[3]=="1"?"    昏迷":"")+"\r\n"+(c[6]==""?"未检出明显状态":c[6])+"  "+Care(c)+"\r\n岗位建议    "+Role80(c[8])));
  if(roster.Text!=people)roster.Text=people;
  var t=(a[3]+" "+a[4]).Trim();
  var rods=Rows("P",3).ToArray();string fuel80=rods.Length==0?"未检测到原版堆内燃料棒":string.Join("、",rods.Select(r=>r[1]+" "+r[2]+"%"));var out80=crew.Where(c=>c[2]=="舱室未知").Select(c=>c[1]).ToArray();
  brief.Text="堆内燃料    "+fuel80+"\r\n"+(out80.Length>0?"请核对位置    "+string.Join("、",out80)+"\r\n":"")+"下一步    "+next70+"\r\n\r\n出航检查    "+(faults.Count+shortages+crew.Count(c=>c[3]=="1"))+" 项待确认\r\n"+string.Join("\r\n",faults.Concat(stock.Where(n=>n.rank==0)).Select(n=>n.title).Concat(crew.Where(c=>c[3]=="1").Select(c=>"昏迷  "+c[1])))+"\r\n\r\n人工确认    人员到齐、氧瓶充足、反应堆供电、装弹与电容。";
  if(t!=task80)SelectBoat901(false);
  if(t!=task80||plan80.Text==""||plan80.Text.StartsWith("等待")){task80=t;plan80.Text="任务提示    "+t+"\r\n\r\n"+Steps80(t)+"\r\n\r\n按任务文字匹配，请以游戏目标为准。";}
 }
 string task80="";
 void Paint80(object o,PaintEventArgs e){
  var g=e.Graphics;int w=chart.Width,h=chart.Height;
  if(closeRange.Checked){
   var all=Rows("H",11).ToArray();if(all.Length==0)return;
   float left=all.Min(r=>Num(r[2])-Num(r[4])/2f),top=all.Min(r=>-Num(r[3])-Num(r[5])/2f);
   float scale=Math.Min((w-16)/Math.Max(1,all.Max(r=>Num(r[2])+Num(r[4])/2f)-left),(h-16)/Math.Max(1,all.Max(r=>-Num(r[3])+Num(r[5])/2f)-top));
   foreach(var r in all){
    var rect=new RectangleF(8+(Num(r[2])-Num(r[4])/2f-left)*scale,8+(-Num(r[3])-Num(r[5])/2f-top)*scale,Math.Max(1,Num(r[4])*scale-1),Math.Max(1,Num(r[5])*scale-1));
    var color=Num(r[8])>0||r[10]=="1"?Color.Firebrick:r[9]=="1"?Color.SlateGray:Num(r[6])>=25?Color.SteelBlue:Num(r[7])<30?Color.DarkGoldenrod:Color.Teal;
    using(var brush=new SolidBrush(color))g.FillRectangle(brush,rect);
    if(rect.Width>30&&rect.Height>16)TextRenderer.DrawText(g,r[1]+" "+r[6]+"%",Font,Rectangle.Round(rect),Color.White,TextFormatFlags.EndEllipsis|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine);
   }
   g.DrawString("数字为积水比例   灰色为湿舱",Font,Brushes.White,8,h-26);return;
  }
  int range=Rows("R",4).Any()?400:150;
  float k=(h/2-22)/(100f*range);
  for(int i=1;i<=4;i++){int r=(h/2-22)*i/4;g.DrawEllipse(Pens.SlateGray,w/2-r,h/2-r,r*2,r*2);}
  g.FillRectangle(Brushes.White,w/2-4,h/2-3,8,6);g.DrawString("外圈 "+range+" m",Font,Brushes.White,6,5);
  foreach(var r in Rows("R",4).Concat(Rows("D",7))){
   float x=w/2+k*Num(r[2]),y=h/2-k*Num(r[3]);g.FillEllipse(r[0]=="R"?Brushes.Turquoise:r[6]=="1"?Brushes.Tomato:Brushes.Gold,x-4,y-4,8,8);
   if(r[0]=="D"||r[1]=="沉船"||r[1]=="遗迹")g.DrawString(r[1],Font,Brushes.White,x+5,y);
  }
 }
}




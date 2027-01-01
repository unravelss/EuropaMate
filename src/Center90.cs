using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
partial class Dive {
 Form center;
 Button[] tabs70=new Button[5];
 Button restore70,capture70,folder70,wiki70,refresh70;
 Label overview,caption,foot70,section;
 ListBox menu70; TextBox query70,body70;
 int stale80;int page70;bool hot70,started70;
 string backupState="启动游戏前和运行中自动检查本地单人存档";
 VoyageVault vault=VoyageVault.Default();
 DateTime checkAt,scanAt;
 BackgroundWorker backupTask;
 void Start70(){
  started70=true;
  hot70=RegisterHotKey(Handle,22,0x4003,0x4B);
  if(!hot70)centerButton.Text="航行中心";
  Capture70(false);
 }
 void Stop70(){
  started70=false;
  if(hot70)UnregisterHotKey(Handle,22);
  if(center!=null)center.Dispose();
 }
 Button centerButton;
 void Setup70(){
  Btn("副舰长  Ctrl+Alt+V",269,17,163,Open80).ForeColor=Mint;centerButton=Btn("航行中心",159,17,104,ToggleCenter);centerButton.ForeColor=Gold;
  tray.ContextMenu.MenuItems.Add("航行中心与存档",delegate{ToggleCenter();});
 }
 bool Working{get{return backupTask!=null&&backupTask.IsBusy;}}
 string SafeBackup(bool manual){try{return vault.Capture(manual);}catch(Exception e){return "备份检查失败  "+e.Message;}}
 void BeforeLaunch(){
  if(Working)throw new IOException("正在备份，请在备份完成后启动。");
  backupState=SafeBackup(false);
  if(backupState.Contains("失败")||backupState.Contains("未备份")){
   if(MessageBox.Show(this,Install.English?"Some saves have no new backup. Launch anyway?":backupState+"\r\n部分存档没有新备份，仍然启动游戏？","EuropaMate",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)throw new IOException("已取消启动。");
  }
  checkAt=DateTime.UtcNow.AddSeconds(45);
 }
 void Capture70(bool manual){
  if(Working)return;
  checkAt=DateTime.UtcNow.AddSeconds(45);
  backupTask=new BackgroundWorker();backupState="正在检查本地单人存档…";
  backupTask.DoWork+=(s,e)=>{e.Result=SafeBackup(manual);};
  backupTask.RunWorkerCompleted+=(s,e)=>{
   if(IsDisposed||!started70)return;
   backupState=e.Error==null?(string)e.Result:e.Error.Message;
   if(center!=null&&center.Visible&&page70==4)Populate70();
  };
  backupTask.RunWorkerAsync();
  if(center!=null&&center.Visible&&page70==4)Populate70();
 }
 void Restore70(){
  var c=menu70.SelectedItem as VoyageVault.Copy;if(c==null||Working)return;
  if(VoyageVault.Running()){MessageBox.Show(center,"请先完全退出潜渊症。");return;}
  if(MessageBox.Show(center,"将恢复 "+c.name+"\r\n备份时间 "+c.time.ToString("yyyy-MM-dd HH:mm:ss")+"\r\n\r\n当前版本会先备份。确认替换本地存档？","确认恢复",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
  vault.Restore(c);backupState="已核对并恢复 "+c.name;Populate70();
 }
 Button Nav(string text,int x,int y,int w,Action call){
  var b=new Button{Bounds=new Rectangle(x,y,w,38),Text=text,BackColor=Pane,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};
  b.FlatAppearance.BorderSize=0;b.Click+=delegate{try{call();}catch(Exception e){MessageBox.Show(center,e.Message,"航行中心");}};center.Controls.Add(b);return b;
 }
 void ToggleCenter(){
  if(center==null)BuildCenter();
  if(center.Visible&&center.WindowState!=FormWindowState.Minimized){center.Hide();return;}
  center.WindowState=FormWindowState.Normal;center.Show();center.Activate();Populate70();
 }
 void BuildCenter(){
  center=new Form{Text="潜航助手 13.0    /    航行中心",ClientSize=new Size(882,574),FormBorderStyle=FormBorderStyle.FixedSingle,StartPosition=FormStartPosition.CenterScreen,MaximizeBox=false,BackColor=Ink,Font=new Font("Microsoft YaHei UI",10),AutoScaleMode=AutoScaleMode.None,KeyPreview=true};
  center.FormClosing+=(s,e)=>{if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;center.Hide();}};
  center.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)center.Hide();};
  Txt(center,"航行中心",22,12,155,47,Mint,18,true);
  overview=Txt(center,"",183,14,676,44,Gray,10,true);
  string[] labels={"下一步","物资盘点","故障诊断","附近生物","存档备份"};
  for(int i=0;i<labels.Length;i++){int j=i;tabs70[i]=Nav(labels[i],24+i*168,70,161,()=>Page70(j));}
  section=Txt(center,"",23,123,119,30,Gray,10,true);
  query70=new TextBox{Bounds=new Rectangle(144,125,238,28),BackColor=Pane,ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle};
  center.Controls.Add(query70);query70.TextChanged+=delegate{Populate70();};
  menu70=new ListBox{Bounds=new Rectangle(24,166,358,326),BackColor=Pane,ForeColor=Color.White,BorderStyle=BorderStyle.None,IntegralHeight=false,HorizontalScrollbar=true,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=32};
  menu70.DrawItem+=(s,e)=>{
   if(e.Index<0||e.Index>=menu70.Items.Count)return;
   var item=menu70.Items[e.Index];var note=item as Note;
   bool sel=(e.State&DrawItemState.Selected)!=0;
   using(var brush=new SolidBrush(sel?Mint:Pane))e.Graphics.FillRectangle(brush,e.Bounds);
   TextRenderer.DrawText(e.Graphics,item.ToString(),menu70.Font,new Rectangle(e.Bounds.X+6,e.Bounds.Y,346,32),sel?Ink:note!=null&&note.rank==0?Gold:Color.White,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine);
  };
  center.Controls.Add(menu70);menu70.SelectedIndexChanged+=delegate{Details70();};
  caption=Txt(center,"",406,119,450,39,Gold,12,true);caption.AutoEllipsis=true;
  body70=new TextBox{Bounds=new Rectangle(412,166,444,264),ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BackColor=Ink,ForeColor=Color.White,Font=new Font("Microsoft YaHei UI",11),BorderStyle=BorderStyle.None};
  center.Controls.Add(body70);
  wiki70=Nav("查询对应百科",410,454,188,()=>{var n=menu70.SelectedItem as Note;if(n!=null){OpenManual();book.Lookup(n.term);}});
  refresh70=Nav("物品库",609,454,244,()=>{var n=menu70.SelectedItem as Note;if(depot==null||!depot.Visible)ToggleDepot();else depot.Activate();if(n!=null){filter.SelectedIndex=0;search.Text=n.term;search.SelectAll();}});
  capture70=Nav("立即备份",410,454,132,()=>Capture70(true));
  restore70=Nav("恢复所选",551,454,134,Restore70);
  folder70=Nav("打开备份目录",694,454,159,()=>{Directory.CreateDirectory(vault.storage);Process.Start(new ProcessStartInfo(vault.storage){UseShellExecute=true});});
  foot70=Txt(center,"",24,501,834,63,Gray,9);foot70.AutoEllipsis=true;
  Page70(0);WindowFit102.FitPanel102(center);
 }
 void Page70(int page){
  page70=page;
  for(int i=0;i<5;i++){tabs70[i].BackColor=i==page?Mint:Pane;tabs70[i].ForeColor=i==page?Ink:Color.White;}
  query70.Clear();menu70.SelectedIndex=-1;Populate70();
 }
 string CurrentKey(object x){var n=x as Note;var c=x as VoyageVault.Copy;return n!=null?n.key:c!=null?c.path:"";}
 bool updating70;
 void Populate70(){
  if(center==null||center.IsDisposed)return;
  bool saves=page70==4;
  overview.Text=saves?"本机单人战役    ·    自动检查已开启    ·    退出游戏后可恢复":summary70;
  section.Text=saves?"筛选存档":"筛选条目";
  capture70.Visible=folder70.Visible=restore70.Visible=saves;
  capture70.Enabled=!Working;wiki70.Visible=!saves;refresh70.Visible=page70==1;
  if(!saves)foot70.Text=new[]{"建议按险情、附近生物、任务和补给更新。Ctrl + Alt + H 开关悬浮助手。","缺 / 备为可用数与建议数。下方明细可搜名称、舱室、容器或标识符。不会自动生成物品。","仅检查主艇。外壳破口、火情、积水、低氧及耐久不足会列在这里。","仅列已加载的非人类目标，排除我方。游戏未标记敌意时请先观察。"}[page70];
  else foot70.Text=backupState+"\r\n"+vault.storage;
  string keep=CurrentKey(menu70.SelectedItem),filter=query70.Text.Trim();
  var entries=new List<object>();
  if(saves){
   try{entries.AddRange(vault.List().Cast<object>());}catch(Exception e){foot70.Text=e.Message;}
  }else entries.AddRange((page70==0?guide:page70==1?stock:page70==2?faults:beasts).Cast<object>());
  if(filter!="")entries=entries.Where(x=>(x.ToString()+" "+(x is Note?((Note)x).detail:"")).IndexOf(filter,StringComparison.OrdinalIgnoreCase)>=0).ToList();
  updating70=true;
  int scroll=menu70.TopIndex,idx=entries.FindIndex(x=>CurrentKey(x)==keep);
  menu70.BeginUpdate();menu70.Items.Clear();menu70.Items.AddRange(entries.ToArray());
  if(entries.Count>0){menu70.SelectedIndex=idx<0?0:idx;if(idx>=0&&scroll>=0&&scroll<entries.Count)menu70.TopIndex=scroll;}
  menu70.EndUpdate();updating70=false;Details70();
 }
 void Details70(){
  if(updating70)return;
  var n=menu70.SelectedItem as Note;var c=menu70.SelectedItem as VoyageVault.Copy;
  wiki70.Enabled=refresh70.Enabled=n!=null;restore70.Enabled=c!=null&&!Working;
  string detail;
  if(n!=null){caption.Text=n.title;detail=n.detail;}
  else if(page70==4){
   caption.Text=c==null?"本地存档备份":c.name;
   detail=(c==null?"":c.time.ToString("yyyy-MM-dd HH:mm:ss")+"    "+c.kind+"\r\n\r\n")+"助手打开时、启动游戏前和运行期间每 45 秒检查一次。只自动保存有变化的本地单人存档，每个存档达到 200 份后暂停自动新增。\r\n\r\n恢复前会校验所选备份，并保留当前版本。请先退出游戏。仅处理以下目录中的 .save 文件。\r\n\r\n"+vault.source;
  }else{
   caption.Text=query70.Text!=""?"没有匹配结果":sweepId==0?"等待航行数据":page70==2?"未发现所列异常":page70==3?"附近未检测到生物":"暂无条目";
   detail=query70.Text!=""?"缩短关键词，或清空筛选框。":sweepId==0?"从面板启动单机游戏，进入战役并等待角色物品栏出现。数据约每 1.3 秒更新。\r\n\r\n可先打开「存档备份」检查备份。":page70==2?"若设备不工作，仍需检查供电、接线、开关和耗材。":"目标可能尚未加载或位于扫描范围外。";
  }
  if(body70.Text!=detail)body70.Text=detail;
 }
 void ClearWatch(string msg){
  if(summary70==msg&&sweepId==0)return;
  radar=new string[0][];orderScan=-1;guide.Clear();stock.Clear();faults.Clear();beasts.Clear();summary70=msg;next70=focus70=alert70="";sweepId=shortages=0;Refresh80();
  if(center!=null&&center.Visible&&page70!=4)Populate70();
 }
 void WatchTick(bool ready){
  if(started70&&DateTime.UtcNow>=checkAt&&!Working)Capture70(false);
  if(!ready||v==null||v.Capacity<5242880){ClearWatch("等待单人战役");return;}
  v.Write(204,1);
  int size=v.ReadInt32(208),seq=v.ReadInt32(212);
  if(size<0){ClearWatch(size==-2?"本局数据量过大，暂不显示":"正在重试读取航行数据");return;}
  if(stale80!=0&&seq==stale80)return;if(seq==sweepId||size==0){if(sweepId!=0&&(DateTime.UtcNow-scanAt).TotalSeconds>5){stale80=sweepId;ClearWatch("数据已过期，等待更新");}return;}
  var data=ReadBlock(4194304,size,1048576);
  if(seq!=v.ReadInt32(212)||size!=v.ReadInt32(208))return;
  try{stale80=0;ParseWatch(data);sweepId=seq;scanAt=DateTime.UtcNow;Refresh80();}catch{ClearWatch("数据不完整，等待下次读取");return;}
  if(center!=null&&center.Visible&&page70!=4)Populate70();
 }
}








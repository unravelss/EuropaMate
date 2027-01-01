using System.IO.MemoryMappedFiles;using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Runtime.InteropServices;
using System.Text;

[assembly:System.Reflection.AssemblyVersion("13.1.0.0")]
partial class Dive : Form {
 static string[] names={"角色无敌","主艇无敌","完全治疗","修补破口","维护设备","充足氧气","战役资金","一键排水","潜水气瓶","焊接燃料","便携电池","反应堆燃料","全员保护","全员治疗","新手预设","全部关闭","舱壁透视","全亮夜视","舰艇广角","稳定镜头","远距声呐","自动灭火","主艇蓄电","压载防护","自主供氧","清晰视野","快速醒神","维持血量","碰撞保护","近景放大","角色经验","天赋点数","巡航助推","一键加速","水平制动","角色升一级","船壳升级","引擎升级","水泵升级","加工升级"};
 static string[] tips={"跟随当前操控角色","保护主艇船体","清除当前角色伤病","修复主艇墙体","主艇可维修设备满耐久","主艇舱室，不含气瓶","每次 +10,000","含压载舱，会使艇上浮","随身及潜水装备内","随身及焊接工具内","随身及工具内的电池","主艇原版堆内燃料棒","存活人类船员，含自己","清除存活船员伤病","增加六项保护和补给","停止所有持续功能","取消视线遮挡","关闭暗光渲染","在舰桥调节广角倍率","取消相机震动","在舰桥调节声呐范围","清除主艇舱室火源","蓄电池和超级电容充电","预防新压载舱菌群侵染","持续补充当前角色氧气","减弱模糊、扭曲和色差","持续清理击晕值","清零失血值，伤口仍在","降低撞击伤害风险","提高滚轮放大上限","基础 +500，可受加成","额外 +1，上限 100","顺向推进，按舰桥设置限速","航行中水平速度加一档","关闭助推并清零水平速度","当前角色到下一级经验线","耐久强化排入一级","最大推力排入一级","最大流量排入一级","加工速度排入一级"};
 static string Key(int i){return i>=35?"仅面板":i>=32?"Ctrl+Alt+"+(i-31):i>=24?"Ctrl+小键盘"+(i-23):(i<8?"":i<16?"Ctrl+Shift+":"Ctrl+")+"F"+(i%8+4);}
 static string dir=Install.Find();
 MemoryMappedFile map;
 MemoryMappedViewAccessor v;
 Process game;
 Button[] switches=new Button[40];
 bool[] down=new bool[19];
 CheckBox shortcuts;
 int beat,flash;
 DateTime until;
 [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr handle,out uint id);
 Button tab3;
 Panel extras;
 Label stats;
 int pulse;
 DateTime last;
 System.Collections.Generic.Queue<Tuple<int,int>> queue=new System.Collections.Generic.Queue<Tuple<int,int>>();
 void Disconnect(){start10=null;lastResult103="已断开，等待本次操作反馈";if(refreshReceipt103!=null)refreshReceipt103();if(quick10!=null&&!quick10.IsDisposed)quick10.Hide();End90();menu90=was90=false;seq90=hoverSeq=0;frame=new string[0][];watchId=watchName="";layers&=~16;stale80=0;ClearWatch("等待单人战役");ResetTools();queue.Clear();flash=0;pulse=0;
  if(v!=null){v.Write(4,-1);v.Dispose();v=null;}
  if(map!=null){map.Dispose();map=null;}
  if(game!=null){game.Dispose();game=null;}
 }
 void Launch(){
  if(Process.GetProcessesByName("Barotrauma").Length!=0)throw new Exception(Install.English?"Close the game first, then launch it here.":"请先正常退出已运行的游戏，再从这里启动。");
  if(Process.GetProcessesByName("steam").Length==0)throw new Exception(Install.English?"Open Steam and sign in first.":"请先打开 Steam 并登录。");
  string dll=Path.Combine(Application.StartupPath,"DiveBridge.dll");
  if(!File.Exists(dll))throw new Exception(Install.English?"Keep DiveBridge.dll next to EuropaMate.exe.":"请将 DiveBridge.dll 与助手放在同一目录。");
  if(System.Reflection.AssemblyName.GetAssemblyName(dll).Version.ToString()!="13.1.0.0")throw new Exception(Install.English?"Use the matching build of DiveBridge.dll.":"请使用与助手同版本的 DiveBridge.dll。");
  if(System.Reflection.AssemblyName.GetAssemblyName(Path.Combine(dir,"Barotrauma.dll")).Version.ToString()!="1.15.41.0")throw new Exception(Install.English?"Game version changed. A compatible build is required.":"游戏版本变化，需要更新助手。");
  BeforeLaunch();Disconnect();
  string id="Local\\Dive_"+Guid.NewGuid().ToString("N");
  map=MemoryMappedFile.CreateNew(id,5439488);v=map.CreateViewAccessor();
  var start=new ProcessStartInfo(Path.Combine(dir,"Barotrauma.exe")){UseShellExecute=false,WorkingDirectory=dir};
  string prev=Environment.GetEnvironmentVariable("DOTNET_STARTUP_HOOKS");
  if(!String.IsNullOrEmpty(prev))start.EnvironmentVariables["DIVE_PREVIOUS"]=prev;
  start.EnvironmentVariables["DOTNET_STARTUP_HOOKS"]=dll+(String.IsNullOrEmpty(prev)?"":";"+prev);
  start.EnvironmentVariables["DIVE_PANEL_ID"]=id;
  try{game=Process.Start(start);}catch{Disconnect();throw;}
 }
 void SendAction(int k){
  if(k==16){armed=-1;menu90=false;StopAuto13();if(v!=null&&v.Capacity>=5315000)v.Write(5310072,0);}
  if(v==null)return;int state=v.ReadInt32(0);if(state!=3&&!(state==5&&k==16))return;if(k!=16&&(v.ReadInt32(52)!=0||v.ReadInt32(8)==16)){Notice90("正在停止修改，请稍候");return;}
  if(k==16){
   queue.Clear();flash=0;v.Write(52,1);if(state==3)v.Write(8,16);return;
  }
  if(queue.Count<16)queue.Enqueue(Tuple.Create(k,Environment.TickCount));else{Receipt103("操作队列已满，未提交");}
 }
 readonly bool[] registered=new bool[35];
 bool listening;
 void BindGameKeys(bool enable){
  if(listening==enable)return;
  listening=enable;
  for(int i=0;i<35;i++){
   if(enable){
    uint mods=i>=32?3u:i<8?0u:i<16?6u:2u;
    registered[i]=RegisterHotKey(Handle,100+i,0x4000u|mods,(uint)(i>=32?49+i-32:i<24?115+i%8:97+i%8));
   }else if(registered[i]){UnregisterHotKey(Handle,100+i);registered[i]=false;}
  }
 }
 void RefreshState(){
  if(game!=null&&game.HasExited){Disconnect();checkAt=DateTime.MinValue;}
  int state=v==null?0:v.ReadInt32(0);
  if(v!=null){
   int p=v.ReadInt32(48);
   if(p!=pulse){pulse=p;last=DateTime.UtcNow;}
   if(state==3&&(DateTime.UtcNow-last).TotalSeconds>3)state=4;
  }
  bool ready=state==3;
  if(!ready){queue.Clear();flash=0;}
  if(state==4&&v.ReadInt32(8)!=0&&v.ReadInt32(8)!=16)v.Write(56,1);
  if(v!=null){v.Write(4,++beat);int k=v.ReadInt32(20);if(k!=0&&ready){Receipt103(Result103(k));flash=k>0&&v.Capacity>=5310048&&v.ReadInt32(5310040)!=0&&v.ReadInt32(5310040)!=v.ReadInt32(156)?0:k;until=DateTime.Now.AddSeconds(1.2);v.Write(20,0);}}
  status.ForeColor=ready?Mint:state<0?Gold:Gray;status.Text=ready?(v.ReadInt32(196)==1?"游戏已暂停  ·  ":"战役已连接  ·  ")+v.ReadInt32(16).ToString("N0")+" MK":state==7?"读档中，等待进入游戏":state==5?"等待角色就绪":state==6?"面板重连中":state==4?"等待游戏响应":state<0?"模块异常，请重启":state==2?"等待单人战役":state==1?"模块已载入":game==null?"未连接游戏":"游戏启动中";
  install.Enabled=game==null;Pulse11(ready);Pulse12(ready);
  info.Text=(hot?"Ctrl + Alt + Home  面板":"双击托盘图标打开")+"    ·    "+(bookHot?"Ctrl + Alt + G  手册":"点「游戏百科」查攻略")+"    ·    "+(ready?"Ctrl+Alt+"+menuKey103+" 快捷菜单":"Ctrl+Alt+F 搜索");
  uint pid;GetWindowThreadProcessId(GetForegroundWindow(),out pid);
  bool listen=ready&&shortcuts.Checked&&game!=null&&pid==game.Id;
  BindGameKeys(listen);int flags=(ready||state==5)?v.ReadInt32(12):0;
  bool ctrl=Held(17),shift=Held(16),alt=Held(18)||Held(91)||Held(92);
  int count=0;
  for(int i=0;i<40;i++){
   if(i<8){
    bool press=Held(115+i);
    int slot=i+(ctrl?(shift?8:16):0);if(press&&!down[i]&&listen&&!alt&&(!shift||ctrl)&&!registered[slot])SendAction(mapping[slot]+1);
    bool num=Held(97+i);
    if(num&&!down[8+i]&&listen&&ctrl&&!alt&&!shift&&!registered[24+i])SendAction(mapping[i+24]+1);
    down[8+i]=num;
    down[i]=press;
    if(i<3){
     bool digit=Held(49+i);
     if(digit&&!down[16+i]&&listen&&ctrl&&Held(18)&&!shift&&!Held(91)&&!Held(92)&&!registered[32+i])SendAction(mapping[32+i]+1);
     down[16+i]=digit;
    }
   }
   bool toggle=i==32||i<32&&((7987|0x3fff0000)&(1<<i))!=0;
   bool active=ready&&(i==32?v.ReadInt32(100)==1:toggle?(flags&(1<<i))!=0:flash==i+1&&DateTime.Now<until);
   var b=switches[i];b.Enabled=ready||(i==15&&state==5);
   b.Text=toggle?(active?"已开启  ●":"已关闭  ○"):(active?"已执行":"执行一次");
   if(state==5&&i<32&&toggle&&(flags&(1<<i))!=0)b.Text="暂停 · 待恢复";if(toggle&&active)count++;
   if(ready&&i==0&&!active&&(flags&4096)!=0)b.Text="全员保护中";
   if(active&&i>=8&&i<=11)b.Text="已开 · "+v.ReadInt32(32+(i-8)*4)+" 件";
   if(active&&(i==20||i==22))b.Text="已开 · "+v.ReadInt32(i==20?68:72)+" 台";
   if(active&&i>=30&&i<32&&v.ReadInt32(76)<0)b.Text="无目标或已满";
   if(ready&&i>=32&&flash==i+1&&DateTime.Now<until){
    int r=v.ReadInt32(108);
    if(r!=1)b.Text=r==2?"已排队 +1":r==-1?"需在艇内离港":r==-2?"暂不可升级":r==-4?"已达上限":r==-5?"查推力或速度":"未执行";
   }
   b.BackColor=active?Mint:LineBlue;b.ForeColor=active?Ink:Color.White;
  }
  hintLine.Text=(ready?(v.ReadInt32(104)==1?"成就标记已禁用":"未见禁用标记，成就未保证"):"成就状态待连接")+"  ·  升级可写入存档  ·  排水影响浮力";Coach(ready);ToolsTick(ready,game!=null&&pid==game.Id);Tick13(ready);stats.Text=state==5?"角色暂不可控，持续功能暂停。切回角色后自动恢复，可到「补给船员」点「全部关闭」。":ready?String.Format("存活船员  {0}     昏迷  {1}     已开启  {2} 项",v.ReadInt32(24),v.ReadInt32(28),count):game!=null?"等待进入单人战役，连接后可在「补给船员」开启新手预设。":"先点左下角「启动单机游戏」进入单人战役，连接后可在「补给船员」开启新手预设。";
  if(ready&&queue.Count>0&&v.ReadInt32(20)==0&&v.ReadInt32(52)==0&&v.ReadInt32(56)==0&&v.ReadInt32(8)==0){
   while(queue.Count>0){var next=queue.Dequeue();if(unchecked((uint)(Environment.TickCount-next.Item2))>2500){Receipt103(Result103(-next.Item1));continue;}v.Write(60,next.Item2);v.Write(8,next.Item1);break;}
  }
 }
 static bool Held(int k){return (GetAsyncKeyState(k)&0x8000)!=0;}

 static Color Ink=Color.FromArgb(25,26,30),Pane=Color.FromArgb(38,40,46),Mint=Color.FromArgb(255,186,70),Gray=Color.FromArgb(207,208,215),Gold=Color.FromArgb(242,167,112);
 Label status,info;
 Button install,tab1,tab2;
 Panel keys,vision,career;
 Button tab4,tab5; Panel boost;Label hintLine;
 Manual book;
 bool bookHot;
 Label coach;
 CheckBox alerts;
 string topic="",previous="";
 DateTime nextTip;
 void Coach(bool ready){
  if(!ready){topic=previous="";coach.Text="航行提示   ·   连接单人战役后监测进水、火情、缺氧和失血";coach.ForeColor=Gray;return;}
  int water=v.ReadInt32(80),fire=v.ReadInt32(84),air=v.ReadInt32(88),blood=v.ReadInt32(92),oxygen=v.ReadInt32(96);
  topic="";string msg="未发现明显险情";
  if(oxygen<35){topic="喘不上气";msg="角色缺氧，检查面罩与气罐，撤到有氧舱";}
  else if(blood>=20){topic="失血";msg="角色失血，先止血，再检查是否需要补血";}
  else if(fire>0){topic="失火";msg="发现火情，先撤人隔离，带灭火器靠近";}
  else if(water>0){topic="进水沉底";msg="积水超过四分之一，穿防护服，查破口和水泵";}
  else if(v.ReadInt32(28)>0){topic="有人昏迷";msg="船员昏迷，先移到安全处检查呼吸";}
  else if(air>0){topic="喘不上气";msg="舱氧不足，查制氧机供电和通风";}
  coach.Text=String.Format("积水 {0}  火情 {1}  低氧 {2}   ·   {3}",water,fire,air,msg);
  coach.ForeColor=topic==""?Mint:Gold;
  if(topic!=""&&topic!=previous&&alerts.Checked&&tray.Visible&&DateTime.UtcNow>=nextTip){
   previous=topic;nextTip=DateTime.UtcNow.AddSeconds(30);
   try{tray.ShowBalloonTip(6000,"潜航助手 · 航行提示",msg+"。点击查看攻略。",ToolTipIcon.Warning);}catch(System.ComponentModel.Win32Exception){}
  }
  if(topic==""||!alerts.Checked||DateTime.UtcNow>=nextTip)previous=topic;
 }
 void HelpNow(){OpenManual();book.Lookup(topic==""?"航行提示":topic);}

 void OpenManual(){
  if(book==null||book.IsDisposed)book=new Manual(dir);
  book.Show();book.WindowState=FormWindowState.Normal;book.Activate();book.FindText();
 }
 void ToggleBook(){if(book!=null&&!book.IsDisposed&&book.Visible&&book.WindowState!=FormWindowState.Minimized)book.Hide();else OpenManual();}
 NotifyIcon tray=new NotifyIcon();
 Timer timer=new Timer();
 [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
 [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
 bool hot;
 Label Txt(Control c,string s,int x,int y,int w,int h,Color color,float size=10,bool bold=false){
  var l=new Label{Text=s,Bounds=new Rectangle(x,y,w,h),ForeColor=color,TextAlign=ContentAlignment.MiddleLeft,Font=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular),UseMnemonic=false};
  c.Controls.Add(l);return l;
 }
 Button Btn(string s,int x,int y,int w,Action a){
  var b=new MarineButton{Text=s,Bounds=new Rectangle(x,y,w,39),FlatStyle=FlatStyle.Flat,BackColor=Pane,ForeColor=Color.White,Cursor=Cursors.Hand};
  b.FlatAppearance.BorderSize=0;b.Click+=delegate{try{a();}catch(Exception e){MessageBox.Show(this,e.Message,"潜航助手");}RefreshState();};Controls.Add(b);return b;
 }
 void Page(int n){if(simple13!=null&&screen13>=0)SetSimple13(false);
  keys.Visible=n==0;extras.Visible=n==1;vision.Visible=n==2;career.Visible=n==3;boost.Visible=n==4;
  var tabs=new[]{tab1,tab2,tab3,tab4,tab5};pageTitle102.Text=tabs[n].Text;for(int j=0;j<5;j++){((MarineButton)tabs[j]).selected=n==j;tabs[j].Invalidate();}
 }
 void Toggle(){if(Visible && WindowState!=FormWindowState.Minimized)Hide();else{Show();WindowState=FormWindowState.Normal;Activate();}}
 protected override void WndProc(ref Message m){if(m.Msg==0x312&&m.WParam.ToInt32()>=71&&m.WParam.ToInt32()<=73){Key90(m.WParam.ToInt32());return;}if(m.Msg==0x312&&m.WParam.ToInt32()>=50&&m.WParam.ToInt32()<=57){Key90(m.WParam.ToInt32());return;}if(m.Msg==0x312&&m.WParam.ToInt32()>=100&&m.WParam.ToInt32()<135){
   uint pid;GetWindowThreadProcessId(GetForegroundWindow(),out pid);
   if(listening&&registered[m.WParam.ToInt32()-100]&&game!=null&&pid==game.Id&&shortcuts.Checked)SendAction(mapping[m.WParam.ToInt32()-100]+1);
   return;
  }
  if(m.Msg==0x312 && m.WParam.ToInt32()==17)Toggle();if(m.Msg==0x312&&m.WParam.ToInt32()==18)ToggleBook();if(m.Msg==0x312)ToolKey(m.WParam.ToInt32());base.WndProc(ref m);}
 Dive(){Load90();Load80();Load10();
  Text="EuropaMate 13.1  /  Barotrauma";Font=new Font("Microsoft YaHei UI",10);BackColor=Ink;
  AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(680,712);StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
  Icon=new Icon(typeof(Dive).Assembly.GetManifestResourceStream("dive.ico"));
  Txt(this,"潜航助手",24,13,172,43,Mint,20,true);

  status=Txt(this,"",440,20,230,35,Mint);
  tab1=Btn("驾驶救援",24,69,84,()=>Page(0));tab2=Btn("补给船员",112,69,84,()=>Page(1));tab3=Btn("视野舰艇",200,69,84,()=>Page(2));tab4=Btn("角色成长",288,69,84,()=>Page(3));tab5=Btn("加速升级",376,69,84,()=>Page(4));var read=Btn("游戏百科",464,69,84,OpenManual);read.ForeColor=Gold;
  var pin=new CheckBox{Text="窗口置顶",Bounds=new Rectangle(558,72,113,32),ForeColor=Gray};pin.CheckedChanged+=delegate{TopMost=pin.Checked;};Controls.Add(pin);
  keys=new Panel{Bounds=new Rectangle(24,119,632,363)};Controls.Add(keys);
  vision=new Panel{Bounds=keys.Bounds};Controls.Add(vision);career=new Panel{Bounds=keys.Bounds};Controls.Add(career);
  boost=new Panel{Bounds=keys.Bounds};Controls.Add(boost);extras=new Panel{Bounds=keys.Bounds};Controls.Add(extras);
  for(int i=0;i<40;i++){
   Panel row=new Panel{Bounds=new Rectangle(0,(i%8)*45,632,42),BackColor=Pane};(i<8?keys:i<16?extras:i<24?vision:i<32?career:boost).Controls.Add(row);
   var binding=Txt(row,i<35?Key(Array.IndexOf(mapping,i)):Key(i),10,0,134,42,Mint,9,true);if(i<35)keys80[i]=binding;Txt(row,names[i],148,0,109,42,Color.White,10,true);
   Txt(row,tips[i],257,0,219,42,Gray,9);int k=i+1;var b=Btn("",476,4,139,()=>{if(k<36||MessageBox.Show(this,names[k-1]+" 可永久改变战役进度。"+(k>=37?"本次将免费排入一级，由游戏结算。":"将修改当前角色经验。")+"全部关闭不会撤销。确认继续？","确认升级",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes)SendAction(k);});b.Height=34;row.Controls.Add(b);switches[i]=b;
  }
  stats=Txt(this,"",24,485,640,30,Color.White,10,true);
  hintLine=Txt(this,"成就未验证  ·  关闭不会撤销加钱、经验等修改  ·  排水影响浮力",24,516,640,29,Gold,9);
  install=Btn("启动单机游戏",24,560,189,Launch);install.BackColor=Mint;install.ForeColor=Ink;
  shortcuts=new CheckBox{Text="启用游戏内热键",Bounds=new Rectangle(230,560,158,39),ForeColor=Gray,Checked=true};Controls.Add(shortcuts);  Btn("收起",554,560,102,Hide);
  coach=Txt(this,"",24,602,535,29,Mint,9);coach.AutoEllipsis=true;
  var hint=Btn("查攻略",554,603,102,HelpNow);hint.Height=28;hint.ForeColor=Gold;
  alerts=new CheckBox{Text="险情通知",Bounds=new Rectangle(402,560,138,39),ForeColor=Gray,Checked=true};Controls.Add(alerts);
  tray.BalloonTipClicked+=delegate{HelpNow();};
  info=Txt(this,"",24,633,638,26,Gray,9);
  tray.Icon=Icon;tray.Text="潜航助手 · 双击显示或隐藏";tray.DoubleClick+=delegate{Toggle();};tray.ContextMenu=new ContextMenu();tray.ContextMenu.MenuItems.Add("显示 / 隐藏",delegate{Toggle();});tray.ContextMenu.MenuItems.Add("打开手册",delegate{OpenManual();});tray.ContextMenu.MenuItems.Add("退出助手",delegate{Close();});tray.Visible=true;
  Resize+=delegate{if(WindowState==FormWindowState.Minimized)Hide();};
  Setup70();SetupTools();var b10=Btn("航行设置",544,632,112,Desk10);b10.Height=26;b10.ForeColor=Mint;info.Width=515;tray.ContextMenu.MenuItems.Add("航行设置与模组",delegate{Desk10();});Shown+=delegate{Start70();RegisterTools();hot=RegisterHotKey(Handle,17,0x4003,0x24);bookHot=RegisterHotKey(Handle,18,0x4003,0x47);RefreshState();};
  FormClosed+=delegate{Close12();Close11();if(font103!=null)font103.Dispose();Stop70();CloseTools();timer.Stop();BindGameKeys(false);if(bookHot)UnregisterHotKey(Handle,18);if(book!=null&&!book.IsDisposed)book.Dispose();Disconnect();if(hot)UnregisterHotKey(Handle,17);tray.Dispose();};
  tray.ContextMenu.MenuItems.Add("舰桥工作台",delegate{Open11();});tray.ContextMenu.MenuItems.Add("新手陪玩与电路图",delegate{Open12();});Load103();Load11();Load12();MainDesign();timer.Interval=40;timer.Tick+=delegate{RefreshState();};timer.Start();Page(0);Home13(0);RefreshState();
 }
 [STAThread]static void Main(){
  Application.EnableVisualStyles();if(!Install.Check(dir))return;

  bool first;using(var mutex=new System.Threading.Mutex(true,"DiveLive602960",out first)){
  if(first)Application.Run(new Dive());else MessageBox.Show(Install.English?"The assistant is already running. Double-click the tray icon.":"潜航助手已经运行，请双击系统托盘图标。");}

 }
}









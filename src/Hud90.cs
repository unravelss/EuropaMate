using System;
using System.Windows.Forms;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Collections.Generic;
partial class Dive{
 [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h,out Rect90 rect);
 [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr h,ref Point point);
 struct Rect90{public int x,y,w,h;}
 class Sky90:Form{
  public Action<Graphics,Size> draw;
  public Sky90(){
   AutoScaleMode=AutoScaleMode.None;FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;
   BackColor=Color.Magenta;TransparencyKey=BackColor;StartPosition=FormStartPosition.Manual;
   DoubleBuffered=true;Opacity=.96;
  }
  protected override bool ShowWithoutActivation{get{return true;}}
  protected override CreateParams CreateParams{get{var cp=base.CreateParams;cp.ExStyle|=0x080800a0;return cp;}}
  protected override void OnPaint(PaintEventArgs e){if(draw!=null)draw(e.Graphics,ClientSize);}
 }
 int painted10=-1;Sky90 sky;
 int layers=1|4|8|128|256,seq90,menuIndex,armed=-1;
 DateTime received,expire90,until90;
 string note90="",watchId="",watchName="",hint90="",hintTitle="",curId="",curName="";
 int hoverSeq,armedWho10,viewPerson,armedCatalog;
 string[][] frame=new string[0][];
 bool menu90,visible90=true,was90;
 readonly uint[] hk90={0x54,0x20,0x37,0x38,0x39,0x50,0x46,0x52};
 bool[] bound90=new bool[8];
 string[] labels90={"生物与血条","同队船员","故障与破口","地标、任务和矿物","航行状态","指向物品提示","舱室小地图","追踪当前物品","追踪氧气罐","追踪焊接燃料","取消物品追踪","修复主艇设备","修补船体破口","排水（含压载舱）","全员治疗","补满已装弹药箱","扑灭主艇火源","生成出舱套装","生成医疗包","生成抢修包","角色无敌","拉远镜头","巡航助推","停止持续修改","组合救援","快速搜索","切换布局","低负载模式","收藏与常用追踪（不切窗口）","切换透视密度"};
 int[] bits90={1,2,4,8,128,256,512};
 string file90=Path.Combine(Install.Data,"layers130.txt");
 void Load90(){OreTable10();try{int m=int.Parse(File.ReadAllText(Inherit11(file90,"layers120.txt")));if(m>=0&&m<=1023)layers=m&943;}catch{}}
 void Save90(){try{Directory.CreateDirectory(Path.GetDirectoryName(file90));File.WriteAllText(file90,(layers&943).ToString());}catch{Notice90("当前设置仅本次生效");}}
 readonly uint[] default901={0x54,0x20,0x37,0x38,0x39,0x50,0x46,0x52};
 readonly uint[] backup901={0x59,0x30,0x34,0x35,0x36,0x4E,0x42,0x55};
 readonly string[] functions901={"隐藏","菜单","上一项","下一项","确认","翻页","搜索","救援"};
 bool[] attempted901=new bool[8];
 DateTime retry901;string conflict901="";
 int first901,next901,total901,displayed901;
 string KeyName901(int n){return hk90[n]==32?"空格":((char)hk90[n]).ToString();}
 bool TryBind901(int i,Func<uint,bool> register){
  hk90[i]=default901[i];
  if(register(hk90[i]))return true;
  if(!register(backup901[i]))return false;
  hk90[i]=backup901[i];return true;
 }
 string Conflicts901(){
  var issues=new List<string>();
  for(int i=0;i<8;i++)if(attempted901[i]){
   if(!bound90[i])issues.Add(functions901[i]+"键均被占用");
   else if(hk90[i]!=default901[i])issues.Add(functions901[i]+"改用 "+KeyName901(i));
  }
  return issues.Count==0?"":"Ctrl+Alt 热键冲突  ·  "+string.Join("，",issues);
 }
 void Bind90(bool active){BindDispatch12(active);
  bool retry=DateTime.UtcNow>=retry901,changed=false;
  for(int i=0;i<8;i++){
   bool want=active&&(i>=6||i<2||(i==5?next901!=0||first901!=0:menu90));
   if(!want){
    if(bound90[i])UnregisterHotKey(Handle,50+i);
    if(attempted901[i])changed=true;
    attempted901[i]=bound90[i]=false;hk90[i]=default901[i];continue;
   }
   if(bound90[i]||attempted901[i]&&!retry)continue;
   attempted901[i]=true;changed=true;
   bound90[i]=TryBind901(i,key=>RegisterHotKey(Handle,50+i,0x4003,key));
  }
  if(retry)retry901=DateTime.UtcNow.AddSeconds(3);
  if(!changed)return;
  string text=Conflicts901();
  if(text!=""&&text!=conflict901){
   Notice90(text);
   if(!visible90&&tray.Visible)try{tray.ShowBalloonTip(4000,"潜航助手",text,ToolTipIcon.Warning);}catch(System.ComponentModel.Win32Exception){}
  }
  if(active){menuKey103=bound90[1]?KeyName901(1):"不可用";findKey103=bound90[6]?KeyName901(6):"不可用";if(attempted901[5])pageKey103=bound90[5]?KeyName901(5):"不可用";lastConflict103=text==""?"本次未检测到冲突":text;}conflict901=text;
 }
 static Rectangle Fit901(List<Rectangle> used,int w,int h,int width,int height,int cx,int cy){
  int x0=Math.Max(6,Math.Min(w-width-6,cx-width/2)),y0=Math.Max(6,Math.Min(h-height-6,cy-42));
  int best=int.MaxValue;Rectangle selected=Rectangle.Empty;
  for(int ring=0;ring<=(h/32)+1;ring++){
   if(ring*32>best)break;
   for(int sign=1;sign>=-1;sign-=2){
    if(ring==0&&sign<0)continue;
    int y=y0+ring*32*sign;if(y<5||y+height>h-5)continue;
    for(int way=-1;way<=1;way+=2){
     int x=x0;
     for(int tries=0;tries<=used.Count;tries++){
      if(x<5||x+width>w-5)break;
      int cost=ring*32+Math.Abs(x-x0);if(cost>=best)break;
      var candidate=new Rectangle(x,y,width,height);bool hit=false;
      foreach(var taken in used){
       if(!candidate.IntersectsWith(taken))continue;
       x=way<0?taken.Left-width-3:taken.Right+3;hit=true;break;
      }
      if(!hit){selected=candidate;best=cost;break;}
     }
    }
   }
  }
  return selected;
 }


 void Notice90(string s){note90=s;until90=DateTime.UtcNow.AddSeconds(3);}
 void Track90(string id,string title){
  watchId=id;watchName=title;layers=id==""?layers&~16:layers|16;
  if(v!=null&&v.Capacity>=5373952){
   var b=Encoding.UTF8.GetBytes(id);v.Write(240,0);if(b.Length>0&&b.Length<=512){v.WriteArray(5308416,b,0,b.Length);v.Write(240,b.Length);}
   v.Write(5308928,unchecked(v.ReadInt32(5308928)+1));frame=new string[0][];first901=next901=0;
  }
  Notice90(id==""?"已清除追踪":"主艇追踪  ·  "+title);
 }
 void Key90(int id){
  uint pid;GetWindowThreadProcessId(GetForegroundWindow(),out pid);
  if(game==null||game.Id!=pid||v==null||v.ReadInt32(0)!=3||!shortcuts.Checked)return;
  if(id>=71&&id<=73){if(dispatchKeys12[id-71])Dispatch12(id-70);return;}if(id==57){pick103=false;visible90=true;if(!menu90||menuIndex!=24){armed=-1;menu90=true;menuIndex=24;}Choose90(24);return;}
  if(id==56){if(!returnPending103&&DateTime.UtcNow>=ignoreSearch103)Quick10();return;}if(id==55){first901=next901;drawn103=new Rectangle[0];return;}
  if(id==50){visible90=!visible90;menu90=false;armed=-1;if(!visible90&&sky!=null)sky.Hide();return;}
  if(id==51){pick103=false;visible90=true;menu90=!menu90;armed=-1;Bind90(true);return;}
  if(!menu90)return;if(pick103){PickKey103(id);return;}
  if(id==52||id==53){armed=-1;menuIndex=(menuIndex+labels90.Length+(id==52?-1:1))%labels90.Length;return;}
  if(id==54)Choose90(menuIndex);
 }
 void Choose90(int n){
  if(n==28){OpenPick103();return;}if(n==29){mode103=(mode103+1)%3;Save103();Notice90("透视密度  ·  "+new[]{"极简","标准","详细"}[mode103]);return;}if(n==25){Quick10();return;}
  if(n==26){Save10();profile10=(profile10+1)%3;layers=layouts[profile10].mask|(layers&16);Save10();Notice90("布局 "+(profile10+1));return;}
  if(n==27){low10=!low10;Save10();return;}
  if(n==23){SendAction(16);Notice90("已请求停止持续修改");return;}
  if(n<bits90.Length){first901=next901=0;layers^=bits90[n];Save10();return;}
  if(n==7){if(curId==""||v==null||v.ReadInt32(136)<=0||hoverSeq!=v.ReadInt32(188)){Notice90("先指向物品，等待名称出现");return;}Track90(curId,curName);}
  else if(n==8)Track90("oxygentank","氧气罐");
  else if(n==9)Track90("weldingfueltank","焊接燃料");
  else if(n==10)Track90("","");
  else{
   if(!Ready80()){Notice90("等待最新单人战役数据");return;}
   if(armed!=n||DateTime.UtcNow>expire90||armedWho10!=v.ReadInt32(156)||(n>=17&&n<=19&&armedCatalog!=v.ReadInt32(132))){armedCatalog=v.ReadInt32(132);armedWho10=v.ReadInt32(156);armed=n;expire90=DateTime.UtcNow.AddSeconds(4);return;}
   armed=-1;
   if(n==16||n==24){Rescue10(n==16?4:rescue10);return;}
   if(n>=17&&n<=19){
    if(!live||items==null||v.ReadInt32(132)!=version){Notice90("物品清单准备中，请稍后重试");return;}
    var ids=kits[n-17].Skip(1).ToArray();
    if(v.ReadInt32(140)!=0||ids.Any(x=>!items.Any(i=>i.id==x))){Notice90("队列忙或缺少本局物品");return;}
    if(!Submit(ids)){Notice90("生成请求未提交");return;}Notice90("请看物品生成回执");
   }else{
    int k=new[]{41,4,8,14,42,22,0,0,0,1,19,33}[n-11];
    if(k!=16&&(queue.Count>0||v.ReadInt32(8)!=0||v.ReadInt32(52)!=0)){Notice90("请等上一项操作完成");return;}
    SendAction(k);Notice90("已请求  ·  "+labels90[n]);
   }
  }
  menu90=false;
 }
 void End90(){HideTiles10(true);
  Bind90(false);if(sky!=null)sky.Dispose();sky=null;
 }
 bool FrameCurrent(){return v!=null&&v.Capacity>=5373952&&v.ReadInt32(5308936)==v.ReadInt32(156)&&v.ReadInt32(5308940)==v.ReadInt32(5308928);}
 DateTime hoverUntil12;void Tick90(bool ready,bool foreground){
  if(v==null||v.Capacity<5373952){BindDispatch12(false);return;}
  int receiver=v.ReadInt32(156);
  if(viewPerson!=receiver){viewPerson=receiver;pick103=false;armed=-1;menu90=false;frame=new string[0][];hoverSeq=v.ReadInt32(188);curId=curName=hint90=hintTitle="";first901=next901=0;was90=false;}
  bool active=ready&&receiver>0&&foreground&&editor==null;
  if(!ready){first901=next901=0;armed=-1;hoverSeq=0;watchId=watchName="";layers&=~16;}
  if(!menu90)pick103=false;if(!active||!visible90||!shortcuts.Checked){menu90=false;pick103=false;armed=-1;}
  Bind90(active&&shortcuts.Checked);
  if(!active||!visible90){first901=next901=0;drawn103=new Rectangle[0];
   HideTiles10();if(sky!=null)sky.Hide();v.Write(228,0);seq90=v.ReadInt32(236);hoverSeq=v.ReadInt32(188);
   frame=new string[0][];curId=hint90=hintTitle="";was90=false;return;
  }
  if(!was90){was90=true;var keep=until90;string message=note90;Track90(watchId,watchName);until90=keep;note90=message;if(conflict901!=""&&DateTime.UtcNow>=until90)Notice90(conflict901);}
  v.Write(244,low10?1:0);v.Write(228,Layer11(layers)|1024);
  v.Write(184,1);
  if(menu90&&(menuIndex==28||menuIndex>=17&&menuIndex<=19)){
   if(depot==null)BuildDepot();v.Write(192,1);UpdateDepot();
  }
  int hn=v.ReadInt32(136),hs=v.ReadInt32(188);
  if(hn<0||hn==0&&DateTime.UtcNow>hoverUntil12)curId=curName=hintTitle=hint90="";
  if(hn>0&&hs!=hoverSeq){
   var f=ReadBlock(4096,hn,12288).Split('\t');
   if(f.Length==12&&hs==v.ReadInt32(188)&&hn==v.ReadInt32(136)){
    hoverSeq=hs;hoverUntil12=DateTime.UtcNow.AddSeconds(1);curId=curName=hintTitle=hint90="";
    if(f[0]!="航行"){
     bool person=f[0]=="人物"||f[0]=="生物";
     if(!person){curId=f[1];curName=f[2];}
     hintTitle=f[2]+(person?"  "+f[3]:"    "+f[5]+"%");
     hint90=f[0]=="生物"?Monster(f[1],f[2])[1]:person?"在船员与医疗页查看状态":Tip(f[1],f[4],f[3]);
     if(hint90=="")hint90=f[3];if(!person)hint90=Explain11(curId,hint90);
    }
   }
  }
  int seq=v.ReadInt32(236),len=v.ReadInt32(232);
  if(seq!=seq90&&len>0&&len<65536&&FrameCurrent()){
   var raw=ReadBlock(5242880,len,65536);
   if(seq==v.ReadInt32(236)&&len==v.ReadInt32(232)&&FrameCurrent()){
    var r=raw.Split(new[]{'\n','\r'},StringSplitOptions.RemoveEmptyEntries).Select(x=>x.Split('\t')).Where(x=>x.Length==6).ToArray();
    if(r.Length>0&&Num(r[0][0])>0&&Num(r[0][1])>0){frame=r;seq90=seq;received=DateTime.UtcNow;}
   }
  }
  var h=GetForegroundWindow();uint pid;GetWindowThreadProcessId(h,out pid);Rect90 rc;Point pt=Point.Empty;
  if(game==null||game.Id!=pid||!GetClientRect(h,out rc)||!ClientToScreen(h,ref pt)||rc.w<560||rc.h<360||frame.Length==0||(DateTime.UtcNow-received).TotalMilliseconds>450){HideTiles10();if(sky!=null)sky.Hide();return;}
  if(sky==null)sky=new Sky90{draw=Paint90};
  var bounds=new Rectangle(pt,new Size(rc.w,rc.h));if(sky.Bounds!=bounds)sky.Bounds=bounds;
  if(Math.Abs(sky.Opacity-opacity103/100.0)>.001)sky.Opacity=opacity103/100.0;if(!sky.Visible)sky.Show();if(!low10||painted10!=seq90||menu90||tiles10.All(x=>x==null||!x.Visible)){painted10=seq90;sky.Invalidate();Tiles10(bounds);}
 }
 static Color Tint90(int t){return t==1?Color.Salmon:t==2?Mint:t==4?Color.Orange:t==8?Color.LightSkyBlue:t==16?Color.Plum:t==64?Color.Turquoise:Gold;}
 void Paint90(Graphics g,Size sz){
  if(frame.Length==0)return;
  int w=sz.Width,h=sz.Height;var info90=frame[0];int rw=Num(info90[0]),rh=Num(info90[1]);if(rw<=0||rh<=0)return;
  var used=new List<Rectangle>();
  Action<string,Rectangle,Color> line=(text,rect,col)=>TextRenderer.DrawText(g,text,Font,rect,col,TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPadding);
  Action<Rectangle,Color> panel=(r,col)=>{using(var b=new SolidBrush(col))g.FillRectangle(b,r);};
  var now=DateTime.UtcNow;
  for(int i=0;i<3;i++)if(TileOn10(i))used.Add(TileRect10(i,sz,false));
  int count=0;
  int menuRows=Math.Min(10,(h-132)/29);
  if(menu90)used.Add(new Rectangle(w/2-192,(h-menuRows*29-106)/2,384,106+menuRows*29));
  var foot=new Rectangle(8,h-50,w-16,33);
  used.Add(foot);
  var pages=new Rectangle(w-248,h-84,240,27);
  used.Add(pages);
  var targets901=frame.Skip(1).Where(r=>{
   if(r[0]!="64"&&r[0]!="32"&&r[0]!="2")return true;
   float sx=(float)Num(r[1])*w/rw,sy=(float)Num(r[2])*h/rh;
   return sx>=5&&sy>=5&&sx<=w-5&&sy<=h-5;
  }).OrderBy(r=>r[0]=="16"?0:r[0]=="1"?1:r[0]=="4"?2:r[0]=="8"?3:4).ThenBy(r=>Num(r[3])).ToArray();
  targets901=Group103(targets901,w,h,rw,rh).ToArray();
  if(font103==null)font103=new Font(Font.FontFamily,Font.Size*scale103/100f);
  var mouse=sky!=null&&sky.Visible?sky.PointToClient(Cursor.Position):new Point(-500,-500);
  var layout103=new List<Rectangle>();var anchors103=new List<Point>();var details103=new List<string>();
  total901=targets901.Length;
  if(first901>=total901)first901=0;
  var drawTags=new List<Action>();
  foreach(var r in targets901.Skip(first901)){
   if(count>=limit103)break;int t=Num(r[0]),hp=Num(r[4]);var col=Tint90(t);
   float px=(float)Num(r[1])*w/rw,py=(float)Num(r[2])*h/rh;
   bool edge=px<5||px>w-5||py<5||py>h-5;
   string arrow="";
   if(edge){
    if(t==64||t==32||t==2)continue;
    float dx=px-w/2,dy=py-h/2;double ang=Math.Atan2(dy,dx);
    arrow="→↘↓↙←↖↑↗"[(int)(Math.Round(ang*4/Math.PI)+8)%8]+" ";
    float k=Math.Min((w/2-14)/Math.Max(.01f,Math.Abs(dx)),(h/2-14)/Math.Max(.01f,Math.Abs(dy)));px=w/2+dx*k;py=h/2+dy*k;
   }
   bool near=false;
   string label=Tag103(t,r,arrow,near,hp);
   if(!near&&mode103<2&&(mode103==0||Num(r[3])>=40))hp=-1;
   int width=Math.Min(246,TextRenderer.MeasureText(label,font103).Width+12);int tagH=font103.Height+6;
   var tag=Fit901(used,w,h,width,tagH+(hp>=0?4:0),(int)px,(int)py);
   if(tag.IsEmpty&&count==0){width=Math.Min(width,120);tag=Fit901(used,w,h,width,tagH,(int)px,(int)py);}if(tag.IsEmpty)break;
   anchors103.Add(new Point((int)px,(int)py));details103.Add(Tag103(t,r,arrow,true,Num(r[4])));layout103.Add(tag);used.Add(Rectangle.Inflate(tag,2,2));count++;
   using(var pen=new Pen(col,1)){if(near||mode103==2||t==16||t==4)g.DrawLine(pen,px,py,tag.X+tag.Width/2,tag.Y+12);g.DrawEllipse(pen,px-4,py-4,8,8);}
   drawTags.Add(delegate{panel(tag,Ink);TextRenderer.DrawText(g,label,font103,new Rectangle(tag.X+6,tag.Y,tag.Width-10,tagH),col,TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPadding);
   if(hp>=0)panel(new Rectangle(tag.X,tag.Bottom-4,Math.Max(0,tag.Width*Math.Min(100,hp)/100),3),col);});
  }
  foreach(var draw in drawTags)draw();
  drawn103=layout103.ToArray();displayed901=count;
  next901=first901+count<total901?first901+count:0;
  if(!menu90&&total901>0&&count==0){panel(pages,Ink);line("画面空间不足，请缩小悬浮组件",pages,Gold);}else if(!menu90&&(next901!=0||first901!=0)){
   panel(pages,Ink);
   line(" "+(first901+1)+"–"+(first901+count)+" / "+total901+"   "+(!shortcuts.Checked?"需启用热键":attempted901[5]&&!bound90[5]?"翻页键被占用":"Ctrl+Alt+"+KeyName901(5)+" 翻页"),pages,Gold);
  }
  if(menu90){
   int size103=pick103?choices103.Length:labels90.Length,index103=pick103?pickAt103:menuIndex;int rows=Math.Min(Math.Min(10,(h-132)/29),size103),from=Math.Max(0,Math.Min(size103-rows,index103-4));
   int x=w/2-192,y=(h-rows*29-106)/2;panel(new Rectangle(x,y,384,106+rows*29),Ink);
   line((pick103?"收藏与常用追踪    ":"潜航助手   /   快捷菜单    ")+(index103+1)+" / "+size103,new Rectangle(x+16,y+7,350,32),Mint);
   for(int j=0;j<rows;j++){
    int i=from+j;var rect=new Rectangle(x+10,y+42+j*29,364,28);if(i==index103)panel(rect,Pane);if(pick103){var entry=choices103[i];line((i==index103?" ›  ":"    ")+entry.name+"  ·  "+entry.pack,rect,i==index103?Mint:Color.White);continue;}
    string suffix=i<bits90.Length?((layers&bits90[i])!=0?"    ● 开":(Layer11(layers)&bits90[i])!=0?"    ◇ 自动":"    ○ 关"):"";
    if(i==24)suffix="   "+RescueText(rescue10);if(i==26)suffix="    "+(profile10+1)+" / 3";if(i==27)suffix=low10?"   开":"   关";
    if(v!=null&&i>=20&&i<=22)suffix=(i==22?v.ReadInt32(100)==1:(v.ReadInt32(12)&(1<<(i==20?0:18)))!=0)?"    ● 开":"    ○ 关";
    line((i==menuIndex?"  ›    ":"       ")+labels90[i]+suffix,rect,i==menuIndex?Mint:Color.White);
   }
   bool confirm=!pick103&&armed==menuIndex&&now<expire90;
   line(confirm?"再次按 Ctrl+Alt+"+KeyName901(4)+" 确认，修改可能写入存档":"Ctrl+Alt    "+KeyName901(2)+" 上一项    "+KeyName901(3)+" 下一项    "+KeyName901(4)+" 确认",new Rectangle(x+15,y+46+rows*29,360,26),Gold);
   line(KeyName901(1)+" 收起菜单   ·   游戏不会自动暂停",new Rectangle(x+15,y+72+rows*29,355,25),Gray);
  }
  string msg=now<until90?note90:v!=null&&(v.ReadInt32(140)!=0||v.ReadInt32(144)!=0&&now<orderUntil)?OrderLine():"";
  if(msg==""&&conflict901!=""&&(menu90||!bound90[0]||!bound90[1]))msg=conflict901;
  if(msg==""&&!menu90){
   int index=Hover103(layout103,anchors103,mouse);
   if(index>=0)msg=details103[index];
  }
  if(msg!=""){int span=Math.Min(w-20,Math.Max(440,TextRenderer.MeasureText(msg,Font).Width+24));var box=new Rectangle((w-span)/2,h-50,span,33);panel(box,Ink);box.Inflate(-8,0);line(msg,box,Gold);}
 }
}



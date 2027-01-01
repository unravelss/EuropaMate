using System;
using System.Windows.Forms;
using System.Linq;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
partial class Dive{
 Panel simple13;int screen13=-1;Button launch13;Label title13,summary13,advice13,connected13,detail13,status13;
 MarineButton[] nav13=new MarineButton[4];Button[] modeButtons13=new Button[3],actions13=new Button[6];Label[] names13=new Label[6],help13=new Label[6];
 string[] tabs13={"常用功能","船员管理","物资管理","游戏百科"};
 string[][] rows13={
 new[]{"新手陪玩|危险提示、设备用途和任务指导|查看","智能船员|随险情变化分派空闲船员|自动分工","画面标记|生物、故障和物资位置|开关","出航整备|检查随身装备和全艇库存|查看清单","组合救援|确认后执行已选救援项目|确认救援","角色与主艇|管理保护、维修、升级等开关|全部功能"},
 new[]{"自动分工|进入战役后手动开启，按险情调整|开关","岗位预设|防御入侵、抢修、救治或待命|选择方案","按险情分工|单次派工，保留你的手动安排|立即分工","原地待命|暂停助手分工，可能中止抢修|待命","撤回助手指令|仅撤销本次助手管理的独立任务|撤回","船员工作台|查看当前动作、危险与排查建议|查看详情"},
 new[]{"出航采购|检查装备和采购缺口|出航检查","物品库|搜索物品、调整品质与投放位置|打开","补给套装|批量生成、库存补齐和多物品追踪|管理","原版物资|查用途、制作配方和所在位置|查询","艇内定位|按舱室查设备、物资与积水|查地图","模组体检|查看来源、重复标识与缺失文件|检查"},
 new[]{"当前任务|看任务阶段、声呐目标与下一步|看任务","怪物图鉴|识别已遇物种，查阅战斗建议|查看","电路追踪|追查上游电源、低压与设备损坏|查线路","接线入门|从电力与信号开始学习|学习","战役成长|从第一次离港到换艇和深海航行|看进度","完整百科|物品、潜艇、天赋和图文攻略|打开"}
 };
 void BuildHome13(){
  var page=simple13=new Panel{Bounds=new Rectangle(0,0,902,660),BackColor=Ink,Visible=false};Controls.Add(page);
  var rail=new Panel{Bounds=new Rectangle(0,0,182,660),BackColor=Color.FromArgb(18,19,23)};page.Controls.Add(rail);rail.Paint+=PaintSub11;
  Txt(rail,"EuropaMate",13,8,122,35,Color.White,13,true);Txt(rail,"13.1",137,10,42,30,Mint,10,true);
  Txt(rail,en?"Solo campaign":"单人战役",20,132,136,28,Muted,9);
  for(int i=0;i<4;i++){int j=i;var b=nav13[i]=(MarineButton)Action11(rail,tabs13[i],10,169+52*i,162,()=>Home13(j));b.Height=40;b.side=true;b.glyph=new[]{0,3,1,7}[i];b.Font=new Font(Font.FontFamily,11,FontStyle.Bold);}
  var more=(MarineButton)Action11(rail,en?"Expert":"高级面板",10,405,162,()=>Page(0));more.side=true;more.glyph=8;
  Action11(rail,en?"Settings":"设置与热键",14,459,154,Desk10);
  Action11(rail,"船员成长",14,509,154,Open131);launch13=Action11(rail,en?"Launch game":"启动单机游戏",14,568,154,Launch,true);launch13.Height=43;launch13.Font=new Font(Font.FontFamily,11,FontStyle.Bold);
  Action11(rail,en?"Hide":"收起",14,617,154,Hide);
  title13=Txt(page,"常用功能",207,13,149,43,Color.White,17,true);
  connected13=Txt(page,"",362,14,186,41,Gray,9);connected13.AutoEllipsis=true;
  for(int i=0;i<3;i++){int j=i;modeButtons13[i]=Action11(page,en?new[]{"Coach","Quiet","Expert"}[i]:new[]{"新手","休闲","专家"}[i],565+i*106,17,99,()=>Mode13(j));}
  var box=new Panel{Bounds=new Rectangle(208,76,670,102),BackColor=Color.FromArgb(43,40,35)};page.Controls.Add(box);
  box.Controls.Add(new Panel{Bounds=new Rectangle(0,0,4,102),BackColor=Mint});
  summary13=Txt(box,"",17,8,633,35,Mint,11,true);advice13=Txt(box,"",17,45,633,48,Color.White,10);
  summary13.AutoEllipsis=advice13.AutoEllipsis=true;
  for(int i=0;i<6;i++){
   int j=i;var panel=new Panel{Bounds=new Rectangle(208,193+i*60,670,56),BackColor=i%2==0?Pane:Sea};page.Controls.Add(panel);
   names13[i]=Txt(panel,"",13,6,131,44,Color.White,11,true);
   help13[i]=Txt(panel,"",148,6,362,44,Gray,9);help13[i].AutoEllipsis=true;
   actions13[i]=Action11(panel,"",518,10,139,()=>Act13(j));
  }
  detail13=Txt(page,"",208,558,670,29,Muted,9);detail13.AutoEllipsis=true;
  status13=Txt(page,"",208,599,405,41,Gray,9);status13.AutoEllipsis=true;
  Action11(page,en?"Stop all   Ctrl+Shift+F11":"全部停止    Ctrl + Shift + F11",619,602,259,()=>{SendAction(16);Refresh13();}).ForeColor=Color.Salmon;
 }
 void SetSimple13(bool basic){
  SuspendLayout();foreach(Control c in Controls)c.Visible=c==simple13?basic:!basic;
  if(basic)simple13.BringToFront();else screen13=-1;ResumeLayout(true);
 }
 void Home13(int n){
  if(screen13<0)SetSimple13(true);screen13=n;
  title13.Text=tabs13[n];for(int i=0;i<4;i++){nav13[i].selected=n==i;nav13[i].Invalidate();}
  for(int i=0;i<6;i++){var x=rows13[n][i].Split('|');names13[i].Text=x[0];help13[i].Text=x[1];actions13[i].Text=x[2];actions13[i].Enabled=true;actions13[i].ForeColor=Color.White;}
  Refresh13();
 }
 void Mode13(int n){
  if(n==2){Page(0);return;}
  mode12=n==0?3:1;visible90=true;Save12();if(modeBtn12!=null&&!modeBtn12.IsDisposed)modeBtn12.Text="陪玩  /  "+modes12[mode12];Refresh13();
 }
 void Pilot13(int tab){Open12();Page12(tab);}
 void Hub13(int tab){Open11();nav11.SelectedIndex=tab;}
 void Refresh13(){
  if(screen13<0||simple13==null)return;
  bool ready=Ready80();launch13.Enabled=install.Enabled;
  connected13.Text=ready?(v.ReadInt32(196)==1?"单人战役已暂停":"单人战役已连接"):status.Text;
  for(int i=0;i<3;i++){bool sel=i==0&&mode12==3||i==1&&mode12==1;modeButtons13[i].BackColor=sel?Mint:Pane;modeButtons13[i].ForeColor=sel?Ink:Gray;}
  summary13.Text=ready?(hazard13!=""?hazard13:screen13==1?"船员调度   /   "+(auto13?"自动":"手动"):Prompt12()):new[]{"第一次出航，先认识你的潜艇","船员分工保留手动岗位","清点物资后再决定是否补给","不进游戏也能查阅原版资料"}[screen13];
  advice13.Text=ready?(screen13==1?feedbackCrew12:hazard13!=""?"打开船员管理查看状态。先让危险区域的船员撤离，再安排救治和抢修。":Step12()):new[]{"从左下角启动单机游戏。进入战役后，这里会提醒你处理危险，并给出下一步建议。","连接后选择岗位预设，或开启自动分工。自动分工不会接管手动指派的船员。","先看出航检查。整备方案只会填入清单，生成前还会请你确认。","电路追踪可查看儒艮等原版潜艇的出厂接线。进入战役后可查当前主艇。"}[screen13];
  if(screen13==0||screen13==1){var sw=actions13[screen13==0?1:0];sw.Text=auto13?"已开启  ●":"已关闭  ○";sw.Enabled=ready||auto13;}
  if(screen13==1)help13[0].Text=auto13?"自动分工中，手动调度会暂停":"根据当前险情安排空闲船员";if(screen13==0){actions13[0].Text=modes12[mode12]+"  ›";actions13[0].ForeColor=Mint;actions13[2].Text=visible90?"已开启  ●":"已关闭  ○";actions13[4].Enabled=ready;}
  if(screen13==1)for(int i=1;i<5;i++)actions13[i].Enabled=ready;
  detail13.Text=screen13==1?"手动调度会暂停自动分工。撤回只影响助手独立派出的指令。":"新手显示详细指导，休闲只提醒险情。专家可打开完整修改面板。";
  status13.Text=ready?"Ctrl+Alt+D  分工    ·    Ctrl+Alt+J  查目标    ·    Ctrl+Alt+T  标记":"原版单人战役    /    高级面板保留全部功能";
 }
 void Act13(int i){
  switch(screen13*10+i){
   case 0:Pilot13(0);break;case 1:case 10:ToggleAuto13();break;
   case 2:visible90=!visible90;menu90=false;break;case 3:case 20:Pilot13(6);break;
   case 4:if(Ready80()&&MessageBox.Show(this,RescueText(rescue10)+(en?"\r\nThese changes cannot be undone. Draining affects buoyancy. Proceed?":"\r\n执行后无法撤回。排水会影响浮力，确定执行？"),"组合救援",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes)Rescue10(rescue10);break;
   case 5:Page(0);break;
   case 11:var menu=new ContextMenuStrip();int j=0;foreach(var name in en?new[]{"Repel intruders","Fix leaks","Rescue","Standby"}:new[]{"战斗防御","抢修优先","医疗优先","原地待命"}){int code=new[]{4,5,6,2}[j++];menu.Items.Add(name,null,delegate{Dispatch12(code);Refresh13();});}menu.Closed+=delegate{menu.Dispose();};menu.Show(actions13[1],0,actions13[1].Height);break;
   case 12:Dispatch12(1);break;case 13:Dispatch12(2);break;case 14:Dispatch12(3);break;
   case 15:case 30:Pilot13(5);if(i==5&&list12.Items.Count>0){var first=list12.Items.Cast<Card12>().FirstOrDefault(x=>x.key.StartsWith("npc"));if(first!=null)list12.SelectedItem=first;}break;case 21:ToggleDepot();break;case 22:Hub13(1);break;case 23:Pilot13(7);break;case 24:Pilot13(4);break;case 25:Hub13(5);break;
   case 31:Pilot13(1);break;case 32:Pilot13(2);break;case 33:Pilot13(3);break;case 34:Pilot13(8);break;case 35:OpenManual();break;
  }
  Refresh13();
 }
}






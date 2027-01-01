using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
static class Guide11{
 public static readonly string[][] Lessons={
 new[]{"第一次驾驶儒艮","反应堆","接线盒","导航终端","引擎","先确认反应堆有燃料并在供电，再看接线盒是否冒烟。到驾驶室打开导航终端，选任务标记，解开对接后低速出发。","艇不动时先排除仍在对接、引擎损坏和供电不足。能转向却无法上浮时改查压载舱。","儒艮级入门"},
 new[]{"破口与排水","穿戴","隔离","焊接","排水","先把氧气瓶装进潜水服。关闭通往完好舱室的门，装上焊接燃料，沿外壳裂口移动焊接工具。","积水仍在上升时检查另一侧外壳和舱门。修好外壳后确认水泵通电且正在排出。不要把正常压载水当成漏水。","进水沉底"},
 new[]{"全艇停电","堆芯","主干线","支路","设备","从反应堆向外检查供电。若整艇断电，先核对燃料和反应堆输出。只有单舱断电时，查该舱上游接线盒。","派电工处理烧坏的接线盒。不要为了排查故障随意拆线。恢复供电后先确认氧气和水泵。","接线盒"},
 new[]{"舰炮打不响","瞄准","装弹器","电容","炮塔","使用正确的潜望镜。把匹配弹药箱放到对应装弹器里，再看超级电容是否有电。","换弹后依然没有反应时，检查供电、装弹器连接和射界。炮塔转不动与没有弹药是两种不同问题。","超级电容"},
 new[]{"出舱与回收","潜水服","供氧","气闸","返艇","装好氧气瓶，检查备用瓶、推进器和电池。记住气闸在艇的哪一侧。每次开外门前先关内门。","返艇箭头指向艇心，沿艇壳寻找原来的入口。氧气读数是角色状态，不能替代瓶内余量。","气闸"},
 new[]{"战斗中分工","声呐","炮手","维修","医疗","先判断威胁在哪一侧。分配船员到有射界的炮塔，留一名机械师修补，一名船员盯设备。","怪物进入艇内时关闭舱门隔离，处理贴身威胁再抢修。检查失血和缺氧，最后补弹和复查外壳。","作战策略"},
 new[]{"换船前检查","航区","船员","补给","试航","比较下一航区需求与新艇耐压、炮位和可用人手。船越大，抢修的路程可能越长。先在选艇换船页核对舱室布局。","换船后检查气闸、应急电源、弹药型号和储物柜。先短途试航，再挑战复杂任务。","换船指南"},
 new[]{"制作与缺料","配方","库存","技能","加工","先确认需要的是加工台还是医疗加工台。对照直接配方核对每种材料，查看技能条件和机器电力。","盘点包括船员身上与设备里的物资，工作台可能拿不到。将材料转移至加工台再开始，别拆掉仍在使用的关键物品。","制造回收"},
 new[]{"压载舱排查","水位","水泵","接线","信号","保持潜艇稳定，观察上浮指令是否让压载舱的水位下降。水位不动时检查水泵损坏和电力。","手动操作能排水但自动不排时，检查导航终端到水泵的控制信号。先记下原接线再修改。","水泵"},
 new[]{"补给优先级","呼吸","维修","电力","武器","在物资与套装页多选氧气瓶、焊接工具和焊接燃料，设定最低保有量，保存到一个套装。","下一次载入套装，先看库存再补缺口。数量充足不代表工具已装好电池或燃料。","物品与配方"}
 };
 public static void Build(Control p,Action<string> lookup){
  var list=new ListBox{Bounds=new Rectangle(16,20,225,468),IntegralHeight=false,BackColor=Color.FromArgb(38,40,46),ForeColor=Color.White,BorderStyle=BorderStyle.None,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=43};
  list.DrawItem+=(o,e)=>{if(e.Index<0)return;bool s=e.Index==list.SelectedIndex;using(var b=new SolidBrush(s?Color.FromArgb(82,62,38):list.BackColor))e.Graphics.FillRectangle(b,e.Bounds);TextRenderer.DrawText(e.Graphics,"   "+(e.Index+1).ToString("00")+"    "+list.Items[e.Index],list.Font,e.Bounds,s?Color.Orange:Color.White,TextFormatFlags.VerticalCenter);};
  var chart=new Panel{Bounds=new Rectangle(262,20,632,184),BackColor=Color.FromArgb(33,35,40)};
  var body=new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,BorderStyle=BorderStyle.None,BackColor=p.BackColor,ForeColor=Color.White,Bounds=new Rectangle(262,225,632,193),Font=new Font("Microsoft YaHei UI",12)};
  var btn=new Button{Text="在百科中查看",FlatStyle=FlatStyle.Flat,BackColor=Color.Orange,ForeColor=Color.Black,Bounds=new Rectangle(262,446,191,40)};
  p.Controls.AddRange(new Control[]{list,chart,body,btn});
  chart.Paint+=(o,e)=>{if(list.SelectedIndex<0)return;var row=Lessons[list.SelectedIndex];var g=e.Graphics;
   using(var f=new Font("Microsoft YaHei UI",16,FontStyle.Bold))g.DrawString(row[0],f,Brushes.White,18,13);
   g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
   using(var pen=new Pen(Color.FromArgb(251,185,78),2)){
    for(int i=0;i<4;i++){
     int x=19+154*i;var state=g.Save();g.TranslateTransform(x+64,95);string name=row[i+1];
     if(name.Contains("电")||name.Contains("线")||name.Contains("反应")||name.Contains("堆")){
      g.DrawRectangle(pen,-21,-20,42,40);g.DrawLines(pen,new[]{new Point(5,-15),new Point(-7,1),new Point(5,1),new Point(-4,15)});
     }else if(name.Contains("水")||name.Contains("泵")){
      for(int y=0;y<18;y+=8)g.DrawBeziers(pen,new[]{new Point(-21,y),new Point(-5,y-9),new Point(4,y+9),new Point(21,y)});
      g.DrawLine(pen,0,-5,0,-23);g.DrawLine(pen,0,-23,-7,-15);g.DrawLine(pen,0,-23,7,-15);
     }else if(name.Contains("氧")||name.Contains("穿")||name.Contains("服")||name.Contains("呼吸")){
      g.DrawEllipse(pen,-17,-18,34,36);g.DrawRectangle(pen,-13,-9,26,15);g.DrawLine(pen,-7,12,7,12);
     }else if(name.Contains("医")||name.Contains("修")||name.Contains("焊")){
      g.DrawRectangle(pen,-20,-14,40,32);g.DrawRectangle(pen,-7,-20,14,6);g.DrawLine(pen,-10,2,10,2);g.DrawLine(pen,0,-8,0,12);
     }else if(name.Contains("炮")||name.Contains("武器")||name.Contains("瞄准")){
      g.DrawEllipse(pen,-16,-16,32,32);g.DrawLine(pen,-23,0,23,0);g.DrawLine(pen,0,-23,0,23);
     }else if(name.Contains("引擎")||name.Contains("导航")||name.Contains("声呐")||name.Contains("航")){
      g.DrawEllipse(pen,-20,-20,40,40);g.DrawArc(pen,-11,-11,22,22,0,260);g.DrawLine(pen,0,0,16,-16);
     }else{
      g.DrawRectangle(pen,-18,-19,36,38);g.DrawLines(pen,new[]{new Point(-11,0),new Point(-3,8),new Point(11,-8)});
     }
     g.Restore(state);TextRenderer.DrawText(g,row[i+1],p.Font,new Rectangle(x,122,127,37),Color.White,TextFormatFlags.VerticalCenter|TextFormatFlags.HorizontalCenter);if(i!=3)g.DrawString("→",p.Font,Brushes.Gray,x+128,87);
    }
   }
  };
  foreach(var a in Lessons)list.Items.Add(a[0]);btn.Click+=delegate{lookup(Lessons[list.SelectedIndex][7]);};
  list.SelectedIndexChanged+=delegate{if(list.SelectedIndex<0)return;var a=Lessons[list.SelectedIndex];body.Text=a[5]+"\r\n\r\n"+a[6];chart.Invalidate();};list.SelectedIndex=0;
 }
}


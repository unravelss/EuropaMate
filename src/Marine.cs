using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
partial class Dive{
 static Color Sea=Color.FromArgb(30,31,36),LineBlue=Color.FromArgb(58,60,68),Muted=Color.FromArgb(167,169,181);
 class MarineButton:Button{
  public bool side,selected;public int glyph;bool hover;
  public MarineButton(){DoubleBuffered=true;UseVisualStyleBackColor=false;}
  protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
  protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
  protected override void OnPaint(PaintEventArgs e){
   var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
   g.Clear(Parent==null?Ink:Parent.BackColor);
   bool counted=Text.StartsWith("已开 · ");bool on=counted||Text=="已开启  ●"||Text=="ON  ●",off=Text=="已关闭  ○"||Text=="OFF  ○",primary=BackColor==Mint;
   Color fg=Enabled?ForeColor:Muted,bg=Enabled?BackColor:Color.FromArgb(46,47,53);
   if(side){bg=selected?Color.FromArgb(72,54,34):Parent.BackColor;fg=selected?Mint:Gray;}
   if(on||off){bg=Parent.BackColor;fg=on?Mint:Muted;}
   if(Enabled&&hover)bg=ControlPaint.Light(bg,.14f);
   int r=12,w=Width-1,h=Height-1;
   using(var p=new GraphicsPath()){
    p.AddArc(0,0,r,r,180,90);p.AddArc(w-r,0,r,r,270,90);p.AddArc(w-r,h-r,r,r,0,90);p.AddArc(0,h-r,r,r,90,90);p.CloseFigure();
    using(var br=new SolidBrush(bg))g.FillPath(br,p);
    if(Focused&&ShowFocusCues)using(var pen=new Pen(primary?Ink:Mint))g.DrawPath(pen,p);
   }
   var box=ClientRectangle;string s=Text;var align=TextFormatFlags.HorizontalCenter;
   if(side){float zoom=Width/162f;var saved=g.Save();g.ScaleTransform(zoom,zoom);NavSymbol11(g,glyph,fg,18);g.Restore(saved);box.X=(int)(43*zoom);box.Width-=(int)(57*zoom);align=TextFormatFlags.Left;if(selected)using(var pen=new Pen(Mint,2))g.DrawLines(pen,new[]{new Point(w-24,h/2-4),new Point(w-20,h/2),new Point(w-24,h/2+4)});}
   if(on||off){
    int x=w-48,y=h/2-9;
    using(var pen=new Pen(on?Mint:Color.FromArgb(82,85,97),18){StartCap=LineCap.Round,EndCap=LineCap.Round})g.DrawLine(pen,x+9,y+9,x+26,y+9);
    using(var br=new SolidBrush(on?Ink:Gray))g.FillEllipse(br,x+(on?20:3),y+3,12,12);
    s=counted?Text.Substring("已开 · ".Length):Text=="ON  ●"?"ON":Text=="OFF  ○"?"OFF":on?"已开启":"已关闭";box.Width-=44;
   }
   TextRenderer.DrawText(g,s,Font,box,fg,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|align);
  }
 }
 Label pageTitle102;
 void MainDesign(){
  SuspendLayout();DoubleBuffered=true;ClientSize=new Size(902,660);
  var rail=new Panel{Bounds=new Rectangle(0,0,182,660),BackColor=Sea};Controls.Add(rail);
  rail.BackColor=Color.FromArgb(18,19,23);rail.Paint+=PaintSub11;
  var brand=Controls.OfType<Label>().First(c=>c.Text=="潜航助手");rail.Controls.Add(brand);brand.SetBounds(17,8,118,35);brand.Font=new Font(Font.FontFamily,16,FontStyle.Bold);brand.ForeColor=Color.White;
  Txt(rail,"13.1",136,10,44,30,Mint,10,true);
  Txt(rail,"操作",19,124,140,22,Muted,9,true);Txt(rail,"工具",19,354,140,22,Muted,9,true);
  var nav=new[]{tab1,tab2,tab3,tab4,tab5};
  for(int i=0;i<5;i++){var b=(MarineButton)nav[i];rail.Controls.Add(b);b.side=true;b.glyph=i;b.SetBounds(10,149+40*i,162,37);b.Font=new Font(Font.FontFamily,11,FontStyle.Bold);}
  Action<string,int,int,int,int> place=(t,x,y,w,h)=>{var b=Controls.OfType<Button>().First(c=>c.Text.StartsWith(t));if(x<182)rail.Controls.Add(b);b.SetBounds(x,y,w,h);};
    place("航行中心",10,381,162,36);place("副舰长",10,421,162,36);place("游戏百科",10,461,162,36);place("航行设置",10,501,162,36);
  foreach(var tool in rail.Controls.OfType<MarineButton>().Where(x=>x.Top>=380)){tool.side=true;tool.glyph=5+(tool.Top-381)/40;tool.Text=tool.Text.Split(' ')[0];}
  var hub=Btn("舰桥工作台",352,14,128,Open11);hub.BackColor=Mint;hub.ForeColor=Ink;hub.Font=new Font(Font,FontStyle.Bold);
  place("启动单机游戏",14,567,154,44);install.Font=new Font(Font.FontFamily,11,FontStyle.Bold);
  place("收起",14,617,154,31);
  pageTitle102=Txt(this,"驾驶救援",206,10,142,45,Color.White,17,true);
  var tutor=Btn(en?"Home":"返回首页",488,14,119,()=>Home13(0));tutor.ForeColor=Mint;tutor.Font=new Font(Font,FontStyle.Bold);status.SetBounds(611,15,158,39);status.AutoEllipsis=true;status.TextAlign=ContentAlignment.MiddleRight;
  Controls.OfType<CheckBox>().First(c=>c.Text=="窗口置顶").SetBounds(778,16,117,36);
  Txt(this,"功能",220,64,100,26,Muted,9);Txt(this,"说明",352,64,188,26,Muted,9);
  Txt(this,"快捷键",612,64,120,26,Muted,9);Txt(this,"状态 / 操作",757,64,112,26,Muted,9).TextAlign=ContentAlignment.MiddleCenter;
  foreach(var p in new[]{keys,extras,vision,career,boost})p.SetBounds(206,96,672,360);
  for(int i=0;i<40;i++){
   var b=switches[i];var row=b.Parent;row.Width=672;row.BackColor=Pane;
   foreach(var l in row.Controls.OfType<Label>()){
    if(l.Left==10){l.SetBounds(406,0,132,42);l.ForeColor=Muted;}
    else if(l.Left==148){l.SetBounds(14,0,129,42);l.ForeColor=Color.White;}
    else l.SetBounds(146,0,258,42);
   }
   b.SetBounds(548,5,116,32);b.AccessibleName=names[i];
  }
  stats.SetBounds(206,461,672,29);stats.AutoEllipsis=true;
  coach.SetBounds(206,494,566,29);place("查攻略",780,494,98,29);
  hintLine.SetBounds(206,527,672,24);hintLine.AutoEllipsis=true;
  shortcuts.SetBounds(206,557,164,33);alerts.SetBounds(384,557,118,33);
  info.SetBounds(206,628,672,24);info.ForeColor=Muted;info.AutoEllipsis=true;
  place("物品库",206,593,159,34);hudBtn.SetBounds(373,593,178,34);place("目标百科",559,593,166,34);place("调整悬浮窗",733,593,145,34);
  var stop11=Btn("全部关闭    Ctrl + Shift + F11",611,556,267,()=>SendAction(16));stop11.ForeColor=Color.Salmon;stop11.Height=32;
  float appliedScale11=ui11/100f;Paint+=(o,e)=>{var state=e.Graphics.Save();e.Graphics.TranslateTransform(AutoScrollPosition.X,AutoScrollPosition.Y);e.Graphics.ScaleTransform(appliedScale11,appliedScale11);using(var pen=new Pen(LineBlue)){e.Graphics.DrawLine(pen,206,60,878,60);e.Graphics.DrawLine(pen,206,554,878,554);}e.Graphics.Restore(state);};
  BuildHome13();ResumeLayout(false);InitScale11();WindowFit102.FitPanel102(this);
 }
 void StyleList(ListBox l){
  l.BorderStyle=BorderStyle.None;l.DrawMode=DrawMode.OwnerDrawFixed;l.ItemHeight=32;
  l.DrawItem+=(o,e)=>{
   if(e.Index<0||e.Index>=l.Items.Count)return;
   bool sel=(e.State&DrawItemState.Selected)!=0;
   using(var brush=new SolidBrush(sel?Color.FromArgb(89,61,28):e.Index%2==0?Pane:Sea))e.Graphics.FillRectangle(brush,e.Bounds);
   if(sel)using(var brush=new SolidBrush(Mint))e.Graphics.FillRectangle(brush,e.Bounds.Left,e.Bounds.Top,3,e.Bounds.Height);
   var area=e.Bounds;area.X+=10;area.Width-=17;var entry=l.Items[e.Index] as Entry;if(entry!=null){var icon=Icon11(entry);if(icon!=null)e.Graphics.DrawImage(icon,area.X,area.Y+2,28,28);area.X+=34;area.Width-=34;}
   TextRenderer.DrawText(e.Graphics,l.GetItemText(l.Items[e.Index]),l.Font,area,sel?Mint:Color.White,TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.VerticalCenter);
   e.DrawFocusRectangle();
  };
 }
 static void SearchField(TextBox t,int x,int y,int w){
  t.BorderStyle=BorderStyle.None;t.BackColor=Pane;t.ForeColor=Color.White;t.Font=new Font("Microsoft YaHei UI",11);
  t.SetBounds(x+12,y+7,w-24,24);
  t.Parent.Paint+=(o,e)=>{int px=t.Left-12,py=t.Top-7;using(var br=new SolidBrush(Pane))e.Graphics.FillRectangle(br,px,py,w,36);using(var pen=new Pen(t.Focused?Mint:Muted,2))e.Graphics.DrawLine(pen,px,py+35,px+w,py+35);};
  t.GotFocus+=delegate{if(t.Parent!=null)t.Parent.Invalidate();};t.LostFocus+=delegate{if(t.Parent!=null)t.Parent.Invalidate();};
 }
}








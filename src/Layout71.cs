using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
partial class Dive {
 bool editHot,placed;
 int alpha=92;
 Point anchor;
 Form editor;
 string layoutPath=Path.Combine(Install.Data,"hud130.ini");
 void LoadLayout(){
  placed=false;alpha=92;
  try{
   string[] s=File.ReadAllText(File.Exists(layoutPath)?layoutPath:Path.Combine(Path.GetDirectoryName(layoutPath),"hud120.ini")).Trim().Split(',');
   int x,y,a;
   if(s.Length!=4||!int.TryParse(s[1],out x)||!int.TryParse(s[2],out y)||!int.TryParse(s[3],out a)||Math.Abs((long)x)>1000000||Math.Abs((long)y)>1000000||a<25||a>100)return;
   placed=s[0]=="1";anchor=new Point(x,y);alpha=a;
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 Point FitHud(Point p){
  var r=Screen.FromPoint(new Point(p.X+189,p.Y+124)).WorkingArea;
  return new Point(Math.Max(r.Left,Math.Min(p.X,r.Right-378)),Math.Max(r.Top,Math.Min(p.Y,r.Bottom-249)));
 }
 Point HudPosition(){
  var r=Screen.FromHandle(GetForegroundWindow()).WorkingArea;
  return FitHud(placed?anchor:new Point(r.Right-396,r.Top+Math.Max(0,(r.Height-249)/2)));
 }
 void EditHud(){
  if(editor!=null){editor.Close();return;}
  Point start=card!=null&&card.Visible?card.Location:HudPosition();
  if(card!=null)card.Hide();
  var w=editor=new Form{Text="悬浮窗调整",Font=Font,AutoScaleMode=AutoScaleMode.None,StartPosition=FormStartPosition.Manual,FormBorderStyle=FormBorderStyle.None,ShowInTaskbar=false,TopMost=true,BackColor=Ink,ClientSize=new Size(378,249),Location=start,KeyPreview=true};
  var title=Txt(w,"✥   拖动这里移动悬浮窗",0,0,378,44,Mint,11,true);
  title.BackColor=Pane;
  var hint=Txt(w,"预览   ·   保存后，鼠标可穿透悬浮窗",16,48,350,34,Color.White);
  var label=Txt(w,"",16,83,350,30,Gold);
  var slider=new TrackBar{Minimum=25,Maximum=100,Value=alpha,TickFrequency=5,Bounds=new Rectangle(12,116,354,46),BackColor=Ink};
  w.Controls.Add(slider);
  Action update=delegate{w.Opacity=slider.Value/100.0;label.Text="不透明度   "+slider.Value+"%       透明度   "+(100-slider.Value)+"%";};
  slider.ValueChanged+=delegate{update();};update();
  bool auto=!placed,drag=false;Point offset=Point.Empty;
  foreach(Control c in new Control[]{w,title,hint,label}){
   c.Cursor=Cursors.SizeAll;
   c.MouseDown+=(o,e)=>{if(e.Button!=MouseButtons.Left)return;drag=true;offset=w.PointToClient(c.PointToScreen(e.Location));c.Capture=true;};
   c.MouseMove+=(o,e)=>{if(!drag||!c.Capture)return;Point p=c.PointToScreen(e.Location);p.Offset(-offset.X,-offset.Y);if(p!=w.Location){auto=false;w.Location=p;}};
   c.MouseCaptureChanged+=delegate{if(!c.Capture&&drag){drag=false;w.Location=FitHud(w.Location);}};
   c.MouseUp+=delegate{c.Capture=false;};
  }
  Func<string,int,Button> button=(text,x)=>{
   var b=new Button{Text=text,Bounds=new Rectangle(x,188,108,42),FlatStyle=FlatStyle.Flat,ForeColor=Color.White,BackColor=Pane,Cursor=Cursors.Hand};
   b.FlatAppearance.BorderSize=0;w.Controls.Add(b);return b;
  };
  var reset=button("恢复默认",16);var cancel=button("取消",135);var save=button("保存",254);
  save.BackColor=Mint;save.ForeColor=Ink;
  reset.Click+=delegate{auto=true;slider.Value=92;var r=Screen.FromControl(w).WorkingArea;w.Location=FitHud(new Point(r.Right-396,r.Top+(r.Height-249)/2));};
  cancel.Click+=delegate{w.Close();};
  save.Click+=delegate{
   var p=FitHud(w.Location);
   try{
    Directory.CreateDirectory(Path.GetDirectoryName(layoutPath));
    File.WriteAllText(layoutPath,(auto?"0":"1")+","+p.X+","+p.Y+","+slider.Value);
   }catch(Exception ex){MessageBox.Show(w,ex.Message,"设置保存失败");return;}
   placed=!auto;anchor=p;alpha=slider.Value;
   if(card!=null)card.Fade(alpha);
   w.Close();
  };
  w.CancelButton=cancel;w.AcceptButton=save;
  w.FormClosed+=delegate{editor=null;};
  w.Show();w.Activate();
 }
}








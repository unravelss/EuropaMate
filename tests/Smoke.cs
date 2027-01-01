using System;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;
using System.Linq;
using System.IO;
class Smoke {
 [STAThread] static void Main(string[] args){try{Test(args);}catch(Exception ex){while(ex!=null){Console.WriteLine(ex.GetType().Name+" "+ex.Message);ex=ex.InnerException;}Environment.ExitCode=1;}} static void Test(string[] args){
  AppDomain.CurrentDomain.SetData("EuropaMate.TestRoot",Path.GetFullPath("bin/test-data/"+args[0]));Application.EnableVisualStyles();
  var t=Assembly.LoadFrom("bin/"+(args.Contains("--en")?"en":"zh")+"/EuropaMate.exe").GetType("Dive");
  var fl=BindingFlags.Instance|BindingFlags.NonPublic;
  using(var f=(Form)Activator.CreateInstance(t,true)){
   try{
    bool english=args.Contains("--en");
    for(int i=0;i<4;i++){
     t.GetMethod("Home13",fl).Invoke(f,new object[]{i});
     var page=(Panel)t.GetField("simple13",fl).GetValue(f);
     var title=(Label)t.GetField("title13",fl).GetValue(f);
     string expected=(english?new[]{"Home","Crew","Supplies","Library"}:new[]{"常用功能","船员管理","物资管理","游戏百科"})[i];
     if(title.Text!=expected)throw new Exception(title.Text);
     var buttons=(Button[])t.GetField("actions13",fl).GetValue(f);
     if(buttons.Length!=6||i==1&&buttons.Take(5).Any(b=>b.Enabled))throw new Exception("Offline crew lock");
     foreach(var c in buttons.Cast<Control>().Concat((Label[])t.GetField("names13",fl).GetValue(f))){
      if(TextRenderer.MeasureText(c.Text,c.Font).Width>c.Width)throw new Exception("Width: "+c.Text);
     }
     Action<Control> init=null;init=c=>{var h=c.Handle;foreach(Control child in c.Controls)init(child);};init(f);using(var b=new Bitmap(page.Width,page.Height)){
      page.DrawToBitmap(b,page.ClientRectangle);
      b.Save("bin/"+(english?"en":"zh")+i+".png",System.Drawing.Imaging.ImageFormat.Png);
     }
     Console.WriteLine("PASS "+expected);
    }
    Func<string,object> field=n=>t.GetField(n,fl).GetValue(f);
    Func<string,object[],object> call=(n,p)=>t.GetMethod(n,fl).Invoke(f,p);
    Action<Control> walk=null;
    int inspected=0;
    walk=c=>{
     var handle=c.Handle;
     if(c is Button && c.Text.Length>0){
      var width=TextRenderer.MeasureText(c.Text,c.Font).Width;
      if(width>c.Width)throw new Exception("WIDTH "+c.Width+" / "+width+" "+c.Text);
     }
     inspected++;
     foreach(Control child in c.Controls)walk(child);
    };
    walk(f);
    var ls=t.Assembly.GetType("LocalStats");
    object stats=ls.GetMethod("From",fl|BindingFlags.Static).Invoke(null,new[]{t.GetField("dir",fl|BindingFlags.Static).GetValue(null)});
    int guns=(int)ls.GetField("WeaponCount",fl).GetValue(stats),ammo=(int)ls.GetField("AmmoCount",fl).GetValue(stats);
    var ores=(System.Collections.Generic.Dictionary<string,string>)ls.GetField("Ores",fl).GetValue(stats);
    if(!ores.ContainsKey("titanite")||!ores["titanite"].Contains("MK")||guns<10||ammo<10)throw new Exception("Local stats");
    Console.WriteLine("PASS live XML weapons "+guns+" ammo "+ammo+" ore "+ores["titanite"]);
    foreach(string build in new[]{"BuildDepot","Build11","Build12","BuildCenter","BuildOps102","BuildDesk102","BuildQuick10","Build131"}){Console.WriteLine(build);call(build,null);}
    foreach(string name in new[]{"depot","hub11","pilot12","center","ops","desk10","quick10","grow131"}){
     if(t.GetField(name,fl)==null)throw new Exception(name);
     walk((Form)field(name));
    }
    Action<Control> bounds=container=>{
     foreach(Control child in container.Controls){
      if(!container.ClientRectangle.Contains(child.Bounds))throw new Exception("outside "+child.Text);
      foreach(Control other in container.Controls)if(child!=other&&child.Bounds.IntersectsWith(other.Bounds))throw new Exception("overlap "+child.Text+" / "+other.Text);
     }
    };
    var home=(Panel)field("simple13");bounds(home);
    foreach(Panel part in home.Controls.OfType<Panel>())bounds(part);
    Action<Control> textFit=container=>{
     foreach(Label label in container.Controls.OfType<Label>()){
      if(label.Text.Length==0)continue;
      var size=TextRenderer.MeasureText(label.Text,label.Font,new Size(label.Width,1000),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix);
      if(size.Height>label.Height||size.Width>label.Width)throw new Exception("CLIP "+label.Text+" "+size+" / "+label.Size);
     }
    };
    for(int screen=0;screen<4;screen++){
     call("Home13",new object[]{screen});textFit(home);
     foreach(Panel part in home.Controls.OfType<Panel>())textFit(part);
    }
    var growth=(Form)field("grow131");bounds(growth);var edit=(Panel)field("edit131");
    if(edit.Enabled)throw new Exception("offline edit");
    using(var mm=System.IO.MemoryMappedFiles.MemoryMappedFile.CreateNew(null,5439488))
    using(var mem=mm.CreateViewAccessor()){
     const int b=5373952;
     t.GetField("v",fl).SetValue(f,mem);t.GetField("sweepId",fl).SetValue(f,1);t.GetField("scanAt",fl).SetValue(f,DateTime.UtcNow);
     mem.Write(0,3);mem.Write(b+44,2);mem.Write(b+52,14);mem.Write(b+40,25);
     for(int i=0;i<2;i++){
      int p=b+128+i*192;
      mem.Write(p,12+i);mem.Write(p+4,99900);mem.Write(p+8,15);mem.Write(p+12,1);mem.Write(p+16,i);mem.Write(p+20,34);
      for(int j=0;j<5;j++)mem.Write(p+24+4*j,(float)(70+i+j));
      var nm=System.Text.Encoding.UTF8.GetBytes("Morgan · Captain #"+(i+1));mem.Write(p+44,nm.Length);mem.WriteArray(p+48,nm,0,nm.Length);
     }
     call("Refresh131",null);var selector=(Button)field("member131");call("Select131",new object[]{13});if(!selector.Text.Contains("#2"))throw new Exception("Selected name missing");
     if(!edit.Enabled||((NumericUpDown[])field("set131"))[0].Value!=71||!((Label)field("shield131")).Text.Contains("1 / 2"))throw new Exception("crew read");
     foreach(Control child in edit.Controls){
      if(!edit.ClientRectangle.Contains(child.Bounds))throw new Exception("outside "+child.Text);
      foreach(Control other in edit.Controls)if(child!=other&&child.Bounds.IntersectsWith(other.Bounds))throw new Exception("overlap "+child.Text+" / "+other.Text);
     }
     var small=new Rectangle(0,0,700,500);var fit=t.Assembly.GetType("WindowFit102").GetMethod("FitArea102");using(var fixture=new Form{ClientSize=growth.ClientSize}){fit.Invoke(null,new object[]{fixture,fixture.ClientSize,small});if(!fixture.AutoScroll||!small.Contains(fixture.Bounds))throw new Exception("small screen fit");}
     walk(growth);textFit(growth);textFit(edit);
     using(var img=new Bitmap(growth.Width,growth.Height)){growth.DrawToBitmap(img,new Rectangle(Point.Empty,img.Size));img.Save("bin/"+(english?"en":"zh")+"-growth.png",System.Drawing.Imaging.ImageFormat.Png);}
     call("Ask131",new object[]{8,true,0,10});
     if(mem.ReadInt32(b)!=8||mem.ReadInt32(b+16)!=10||edit.Enabled)throw new Exception("growth send");
     mem.Write(b+32,mem.ReadInt32(b+24));mem.Write(b+36,1);mem.Write(b,0);call("Refresh131",null);if(!edit.Enabled)throw new Exception("receipt");
     var input=(NumericUpDown[])field("set131");
     int offset131=b+128+192;
     mem.Write(offset131+24,79f);call("Refresh131",null);if(input[0].Value!=79)throw new Exception("stale skill input");
     input[0].Value=86;mem.Write(offset131+24,80f);call("Refresh131",null);if(input[0].Value!=86)throw new Exception("edited skill overwritten");
     var wide=System.Text.Encoding.UTF8.GetBytes(new string('舰',22)+" · "+new string('医',12)+" #65535");
     mem.Write(offset131+44,wide.Length);mem.WriteArray(offset131+48,wide,0,wide.Length);call("Refresh131",null);
     if(!selector.Text.EndsWith("#65535")||TextRenderer.MeasureText(selector.Text,selector.Font).Width>selector.Width)throw new Exception("ID clipped");
     mem.Write(b+52,15);mem.Write(b+44,1);call("Refresh131",null);
     if((int)field("selected131")!=-1||input[0].Enabled||!selector.Enabled)throw new Exception("silent retarget");
     call("Select131",new object[]{12});if(!input[0].Enabled||input[0].Value!=70)throw new Exception("reselect");
     mem.Write(b+44,321);call("Refresh131",null);if(edit.Enabled)throw new Exception("oversize roster accepted");
     mem.Write(b+44,1);mem.Write(b+128+24,float.NaN);call("Refresh131",null);if(edit.Enabled)throw new Exception("invalid skill accepted");mem.Write(b+128+24,70f);
     call("Refresh131",null);if(!edit.Enabled)throw new Exception("recovery");
     Console.WriteLine("PASS growth long names, no silent retarget, input edits, invalid frame recovery");
     mem.Write(0,2);call("Refresh131",null);if(edit.Enabled||selector.Text!="—")throw new Exception("disconnected");
     t.GetField("v",fl).SetValue(f,null);t.GetField("sweepId",fl).SetValue(f,0);
     Console.WriteLine("PASS growth: geometry, selection, protection, rate command, ack and disconnect");
    }

    var pilot=(Form)field("pilot12");
    var list=(ListBox)field("list12");
    var body=(TextBox)field("text12");
    for(int pageIndex=0;pageIndex<9;pageIndex++){
     call("Page12",new object[]{pageIndex});
     if(list.Items.Count==0||body.Text.Length==0||body.Text.Contains("Exception"))throw new Exception("Page "+pageIndex);
     if(pageIndex==1&&list.Items.Count<50||pageIndex==2&&list.Items.Count<20||pageIndex==3&&list.Items.Count!=12||pageIndex==8&&list.Items.Count!=10)throw new Exception("Incomplete page "+pageIndex);
     if(pageIndex==7){
      var search=(TextBox)field("find12");search.Text=english?"welding tool":"焊接工具";if(list.Items.Count==0)throw new Exception("Search");search.Text="";
     }
     if(pageIndex==2||pageIndex==3||pageIndex==5){
      using(var bmp=new Bitmap(pilot.Width,pilot.Height)){
       pilot.DrawToBitmap(bmp,new Rectangle(Point.Empty,bmp.Size));
       bmp.Save("bin/"+(english?"en":"zh")+"Coach"+pageIndex+".png",System.Drawing.Imaging.ImageFormat.Png);
      }
     }
     Console.WriteLine("PASS page "+pageIndex+" rows "+list.Items.Count);
    }
    string q=(string)call("TaskStep13",new object[]{new[]{"Q","1","Test",english?"Active mission":"进行中","mining","1","","",""}});
    if(!q.Contains(english?"cutter":"切割器"))throw new Exception(q);
    using(var manual=(Form)Activator.CreateInstance(t.Assembly.GetType("Manual"),new object[]{t.GetField("dir",fl|BindingFlags.Static).GetValue(null)})){
     walk(manual);
     var find=(TextBox)manual.GetType().GetField("query",fl).GetValue(manual);
     var results=(ListBox)manual.GetType().GetField("list",fl).GetValue(manual);
     find.Text=english?"welding tool":"焊接工具";
     if(results.Items.Count==0)throw new Exception("Handbook search");
    }
    Console.WriteLine("PASS handbook, mission guidance, controls "+inspected);
   }finally{((NotifyIcon)t.GetField("tray",fl).GetValue(f)).Dispose();}
  }
 }
}









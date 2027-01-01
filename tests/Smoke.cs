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
    foreach(string build in new[]{"BuildDepot","Build11","Build12","BuildCenter","BuildOps102","BuildDesk102","BuildQuick10"}){Console.WriteLine(build);call(build,null);}
    foreach(string name in new[]{"depot","hub11","pilot12","center","ops","desk10","quick10"}){
     if(t.GetField(name,fl)==null)throw new Exception(name);
     walk((Form)field(name));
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








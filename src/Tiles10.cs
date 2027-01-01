using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
partial class Dive{
 void HideTiles10(bool dispose=false){
  for(int i=0;i<3;i++)if(tiles10[i]!=null){if(dispose){tiles10[i].Dispose();tiles10[i]=null;}else if(tiles10[i].Visible)tiles10[i].Hide();}
 }
 bool TileOn10(int i){
  if(menu90)return false;
  return i==0?((layers&128)!=0||mode12>0):i==1?!hud&&((layers&256)!=0||mode12>=2)&&hintTitle!="":(Layer11(layers)&512)!=0;
 }
 void Tiles10(Rectangle gameArea){
  for(int i=0;i<3;i++){
   if(!TileOn10(i)){if(tiles10[i]!=null&&tiles10[i].Visible)tiles10[i].Hide();continue;}
   int index=i;var r=TileRect10(i,gameArea.Size,false);r.Offset(gameArea.Location);
   var tile=tiles10[i];if(tile==null){tile=tiles10[i]=new Sky90{draw=(g,s)=>PaintTile10(index,g,s)};}
   if(tile.Bounds!=r)tile.Bounds=r;
   var alpha=layouts[profile10].alpha[i]/100.0;if(Math.Abs(tile.Opacity-alpha)>.001)tile.Opacity=alpha;
   if(!tile.Visible)tile.Show();tile.Invalidate();
  }
 }
 Dictionary<string,string> oreNames10=new Dictionary<string,string>();
 void OreTable10(){
  using(var r=new System.IO.StreamReader(typeof(Dive).Assembly.GetManifestResourceStream("ore"))){
   while(!r.EndOfStream){string[] parts=r.ReadLine().Split('|');if(parts.Length!=3)continue;oreNames10[parts[0]]=parts[0]+" "+parts[1]+"MK"+(parts[2]==""?"":" · "+parts[2].Split('、')[0]);}
  }
 }
 string Ore10(string name){string label;return oreNames10.TryGetValue(name,out label)?label:name;}
 string Mini10(){
  if(mode12>=2&&curId!="")return Describe12(curId,hint90);if(defs.Count==0||curId=="")return hint90;

  System.Xml.Linq.XElement e;if(!defs.TryGetValue(curId,out e))return hint90;
  var f=Kids80(e,"Fabricate").FirstOrDefault();
  if(f==null)return hint90;
  string ingredients=string.Join("、",Kids80(f,"RequiredItem").Select(m=>(Attr(m,"identifier")==""?Attr(m,"tag"):Item80(Attr(m,"identifier")))+"×"+Math.Max(1,Num(Attr(m,"amount")))));
  return ingredients==""?hint90:"材料  "+ingredients+"\n"+hint90;
 }
 string Scene10(){
  if(frame.Length==0)return "";
  var h=frame[0];bool away=h[3]=="离艇";
  if(!auto10)return away?"离艇":"艇内";
  if(away)return Num(h[4])<40?"低氧返艇":"探索";
  if(faults.Any(n=>n.rank<=2))return "抢险";
  if(frame.Skip(1).Any(r=>r[0]=="1"))return "战斗";
  if(curId.Contains("fabricator"))return "加工";
  if(curId.Contains("periscope")||curId.Contains("turret"))return "炮位";
  if(curId.Contains("navigation")||curId.Contains("sonar"))return "驾驶";
  var s=Rows("S",9).FirstOrDefault();return s!=null&&s[1]=="1"?"停靠":"航行";
 }
 string Advice10(){
  if(auto10&&frame.Length>0&&frame[0][3]=="离艇"){
   var home=frame.Skip(1).FirstOrDefault(r=>r[0]=="8"&&r[5]=="返艇");
   return (home==null?"查看返艇方向":"距艇心 "+home[3]+" m")+"    "+(Num(frame[0][4])<40?"角色缺氧，先检查供氧并撤离":"检查气瓶余量和返程路线");
  }
  if(topic!="")return coach.Text;if(auto10&&Ready80()){var threat=Threat11();if(threat!="")return threat;}
  if(auto10&&scene10=="战斗")return "敌对目标    "+string.Join("、",frame.Skip(1).Where(r=>r[0]=="1").OrderBy(r=>Num(r[3])).Take(2).Select(r=>r[5]+" "+r[3]+"m"));
  if(auto10&&scene10=="加工")return "Ctrl+Alt+F 查配方和物资位置";
  if(auto10&&scene10=="停靠")return "核对补给、燃料和船员，确认后离站";
  return next70;
 }
 void PaintTile10(int i,Graphics g,Size size){
  if(frame.Length==0)return;
  int w=size.Width,h=size.Height;g.Clear(Ink);
  if(i==2){
   var rooms=Rows("H",11).ToArray();if(rooms.Length==0)return;
   float x0=rooms.Min(r=>Num(r[2])-Num(r[4])/2f),y0=rooms.Min(r=>-Num(r[3])-Num(r[5])/2f);
   float ratio=Math.Min((w-16)/Math.Max(1,rooms.Max(r=>Num(r[2])+Num(r[4])/2f)-x0),(h-16)/Math.Max(1,rooms.Max(r=>-Num(r[3])+Num(r[5])/2f)-y0));
   foreach(var r in rooms)using(var b=new SolidBrush(r[10]=="1"||Num(r[8])>0?Color.Tomato:r[9]=="1"?Color.SlateGray:Num(r[6])>=25?Color.CornflowerBlue:Num(r[7])<30?Gold:Color.Teal))
    g.FillRectangle(b,8+(int)((Num(r[2])-Num(r[4])/2f-x0)*ratio),8+(int)((-Num(r[3])-Num(r[5])/2f-y0)*ratio),Math.Max(1,(int)(Num(r[4])*ratio)-1),Math.Max(1,(int)(Num(r[5])*ratio)-1));
   return;
  }
  using(var f=new Font("Microsoft YaHei UI",Math.Max(10,h*.127f),FontStyle.Regular,GraphicsUnit.Pixel)){
   Action<int,string,Color> row=(n,text,col)=>TextRenderer.DrawText(g,text,f,new Rectangle(10,n*h/4,w-18,h/4),col,TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter);
   if(i==1){
    row(0,hintTitle,Mint);TextRenderer.DrawText(g,Mini10(),f,new Rectangle(10,h/4,w-20,h*3/4-4),Color.White,TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis);return;
   }
   var data=frame[0];var session=Rows("S",9).FirstOrDefault();scene10=Scene10();
   string rod=string.Join("/",Rows("P",3).Select(r=>r[2]+"%"));
   row(0,scene10+"    "+data[2]+" km/h    氧 "+data[4]+"    HP "+data[5]+"    堆 "+(rod==""?"—":rod),Mint);
   row(1,"故障 "+faults.Count+"    生物 "+beasts.Count+"    缺货 "+shortages+"    "+(session==null?"同步中":session[3]),Color.White);
   row(2,mode12>0&&Ready80()?Prompt12():Advice10(),Gold);if(mode12==3&&watchName==""&&Ready80()){row(3,Step12(),Gray);return;}
   row(3,!shortcuts.Checked?"面板未启用热键":watchName!=""?"追踪 "+watchName+"   "+frame.Count(r=>r[0]=="16")+" 处":"Ctrl+Alt    "+KeyName901(1)+" 菜单    "+KeyName901(0)+" 隐藏    "+KeyName901(6)+" 搜索",Gray);
  }
 }
}




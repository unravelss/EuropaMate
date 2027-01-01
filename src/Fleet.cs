using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
partial class Manual {
 class Boat {
  public string id,name,role,guns,shop;
  public int tier,min,max,price,slots,suits;
  public List<Cabin> rooms=new List<Cabin>();
  public override string ToString(){return name;}
  public string Summary(){return name+"   T"+tier+"  "+role+"   "+min+"–"+max+" 人    "+price.ToString("N0")+" MK";}
 }
 class Cabin {
  public RectangleF box;public string name;
  public List<string> tools=new List<string>();
  public Rectangle pixels;
 }
 List<Boat> fleet=new List<Boat>();
 static RectangleF RectOf(XElement e){
  var r=A(e,"rect").Split(',');if(r.Length!=4)return RectangleF.Empty;
  var z=r.Select(x=>float.Parse(x,System.Globalization.CultureInfo.InvariantCulture)).ToArray();
  return new RectangleF(z[0],-z[1],z[2],z[3]);
 }
 static string CountNames(IEnumerable<string> names){
  return string.Join("、",names.GroupBy(x=>x).Select(x=>x.Key+(x.Count()>1?" ×"+x.Count():"")));
 }
 void BoatData(XElement e,string id,string cls){
  if(cls!="Attack"&&cls!="Scout"&&cls!="Transport")return;
  var b=new Boat{id=id,name=Word("submarine.name."+id,id),role=cls=="Attack"?"攻击":cls=="Scout"?"侦察":"运输",
   tier=int.Parse(A(e,"tier")),price=int.Parse(A(e,"price")),min=int.Parse(A(e,"recommendedcrewsizemin")),max=int.Parse(A(e,"recommendedcrewsizemax"))};
  foreach(var h in Kids(e,"Hull")){
   var r=RectOf(h);if(r.Width<=0||r.Height<=0)continue;
   string raw=A(h,"RoomName");
   b.rooms.Add(new Cabin{box=r,name=Word(raw,raw==""?"舱区":raw.Replace("roomname.",""))});
  }
  var ids=Kids(e,"Item").Select(x=>A(x,"identifier")).ToArray();
  var weapons=new[]{"coilgun","pulselaser","railgun","flakcannon","doublecoilgun","chaingun"};
  b.guns=CountNames(ids.Where(x=>weapons.Contains(x)).Select(x=>NameOf(x)));
  b.shop=(ids.Contains("fabricator")?"造":"–")+(ids.Contains("deconstructor")?"拆":"–")+(ids.Contains("medicalfabricator")?"医":"–");
  b.slots=ids.Count(x=>x.EndsWith("turrethardpoint"));b.suits=ids.Count(x=>x=="divingsuitlocker");
  string[] useful={"ladder","engine","largeengine","shuttleengine","outpostoxygenerator","navterminal","statusmonitor","periscope","fabricator","medicalfabricator","deconstructor","divingsuitlocker","reactor1","oxygenerator","shuttleoxygenerator","supercapacitor","battery","pump","smallpump","junctionbox","crateshelf","fireextinguisher","medcabinet","steelcabinet","oxygentankshelf2","coilgunloader","pulselaserloader","railgunloader","chaingunloader","doublecoilgunloader","flakcannonloader"};
  foreach(var item in Kids(e,"Item")){
   string key=A(item,"identifier");if(!useful.Contains(key))continue;
   var r=RectOf(item);if(r.IsEmpty)continue;
   foreach(var c in b.rooms)if(key=="ladder"?c.box.IntersectsWith(r):c.box.Contains(r.X+r.Width/2,r.Y+r.Height/2))c.tools.Add(key);
  }
  if(b.rooms.Count>0)fleet.Add(b);
 }
 FleetWindow shipWindow;
 void OpenShips(){
  if(fleet.Count==0){MessageBox.Show("未读取到原版艇文件，请检查游戏安装目录。");return;}
  if(shipWindow==null||shipWindow.IsDisposed)shipWindow=new FleetWindow(this);
  var page=list.SelectedItem as Entry;
  if(page!=null){
   var boat=fleet.FirstOrDefault(x=>page.cat=="原版潜艇"?page.code==x.id:page.cat=="换艇笔记"?page.title==x.name+" · 换艇笔记":page.cat=="儒艮级入门"?x.id=="Dugong":page.title.StartsWith("野獾级第一趟")&&x.id=="Barsuk");
   if(boat!=null)shipWindow.LoadBoat(boat);
  }
  if(!shipWindow.Visible)shipWindow.Show(this);
  shipWindow.WindowState=FormWindowState.Normal;shipWindow.Activate();
 }
 class Diagram:Panel{public Diagram(){DoubleBuffered=true;}}
 class FleetWindow:Form{
  Manual owner;
  ComboBox role=new ComboBox(),tier=new ComboBox(),basis=new ComboBox(),find=new ComboBox();
  NumericUpDown crew=new NumericUpDown(),money=new NumericUpDown();
  ListView rows=new ListView();
  Label delta=new Label(),room=new Label(),caption=new Label();
  Diagram map=new Diagram();
  Boat current;Cabin selected;
  Color gold=Color.FromArgb(255,207,126);
  Control Place(Control c,int x,int y,int w,int h){
   c.Bounds=new Rectangle(x,y,w,h);c.BackColor=owner.panel;c.ForeColor=owner.soft;Controls.Add(c);return c;
  }
  Label L(string t,int x,int y,int w){var l=new Label{Text=t,TextAlign=ContentAlignment.MiddleLeft};Place(l,x,y,w,28);l.BackColor=owner.ink;return l;}
  void Box(ComboBox b,int x,int y,int w,object[] values){
   Place(b,x,y,w,28);b.DropDownStyle=ComboBoxStyle.DropDownList;b.Items.AddRange(values);b.SelectedIndex=0;
  }
  void ButtonOf(string t,int x,int y,int width,Action action){
   var b=new Button{Text=t,FlatStyle=FlatStyle.Flat};Place(b,x,y,width,30);b.FlatAppearance.BorderSize=0;b.ForeColor=owner.mint;b.Click+=delegate{action();};
  }
  public FleetWindow(Manual m){
   owner=m;Font=m.Font;Text="选艇与换船   /   原版舱室图";BackColor=m.ink;AutoScaleMode=AutoScaleMode.None;
   StartPosition=FormStartPosition.CenterScreen;ClientSize=new Size(995,685);MinimumSize=new Size(1012,640);WindowFit102.FitPanel102(this);KeyPreview=true;
   var boats=m.fleet.OrderBy(b=>b.id=="Dugong"?0:b.tier).ThenBy(b=>b.price).ToArray();
   L("现艇",16,12,42);Box(basis,58,12,150,boats);
   L("人数",224,12,44);Place(crew,268,12,54,26);crew.Maximum=99;
   L("购艇预算 MK",339,12,100);Place(money,440,12,100,26);money.Maximum=9999999;money.Increment=1000;money.ThousandsSeparator=true;
   Box(role,555,12,108,new[]{"全部艇型","侦察","攻击","运输"});Box(tier,675,12,98,new[]{"全部等级","T1","T2","T3"});
   ButtonOf("重置筛选",784,11,91,ResetFilters);
   ButtonOf("换船攻略",883,11,96,delegate{Go("换船流程");});
   L("人数与预算填 0 表示不限。按建议最低人数筛选，预算请先扣除补给费。造 / 拆 / 医 表示加工台、解构仪、医疗加工台。",16,45,965).ForeColor=m.soft;
   Place(rows,16,79,963,194);rows.View=View.Details;rows.FullRowSelect=true;rows.MultiSelect=false;rows.HideSelection=false;rows.BorderStyle=BorderStyle.None;rows.Font=new Font("Microsoft YaHei UI",9);rows.HeaderStyle=ColumnHeaderStyle.Nonclickable;
   int[] widths={146,85,75,101,85,314,60,60};int k=0;
   foreach(var s in new[]{"候选艇","等级 / 型","建议人数","基础价 MK","造 拆 医","原装火炮","空位","服柜"})rows.Columns.Add(s,widths[k++]);
   Place(delta,16,279,963,53);delta.ForeColor=gold;delta.Padding=new Padding(8,4,0,0);
   Place(caption,16,340,530,29);caption.ForeColor=m.mint;caption.BackColor=m.ink;caption.TextAlign=ContentAlignment.MiddleLeft;
   Box(find,554,340,188,new[]{"点选舱室","导航终端","反应堆","制氧机","潜水服柜","水泵","潜望镜","加工台","医疗加工台","解构仪","接线盒","梯子"});
   ButtonOf("看本艇攻略",751,338,111,delegate{if(current!=null)Go(current.id=="Dugong"?"儒艮级入门":current.id=="Barsuk"?"野獾级第一趟":current.name+" · 换艇笔记");});
   ButtonOf("参数卡",871,338,108,delegate{if(current!=null)Go(current.name+" · "+current.id);});
   Place(map,16,379,963,199);map.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;map.BackColor=Color.FromArgb(9,19,30);map.Cursor=Cursors.Hand;
   Place(room,16,584,963,58);room.Anchor=AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;room.Padding=new Padding(8,5,0,0);
   var note=L("示意图按原版舱区坐标绘制，左为艇尾。点击色块查主要设备。只统计主文件，不含改装和附艇。以船商实际报价和库存为准。",16,647,967);note.Anchor=AnchorStyles.Bottom|AnchorStyles.Left;
   map.Paint+=PaintRooms;map.Resize+=delegate{map.Invalidate();};
   map.MouseClick+=delegate(object s,MouseEventArgs e){if(current==null)return;var c=current.rooms.FirstOrDefault(x=>x.pixels.Contains(e.Location));if(c!=null){find.SelectedIndex=0;selected=c;Describe();}};
   rows.SelectedIndexChanged+=delegate{if(rows.SelectedItems.Count>0)Choose((Boat)rows.SelectedItems[0].Tag);};
   role.SelectedIndexChanged+=delegate{Fill();};tier.SelectedIndexChanged+=delegate{Fill();};crew.ValueChanged+=delegate{Fill();};money.ValueChanged+=delegate{Fill();};
   basis.SelectedIndexChanged+=delegate{Compare();};find.SelectedIndexChanged+=delegate{Locate();};
   KeyDown+=delegate(object s,KeyEventArgs e){if(e.KeyCode==Keys.Escape)Close();};Fill();
  }
  void Go(string s){Hide();owner.Activate();owner.Lookup(s);}
  public void LoadBoat(Boat b){current=b;find.SelectedIndex=0;ResetFilters();foreach(ListViewItem row in rows.Items)if(row.Tag==b){row.Selected=true;row.Focused=true;row.EnsureVisible();}Choose(b);}
  void ResetFilters(){crew.Value=money.Value=0;role.SelectedIndex=tier.SelectedIndex=0;Fill();}
  void Fill(){
   rows.BeginUpdate();rows.Items.Clear();
   foreach(var b in owner.fleet.Where(x=>(role.SelectedIndex==0||role.Text==x.role)&&(tier.SelectedIndex==0||x.tier==tier.SelectedIndex)&&(money.Value==0||x.price<=money.Value)&&(crew.Value==0||x.min<=crew.Value)).OrderBy(x=>x.tier).ThenBy(x=>x.price)){
    var row=new ListViewItem(new[]{b.name,"T"+b.tier+" "+b.role,b.min+"–"+b.max,b.price.ToString("N0"),b.shop,b.guns,b.slots.ToString(),b.suits.ToString()}){Tag=b};
    if(b.id=="Dugong")row.ForeColor=owner.mint;rows.Items.Add(row);
   }
   rows.EndUpdate();
   if(rows.Items.Count==0){Choose(null);return;}
   var match=rows.Items.Cast<ListViewItem>().FirstOrDefault(x=>x.Tag==(current??basis.SelectedItem))??rows.Items[0];
   match.Selected=true;match.Focused=true;match.EnsureVisible();Choose((Boat)match.Tag);
  }
  void Choose(Boat b){current=b;Compare();Locate();}
  void Compare(){
   if(current==null){delta.Text="没有符合条件的主艇。试试降低目标等级或放宽预算，人数填 0 可查看全表。";return;}
   var a=(Boat)basis.SelectedItem;var b=current;
   delta.Text="现艇    "+a.Summary()+"     →     "+b.Summary()+"\n"+(a==b?"当前为现艇。选择上表另一行，对照两艘艇的设备。":"基础价差 "+(b.price-a.price).ToString("+#,0;-#,0;0")+" MK（按整艇报价备款）    服柜 "+a.suits+" → "+b.suits+"    工位 "+a.shop+" → "+b.shop+"    "+(crew.Value>0&&crew.Value>b.max?"超过建议人数，复查装备数量。":"请另留弹药和燃料预算。"));
  }
  bool Hit(Cabin c){
   string[] ids={"","navterminal","reactor1","oxygenerator","divingsuitlocker","pump","periscope","fabricator","medicalfabricator","deconstructor","junctionbox","ladder"};
   int n=find.SelectedIndex;return n>0&&(c.tools.Contains(ids[n])||n==3&&(c.tools.Contains("shuttleoxygenerator")||c.tools.Contains("outpostoxygenerator"))||n==5&&c.tools.Contains("smallpump"));
  }
  void Locate(){selected=current==null?null:current.rooms.FirstOrDefault(Hit);Describe();}
  void Describe(){
   map.Invalidate();caption.Text=current==null?"":current.name+"   /   "+current.id+"     ·     "+current.rooms.Count+" 个舱区     ·     "+(find.SelectedIndex==0?"点击舱室或右侧选择设备":"匹配 "+current.rooms.Count(Hit)+" 个舱区");
   if(current==null){room.Text="";return;}
   if(selected==null){room.Text=find.SelectedIndex==0?"点图上的舱室查看主要设备。窄舱可用右上角设备列表定位。":"主艇舱区内未匹配到"+find.Text+"，请核对原装配置或附艇。";return;}
   string t=CountNames(selected.tools.Select(x=>owner.NameOf(x)));
   room.Text=selected.name+"   /   "+(find.SelectedIndex==0?"舱内设备":"高亮所有匹配舱区，下方显示首个舱区")+"\n"+(t==""?"未记录主要设备":t);
  }
  void PaintRooms(object sender,PaintEventArgs e){
   if(current==null)return;var a=current.rooms;
   float x=a.Min(c=>c.box.Left),y=a.Min(c=>c.box.Top),w=a.Max(c=>c.box.Right)-x,h=a.Max(c=>c.box.Bottom)-y;
   float z=Math.Min((map.Width-24)/w,(map.Height-18)/h);
   using(var bg=new SolidBrush(Color.FromArgb(34,64,83)))using(var high=new SolidBrush(owner.mint))using(var edge=new Pen(Color.FromArgb(88,132,151))){
    foreach(var c in a){
     var r=c.box;var p=c.pixels=new Rectangle((int)((map.Width-w*z)/2+(r.X-x)*z),(int)((map.Height-h*z)/2+(r.Y-y)*z),Math.Max(1,(int)(r.Width*z)-2),Math.Max(1,(int)(r.Height*z)-2));
     bool on=c==selected||Hit(c);e.Graphics.FillRectangle(on?high:bg,p);e.Graphics.DrawRectangle(edge,p);
     if(p.Width>44&&p.Height>17)TextRenderer.DrawText(e.Graphics,c.name,Font,p,on?owner.ink:owner.soft,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine);
    }
   }
  }
 }
}







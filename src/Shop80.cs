using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Xml.Linq;
partial class Dive{
 Dictionary<string,XElement> defs=new Dictionary<string,XElement>(StringComparer.OrdinalIgnoreCase);
 ListBox parts80;TextBox craft80,find80;PictureBox icon80;ComboBox recipe80;bool filling;
 string Item80(string id){var item=basic.FirstOrDefault(b=>b.id==id);return item==null?id:item.name;}
 static IEnumerable<XElement> Kids80(XElement e,string name){return e.Elements().Where(x=>x.Name.LocalName.Equals(name,StringComparison.OrdinalIgnoreCase));}
 void SetupShop(Control p){
  if(depot==null)BuildDepot();
  find80=Add80(p,new TextBox(),16,14,271,30);find80.Text="扳手";
  parts80=Add80(p,new ListBox{IntegralHeight=false},16,55,271,341);
  icon80=Add80(p,new PictureBox{SizeMode=PictureBoxSizeMode.Zoom},302,14,70,70);
  recipe80=Add80(p,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},388,19,459,34);
  Txt(p,"原版配方 · 只补一批直接材料 · 双击材料名称可搜索",389,49,470,33,Gray,9);
  craft80=Box80(p,302,96,547,300);
  B80(p,"查存放位置",16,406,130,()=>{if(Picked80==null)return;if(center==null||!center.Visible)ToggleCenter();Page70(1);query70.Text=Picked80.id;center.Activate();});
  B80(p,"查看攻略",157,406,130,()=>{if(Picked80!=null)Lookup80(Picked80.name);});
  B80(p,"刷新库存",302,406,130,()=>Craft80(false));
  B80(p,"生成缺少的材料",444,406,211,()=>Craft80(true));
  B80(p,"全套探险装备",667,406,182,()=>Order80(kits.Last().Skip(1).ToArray()));
  find80.TextChanged+=delegate{Find80();};parts80.SelectedIndexChanged+=delegate{Recipe80();};recipe80.SelectedIndexChanged+=delegate{if(!filling)Craft80(false);};
  craft80.DoubleClick+=delegate{int i=craft80.Text.Substring(0,Math.Min(craft80.TextLength,craft80.SelectionStart)).Count(ch=>ch=='\n');if(i>=0&&i<craft80.Lines.Length){var s=craft80.Lines[i].Trim();if(s.StartsWith("• "))find80.Text=s.Substring(2).Split('×')[0].Trim();}};
  Find80();
 }
 Entry Picked80{get{return parts80.SelectedItem as Entry;}}
 void Find80(){
  parts80.BeginUpdate();parts80.Items.Clear();var q=find80.Text.Trim();
  parts80.Items.AddRange(basic.Where(b=>(b.name+" "+b.id).IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0).OrderByDescending(b=>b.name==q||b.id==q).ThenBy(b=>b.name).Cast<object>().ToArray());
  parts80.EndUpdate();if(parts80.Items.Count>0)parts80.SelectedIndex=0;else Recipe80();
 }
 void Recipe80(){
  filling=true;recipe80.Items.Clear();if(icon80.Image!=null){var old=icon80.Image;icon80.Image=null;old.Dispose();}
  var item=Picked80;XElement e;
  if(item!=null&&defs.TryGetValue(item.id,out e)){
   foreach(var f in Kids80(e,"Fabricate"))recipe80.Items.Add("方案 "+(recipe80.Items.Count+1)+"    "+Attr(f,"suitablefabricators")+"    "+Attr(f,"requiredtime")+" 秒");
   if(recipe80.Items.Count>0)recipe80.SelectedIndex=0;
   try{
    var pic=Kids80(e,"InventoryIcon").Concat(Kids80(e,"Sprite")).First();var tex=Attr(pic,"texture");
    var a=Attr(pic,"sourcerect").Split(',').Select(int.Parse).ToArray();
    if(tex.StartsWith("Content/",StringComparison.OrdinalIgnoreCase)&&!tex.Contains("..")&&a.Length==4)
    using(var source=new Bitmap(Path.Combine(dir,tex)))icon80.Image=source.Clone(new Rectangle(a[0],a[1],a[2],a[3]),source.PixelFormat);
   }catch{}
  }
  filling=false;Craft80(false);
 }
 void Tree80(string id,int depth,List<string> lines,HashSet<string> seen){
  XElement def;if(depth>3||lines.Count>70||!defs.TryGetValue(id,out def)||!seen.Add(id))return;
  var r=Kids80(def,"Fabricate").FirstOrDefault();if(r!=null)foreach(var m in Kids80(r,"RequiredItem")){
   var k=Attr(m,"identifier");if(k=="")continue;lines.Add(new string(' ',depth*4)+"• "+Item80(k)+" × "+Math.Max(1,Num(Attr(m,"amount"))));Tree80(k,depth+1,lines,seen);}
  seen.Remove(id);
 }
 void Craft80(bool send){
  var b=Picked80;if(b==null){craft80.Text="没有匹配物品";return;}
  var lines=new List<string>{b.name+"   /   "+b.id,b.desc,""};bool ok=Ready80();
  var missing80=new List<string>();
  if(recipe80.SelectedIndex<0){craft80.Text=string.Join("\r\n",lines)+"没有直接制造配方。";return;}
  var f=Kids80(defs[b.id],"Fabricate").ElementAt(recipe80.SelectedIndex);
  lines.Add("成品 × "+Math.Max(1,Num(Attr(f,"amount")))+"    "+string.Join("  ",Kids80(f,"RequiredSkill").Select(z=>Attr(z,"identifier")+" "+Attr(z,"level"))));
  var seen=new HashSet<string>();var left=Rows("I",9).GroupBy(x=>x[1]).ToDictionary(g=>g.Key,g=>g.Sum(x=>Num(x[7])));
  foreach(var m in Kids80(f,"RequiredItem")){
   string id=Attr(m,"identifier");int qty80=Math.Max(1,Num(Attr(m,"amount")));
   if(id==""||qty80>20||Attr(m,"tag")!=""||Attr(m,"mincondition")!=""||Attr(m,"maxcondition")!=""||Attr(m,"usecondition")!=""){ok=false;lines.Add("请人工核对    "+(id==""?Attr(m,"tag"):Item80(id))+" × "+qty80+"    标签、耐久或数量限制");continue;}
   int have=left.ContainsKey(id)?left[id]:0;int lack=Math.Max(0,qty80-have);left[id]=Math.Max(0,have-qty80);
   lines.Add("• "+Item80(id)+" × "+qty80+(Ready80()?"    有余量 "+have+"    缺 "+lack:"    库存未连接"));
   missing80.AddRange(Enumerable.Repeat(id,lack));Tree80(id,1,lines,seen);
  }
  lines.Add("\r\n缩进为下级首个配方的单批参考。库存含主艇设备及离艇船员，未核对加工台可达性和技能。");
  lines.Add(!ok?"当前不能自动补料，需有效战役及明确的材料要求。":missing80.Count==0?"直接材料已齐。":"直接材料缺 "+missing80.Count+" 件。");
  craft80.Text=string.Join("\r\n",lines);
  if(send&&ok&&missing80.Count>0)Order80(missing80.ToArray(),true);
 }
 int orderScan=-1;
 void Order80(string[] ids,bool materials=false){
  if(!Ready80()||ids.Length==0||ids.Length>20||orderScan==sweepId||v.ReadInt32(140)!=0){MessageBox.Show(ops,"需要新鲜的单人战役数据、空闲队列和 1 至 20 件物品。");return;}
  if(!depot.Visible)ToggleDepot();else depot.Activate();v.Write(192,1);UpdateDepot();
  if(!live||ids.Any(id=>!items.Any(i=>i.id==id))){report.Text="等待本局物品清单加载，或有物品不受支持。请检查后重试。";return;}
  var snapshot=v;int receiver=v.ReadInt32(156),catalog=version;string original=craft80.Text;
  if(MessageBox.Show(depot,"按物品库当前品质、耐久和投放位置生成以下物品？\n"+string.Join("、",ids.Select(Item80)),"确认补给",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
  if(!Ready80()||snapshot!=v||receiver!=v.ReadInt32(156)||catalog!=v.ReadInt32(132)||v.ReadInt32(140)!=0){report.Text="战役或队列已变化，请重试。";return;}
  if(materials){Craft80(false);if(original!=craft80.Text){report.Text="库存已变化，请重新核对材料。";return;}}
  if(Submit(ids))orderScan=sweepId;else report.Text="物品未提交，检查清单、角色与数量后重试。";
 }
}


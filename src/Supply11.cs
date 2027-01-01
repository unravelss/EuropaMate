using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using System.Text;
partial class Dive{
 Dictionary<string,Bitmap> icons11=new Dictionary<string,Bitmap>();
 Bitmap Icon11(Entry entry){
  if(entry==null||!defs.ContainsKey(entry.id)||!(entry.pack=="原版"||entry.pack.Equals("Vanilla",StringComparison.OrdinalIgnoreCase)))return null;
  Bitmap icon;if(icons11.TryGetValue(entry.id,out icon))return icon;
  icons11[entry.id]=null;
  try{
   var el=defs[entry.id].Elements().FirstOrDefault(x=>x.Name.LocalName.Equals("inventoryicon",StringComparison.OrdinalIgnoreCase));
   if(el==null)el=defs[entry.id].Elements().FirstOrDefault(x=>x.Name.LocalName.Equals("sprite",StringComparison.OrdinalIgnoreCase));
   if(el==null)return null;
   string rel=Attr(el,"texture").Replace('/','\\');if(!rel.EndsWith(".png",StringComparison.OrdinalIgnoreCase)||rel.Contains("..")||rel.Contains(":")||Path.IsPathRooted(rel))return null;
   string path=Path.GetFullPath(Path.Combine(rel.StartsWith("Content\\",StringComparison.OrdinalIgnoreCase)?dir:iconBase11[entry.id],rel));
   if(!path.StartsWith(Path.Combine(dir,"Content")+"\\",StringComparison.OrdinalIgnoreCase)||!File.Exists(path))return null;
   var a=Attr(el,"sourcerect").Split(',').Select(int.Parse).ToArray();if(a.Length!=4||a[2]<=0||a[3]<=0)return null;
   if(atlas11==null||sheet11!=path){if(atlas11!=null)atlas11.Dispose();atlas11=null;using(var fs=File.OpenRead(path))using(var src=Image.FromStream(fs)){atlas11=new Bitmap(src);}sheet11=path;}
   var rec=new Rectangle(a[0],a[1],a[2],a[3]);if(!new Rectangle(Point.Empty,atlas11.Size).Contains(rec))return null;
   float factor=64f/Math.Max(a[2],a[3]);icon=new Bitmap(64,64);
   using(var g=Graphics.FromImage(icon))g.DrawImage(atlas11,new Rectangle((int)(32-a[2]*factor/2),(int)(32-a[3]*factor/2),Math.Max(1,(int)(a[2]*factor)),Math.Max(1,(int)(a[3]*factor))),rec,GraphicsUnit.Pixel);
   return icons11[entry.id]=icon;
  }catch{return null;}
 }
 Bitmap atlas11;string sheet11;
 Dictionary<string,string> iconBase11=new Dictionary<string,string>();
 ListBox catalog11,basket11;TextBox query11,detail11;NumericUpDown qty11;Label feedback11;Button slot11;int slotNumber11;List<Entry> listed11;
 Dictionary<string,int> kit11=new Dictionary<string,int>();Dictionary<string,string> sources11=new Dictionary<string,string>();
 List<string> recent11=new List<string>();
 string path11=Path.Combine(Install.Data,"supplies13");
 string KitPath11(){return Path.Combine(path11,"kit"+slotNumber11+".txt");}
 void SupplyPane11(Control p){
  query11=Add80(p,new TextBox(),16,15,370,30);SearchField(query11,16,12,375);
  catalog11=Add80(p,new ListBox{IntegralHeight=false,SelectionMode=SelectionMode.MultiExtended},16,57,375,303);StyleList(catalog11);
  detail11=Box80(p,16,368,375,90);qty11=Add80(p,new NumericUpDown{Minimum=1,Maximum=20,Value=1},16,472,60,28);
  Action11(p,"加入清单",84,465,128,AddSupply11,true);Action11(p,"追踪所选",220,465,171,()=>TrackMany11(catalog11.SelectedItems.Cast<Entry>().ToArray()));
  slot11=Action11(p,"套装 1    /    切换",414,12,167,()=>{slotNumber11=(slotNumber11+1)%5;slot11.Text="套装 "+(slotNumber11+1)+"    /    切换";feedback11.Text="点击载入读取此槽位，保存将写入当前清单";});
  slotNumber11=0;
  Action11(p,"保存",591,12,90,()=>{if(kit11.Count==0){feedback11.Text="请先加入物品";return;}Directory.CreateDirectory(path11);File.WriteAllLines(KitPath11(),kit11.Select(k=>k.Key+"\t"+k.Value+"\t"+sources11[k.Key]));feedback11.Text="已保存到套装 "+(slotNumber11+1);});
  Action11(p,"载入",691,12,95,LoadKit11);Action11(p,"清空",796,12,105,()=>{kit11.Clear();sources11.Clear();RefreshSupply11(Ready80());});
  Txt(p,"目标  /  可用  /  缺少       ·       补给清单",414,58,489,30,Gray,9);
  basket11=Add80(p,new ListBox{IntegralHeight=false},414,91,487,205);StyleList(basket11);basket11.SelectedIndexChanged+=delegate{int i=basket11.SelectedIndex;if(i>=0&&i<kit11.Count){string id=kit11.Keys.ElementAt(i);var item=Match11(id);detail11.Text=(item==null?"来源不符":item.name)+"   /   "+sources11[id]+"\r\n"+id+"\r\n目标数量 "+kit11[id];}};
  Action11(p,"移除",414,305,90,()=>{int i=basket11.SelectedIndex;if(i>=0&&i<kit11.Count){var id=kit11.Keys.ElementAt(i);kit11.Remove(id);sources11.Remove(id);RefreshSupply11(Ready80());}});
  Action11(p,"追踪清单",515,305,120,()=>TrackMany11(kit11.Keys.Select(Match11).ToArray()));
  Action11(p,"最近提交",646,305,123,()=>{if(recent11.Count==0){feedback11.Text="本次还没有提交记录";return;}detail11.Text=string.Join("\r\n",recent11);});
  Action11(p,"查百科",780,305,121,()=>{var b=catalog11.SelectedItem as Entry;if(b!=null)Lookup80(b.name);});
  Txt(p,"左侧按 Ctrl 或 Shift 多选，数字为每种加入数量。按本局可用库存补差额，包含主艇设备和船员携带的物品。每批最多 20 件。",414,347,487,61,Gray,9);
  feedback11=Txt(p,"可以离线编辑清单。进战役后再生成。",414,408,487,48,Gold,9);feedback11.AutoEllipsis=true;
  Action11(p,"整套生成",414,465,229,()=>Give11(false));Action11(p,"一键补齐缺口",655,465,246,()=>Give11(true),true);
  query11.TextChanged+=delegate{Catalog11();};catalog11.SelectedIndexChanged+=delegate{var b=catalog11.SelectedItem as Entry;detail11.Text=b==null?"按名称、标识符、模组名搜索。":b.name+"    /    "+b.pack+"\r\n"+Tip(b.id,b.cat,b.desc)+"\r\n"+b.desc;};
  Catalog11();
 }
 void Catalog11(){
  listed11=items;var keys=query11.Text.Trim().Split(new[]{' ','　'},StringSplitOptions.RemoveEmptyEntries);
  catalog11.BeginUpdate();catalog11.Items.Clear();catalog11.Items.AddRange(items.Where(x=>keys.All(k=>(x.name+" "+x.id+" "+x.pack).IndexOf(k,StringComparison.OrdinalIgnoreCase)>=0)).OrderBy(x=>x.name).ToArray());catalog11.EndUpdate();
  if(catalog11.Items.Count>0)catalog11.SelectedIndex=0;else detail11.Text="没有匹配的物品，请更换关键词。";
 }
 void AddSupply11(){
  var chosen=catalog11.SelectedItems.Cast<Entry>().ToArray();int n=(int)qty11.Value;
  if(chosen.GroupBy(x=>x.id,StringComparer.OrdinalIgnoreCase).Any(g=>g.Count()>1)){feedback11.Text="同一标识符有多个来源，请只选其中一个";return;}if(chosen.Length==0||kit11.Values.Sum()+chosen.Length*n>20||chosen.Any(x=>!items.Contains(x)||sources11.ContainsKey(x.id)&&!Matches11(x,sources11[x.id]))){feedback11.Text="检查选择、物品来源或总数（最多 20 件）";return;}
  foreach(var b in chosen){kit11[b.id]=(kit11.ContainsKey(b.id)?kit11[b.id]:0)+n;sources11[b.id]=b.pack;}
  feedback11.Text="清单合计 "+kit11.Values.Sum()+" 件";RefreshSupply11(Ready80());
 }
 bool Matches11(Entry x,string pack){return x.pack==pack||((pack=="原版"||pack=="Vanilla")&&(x.pack=="Vanilla"||x.pack=="原版"));}
 Entry Match11(string id){return items.FirstOrDefault(x=>x.id==id&&Matches11(x,sources11[id]));}
 void LoadKit11(){
  string src12=KitPath11();if(!File.Exists(src12)&&Path.GetFileName(path11)=="supplies13")src12=Path.Combine(Path.GetDirectoryName(path11),"supplies12",Path.GetFileName(src12));if(!File.Exists(src12)){feedback11.Text="当前槽位没有套装";return;}
  var a=File.ReadAllLines(src12).Select(x=>x.Split('\t')).ToArray();
  if(a.Length<1||a.Length>20||a.Any(x=>x.Length!=3||Num(x[1])<1||Num(x[1])>20||x[0]=="")||a.Sum(x=>Num(x[1]))>20||a.Select(x=>x[0]).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=a.Length){feedback11.Text="套装数据异常，未替换清单";return;}
  basket11.ClearSelected();kit11=a.ToDictionary(x=>x[0],x=>Num(x[1]));sources11=a.ToDictionary(x=>x[0],x=>x[2]);RefreshSupply11(Ready80());feedback11.Text="已载入套装 "+(slotNumber11+1);
 }
 void RefreshSupply11(bool ready){
  if(listed11!=items)Catalog11();var have=Inventory10();int sel=basket11.SelectedIndex;
  var rows=kit11.Select(k=>{var b=Match11(k.Key);int n=have.ContainsKey(k.Key)?have[k.Key]:0;return k.Value+"    /    "+(ready&&b!=null?n+"    /    "+Math.Max(0,k.Value-n):"—    /    —")+"      "+(b==null?"[来源不符] "+k.Key:b.name);}).ToArray();
  if(!rows.SequenceEqual(basket11.Items.Cast<string>())){int top=basket11.TopIndex;basket11.BeginUpdate();try{for(int i=0;i<rows.Length;i++){if(i>=basket11.Items.Count)basket11.Items.Add(rows[i]);else if(!rows[i].Equals(basket11.Items[i]))basket11.Items[i]=rows[i];}while(basket11.Items.Count>rows.Length)basket11.Items.RemoveAt(basket11.Items.Count-1);if(sel>=0&&sel<rows.Length&&basket11.SelectedIndex!=sel)basket11.SelectedIndex=sel;if(top>=0&&top<rows.Length)basket11.TopIndex=top;}finally{basket11.EndUpdate();}}
  if(ready&&v.ReadInt32(144)!=0&&DateTime.UtcNow<orderUntil)feedback11.Text=OrderLine();
 }
 string[] Need11(bool missingOnly){
  var stock11=Inventory10();
  return kit11.SelectMany(k=>Enumerable.Repeat(k.Key,Math.Max(0,k.Value-(missingOnly&&stock11.ContainsKey(k.Key)?stock11[k.Key]:0)))).ToArray();
 }
 void Give11(bool missingOnly){
  if(!Ready80()||v.ReadInt32(208)<=0||sweepId!=v.ReadInt32(212)||!live||v.ReadInt32(140)!=0||v.ReadInt32(132)!=version||orderScan==sweepId||kit11.Count==0||kit11.Keys.Any(k=>Match11(k)==null)){feedback11.Text="需要新鲜战役数据、匹配来源的清单和空闲队列";return;}
  var ids=Need11(missingOnly);if(ids.Length==0){feedback11.Text="当前库存已满足清单";return;}
  var link=v;int who=v.ReadInt32(156),serial=version;
  if(MessageBox.Show(hub11,string.Join("\n",ids.GroupBy(x=>x).Select(g=>Match11(g.Key).name+"  ["+g.Key+"] × "+g.Count()))+"\n"+quality.Text+"  "+dur.Value+"%  "+dest.Text+"\n可能写入存档，确认生成？","物资确认",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
  if(v!=link||!Ready80()||v.ReadInt32(208)<=0||sweepId!=v.ReadInt32(212)||who!=v.ReadInt32(156)||serial!=version||!ids.SequenceEqual(Need11(missingOnly))||kit11.Keys.Any(k=>Match11(k)==null)||!Submit(ids)){feedback11.Text="库存、角色或清单已变，请重新确认";return;}
  orderScan=sweepId;feedback11.Text="已提交 "+ids.Length+" 件";
 }
 void TrackMany11(Entry[] selected){
  if(!Ready80()||!live||v.ReadInt32(156)<=0||v.ReadInt32(128)<=0||version!=v.ReadInt32(132)||selected.Length<1||selected.Length>8||selected.Any(e=>e==null||!items.Contains(e))){feedback11.Text="请在当前战役选择 1 至 8 种物品";return;}
  var ids=string.Join("\n",selected.Select(x=>x.id).Distinct());
  if(Encoding.UTF8.GetByteCount(ids)>512){feedback11.Text="标识符过长，请减少追踪种类";return;}
  visible90=true;Track90(ids,string.Join("、",selected.Select(x=>x.name)));feedback11.Text="正在追踪 "+selected.Length+" 种物品";
 }
}



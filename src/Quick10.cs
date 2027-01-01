using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Xml.Linq;
partial class Dive{
 Form quick10;TextBox q10,read10;ListBox found10;Label quickState;NumericUpDown how10;
 List<Entry> shown10;int list10=-1,person10;DateTime lastQuick;
 string Preview10(Entry b){
  string tip=Tip(b.id,b.cat,b.desc);string text=b.name+"    "+b.id+"\r\n"+b.pack+"    "+b.cat+"\r\n\r\n"+b.desc+(tip!=""&&tip!=b.desc?"\r\n"+tip:"");
  XElement e=null;var matches=packs10.Where(p=>p.title.Equals(b.pack,StringComparison.OrdinalIgnoreCase)&&p.defs.ContainsKey(b.id)).ToArray();
  var active=matches.Where(p=>p.enabled).ToArray();
  var mod=active.Length==1?active[0]:matches.Length==1?matches[0]:null;
  if(mod!=null)e=mod.defs[b.id];
  else if(matches.Length>1)text+="\r\n同名模组包含同一物品，请在模组中心核对来源。";
  else if(b.pack=="原版"||b.pack.Equals("Vanilla",StringComparison.OrdinalIgnoreCase))defs.TryGetValue(b.id,out e);
  if(e!=null){
   foreach(var f in Kids80(e,"Fabricate").Take(3)){
    text+="\r\n\r\n"+Attr(f,"suitablefabricators")+"   "+string.Join("、",Kids80(f,"RequiredItem").Select(z=>(Attr(z,"identifier")==""?Attr(z,"tag"):mod!=null&&mod.defs.ContainsKey(Attr(z,"identifier"))?mod.Name(Attr(z,"identifier")):Item80(Attr(z,"identifier")))+" ×"+Math.Max(1,Num(Attr(z,"amount")))));
   }
   string cost=Kids80(e,"Price").Select(z=>Attr(z,"baseprice")).FirstOrDefault();if(!string.IsNullOrEmpty(cost))text+="\r\n基础价格    "+cost+" MK";
  }
  var loc=Rows("I",9).Where(r=>r[1]==b.id).ToArray();
  return text+"\r\n\r\n"+(loc.Length>0?Locations(loc):"暂未在盘点中找到");
 }
 void Find10(){FindList10(false);}
 void FindList10(bool preserve){
  var old=found10.SelectedItem as Entry;
  var terms=q10.Text.Trim().Split(new[]{' ','　'},StringSplitOptions.RemoveEmptyEntries);
  var result=items.Where(b=>terms.All(k=>(b.name+" "+b.id+" "+b.pack).IndexOf(k,StringComparison.OrdinalIgnoreCase)>=0)).OrderByDescending(b=>b.id==q10.Text||b.name==q10.Text).ThenByDescending(b=>stars.Contains(b.id)).ThenBy(b=>b.name).ToArray();
  found10.BeginUpdate();found10.Items.Clear();found10.Items.AddRange(result);found10.EndUpdate();
  if(result.Length>0)found10.SelectedIndex=preserve?(old==null?-1:Array.FindIndex(result,b=>b.id==old.id&&b.pack==old.pack)):0;if(found10.SelectedIndex<0)read10.Text=result.Length==0?"没有匹配物品":"清单已变化，请重新选择物品。";
 }
 void BuildQuick10(){
  if(depot==null)BuildDepot();
  if(!scanned10)Scan10();
  quick10=new Form{Text="潜航助手 13.0  /  快速搜索",TopMost=true,StartPosition=FormStartPosition.Manual,AutoScaleMode=AutoScaleMode.None,BackColor=Ink,ClientSize=new Size(724,444),ShowInTaskbar=false,KeyPreview=true,FormBorderStyle=FormBorderStyle.FixedToolWindow,Font=Font};
  Txt(quick10,"快速搜索",14,6,141,39,Mint,14,true);
  Txt(quick10,"输入名称、标识符或模组名    ·    Enter 追踪    Esc 返回",160,6,488,39,Gray,9);
  q10=Add80(quick10,new TextBox(),15,52,628,31);
  found10=Add80(quick10,new ListBox{IntegralHeight=false},16,129,315,216);
  read10=Box80(quick10,345,129,363,216);
  how10=Add80(quick10,new NumericUpDown{Minimum=1,Maximum=20,Value=1},365,363,64,31);
  B80(quick10,"追踪位置",16,356,134,Locate10);
  B80(quick10,"收藏 / 取消",160,356,129,()=>{var b=found10.SelectedItem as Entry;if(b==null)return;if(!stars.Remove(b.id))stars.Add(b.id);try{System.IO.File.WriteAllLines(starFile,stars);}catch{quickState.Text="收藏仅在本次会话生效";return;}quickState.Text=stars.Contains(b.id)?"已收藏":"已取消收藏";});
  var generate=B80(quick10,"生成所选",444,356,128,Give10);generate.BackColor=Mint;generate.ForeColor=Ink;B80(quick10,"返回游戏",582,356,126,Return10);
  WindowFit102.FitPanel102(quick10);StyleList(found10);SearchField(q10,16,51,692);Txt(quick10,"搜索结果",16,94,180,29,Gray,10,true);Txt(quick10,"物品详情",345,94,210,29,Gray,10,true);Txt(quick10,"数量",313,356,49,36,Gray);quickState=Txt(quick10,"",16,400,692,34,Gold,9);
  found10.SelectedIndexChanged+=delegate{var b=found10.SelectedItem as Entry;if(b!=null)read10.Text=Preview10(b);};
  q10.PreviewKeyDown+=(o,e)=>{if(e.KeyCode==Keys.Up||e.KeyCode==Keys.Down||e.KeyCode==Keys.Enter)e.IsInputKey=true;};found10.PreviewKeyDown+=(o,e)=>{if(e.KeyCode==Keys.Enter)e.IsInputKey=true;};q10.TextChanged+=delegate{Find10();};
  quick10.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Escape){e.SuppressKeyPress=true;Return10();}else if(e.KeyCode==Keys.Enter&&!e.Alt&&!e.Control&&(q10.Focused||found10.Focused)){e.SuppressKeyPress=true;Locate10();}else if(q10.Focused&&found10.Items.Count>0&&(e.KeyCode==Keys.Down||e.KeyCode==Keys.Up)){e.SuppressKeyPress=true;found10.SelectedIndex=Math.Max(0,Math.Min(found10.Items.Count-1,found10.SelectedIndex+(e.KeyCode==Keys.Down?1:-1)));}};
  quick10.FormClosing+=(o,e)=>{if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Return10();}};
 }
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr h);
 IntPtr back10;

 void Quick10(){
  returnPending103=watchPause103=verifying103=false;wasPaused103=v.ReadInt32(196)==1;back10=GetForegroundWindow();menu90=false;armed=-1;
  if(quick10==null||quick10.IsDisposed)BuildQuick10();
  var r=Screen.FromHandle(back10).WorkingArea;quick10.Location=new Point(r.Left+(r.Width-quick10.Width)/2,r.Top+Math.Max(0,(r.Height-quick10.Height)/2));
  person10=v.ReadInt32(156);list10=-1;found10.Items.Clear();read10.Clear();quickState.Text="正在读取本局清单";v.Write(192,1);lastQuick=DateTime.MinValue;quick10.Show();quick10.Activate();q10.Text=curId;q10.SelectAll();q10.Focus();QuickTick10();
 }
 void QuickTick10(){
  if(quick10==null||!quick10.Visible)return;
  if(v==null||v.ReadInt32(0)!=3||v.ReadInt32(156)!=person10){quick10.Hide();return;}
  if(DateTime.UtcNow<lastQuick)return;lastQuick=DateTime.UtcNow.AddMilliseconds(200);
  v.Write(192,1);UpdateDepot();if(!live){found10.Items.Clear();read10.Clear();quickState.Text=report.Text;return;}
  RefreshQuickList10();
 }
 void RefreshQuickList10(){
  if(list10!=version||shown10!=items){shown10=items;bool changed=list10>=0;list10=version;FindList10(changed);int left=v.ReadInt32(5308932);quickState.Text=items.Count+" 件本局物品    ·    "+(left>0?"容量限制，未列出 "+left+" 件":"生成沿用物品库的品质、耐久和投放位置");}
  else if(lastQuickScan!=sweepId&&found10.SelectedItem is Entry){var text=Preview10((Entry)found10.SelectedItem);if(read10.Text!=text)read10.Text=text;}
  lastQuickScan=sweepId;
 }
 int lastQuickScan;
 bool CanQuick10(){return Ready80()&&live&&list10==version&&v.ReadInt32(128)>0&&v.ReadInt32(132)==list10&&person10>0&&person10==v.ReadInt32(156)&&items.Contains(found10.SelectedItem as Entry);}
 void Locate10(){if(returnPending103)return;var b=found10.SelectedItem as Entry;if(!CanQuick10()){quickState.Text="请等待本局清单并选择物品";return;}visible90=true;Track90(b.id,b.name);Return10();}
 void Give10(){if(returnPending103)return;
  var b=found10.SelectedItem as Entry;
  if(!CanQuick10()||v.ReadInt32(140)!=0){quickState.Text="未就绪或队列忙，请稍候";return;}
  int amount=(int)how10.Value,serial=list10,person=person10;var link=v;
  if(MessageBox.Show(quick10,b.name+"  ["+b.pack+" / "+b.id+"] × "+amount+"   "+quality.Text+"   耐久 "+dur.Value+"%   "+dest.Text+"\n生成后可能写入存档，确认继续？","快速生成",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
  if(!CanQuick10()||b!=found10.SelectedItem||!quick10.Visible||link!=v||v.ReadInt32(132)!=serial||person!=v.ReadInt32(156)||v.ReadInt32(140)!=0){quickState.Text="战役或物品清单已变化，请重选";return;}
  if(!Submit(Enumerable.Repeat(b.id,amount).ToArray())){quickState.Text="请求未提交，请检查当前角色和队列。";return;}Return10();
 }
}


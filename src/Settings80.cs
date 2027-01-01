using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
partial class Dive{
 string cfg80=Path.Combine(Install.Data,"ops130.txt");
 int[] masks={4403,0x70000,0x30},mapping=Enumerable.Range(0,35).ToArray();
 Label[] keys80=new Label[35];int color80,size80;bool hideGear;
 void Load80(){
  try{
   var a=File.ReadAllText(File.Exists(cfg80)?cfg80:Path.Combine(Path.GetDirectoryName(cfg80),"ops120.txt")).Split(',').Select(int.Parse).ToArray();
   if(a.Length!=42||a[0]<5||a[0]>30||a[1]<0||a[1]>2||a[2]<0||a[2]>2)return;
   var m=a.Skip(7).ToArray();if(m.Distinct().Count()!=35||m.Min()!=0||m.Max()!=34||m[15]!=15)return;
   boost80=a[0];color80=a[1];size80=a[2];hideGear=a[3]==1;masks=a.Skip(4).Take(3).Select(i=>i&(7987|0x3fff0000)).ToArray();mapping=m;
   for(int k=0;k<mapping.Length;k++)if(keys80[mapping[k]]!=null)keys80[mapping[k]].Text=Key(k);
  }catch{}
 }
 void Save80(){
  try{Directory.CreateDirectory(Path.GetDirectoryName(cfg80));File.WriteAllText(cfg80,string.Join(",",new[]{boost80,color80,size80,hideGear?1:0}.Concat(masks).Concat(mapping)));}
  catch(Exception e){MessageBox.Show("设置未写入磁盘。"+e.Message);}
 }
 void Options80(Control p){
  Txt(p,"持续修改方案",19,10,350,42,Mint,12,true);
  var slots=Pick80(p,20,63,191,new[]{"方案一","方案二","方案三"});
  var description=Txt(p,"",20,105,825,66,Gray);
  Action show=delegate{int mask=masks[slots.SelectedIndex];description.Text="将替换当前持续开关，不含巡航、单次修改或物品。\n"+(mask==0?"全部关闭":string.Join("、",names.Take(30).Where((n,i)=>(mask&(1<<i))!=0)));};
  slots.SelectedIndexChanged+=delegate{show();};show();
  B80(p,"保存当前开关",230,58,193,()=>{if(!Ready80()){MessageBox.Show(ops,"请连接单人战役。");return;}masks[slots.SelectedIndex]=v.ReadInt32(12)&(7987|0x3fff0000);Save80();show();});
  B80(p,"应用所选方案",439,58,187,()=>{if(!Ready80()||queue.Count!=0||v.ReadInt32(8)!=0||v.ReadInt32(52)!=0){MessageBox.Show(ops,"请等待单人战役连接或上一条操作完成。");return;}v.Write(224,masks[slots.SelectedIndex]);Act80(43);});
  Txt(p,"游戏热键互换    /    保留紧急停止 Ctrl + Shift + F11",19,177,825,43,Mint,11,true);
  var a=Pick80(p,20,231,278,names.Take(35).ToArray());var b=Pick80(p,314,231,278,names.Take(35).ToArray());b.SelectedIndex=1;
  Action refresh=delegate{
   int i=a.SelectedIndex,j=b.SelectedIndex;a.Items.Clear();b.Items.Clear();
   for(int k=0;k<35;k++){string s=Key(k)+"    "+names[mapping[k]];a.Items.Add(s);b.Items.Add(s);keys80[mapping[k]].Text=Key(k);}
   a.SelectedIndex=i;b.SelectedIndex=j;
  };refresh();
  B80(p,"交换",611,226,110,()=>{int i=a.SelectedIndex,j=b.SelectedIndex;if(i==15||j==15){MessageBox.Show(ops,"停止键固定。");return;}int t=mapping[i];mapping[i]=mapping[j];mapping[j]=t;Save80();refresh();});
  B80(p,"还原热键",732,226,120,()=>{mapping=Enumerable.Range(0,35).ToArray();Save80();refresh();});
  Txt(p,"悬浮助手外观",19,281,450,44,Mint,12,true);
  var color=Pick80(p,20,337,192,new[]{"青绿","琥珀","浅蓝"});color.SelectedIndex=color80;
  var size=Pick80(p,227,337,202,new[]{"正文 10 号","正文 9 号","正文 11 号"});size.SelectedIndex=size80;
  var hide=Add80(p,new CheckBox{Text="隐藏随身物资",Checked=hideGear},448,336,169,33);
  B80(p,"保存外观",635,333,210,()=>{color80=color.SelectedIndex;size80=size.SelectedIndex;hideGear=hide.Checked;Save80();Style80();});
  Txt(p,"Ctrl + Alt + M 可调整位置和透明度。较大字号可能省略长提示。",19,391,812,44,Gray);
 }
 void Style80(){
  if(card==null||card.IsDisposed)return;
  heading.ForeColor=new[]{Mint,Gold,Color.LightSkyBlue}[color80];gear.Visible=!hideGear;advice.Font=new Font("Microsoft YaHei UI",new[]{10,9,11}[size80]);
 }
 Overlay crew80;Label crewText;int crewSeq;
 void ToggleCrew80(){
  if(crew80!=null){crew80.Dispose();crew80=null;return;}
  crew80=new Overlay{ClientSize=new Size(345,215),FormBorderStyle=FormBorderStyle.None,TopMost=true,ShowInTaskbar=false,StartPosition=FormStartPosition.Manual,BackColor=Ink,AutoScaleMode=AutoScaleMode.None};
  crewText=Txt(crew80,"",11,6,325,203,Mint,9);crewText.TextAlign=ContentAlignment.TopLeft;crewSeq=-1;
 }
 void Tick80(bool ready,bool foreground){
  if(ready)v.Write(216,boost80);
  if(crew80==null)return;
  if(!ready||!foreground||sweepId==0||editor!=null){crew80.Hide();return;}
  if(crewSeq!=sweepId||!crew80.Visible){
   crewSeq=sweepId;
   var rows=Rows("C",11).OrderByDescending(r=>r[3]=="1").ThenBy(r=>Num(r[9])).ToArray();
   crewText.Text="船员状态    "+rows.Length+" 人   ·   优先显示 8 人\r\n"+string.Join("\r\n",rows.Take(8).Select(c=>c[1].Substring(0,Math.Min(c[1].Length,9))+"   HP "+c[9]+"/"+c[10]+"   氧 "+c[4]+(c[3]=="1"?"  昏迷":c[6]!=""?"  有状态":"")));
   var r0=Screen.FromHandle(GetForegroundWindow()).WorkingArea;crew80.Location=new Point(r0.Left+14,r0.Top+40);crew80.Fade(alpha);if(!crew80.Visible)crew80.Show();
  }
 }
}






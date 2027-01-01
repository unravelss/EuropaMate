using System;
using System.IO.MemoryMappedFiles;
using System.Threading;
using System.Linq;
using Barotrauma;using Barotrauma.Items.Components;

[assembly:System.Reflection.AssemblyVersion("13.1.0.0")]
public class StartupHook {
 public static void Initialize(){
  var channel=Environment.GetEnvironmentVariable("DIVE_PANEL_ID");
  if(string.IsNullOrEmpty(channel))return;
  Environment.SetEnvironmentVariable("DIVE_PANEL_ID",null);
  Environment.SetEnvironmentVariable("DOTNET_STARTUP_HOOKS",Environment.GetEnvironmentVariable("DIVE_PREVIOUS"));
  var thread=new Thread(()=>Run(channel)){IsBackground=true,Name="Dive single player"};
  thread.Start();
 }
 static void Run(string channel){
  try{
   using(var map=MemoryMappedFile.OpenExisting(channel))
   using(var v=map.CreateViewAccessor()){
    v.Write(0,1);
    while(!AppDomain.CurrentDomain.GetAssemblies().Any(a=>a.GetName().Name=="Barotrauma"))Thread.Sleep(300);
    Thread.Sleep(1500);
    try{Loop(v);}catch{v.Write(0,-1);}
   }
  }catch{}
 }
 // Dedicated 64 KiB page after the 13.0 map. Only the game thread mutates characters.
 const int G=5373952;
 static readonly Identifier[] jobs131=new[]{"helm","weapons","mechanical","electrical","medical"}.Select(x=>new Identifier(x)).ToArray();
 class Record131 {
  public CharacterInfo info; public object job; public int token,previous,mask,xp,points;
  public Identifier[] spent;
  public bool Blocked => (mask&96)!=0 && (spent==null || spent.Length!=info.UnlockedTalents.Count() || !spent.All(id=>info.UnlockedTalents.Contains(id))); public float[] skill=new float[5];public int remainder;
  public void Save(int bits){
   for(int i=0;i<5;i++)if((bits&1<<i)!=0&&(mask&1<<i)==0)skill[i]=info.Job.GetSkillLevel(jobs131[i]);
   if((bits&32)!=0&&(mask&32)==0)xp=info.ExperiencePoints;
   if((bits&64)!=0&&(mask&64)==0)points=info.AdditionalTalentPoints;
   if((bits&96)!=0&&(mask&96)==0)spent=info.UnlockedTalents.ToArray();
   mask|=bits;
  }
  public bool Restore(){
   if(mask==0)return false;
   for(int i=0;i<5;i++)if((mask&1<<i)!=0){info.SetSkillLevel(jobs131[i],skill[i],false);if(Math.Abs(info.Job.GetSkillLevel(jobs131[i])-skill[i])<.01f)mask&=~(1<<i);}
   if(Blocked)return false;
   if((mask&32)!=0){info.SetExperience(xp);if(info.ExperiencePoints==xp)mask&=~32;}
   if((mask&64)!=0){info.AdditionalTalentPoints=points;if(info.AdditionalTalentPoints==points)mask&=~64;}
   remainder=0;return mask==0;
  }
 }
 static readonly System.Collections.Generic.Dictionary<Character,Record131> records131=new System.Collections.Generic.Dictionary<Character,Record131>();
 static int serial131,rate131=10,epoch131;static Character[] roster131=new Character[0];
 static void Clear131(MemoryMappedViewAccessor v){
  records131.Clear();roster131=new Character[0];rate131=10;epoch131++;
  if(v.Capacity<G+65536)return;
  v.Write(G+44,0);v.Write(G+40,10);v.Write(G+52,epoch131);v.Write(G+36,-1);v.Write(G+32,v.ReadInt32(G+24));v.Write(G,0);
 }
 static bool Edit131(Character ch,Record131 r,int op,int slot,int val){
  var ci=r.info;
  if(op==1||op==2){
   if(op==1&&(slot<0||slot>4||val<0||val>100))return false;
   int bits=op==1?1<<slot:31;
   for(int i=0;i<5;i++)if((bits&1<<i)!=0){
    float now=ci.Job.GetSkillLevel(jobs131[i]);
    if(!float.IsFinite(now)||now<0)return false;
    if(op==2?now>=100:now==val)bits&=~(1<<i);
   }
   if(bits==0)return true;
   r.Save(bits);
   bool ok=true;
   for(int i=0;i<5;i++)if((bits&1<<i)!=0){
    float next=op==1?val:Math.Max(100,ci.Job.GetSkillLevel(jobs131[i]));
    ci.SetSkillLevel(jobs131[i],next,false);ok&=Math.Abs(ci.Job.GetSkillLevel(jobs131[i])-next)<.01f;
   }
   return ok;
  }
  if(op==3||op==4){
   int next=op==3?checked(ci.ExperiencePoints+val):ci.GetExperienceRequiredToLevelUp();
   if(next<=ci.ExperiencePoints||next>1000000||op==3&&(val<1||val>10000))return false;
   r.Save(32);ci.SetExperience(next);return ci.ExperiencePoints==next;
  }
  if(op==5){
   if(val<1||val>100||ci.AdditionalTalentPoints>100-val)return false;
   r.Save(64);int n=ci.AdditionalTalentPoints+val;ci.AdditionalTalentPoints=n;return ci.AdditionalTalentPoints==n;
  }
  if(op==6)return r.Restore();
  if(op==7){
   string path=System.IO.Path.Combine(AppContext.BaseDirectory,"Content","Talents","TalentTrees.xml");
   var tree=System.Xml.Linq.XDocument.Load(path).Root.Elements("TalentTree").SingleOrDefault(x=>string.Equals((string)x.Attribute("jobidentifier"),ci.Job.Prefab.Identifier.Value,StringComparison.OrdinalIgnoreCase));
   if(tree==null)return false;
   var ids=tree.Descendants("TalentOption").Select(x=>new Identifier((string)x.Attribute("identifier"))).Distinct().ToArray();
   if(ids.Any(id=>!TalentPrefab.TalentPrefabs.Any(p=>p.Identifier==id)))return false;
   if(ids.Length==0||ids.Length>200)return false;
   foreach(var id in ids)if(!ci.UnlockedTalents.Contains(id))ch.GiveTalent(id,false);
   return ids.All(id=>ci.UnlockedTalents.Contains(id));
  }
  return false;
 }
 static void Grow131(MemoryMappedViewAccessor v,Character[] crew,int key){
  if(v.Capacity<G+65536)return;
  int op=v.ReadInt32(G);Thread.MemoryBarrier();
  int ticket=v.ReadInt32(G+24),result=-1,failed=0,blocked=0;
  try{
   var list=crew.Where(x=>x.IsHuman&&!x.IsDead&&!x.Removed&&x.Info?.Job!=null).ToArray();
   if(list.Length>320)throw new InvalidOperationException();
   if(!roster131.SequenceEqual(list)){
    foreach(var old in records131.Keys.ToArray())if(!list.Contains(old))records131.Remove(old);
    epoch131++;roster131=list;
   }
   if(key==16)rate131=10;
   foreach(var ch in list){
    var ci=ch.Info;
    if(!records131.TryGetValue(ch,out var r)||r.info!=ci||!object.ReferenceEquals(r.job,ci.Job)){
     records131[ch]=r=new Record131{info=ci,job=ci.Job,token=++serial131,previous=ci.ExperiencePoints};epoch131++;
    }
    int delta=ci.ExperiencePoints-r.previous;
    // Undo only assistant rewards. Retain observed game XP earned after the backup.
    if((r.mask&32)!=0&&delta!=0)r.xp=(int)Math.Clamp((long)r.xp+delta,0L,1000000L);
    if(delta<0||rate131==10)r.remainder=0;
    if(rate131>10&&key!=16&&delta>0&&delta<=100000&&ci.ExperiencePoints<1000000){
     int extra=delta*(rate131-10)+r.remainder;
     if(extra>=10){
      r.Save(32);
      int wanted=Math.Min(1000000,ci.ExperiencePoints+extra/10);
      try{ci.SetExperience(wanted);}finally{r.previous=ci.ExperiencePoints;}
      if(ci.ExperiencePoints!=wanted)rate131=10;
     }
     r.remainder=extra%10;
    }
    r.previous=ci.ExperiencePoints;
   }
   if(op!=0&&key!=16&&v.ReadInt32(52)==0&&unchecked((uint)(Environment.TickCount-v.ReadInt32(G+8)))<2500&&v.ReadInt32(G+20)==epoch131){
    int token=v.ReadInt32(G+4),slot=v.ReadInt32(G+12),val=v.ReadInt32(G+16);
    if(op==8&&val>=10&&val<=200){if(rate131!=val)foreach(var r in records131.Values)r.remainder=0;rate131=val;result=1;}
    else if(op>=1&&op<=7&&(token>0||token==0&&op!=1&&op!=7)){
     result=0;
     foreach(var ch in list){
      var r=records131[ch];if(token!=0&&token!=r.token||op==6&&r.mask==0)continue;
      try{if(Edit131(ch,r,op,slot,val))result++;else{failed++;if(op==6&&r.Blocked)blocked++;}}catch{failed++;}
      r.previous=r.info.ExperiencePoints;
     }
    }
   }
   int seq=(v.ReadInt32(G+48)&~1)+1;v.Write(G+48,seq);Thread.MemoryBarrier();
   int count=0;
   foreach(var ch in list.Take(320)){
    var r=records131[ch];var ci=r.info;int p=G+128+count*192;
    v.Write(p,r.token);v.Write(p+4,ci.ExperiencePoints);v.Write(p+8,ci.GetAvailableTalentPoints());v.Write(p+12,r.mask);
    v.Write(p+16,ch.GodMode?1:0);v.Write(p+20,ci.GetCurrentLevel());
    for(int i=0;i<5;i++)v.Write(p+24+4*i,ci.Job.GetSkillLevel(jobs131[i]));
    var bytes=System.Text.Encoding.UTF8.GetBytes(Clean(ch.Name,22)+" · "+Clean(ci.Job.Name?.Value??"",12)+" #"+ch.ID);
    int n=Math.Min(139,bytes.Length);v.Write(p+44,n);v.WriteArray(p+48,bytes,0,n);count++;
   }
   v.Write(G+40,rate131);v.Write(G+44,count);v.Write(G+52,epoch131);Thread.MemoryBarrier();v.Write(G+48,seq+1);
  }catch{v.Write(G+44,0);result=-1;rate131=10;epoch131++;v.Write(G+52,epoch131);}
  finally{if(op!=0){v.Write(G+36,result);v.Write(G+56,failed);v.Write(G+60,blocked);v.Write(G+32,ticket);Thread.MemoryBarrier();v.Write(G,0);}}
 }
 // Keep manual XP changes out of the multiplier.
 static void Sync131(Character c){if(records131.TryGetValue(c,out var r))r.previous=r.info.ExperiencePoints;}


 const int HudAt=5242880;
 class Pin90{
  public Entity e; public int type,quantity=1;public string text;public int hp;
  public Pin90(Entity ent,int t,string label,int life=-1){e=ent;type=t;text=Clean(label,34);hp=life;}
 }
 static System.Collections.Generic.List<Pin90> pins=new System.Collections.Generic.List<Pin90>();
 static Character observer1001;static Submarine hull1001;static int track1001;static long scan90;static int mask90;
 static void Off90(MemoryMappedViewAccessor v){
  if(v.Capacity>=HudAt+65536)v.Write(232,0);
  pins.Clear();observer1001=null;hull1001=null;scan90=0;
 }
 static void Vision90(MemoryMappedViewAccessor v){
  if(v.Capacity<HudAt+66100)return;
  var c=Character.Controlled;var sub=Submarine.MainSub;int mask=v.ReadInt32(228);
  if(mask==0||v.ReadInt32(0)!=3||!GameMain.IsSingleplayer||GameMain.Client!=null||GameMain.Instance.LoadingScreenOpen||GameMain.GameSession!=session||session==null||!session.IsRunning||session.GameMode?.GetType().Name!="SinglePlayerCampaign"||GameMain.GameScreen==null||Screen.Selected!=GameMain.GameScreen||c==null||c.IsDead||c.Removed||sub==null||sub.Removed||c.ID!=v.ReadInt32(156)){Off90(v);return;}
  var cam=GameMain.GameScreen.Cam;
  if(cam==null||GameMain.GraphicsWidth<=0||GameMain.GraphicsHeight<=0){Off90(v);return;}
  int revision=v.ReadInt32(5308928);
  if(mask!=mask90||observer1001!=c||hull1001!=sub||revision!=track1001||Environment.TickCount64>=scan90){
   observer1001=c;hull1001=sub;track1001=revision;
   scan90=Environment.TickCount64+(v.ReadInt32(244)==1?780:330);mask90=mask;pins.Clear();
   bool Has(int n)=>(mask&n)!=0;
   if(c.Submarine!=sub&&Has(8))pins.Add(new Pin90(sub,8,"返艇"));
   if(Has(4)){
    foreach(var g in Gap.GapList)if(!g.Removed&&g.Submarine==sub&&!g.IsRoomToRoom&&g.ConnectedWall!=null&&g.Open>0)pins.Add(new Pin90(g,4,"破口 "+Place(g.FlowTargetHull)));
    foreach(var h in Hull.HullList){
     if(h.Removed||h.Submarine!=sub)continue;
     if(h.FireSources.Count>0)pins.Add(new Pin90(h,4,"火情 "+Place(h)));
     else if(!h.IsWetRoom&&h.Volume>0&&h.WaterVolume>=h.Volume*.25f)pins.Add(new Pin90(h,4,"积水 "+(int)(100*h.WaterVolume/h.Volume)+"%"));
     else if(!h.IsWetRoom&&h.OxygenPercentage<30)pins.Add(new Pin90(h,4,"低氧 "+Place(h)));
    }
   }
   if(Has(1)||Has(2))foreach(var ch in Character.CharacterList){
    if(ch==c||ch.Removed||ch.IsDead||!ch.Enabled)continue;
    bool friend=ch.IsHuman&&ch.TeamID==c.TeamID;
    if(friend?!Has(2):!Has(1)||ch.IsOnPlayerTeam)continue;
    if((ch.WorldPosition-sub.WorldPosition).Length()*Physics.DisplayToRealWorldRatio>150&&(ch.WorldPosition-c.WorldPosition).Length()*Physics.DisplayToRealWorldRatio>100)continue;
    string label=ch.Name+(friend?" "+ch.Info?.Job?.Name?.Value:"")+(ch.IsUnconscious?" 昏迷":friend&&ch.Oxygen<35?" 缺氧":"");
    pins.Add(new Pin90(ch,friend?2:ch.IsHostileToPlayerTeam?1:32,label,(int)Math.Clamp(ch.Vitality*100/Math.Max(ch.MaxVitality,1),0,100)));
   }
   if(Has(4))foreach(var it in Item.RepairableItems)if(!it.Removed&&it.Submarine==sub&&it.ParentInventory==null&&it.ConditionPercentage<70)pins.Add(new Pin90(it,4,it.Name+" "+(int)it.ConditionPercentage+"%"));
   if(Has(8)){
    foreach(var other in Submarine.Loaded){
     if(other==sub||other.Removed||other.Info==null)continue;
     string kind=other.Info.Type.ToString();if((other.WorldPosition-c.WorldPosition).Length()*Physics.DisplayToRealWorldRatio>400)continue;
     if((kind=="Player"||kind=="AIControlled")&&other.TeamID!=c.TeamID&&(other.TeamID==CharacterTeamType.Team1||other.TeamID==CharacterTeamType.Team2))pins.Add(new Pin90(other,1,"对方阵营潜艇"));
     else if((kind=="Player"||kind=="AIControlled")&&Character.CharacterList.Any(ch=>ch!=null&&!ch.IsDead&&!ch.Removed&&ch.IsHuman&&ch.Submarine==other&&ch.IsHostileToPlayerTeam))pins.Add(new Pin90(other,1,"艇内发现敌对人员"));
     if(kind=="Ruin"||kind=="Wreck")pins.Add(new Pin90(other,8,kind=="Ruin"?"遗迹":"沉船"));
    }

   }
   var find=(Has(16)?System.Text.Encoding.UTF8.GetString(Read90(v)):"").Split(new[]{(char)10},StringSplitOptions.RemoveEmptyEntries).Take(8).Select(x=>Clean(x,128)).ToArray();
   if(Has(8)||find.Length>0){
    int ores=0,hits=0;var tracked=new System.Collections.Generic.Dictionary<(Entity,string),Pin90>();
    foreach(var it in Item.ItemList){
     if(it==null||it.Removed)continue;
     if(find.Length>0&&find.Contains(K(it))){
      var owner=it.GetRootInventoryOwner()??it;
      if(owner.Submarine==sub&&!owner.Removed){
       if(tracked.TryGetValue((owner,K(it)),out var same))same.quantity++;
       else if(hits<120){var loc=new Pin90(owner,16,it.Name+" · "+(owner is Character who?who.Name:owner is Item box&&box!=it?box.Name:"散放"));tracked.Add((owner,K(it)),loc);pins.Add(loc);hits++;}
      }
     }
     if(Has(8)&&ores<70&&it.Submarine==null&&it.ParentInventory==null&&it.HasTag(new Identifier("ore"))&&(it.WorldPosition-c.WorldPosition).Length()*Physics.DisplayToRealWorldRatio<120){pins.Add(new Pin90(it,64,it.Name));ores++;}
    }
   }
  }
  var output=new System.Text.StringBuilder();
  output.AppendLine(GameMain.GraphicsWidth+"\t"+GameMain.GraphicsHeight+"\t"+(int)(sub.Velocity.Length()*3.6f)+"\t"+(c.Submarine==sub?"艇内":"离艇")+"\t"+(int)c.Oxygen+"\t"+(int)c.Vitality);
  if((mask&8)!=0)try{foreach(var m in session.Missions.Where(x=>!x.Completed&&!x.Failed))foreach(var t in m.SonarLabels.Take(5)){
   if(output.Length>3600)break;var p=cam.WorldToScreen(t.Position);if(!float.IsFinite(p.X)||!float.IsFinite(p.Y))continue;
   output.AppendLine("8\t"+(int)p.X+"\t"+(int)p.Y+"\t"+(int)((t.Position-c.WorldPosition).Length()*Physics.DisplayToRealWorldRatio)+"\t-1\t"+Clean(t.Label?.Value??m.Name?.Value,28));
  }}catch{}
  foreach(var pin in pins.Where(p=>p.type==16).Concat(pins.Where(p=>p.type!=16)).Take(300)){
   if(pin.e.Removed||pin.e is Character unit&&(unit==c&&pin.type!=16||unit.IsDead||!unit.Enabled))continue;
   var world=pin.e.WorldPosition;var pt=cam.WorldToScreen(world);
   if(!float.IsFinite(pt.X)||!float.IsFinite(pt.Y))continue;
   output.Append(pin.type).Append('\t').Append((int)pt.X).Append('\t').Append((int)pt.Y).Append('\t').Append((int)((world-c.WorldPosition).Length()*Physics.DisplayToRealWorldRatio)).Append('\t').Append(pin.hp).Append('\t').AppendLine(pin.text+(pin.quantity>1?" ×"+pin.quantity:""));
  }
  var bytes=System.Text.Encoding.UTF8.GetBytes(output.ToString());
  if(bytes.Length>=65536){int end=Array.LastIndexOf(bytes,(byte)10,65534);if(end<0){Off90(v);return;}Array.Resize(ref bytes,end+1);}
  v.Write(232,0);v.Write(5308936,(int)c.ID);v.Write(5308940,revision);v.WriteArray(HudAt,bytes,0,bytes.Length);v.Write(236,v.ReadInt32(236)+1);v.Write(232,bytes.Length);
 }
 static byte[] Read90(MemoryMappedViewAccessor v){
  int len=v.ReadInt32(240);if(len<1||len>512)return Array.Empty<byte>();var b=new byte[len];v.ReadArray(HudAt+65536,b,0,len);return b;
 }

 static void Loop(MemoryMappedViewAccessor v){
  while(GameMain.MainThread==null)Thread.Sleep(250);
  int last=0;long due=0,lastPulse=Environment.TickCount64;int pending=0;
  while(true){
   bool project=v.Capacity>=HudAt+66000&&v.ReadInt32(228)!=0;Thread.Sleep(project?(v.ReadInt32(244)==1?82:32):145);if(Interlocked.Exchange(ref pending,1)!=0)continue;bool step=!project||Environment.TickCount64>=due;if(step)due=Environment.TickCount64+145;if(GameMain.MainThread==null)return;
   int p=v.ReadInt32(4);
   if(p!=last){lastPulse=Environment.TickCount64;last=p;}
   bool quit=p<0;bool stalled=Environment.TickCount64-lastPulse>=6500;
   CrossThread.RequestExecutionOnMainThread(delegate{
    try{
     if(stalled&&v.ReadInt32(4)==p&&p>=0){Reset();Clear(v,6);}
     else if(step||quit)Step(v,quit||v.ReadInt32(4)<0);
     try{Vision90(v);}catch{Off90(v);}
     v.Write(48,v.ReadInt32(48)+1);
    }
    catch{try{Reset();}catch{} Clear(v,-2);}finally{Interlocked.Exchange(ref pending,0);}
   });
   if(quit){while(Volatile.Read(ref pending)!=0)Thread.Sleep(10);return;}
  }
 }
 static void Clear(MemoryMappedViewAccessor v,int state){Clear131(v);if(v.Capacity>=5315000){v.Write(5310072,0);v.Write(5310084,0);}
  CancelParcel(v,-2,state==6?1:2);v.Write(208,0);nextSweep=0;v.Write(136,0);v.Write(156,0);v.Write(128,0);available=null;v.Write(100,0);v.Write(0,state);v.Write(8,0);v.Write(12,0);v.Write(20,0);v.Write(52,0);v.Write(56,0);
 }
 static bool On(int key){return (flags&(1<<(key-1)))!=0;}
 static Barotrauma.Lights.LightManager lights;
 static bool? los,light,shake;
 static Camera camera;
 static float? far,near,originalZoom,followZoom;
 static Submarine protectedSub;
 static bool flora;
 static readonly System.Collections.Generic.Dictionary<ItemComponent,float> ranges=new System.Collections.Generic.Dictionary<ItemComponent,float>();
 static void RestoreLight(){
  if(lights!=null){if(los.HasValue)lights.LosEnabled=los.Value;if(light.HasValue)lights.LightingEnabled=light.Value;}
  lights=null;los=light=null;
 }
 static void RestoreCamera(){
  if(camera!=null){
   if(far.HasValue){camera.MinZoom=far.Value;camera.DefaultZoom=followZoom.Value;}
   if(near.HasValue)camera.MaxZoom=near.Value;
   if(originalZoom.HasValue||camera.Zoom>camera.MaxZoom){camera.Zoom=Math.Clamp(originalZoom??camera.MaxZoom,camera.MinZoom,camera.MaxZoom);camera.StopMovement();}
  }
  camera=null;far=near=originalZoom=followZoom=null;
 }
 static void RestoreFlora(){
  if(protectedSub!=null&&!protectedSub.Removed)protectedSub.ImmuneToBallastFlora=flora;
  protectedSub=null;
 }
 static readonly Type sonarType=typeof(GameMain).Assembly.GetType("Barotrauma.Items.Components.Sonar");
 static readonly System.Reflection.PropertyInfo rangeProp=sonarType?.GetProperty("Range");
 static ItemComponent[] Sonars(){
  var list=sonarType?.GetField("SonarList")?.GetValue(null) as System.Collections.Generic.IEnumerable<ItemComponent>;
  return list==null||rangeProp==null?new ItemComponent[0]:list.ToArray();
 }
 static void RestoreSonar(ItemComponent sonar){
  if(sonar.Item!=null&&!sonar.Item.Removed)rangeProp.SetValue(sonar,ranges[sonar]);
  ranges.Remove(sonar);
 }
 static void UndoExtras(){
  RestoreLight();RestoreCamera();RestoreFlora();
  if(shake.HasValue){Camera.DisableCameraShake=shake.Value;shake=null;}
  foreach(var sonar in ranges.Keys.ToArray())RestoreSonar(sonar);
 }
 static int zoom11; static void Vision(MemoryMappedViewAccessor v){
  if(lights!=GameMain.LightManager){RestoreLight();lights=GameMain.LightManager;}
  if(lights!=null){
   if(On(17)){los=los??lights.LosEnabled;lights.LosEnabled=false;}
   else if(los.HasValue){lights.LosEnabled=los.Value;los=null;}
   if(On(18)){light=light??lights.LightingEnabled;lights.LightingEnabled=false;}
   else if(light.HasValue){lights.LightingEnabled=light.Value;light=null;}
  }
  if(On(20)){shake=shake??Camera.DisableCameraShake;Camera.DisableCameraShake=true;}
  else if(shake.HasValue){Camera.DisableCameraShake=shake.Value;shake=null;}
  var cam=GameMain.GameScreen.Cam;
  if(camera!=cam){RestoreCamera();camera=cam;}
  if(cam==null)return;
  if(On(19)){
   int level=v.Capacity>=5310060?v.ReadInt32(5310052):0;bool first=!far.HasValue||zoom11!=level;zoom11=level;float ratio=level is >=100 and <=300?100f/level:.55f;
   followZoom=followZoom??cam.DefaultZoom;cam.DefaultZoom=followZoom.Value*ratio;far=far??cam.MinZoom;originalZoom=originalZoom??cam.Zoom;
   cam.MinZoom=Math.Max(.001f,far.Value*(level==0?.5f:ratio));
   if(first){cam.Zoom=Math.Clamp(originalZoom.Value*ratio,cam.MinZoom,cam.MaxZoom);cam.StopMovement();}
  }else if(far.HasValue){
   cam.MinZoom=far.Value;cam.DefaultZoom=followZoom.Value;cam.Zoom=Math.Clamp(originalZoom.Value,cam.MinZoom,cam.MaxZoom);cam.StopMovement();followZoom=far=originalZoom=null;
  }
  if(On(30)){near=near??cam.MaxZoom;cam.MaxZoom=Math.Min(10f,near.Value*2);}
  else if(near.HasValue){cam.MaxZoom=near.Value;if(cam.Zoom>near.Value){cam.Zoom=near.Value;cam.StopMovement();}near=null;}
 }
 static void Extra(Character c,Submarine sub,int key,MemoryMappedViewAccessor v){
  Vision(v);
  if(protectedSub!=sub||!On(24))RestoreFlora();
  if(On(24)){
   if(protectedSub==null){protectedSub=sub;flora=sub.ImmuneToBallastFlora;}
   sub.ImmuneToBallastFlora=true;
  }
  var activeSonars=On(21)?Sonars():null;
  foreach(var sonar in ranges.Keys.ToArray())
   if(!On(21)||sonar.Item==null||sonar.Item.Removed||sonar.Item.Submarine!=sub||sonar.Item.ParentInventory!=null||!activeSonars.Contains(sonar))RestoreSonar(sonar);
  if(On(21))foreach(var sonar in activeSonars){
   if(sonar.Item==null||sonar.Item.Removed||sonar.Item.Submarine!=sub||sonar.Item.ParentInventory!=null)continue;
   float current=(float)rangeProp.GetValue(sonar);if(current<=0)continue;if(!ranges.ContainsKey(sonar))ranges.Add(sonar,current);
   int sonar11=v.Capacity>=5310060?v.ReadInt32(5310056):0;float r=Math.Min(100000f,ranges[sonar]*(sonar11 is >=100 and <=250?sonar11/100f:1.5f));if(current!=r)rangeProp.SetValue(sonar,r);
  }
  v.Write(68,ranges.Count);
  if(On(22))foreach(var h in Hull.HullList.ToArray())
   if(!h.Removed&&h.Submarine==sub)foreach(var fire in h.FireSources.ToArray())fire.Remove();
  int batteries=0;
  if(On(23))foreach(var it in Item.ItemList){
   if(it.Removed||it.Submarine!=sub)continue;
   var id=it.Prefab.Identifier.Value;
   if(id!="battery"&&id!="supercapacitor")continue;
   var cell=it.GetComponent<PowerContainer>();
   if(cell!=null){cell.Charge=cell.GetCapacity();batteries++;}
  }
  v.Write(72,batteries);
  if(On(25)&&c.Oxygen<100)c.Oxygen=100;
  if(On(26)){c.BlurStrength=0;c.RadialDistortStrength=0;c.DistortStrength=0;c.ChromaticAberrationStrength=0;}
  if(On(27)&&c.Stun>0)c.Stun=0;
  if(On(28)&&c.Bloodloss>0)c.Bloodloss=0;
  if(On(29)&&c.DisableImpactDamageTimer<.35f)c.DisableImpactDamageTimer=.4f;
  if(key==31||key==32){
   var ci=c.Info;
   if(ci==null||(key==32&&ci.AdditionalTalentPoints>=100))v.Write(76,-1);
   else{if(key==31)ci.GiveExperience(500);else ci.AdditionalTalentPoints++;v.Write(76,1);}
  }
 }

 static void Observe(Character c,Submarine sub,MemoryMappedViewAccessor v){
  int wet=0,fire=0,air=0;
  foreach(var h in Hull.HullList){
   if(h.Removed||h.Submarine!=sub)continue;
   if(h.FireSources.Count>0)fire++;
   if(h.IsWetRoom||h.Volume<=0)continue;
   if(h.WaterVolume>=h.Volume*.25f)wet++;
   if(h.OxygenPercentage<30&&h.WaterVolume<h.Volume*.25f)air++;
  }
  v.Write(80,wet);v.Write(84,fire);v.Write(88,air);v.Write(92,(int)c.Bloodloss);v.Write(96,(int)c.Oxygen);
 }
 static Submarine cruise;
 static readonly string[] upgrades={"increasewallhealth","increaseenginemaxforce","increasemaxpumpflow","increasefabricationspeed"};
 static int QueueLevel(CampaignMode campaign,int index){
  var manager=campaign.UpgradeManager;
  if(manager==null||!manager.CanUpgradeSub())return -2;
  var prefab=UpgradePrefab.Prefabs.FirstOrDefault(p=>p.Identifier.Value==upgrades[index]);
  var category=prefab?.UpgradeCategories.FirstOrDefault();
  if(category==null)return -3;
  int level=manager.GetUpgradeLevel(prefab,category,null);
  if(level>=prefab.GetMaxLevelForCurrentSub())return -4;
  manager.AddUpgradeExternally(prefab,category,1);
  return manager.GetUpgradeLevel(prefab,category,null)>level?2:-3;
 }
 static void Assist(Character c,Submarine sub,CampaignMode campaign,int key,MemoryMappedViewAccessor v){
  v.Write(104,AchievementManager.CheatsEnabled?1:0);
  int result=1;
  if(key==16||cruise!=sub)cruise=null;
  if(key==33)cruise=cruise==null?sub:null;
  if(key==35)cruise=null;
  if(cruise!=null||key==34||key==35){
   if(sub.DockedTo.Any()||c.Submarine!=sub){cruise=null;result=-1;}
   else{
    var speed=sub.Velocity;
    int limit=v.Capacity>=5310060?v.ReadInt32(5310048):0;float cap=limit is >=1 and <=12?limit:12f;float x=Math.Abs(speed.X);
    if(key==35){speed.X=0;sub.Velocity=speed;}else if(x>=cap){if(cruise!=null&&!GameMain.Instance.Paused&&x>cap){speed.X=Math.Sign(speed.X)*cap;sub.Velocity=speed;}if(key==34)result=-5;}
    else if(key==34||!GameMain.Instance.Paused){
     bool thrust=false;
     if(x>.35f&&x<12f)foreach(var it in Item.ItemList){
      if(it.Removed||it.Submarine!=sub||it.Condition<=0)continue;
      var motor=it.GetComponent<Engine>();
      if(motor!=null&&Math.Abs(motor.Force)>15&&motor.Voltage>=motor.MinVoltage&&motor.Force*speed.X>0){thrust=true;break;}
     }
     if(thrust){
      speed.X=Math.Sign(speed.X)*Math.Min(cap,x+(key==34?2f:.14f)*(v.ReadInt32(216) is >= 5 and <= 30?v.ReadInt32(216)/10f:1f));
      sub.Velocity=speed;
     }else if(key==34)result=-5;
    }
   }
  }
  v.Write(100,cruise==null?0:1);
  if(key==36){
   var ci=c.Info;
   if(ci==null)result=-3;
   else{
    int next=ci.GetExperienceRequiredToLevelUp();
    if(next<=ci.ExperiencePoints)result=-4;
    else{ci.SetExperience(next);if(ci.ExperiencePoints<next)result=-3;}
   }
  }
  if(key>=37&&key<=40)result=QueueLevel(campaign,key-37);
  if(key>=33&&key<=40)v.Write(108,result);
 }

 const int CatalogAt=16384;
 static System.Collections.Generic.Dictionary<string,ItemPrefab> available;
 static readonly System.Collections.Generic.HashSet<string> graded=new System.Collections.Generic.HashSet<string>();
 static string Clean(string s,int limit=150){
  s=(s??"").Replace('\t',' ').Replace('\n',' ').Replace('\r',' ').Trim();
  return s.Length>limit?s.Substring(0,limit):s;
 }
 static void BuildItems(MemoryMappedViewAccessor v){
  var data=new System.Text.StringBuilder();
  int bytesUsed=0,skipped=0;
  available=new System.Collections.Generic.Dictionary<string,ItemPrefab>();
  graded.Clear();
  foreach(var p in ItemPrefab.Prefabs){
   try{
    var id=p.Identifier.Value;
    if(string.IsNullOrWhiteSpace(id)||id.Length>128||Clean(id)!=id||available.ContainsKey(id)||p.ConfigElement==null)continue;
    var parts=p.ConfigElement.Elements().Select(z=>z.Name.LocalName.ToLowerInvariant()).ToArray();
    if(!parts.Contains("body")||!parts.Any(z=>z=="wearable"||z=="holdable"||z=="pickable"||z=="meleeweapon"||z=="throwable"))continue;
    var name=Clean(p.Name?.Value);if(name=="")name=id;
    bool q=parts.Contains("quality");
    var line=string.Join("\t",id,name,p.Category.ToString(),Clean(p.ContentPackage?.Name),q?"1":"0",Clean(p.Description?.Value,360),string.Join(",",parts.Where(z=>z=="projectile"||z=="rangedweapon"||z=="wearable"||z=="connectionpanel")))+"\n";
    int needed=System.Text.Encoding.UTF8.GetByteCount(line);
    if(bytesUsed+needed>RadarAt-CatalogAt){skipped++;continue;}bytesUsed+=needed;
    available.Add(id,p);if(q)graded.Add(id);
    data.Append(line);
   }catch{}
  }
  var bytes=System.Text.Encoding.UTF8.GetBytes(data.ToString());
  if(v.Capacity>=5308944)v.Write(5308932,skipped);
  if(bytes.Length==0){v.Write(128,-2);return;}
  v.Write(128,0);v.WriteArray(CatalogAt,bytes,0,bytes.Length);v.Write(132,v.ReadInt32(132)+1);v.Write(128,bytes.Length);
 }
 class Delivery{
  public Character target; public int percent,quality; public bool bag;
  public int total,done,inside; public bool waiting,failed;public long since,pausedAt;public int resumeFrames;
  public System.Collections.Generic.Queue<ItemPrefab> requests=new System.Collections.Generic.Queue<ItemPrefab>();
 }
 static Delivery parcel;
 static void CancelParcel(MemoryMappedViewAccessor v,int status,int reason=0){
  if(parcel!=null||v.ReadInt32(140)!=0){if(parcel!=null){v.Write(160,parcel.done);v.Write(168,parcel.inside);}v.Write(200,reason);parcel=null;v.Write(144,status);v.Write(140,0);}
 }
 static void Deliver(MemoryMappedViewAccessor v,Character c){
  var n=v.ReadInt32(140);
  if(n==0&&parcel==null)return;
  if(n<0){CancelParcel(v,-2);return;}
  if(parcel==null){
   if(n>3840||v.ReadInt32(128)<=0||v.ReadInt32(252)!=v.ReadInt32(132)||v.ReadInt32(148)!=c.ID||unchecked((uint)(Environment.TickCount-v.ReadInt32(152)))>4000){CancelParcel(v,-1);return;}
   var raw=new byte[n];v.ReadArray(256,raw,0,n);
   var ids=System.Text.Encoding.UTF8.GetString(raw).Split('\n');
   var job=new Delivery{target=c,quality=v.ReadInt32(172),percent=v.ReadInt32(176),bag=v.ReadInt32(180)==1,total=ids.Length};
   if(ids.Length>20||job.percent<1||job.percent>100||job.quality<0||job.quality>3){CancelParcel(v,-1);return;}
   foreach(var id in ids){
    if(available==null||!available.TryGetValue(id,out var p)){CancelParcel(v,-1);return;}
    job.requests.Enqueue(p);
   }
   parcel=job;v.Write(164,job.total);v.Write(144,1);
  }
  var d=parcel;
  if(c!=d.target||c.IsDead||c.Removed||Entity.Spawner==null){CancelParcel(v,-2,3);return;}
  v.Write(160,d.done);v.Write(168,d.inside);
  if(d.waiting){
   if(d.failed){CancelParcel(v,-3);return;}
   long now=Environment.TickCount64;
   if(GameMain.Instance.Paused){if(d.pausedAt==0)d.pausedAt=now;return;}
   if(d.pausedAt!=0){d.since+=now-d.pausedAt;d.pausedAt=0;}
   if(now-d.since>20000)CancelParcel(v,-3);
   return;
  }
  if(d.requests.Count==0){CancelParcel(v,2);return;}
  if(GameMain.Instance.Paused){d.resumeFrames=3;return;}if(d.resumeFrames>0){d.resumeFrames--;return;}if(v.ReadInt32(140)<0)return;
  var next=d.requests.Dequeue();d.waiting=true;d.pausedAt=0;d.since=Environment.TickCount64;
  Entity.Spawner.AddItemToSpawnQueue(next,c.Position,c.Submarine,null,graded.Contains(next.Identifier.Value)?(int?)d.quality:null,item=>{
   if(parcel!=d||!d.waiting||d.failed)return;
   if(item==null||item.Removed){d.failed=true;return;}
   try{
    if(v.ReadInt32(140)<0||v.ReadInt32(52)!=0||Character.Controlled!=c||c.IsDead||c.Removed){d.done++;d.waiting=false;return;}
    item.Condition=item.MaxCondition*d.percent/100f;
    if(d.bag&&!c.Removed&&!c.IsDead&&Character.Controlled==c&&c.Inventory!=null&&c.TryPutItemInAnySlot(item))d.inside++; }catch{d.failed=true;return;} d.done++;d.waiting=false;
  });
 }
  static string Objectives(){
  try{
   var field=typeof(GameMain).Assembly.GetType("Barotrauma.ObjectiveManager")?.GetField("activeObjectives",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public);
   if(field?.GetValue(null) is not System.Collections.IEnumerable list)return "";
   var labels=new System.Collections.Generic.List<string>();
   foreach(var e in list){
    if(e==null)continue;
    var type=e.GetType();
    if(type.GetProperty("IsCompleted")?.GetValue(e) is true)continue;
    var txt=type.GetField("ObjectiveText")?.GetValue(e)?.ToString();
    if(!string.IsNullOrWhiteSpace(txt))labels.Add(Clean(txt,55));
    if(labels.Count>=5)break;
   }
   return string.Join(" / ",labels);
  }catch{return "";}
 }
 static int lastRead;
 static void Inspect(MemoryMappedViewAccessor v,Character c){
  if(v.ReadInt32(184)==0){v.Write(136,0);return;}if(unchecked((uint)(Environment.TickCount-lastRead))<340)return;
  lastRead=Environment.TickCount;
  var it=Inventory.SelectedSlot?.Item;
  string source="物品栏";
  if(it==null){source="可交互";it=c.FocusedItem;}
  var target=c.FocusedCharacter;
  if(it==null&&target==null){it=c.SelectedItem;source="操作中";}
  string id="",name="",desc="",cat="";int pct=-1;
  if(it!=null&&!it.Removed){
   id=it.Prefab.Identifier.Value;name=it.Name;desc=it.Description;cat=it.Prefab.Category.ToString();pct=(int)it.ConditionPercentage;
  }else if(target!=null&&!target.Removed){
   source=target.IsHuman?"人物":"生物";id=target.SpeciesName.Value;name=target.Name;desc=target.IsDead?"已死亡":target.IsUnconscious?"昏迷":"活动中";
  }else source="航行";
  string room=c.CurrentHull?.DisplayName?.Value??"舱外";
  string objective=string.Join(" / ",GameMain.GameSession.Missions.Where(m=>!m.Completed&&!m.Failed).Take(2).Select(m=>m.Name?.Value+" "+m.Description?.Value));
  if(string.IsNullOrWhiteSpace(objective))objective=Objectives();string health=string.Join("、",c.CharacterHealth.GetAllAfflictions().Where(a=>a.Strength>1).OrderByDescending(a=>a.Strength).Take(3).Select(a=>a.Name));
  var gear=c.Inventory?.GetAllItems(true).Where(t=>t!=null&&!t.Removed&&t.Condition>0).ToArray()??Array.Empty<Item>();
  int tanks=gear.Count(t=>t.Prefab.Identifier.Value=="oxygentank"||t.Prefab.Identifier.Value=="oxygenitetank");
  int fuel=gear.Count(t=>t.Prefab.Identifier.Value=="weldingfueltank"||t.Prefab.Identifier.Value=="incendiumfueltank");
  var encoded=System.Text.Encoding.UTF8.GetBytes(string.Join("\t",source,Clean(id),Clean(name),Clean(desc,450),Clean(cat),pct.ToString(),Clean(room),Clean(objective,420),Clean(health),tanks.ToString(),fuel.ToString(),Clean(c.Name)));
  v.Write(136,0);if(v.Capacity>=5310064)v.Write(5310060,it!=null&&!it.Removed?(int)it.ID:0);v.WriteArray(4096,encoded,0,encoded.Length);v.Write(188,v.ReadInt32(188)+1);v.Write(136,encoded.Length);
 }
 static void Toolkit(MemoryMappedViewAccessor v,Character c,int key){
  if(v.ReadInt32(156)!=(int)c.ID){v.Write(208,0);nextSweep=0;v.Write(136,0);}v.Write(156,(int)c.ID);v.Write(196,GameMain.Instance.Paused?1:0);
  if(key==16){CancelParcel(v,-2,4);return;}
  if(v.ReadInt32(192)!=0&&available==null)try{BuildItems(v);}catch{v.Write(128,-1);}
  try{Deliver(v,c);}catch{CancelParcel(v,-3);}
  try{Inspect(v,c);}catch{v.Write(136,-1);}
 }

 static int flags;
 static readonly System.Collections.Generic.Dictionary<Character,bool> saved=new System.Collections.Generic.Dictionary<Character,bool>();
 static void Restore(Character ch){
  if(!ch.Removed)ch.GodMode=saved[ch];
  saved.Remove(ch);
 }
 static void Protect(Character c,Character[] crew){
  foreach(var ch in saved.Keys.ToArray())
   if(!(ch==c&&(flags&1)!=0)&&!((flags&4096)!=0&&crew.Contains(ch)))Restore(ch);
  if((flags&1)!=0)Guard(c);
  if((flags&4096)!=0)foreach(var ch in crew)Guard(ch);
 }
 static void Guard(Character ch){
  if(!saved.ContainsKey(ch))saved.Add(ch,ch.GodMode);
  if(!ch.GodMode)ch.GodMode=true;
 }
 static void Fill(Item it,int slot,MemoryMappedViewAccessor v){
  if((flags&(1<<(slot-1)))==0||it.Removed)return;
  if(it.Condition<it.MaxCondition)it.Condition=it.MaxCondition;
  int addr=32+(slot-9)*4;
  v.Write(addr,v.ReadInt32(addr)+1);
 }
 static void Supplies(Character c,Submarine sub,MemoryMappedViewAccessor v){
  for(int i=32;i<=44;i+=4)v.Write(i,0);
  if((flags&1792)!=0&&c.Inventory!=null){
   var gear=c.Inventory.GetAllItems(true).Where(x=>x!=null&&!x.Removed).ToArray();
   foreach(var it in gear.Concat(gear.SelectMany(x=>x.ContainedItemsRecursive)).Distinct().ToArray()){
    if(it==null||it.Removed)continue;
    switch(it.Prefab.Identifier.Value){
     case "oxygentank":case "oxygenitetank":Fill(it,9,v);break;
     case "weldingfueltank":case "incendiumfueltank":Fill(it,10,v);break;
     case "batterycell":case "fulguriumbatterycell":Fill(it,11,v);break;
    }
   }
  }
  if((flags&2048)!=0){
   foreach(var it in Item.ItemList.ToArray()){
    if(it.Removed||it.Container==null||it.Container.Submarine!=sub||it.Container.Prefab.Identifier.Value!="reactor1")continue;
    switch(it.Prefab.Identifier.Value){
     case "fuelrod":case "thoriumfuelrod":case "fulguriumfuelrod":case "fulguriumfuelrodvolatile":Fill(it,12,v);break;
    }
   }
  }
 }

 static Submarine ship;
 static bool oldShip;
 static GameSession session;
 static void ReleasePerson(){foreach(var ch in saved.Keys.ToArray())Restore(ch);}
 static void ReleaseShip(){if(ship!=null&&!ship.Removed)ship.GodMode=oldShip;ship=null;}
  const int RadarAt=4194304;
 static long nextSweep;
 static string Place(Hull h)=>h==null?"舱室未知":Clean(h.DisplayName?.Value??"未命名舱",45);
 static string K(Item it)=>it.Prefab.Identifier.Value;
 static void Sweep(MemoryMappedViewAccessor v,Character player,Submarine sub){
  if(v.Capacity<RadarAt+1048576||v.ReadInt32(204)!=1||Environment.TickCount64<nextSweep)return;
  nextSweep=Environment.TickCount64+1250;
  var output=new System.Text.StringBuilder();
  void Row(params string[] fields){
   output.AppendLine(string.Join("\t",fields.Select(f=>Clean(f,180))));
  }
    try{
   int budget12=0;
   foreach(var dev in Item.ItemList){
    if(dev==null||dev.Removed||dev.Submarine!=sub||dev.Connections==null)continue;
    var load12=dev.GetComponent<Powered>();string voltage12=load12==null?"":((int)(load12.Voltage*100)).ToString();foreach(var port in dev.Connections){
     var peers=port.Recipients.ToArray();
     if(++budget12>1800)break;
     void Wire12(params string[] parts){output.AppendLine(string.Join("\t",parts.Select(x=>Clean(x,1600))));} Wire12("W",dev.ID.ToString(),K(dev),dev.Name,Place(dev.CurrentHull),((int)dev.ConditionPercentage).ToString(),port.Name,port.IsPower?"1":"0",port.IsOutput?"1":"0",string.Join(",",peers.Where(x=>x?.Item!=null&&x.Item.Submarine==sub).Select(x=>x.Item.ID+":"+x.Name)),voltage12);
    }
    if(budget12>1800){Row("X","limit");break;}
   }
   if(player.Inventory!=null)foreach(var gear in player.Inventory.GetAllItems(true))if(gear!=null&&!gear.Removed)
     Row("G",K(gear),gear.Name,((int)gear.ConditionPercentage).ToString(),player.HasEquippedItem(gear)?"1":"0");
  }catch{Row("X","partial");}
  int crew=0;
  foreach(var ch in Character.CharacterList){
   if(ch==null||ch.Removed||ch.IsDead)continue;
   if(ch.IsHuman){if(ch.Submarine==sub&&ch.IsHostileToPlayerTeam)Row("Z","intruder");if(ch.TeamID==player.TeamID&&!ch.IsHostileToPlayerTeam){
 try{
   var obj=(ch.AIController as HumanAIController)?.ObjectiveManager?.CurrentObjective?.GetType().Name??"";
   var orders=ch.CurrentOrders?.Where(x=>x!=null).Select(x=>x.Identifier.Value).ToArray()??Array.Empty<string>();
   bool owned=led12.TryGetValue(ch,out var mine)&&ch.CurrentOrders!=null&&ch.CurrentOrders.Count==1&&ReferenceEquals(ch.CurrentOrders[0],mine);
   var kit=ch.Inventory?.GetAllItems(true).Where(x=>x!=null&&!x.Removed&&x.Condition>0).Select(x=>K(x)).Distinct().ToArray()??Array.Empty<string>();
   string mask=string.Join(",",kit.Where(k=>k=="weldingtool"||k.Contains("fueltank")||k=="screwdriver"||k=="wrench"||k.Contains("oxygentank")||k.Contains("divingsuit")||k=="pucs"||k=="slipsuit"||k=="extinguisher"));
   Row("N",ch.ID.ToString(),ch.Name,Place(ch.CurrentHull),ch==player?"玩家":ch.IsBot?"NPC":"队友",ch.CurrentHull!=null&&ch.Submarine==sub?"1":"0",string.Join(",",orders),obj,owned?"1":"0",mask,((int)ch.Oxygen).ToString(),((int)ch.Bloodloss).ToString(),((int)ch.Vitality).ToString(),((int)ch.MaxVitality).ToString(),ch.IsUnconscious?"1":"0",ch.CurrentHull?.FireSources.Count>0?"1":"0",ch.Enabled?"1":"0");
 }catch{}
 crew++;
 var ill=ch.CharacterHealth.GetAllAfflictions().Where(a=>a.Strength>1).OrderByDescending(a=>a.Strength).Take(6).ToArray();
 try{if(ch.Info!=null)Row("T",ch.Name,ch.Info.GetAvailableTalentPoints().ToString(),ch.Info.ExperiencePoints.ToString(),ch.Info.GetExperienceRequiredToLevelUp().ToString(),ch.Info.Job?.Name?.Value??"",string.Join(",",new[]{"helm","weapons","mechanical","electrical","medical"}.Select(skill=>((int)ch.GetSkillLevel(new Identifier(skill))).ToString())));}catch{}
 Row("C",ch.Name,Place(ch.CurrentHull),ch.IsUnconscious?"1":"0",((int)ch.Oxygen).ToString(),((int)ch.Bloodloss).ToString(),string.Join("、",ill.Select(a=>a.Name+" "+(int)a.Strength)),string.Join(",",ill.Select(a=>a.Identifier.Value)),ch.Info?.Job?.Name?.Value??"",((int)ch.Vitality).ToString(),((int)ch.MaxVitality).ToString());
 }continue;}
   if(!ch.Enabled||ch.IsOnPlayerTeam)continue;
   var delta=ch.WorldPosition-sub.WorldPosition;
   var near=ch.WorldPosition-player.WorldPosition;
   bool inside=ch.CurrentHull?.Submarine==sub;
   float dist=delta.Length()*Physics.DisplayToRealWorldRatio;
   float fromMe=near.Length()*Physics.DisplayToRealWorldRatio;
   if(!inside&&dist>120&&fromMe>60&&player.FocusedCharacter!=ch)continue;
   Row("D",ch.Name,((int)delta.X).ToString(),((int)delta.Y).ToString(),((int)ch.Vitality).ToString(),((int)ch.MaxVitality).ToString(),ch.IsHostileToPlayerTeam?"1":"0");
   Row("B",ch.SpeciesName.Value,ch.Name,inside?Place(ch.CurrentHull):"艇外",((int)dist).ToString(),((int)fromMe).ToString(),ch.IsHostileToPlayerTeam?"1":"0",inside?"1":"0",player.FocusedCharacter==ch?"1":"0");
  }
  int q13=0;
  foreach(var task10 in GameMain.GameSession.Missions)try{
   string status=task10.Completed?"完成":task10.Failed?"失败":"进行中";Row("M",task10.Name?.Value,task10.Reward.ToString(),status);
   int seq=++q13;
   var pt=task10.SonarLabels.OrderBy(t=>(t.Position-player.WorldPosition).Length()).Take(1).ToArray();
   string dest=pt.Length>0?pt[0].Label?.Value:"";
   string distance=pt.Length>0?((int)((pt[0].Position-player.WorldPosition).Length()*Physics.DisplayToRealWorldRatio)).ToString():"";
   Row("Q",seq.ToString(),task10.Name?.Value,status,task10.GetType().Name,task10.State.ToString(),dest,distance,task10.Description?.Value);
  }catch{}
  var tasks=string.Join(" / ",GameMain.GameSession.Missions.Where(m=>!m.Completed&&!m.Failed).Take(3).Select(m=>m.Name?.Value));
  Row("S",sub.DockedTo.Any()?"1":"0",crew.ToString(),tasks, Objectives(),player.Name,Place(player.CurrentHull),GameMain.Instance.Paused?"1":"0",player.Submarine==sub?"1":"0");
  foreach(var h in Hull.HullList){
   if(h.Removed||h.Submarine!=sub)continue;
   if(h.FireSources.Count>0)Row("F","fire",Place(h),"火情",h.FireSources.Count.ToString());
   if(h.Volume<=0)continue;
   int wet=(int)(h.WaterVolume*100/h.Volume);
   var dp=h.WorldPosition-sub.WorldPosition;
   Row("H",Place(h),((int)dp.X).ToString(),((int)dp.Y).ToString(),h.Rect.Width.ToString(),h.Rect.Height.ToString(),wet.ToString(),((int)h.OxygenPercentage).ToString(),h.FireSources.Count.ToString(),h.IsWetRoom?"1":"0",Gap.GapList.Any(g=>!g.Removed&&g.Submarine==sub&&g.ConnectedWall!=null&&!g.IsRoomToRoom&&g.Open>0&&g.FlowTargetHull==h)?"1":"0");
   if(!h.IsWetRoom&&wet>=25)Row("F","water",Place(h),"积水",wet.ToString());
   if(!h.IsWetRoom&&wet<25&&h.OxygenPercentage<30)Row("F","air",Place(h),"舱氧",(int)h.OxygenPercentage+"");
  }
  foreach(var gap in Gap.GapList){
   if(gap.Removed||gap.Submarine!=sub||gap.ConnectedWall==null||gap.IsRoomToRoom||gap.Open<=0)continue;
   Row("F","breach",Place(gap.FlowTargetHull),"外壳破口",((int)(gap.Open*100)).ToString());
  }
  foreach(var it in Item.RepairableItems){
   if(it==null||it.Removed||it.Submarine!=sub||it.ParentInventory!=null||it.ConditionPercentage>=80)continue;
   Row("F",K(it),Place(it.CurrentHull),it.Name,((int)it.ConditionPercentage).ToString());
  }
  foreach(var other in Submarine.Loaded){
 if(other==null||other.Removed||other==sub||other.Info==null)continue;
 var kind=other.Info.Type.ToString();
 if(kind!="Wreck"&&kind!="Ruin")continue;
 var pos80=other.WorldPosition-sub.WorldPosition;
 if(pos80.Length()*Physics.DisplayToRealWorldRatio<=400)Row("R",kind=="Wreck"?"沉船":"遗迹",((int)pos80.X).ToString(),((int)pos80.Y).ToString());}
 int ores=0;
 var groups=new System.Collections.Generic.Dictionary<string,int[]>();
  foreach(var it in Item.ItemList){
   if(it==null||it.Removed)continue;
   if(it.Submarine==null&&it.ParentInventory==null&&ores<200&&it.HasTag(new Identifier("ore"))){
 var d=it.WorldPosition-sub.WorldPosition;
 if(d.Length()*Physics.DisplayToRealWorldRatio<=180){Row("R",it.Name,((int)d.X).ToString(),((int)d.Y).ToString());ores++;}}
 if(it.Container!=null&&it.Container.Submarine==sub&&K(it.Container)=="reactor1"&&K(it).Contains("fuelrod"))Row("P",it.Name,((int)it.ConditionPercentage).ToString());
 var root=it.GetRootInventoryOwner()??it;
   if(root==null||root.Removed)continue;
   var owner=root as Character;
   bool carried=owner!=null;
   if(carried){
    if(!owner.IsHuman||owner.TeamID!=player.TeamID||owner.IsDead)continue;
   }else if(root.Submarine!=sub)continue;
      if(!carried&&it.ParentInventory==null){
    var itemId=K(it);
    if(itemId=="coilgunloader"||itemId=="chaingunloader"||itemId=="flakcannonloader"||itemId=="pulselaserloader"||itemId=="railgunloader"){
     int loaded=it.OwnInventory?.GetAllItems(false).Count(a=>a!=null&&!a.Removed&&a.Condition>0)??0;
     Row("L",itemId,Place(it.CurrentHull),it.Name,loaded.ToString());
    }
    if(it.AllowedSlots==null||!it.AllowedSlots.Any())continue;
   }
   string pos=carried?("随身 "+owner.Name):Place((root as Item)?.CurrentHull??it.CurrentHull);
   string box=carried?"":root==it?"散放":(root as Item)?.Name;
   string tag=string.Join("\t","I",Clean(K(it)),Clean(it.Name,56),Clean(pos,60),Clean(box,48),carried?"1":"0");
   if(!groups.TryGetValue(tag,out var stats))groups[tag]=stats=new int[3];
   stats[0]++;if(it.Condition>0)stats[1]++;stats[2]+=(int)it.ConditionPercentage;
  }
  foreach(var kv in groups)output.Append(kv.Key).Append("\t").AppendLine(string.Join("\t",kv.Value));
  var data=System.Text.Encoding.UTF8.GetBytes(output.ToString());
  if(data.Length>1048576){v.Write(208,-2);return;}
  v.Write(208,0);if(v.Capacity>=5310068)v.Write(5310064,(int)player.ID);v.WriteArray(RadarAt,data,0,data.Length);v.Write(212,v.ReadInt32(212)+1);v.Write(208,data.Length);
 }
  static readonly System.Collections.Generic.Dictionary<Character,Order> led12=new();
 static void Crew12(MemoryMappedViewAccessor v,Character c,Submarine sub,Character[] crew,int key){
  if(v.Capacity<5315000)return;
  int action=v.ReadInt32(5310072);if(action==0)return;
  string result="未执行";
  try{
   if(action==7&&(GameMain.Instance.Paused||v.ReadInt32(5310092)!=0)){result="已取消，暂停或停止自动分工";return;}if(action<1||action>7||key==16||v.ReadInt32(52)!=0||v.ReadInt32(5310076)!=(int)c.ID||unchecked((uint)(Environment.TickCount-v.ReadInt32(5310080)))>4200||c.IsUnconscious||c.IsDead){result="已取消，指令过期、停止或角色变化";return;}
   var idle=crew.Where(ch=>ch!=c&&ch.IsBot&&ch.Enabled&&!ch.IsUnconscious&&ch.CurrentHull!=null&&ch.Submarine==sub&&ch.CurrentOrders!=null&&!ch.IsHostileToPlayerTeam).ToList();
   var log=new System.Collections.Generic.List<string>();
   foreach(var ch in led12.Keys.ToArray())if(!crew.Contains(ch)||ch.CurrentOrders==null||!ch.CurrentOrders.Any(x=>ReferenceEquals(x,led12[ch])))led12.Remove(ch);
   int unsafe13=action==7?idle.RemoveAll(ch=>ch.Oxygen<30||ch.Bloodloss>=25||ch.Vitality<ch.MaxVitality*.33f):0;int busy=idle.RemoveAll(ch=>ch.CurrentOrders.Count!=0&&(!led12.ContainsKey(ch)||ch.CurrentOrders.Count!=1));
   int n=0;
   void Work(Character ch,string id,string what){
    if(action==7&&(GameMain.Instance.Paused||v.ReadInt32(5310092)!=0))return;idle.Remove(ch);
    try{
     var prefab=id==""?null:OrderPrefab.Prefabs.FirstOrDefault(p=>p.Identifier.Value==id);
     if(id!=""&&prefab==null){log.Add(ch.Name+" 缺指令");return;}
     if(led12.TryGetValue(ch,out var old)){
      if(old.Identifier.Value==id){log.Add(ch.Name+" 保持"+what);return;}
      if(ch.CurrentOrders.Count!=1||!ReferenceEquals(ch.CurrentOrders[0],old))return;
      ch.SetOrder(old.GetDismissal(),true,false,false);
      if(ch.CurrentOrders.Count!=0){log.Add(ch.Name+" 未撤回");return;}
      led12.Remove(ch);
      if(id==""){n++;log.Add(ch.Name+" 已撤回");return;}
     }
     if(id==""||ch.CurrentOrders.Count!=0)return;
     var order=new Order(prefab,(Entity)null,(ItemComponent)null,c).WithManualPriority(3);
     ch.SetOrder(order,true,false,false);
     if(ch.CurrentOrders.Any(x=>ReferenceEquals(x,order))){led12[ch]=order;n++;log.Add(ch.Name+" "+what);}
     else log.Add(ch.Name+" 未接收");
    }catch{log.Add(ch.Name+" 跳过");}
   }
   if(action==1||action>=4){
    void Pick(string id,string title,string skill){
     if(idle.Count==0)return;
     var candidate=idle.OrderByDescending(x=>led12.TryGetValue(x,out var o)&&o.Identifier.Value==id).ThenByDescending(x=>x.GetSkillLevel(new Identifier(skill))).First();
     Work(candidate,id,title);
    }
    if(Hull.HullList.Any(h=>!h.Removed&&h.Submarine==sub&&h.FireSources.Count>0))Pick("extinguishfires","灭火","mechanical");
    if(action==5)Pick("fixleaks","堵漏","mechanical");if(action==6)Pick("rescue","救治","medical");if(action==4||Character.CharacterList.Any(x=>!x.Removed&&!x.IsDead&&x.Submarine==sub&&x.IsHostileToPlayerTeam))Pick("fightintruders","抗敌","weapons");
    if(action!=6&&crew.Any(x=>x.Submarine==sub&&(x.IsUnconscious||x.Bloodloss>10||x.Vitality<x.MaxVitality*.65f)))Pick("rescue","救治","medical");
    if(action!=5&&Gap.GapList.Any(x=>!x.Removed&&x.Submarine==sub&&x.ConnectedWall!=null&&!x.IsRoomToRoom&&x.Open>0))Pick("fixleaks","堵漏","mechanical");
    foreach(var bot in idle.ToArray())Work(bot,"repairsystems","维修巡检");
   }else if(action==2){foreach(var bot in idle.ToArray())Work(bot,"wait","待命");}
   else foreach(var bot in idle.ToArray())if(led12.ContainsKey(bot))Work(bot,"","撤回");
   result=(unsafe13>0?"暂缓派工 "+unsafe13+" 人  ·  ":"")+"已变更 "+n+" 人  ·  保留已有岗位 "+busy+" 人\r\n"+(log.Count>0?string.Join("   /   ",log):"没有可调度的空闲船员或可撤回的本轮指令");
  }catch{result="调度中断，请在船员面板核对已接收的指令";}
  finally{
   var bytes=System.Text.Encoding.UTF8.GetBytes(Clean(result,950));v.WriteArray(5310100,bytes,0,bytes.Length);v.Write(5310084,bytes.Length);v.Write(5310072,0);
  }
 }
 static bool entered;static void Reset(){led12.Clear();entered=false;cruise=null;flags=0;ReleasePerson();ReleaseShip();UndoExtras();session=null;}
 public static void Step(MemoryMappedViewAccessor v,bool quit){
  var s=GameMain.GameSession;
  int key=v.ReadInt32(8);
  if(quit||!GameMain.IsSingleplayer||GameMain.Client!=null||s==null||!s.IsRunning||s.GameMode==null||s.GameMode.GetType().Name!="SinglePlayerCampaign"||Screen.Selected!=GameMain.GameScreen||GameMain.GameScreen==null){
   Reset();Clear(v,quit?0:2);return;
  }
  if(GameMain.Instance.LoadingScreenOpen){Reset();Clear(v,7);return;}if(session!=s){Reset();session=s;key=0;Clear(v,2);v.Write(144,0);v.Write(160,0);v.Write(164,0);v.Write(168,0);}
  var c=Character.Controlled;var sub=Submarine.MainSub;
  if(sub==null||sub.Removed){
   Reset();Clear(v,2);return;
  }
  if(c==null||c.Removed||c.IsDead||(!entered&&GUI.DisableHUD)){
   if(v.Capacity>=G+65536){
    v.Write(G+44,0);v.Write(G+36,-1);v.Write(G+32,v.ReadInt32(G+24));v.Write(G,0);
    if(roster131.Length>0){epoch131++;v.Write(G+52,epoch131);roster131=new Character[0];}
    foreach(var row in records131.Values){row.previous=row.info.ExperiencePoints;row.remainder=0;}
   }
   if(key==16||v.ReadInt32(52)!=0){flags=0;rate131=10;}
   if(v.Capacity>=5315000){v.Write(5310072,0);v.Write(5310084,0);}CancelParcel(v,-2,3);v.Write(208,0);nextSweep=0;v.Write(136,0);v.Write(156,0);cruise=null;v.Write(100,0);ReleasePerson();ReleaseShip();UndoExtras();v.Write(8,0);v.Write(20,0);v.Write(56,0);if(v.ReadInt32(52)!=0){flags=0;v.Write(52,0);}v.Write(12,flags);v.Write(0,5);return;
  }
  entered=true;int stamp=v.ReadInt32(60);
  if(v.ReadInt32(52)!=0||key==16)key=16;
  else if(v.ReadInt32(56)!=0||(key!=0&&stamp!=0&&unchecked((uint)(Environment.TickCount-stamp))>2500)){
   if(key>0)v.Write(20,-key);key=0;v.Write(8,0);v.Write(56,0);
  }
  if(key==43)flags=v.ReadInt32(224)&(7987|0x3fff0000);
  if(key==15)flags|=1|2|16|32|256|4096;
  else if(key==16)flags=0;
  else if(key>=1&&key<=30&&((7987|0x3fff0000)&(1<<(key-1)))!=0)flags^=1<<(key-1);
  var crew=s.CrewManager==null?new Character[]{c}:s.CrewManager.GetCharacters().Where(ch=>ch!=null&&!ch.Removed&&!ch.IsDead&&ch.IsHuman&&ch.TeamID==c.TeamID).Concat(new Character[]{c}).Distinct().ToArray();
  int dry=0,fixedItems=0,sections=0,treated=0;
  int Fires103()=>Hull.HullList.Where(h=>!h.Removed&&h.Submarine==sub).Sum(h=>h.FireSources.Count);
  int flames=(key==44||key==22)?Fires103():0;
  void Heal103(Character ch){
   int Before()=>ch.CharacterHealth.GetAllAfflictions().Count(a=>a.Strength>1);
   int was=Before();ch.CharacterHealth.RemoveAllAfflictions();if(Before()<was)treated++;
  }
  Grow131(v,crew,key);Crew12(v,c,sub,crew,key);Toolkit(v,c,key);try{Sweep(v,c,sub);}catch{v.Write(208,-1);}try{Assist(c,sub,s.Campaign,key,v);}catch{cruise=null;v.Write(100,0);v.Write(108,-3);}if(key==36)Sync131(c);Observe(c,sub,v);Protect(c,crew);
  int rescue10=key==44?v.ReadInt32(248)&31:0;
  if((rescue10&4)!=0)foreach(var room10 in Hull.HullList.ToArray())if(!room10.Removed&&room10.Submarine==sub)foreach(var fire10 in room10.FireSources.ToArray())fire10.Remove();
  if(key==14||(rescue10&8)!=0)foreach(var ch in crew)Heal103(ch);
  v.Write(24,crew.Length);v.Write(28,crew.Count(ch=>ch.IsUnconscious));
  Supplies(c,sub,v);Extra(c,sub,key,v);if(key==31)Sync131(c);

  if(ship!=sub||(flags&2)==0)ReleaseShip();

  if((flags&2)!=0){if(ship==null){ship=sub;oldShip=sub.GodMode;}sub.GodMode=true;}
  if(key==3)Heal103(c);
  if(key==4||(rescue10&1)!=0){bool was=sub.GodMode;try{sub.GodMode=false;foreach(var wall in Structure.WallList.ToArray())
    if(!wall.Removed&&wall.Submarine==sub&&wall.HasBody)
     for(int i=0;i<wall.SectionCount;i++){var before=wall.SectionDamage(i);wall.SetDamage(i,0,null,false,false,false,false);if(before>0&&wall.SectionDamage(i)<before)sections++;} }finally{sub.GodMode=was;}}
  if(key==42){
 int replenished=0;
 foreach(var loader in Item.ItemList.ToArray()){
 if(loader==null||loader.Removed||loader.Submarine!=sub||loader.OwnInventory==null)continue;
 string id=K(loader);
 if(id!="coilgunloader"&&id!="chaingunloader"&&id!="pulselaserloader"&&id!="flakcannonloader")continue;
 foreach(var box in loader.OwnInventory.GetAllItems(false).ToArray()){
 if(box==null||box.Removed||box.Condition>=box.MaxCondition||!K(box).Contains("ammobox"))continue;
 box.Condition=box.MaxCondition;if(box.Condition>=box.MaxCondition)replenished++;}}
 v.Write(220,replenished);}
 if(key==41||(rescue10&2)!=0||(flags&16)!=0)foreach(var item in Item.RepairableItems.ToArray())
    if(!item.Removed&&item.Submarine==sub&&item.Condition<item.MaxCondition){item.Condition=item.MaxCondition;if(item.Condition>=item.MaxCondition)fixedItems++;}
  if((flags&32)!=0||key==8||(rescue10&16)!=0)foreach(var room in Hull.HullList)
    if(!room.Removed&&room.Submarine==sub){
     if((flags&32)!=0)room.OxygenPercentage=100;
     if(key==8||(rescue10&16)!=0){bool wet=room.WaterVolume>0;room.WaterVolume=0;if(wet&&room.WaterVolume<=0)dry++;}
    }
  if(key==7)s.Campaign.Bank.Give(10000);
  v.Write(16,s.Campaign.Bank.Balance);v.Write(12,flags);v.Write(0,3);
  if(key!=0){
   if(v.Capacity>=5310048){v.Write(5310040,(int)c.ID);v.Write(5310044,flags);
    v.Write(5310000,dry);v.Write(5310004,fixedItems);v.Write(5310008,sections);v.Write(5310012,treated);
    v.Write(5310016,flames>0?Math.Max(0,flames-Fires103()):0);v.Write(5310020,rescue10);
    v.Write(5310024,c.GodMode?1:0);v.Write(5310028,sub.GodMode?1:0);v.Write(5310032,crew.Count(ch=>ch.GodMode));v.Write(5310036,crew.Length);
   }
   v.Write(20,key);v.Write(8,0);
   if(key==16){v.Write(56,0);v.Write(52,0);}
  }
 }
}


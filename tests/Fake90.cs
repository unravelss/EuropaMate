using System;
using System.Threading;
using System.Collections.Generic;
using System.IO.MemoryMappedFiles;

namespace Barotrauma {public class UpgradeCategory{}
public class UpgradePrefab:Prefab{
 public static UpgradePrefab[] Prefabs=Array.ConvertAll(new[]{"increasewallhealth","increaseenginemaxforce","increasemaxpumpflow","increasefabricationspeed"},id=>new UpgradePrefab{Identifier=new Identifier(id)});
 public UpgradeCategory[] UpgradeCategories={new UpgradeCategory()};
 public int GetMaxLevelForCurrentSub()=>1; public int level;
}
public class UpgradeManager{
 public bool ok=true;public bool CanUpgradeSub()=>ok;
 public int GetUpgradeLevel(UpgradePrefab p,UpgradeCategory c,object sub)=>p.level;
 public void AddUpgradeExternally(UpgradePrefab p,UpgradeCategory c,int n){p.level+=n;}
}
public class AchievementManager{public static bool CheatsEnabled;}
public struct Speed{public float Length()=>Math.Abs(X);public float X,Y;}

namespace Networking{public class GameClient{}}
namespace Lights {public class LightManager{public bool LosEnabled=true,LightingEnabled=true;}}
namespace Items.Components{public class Powered{public float Voltage=0.5f;}
 public class Engine{public float Voltage=1,MinVoltage=.5f,Force=90;} public class ItemComponent{public Item Item{get;}=new Item();}
 internal class Sonar:ItemComponent{public static List<Sonar> SonarList=new List<Sonar>{new Sonar()};public float Range{get;set;}=4000;}
 public class PowerContainer:ItemComponent{public float GetCapacity()=>80;public float Charge{get;set;}}
}
public class Camera{public Loc WorldToScreen(Loc p)=>new Loc{X=960+p.X*Zoom,Y=540-p.Y*Zoom};public float DefaultZoom{get;set;}=1;public float targetZoom=1;public void StopMovement(){targetZoom=Zoom;}public static bool DisableCameraShake;public float MinZoom{get;set;}=.4f;public float MaxZoom{get;set;}=2;public float Zoom{get;set;}=1;}
public class FireSource{public void Remove(){Hull.HullList[0].FireSources.Remove(this);}}
public class FakeJob{public Prefab Prefab=new Prefab{Identifier=new Identifier("captain")};public Txt Name;public Dictionary<string,float> s=new Dictionary<string,float>();public float GetSkillLevel(Identifier id)=>s.TryGetValue(id.Value,out var x)?x:42.5f;}public class TalentPrefab:Prefab{public static Prefab[] TalentPrefabs={new Prefab{Identifier=new Identifier("testtalent")}};}public class CharacterInfo{public int GetAvailableTalentPoints()=>3;public FakeJob Job=new FakeJob();public List<Identifier> UnlockedTalents=new List<Identifier>();public int GetCurrentLevel()=>xp/1000;public void SetSkillLevel(Identifier id,float x,bool b){Job.s[id.Value]=x;}public Txt Name;public int GetExperienceRequiredToLevelUp()=>1000;public int ExperiencePoints=>xp; public void SetExperience(int n){xp=n;}public int AdditionalTalentPoints{get;set;}public int xp;public void GiveExperience(int x){xp+=x;}}
public class GUI{public static bool DisableHUD;}public class GameMain{public static int GraphicsWidth=1920,GraphicsHeight=1080;public bool LoadingScreenOpen;public static GameMain Instance=new GameMain(); public bool Paused;public static Lights.LightManager LightManager=new Lights.LightManager();
public static Thread MainThread=>Thread.CurrentThread;
public static GameSession GameSession{get;}=new GameSession();
public static Networking.GameClient Client;
public static bool IsSingleplayer=>Client==null;
public static GameScreen GameScreen=new GameScreen();
}
public class GameMode{}
public class CampaignMode:GameMode{public UpgradeManager UpgradeManager=new UpgradeManager();public Wallet Bank=new Wallet();}
public class SinglePlayerCampaign:CampaignMode{}
public class Wallet{ public int Balance{get;set;} public void Give(int n){Balance+=n;} }
public class CrewManager{
 public Character mate=new Character(), outsider=new Character{TeamID=(CharacterTeamType)2};
 public IEnumerable<Character> GetCharacters()=>new[]{mate,outsider,Character.Controlled};
}
public enum CharacterTeamType{A,B,C,Team1,Team2}
public class Inventory{public static Slot SelectedSlot=new Slot();public List<Item> gear=new List<Item>();public IEnumerable<Item> GetAllItems(bool b)=>gear;}
public class CharacterInventory:Inventory{}
public class Prefab{public Identifier Identifier;}
public class Txt{public string Value="测试";}
public class Part{public Part Name=>this; public string LocalName;public Part[] Elements()=>new[]{new Part{LocalName="body"},new Part{LocalName="meleeweapon"},new Part{LocalName="quality"}};}
public class Pack{public string Name="Vanilla";}
public class ItemPrefab:Prefab{public static ItemPrefab[] Prefabs={new ItemPrefab{Identifier=new Identifier("wrench")}};public Part ConfigElement=new Part();public Txt Name=new Txt(),Description=new Txt();public Pack ContentPackage=new Pack();public string Category="Tool";}
public class Mission{public int State=2;public int Reward=1200;public (Txt Label, Loc Position)[] SonarLabels=Array.Empty<(Txt,Loc)>();public bool Completed,Failed;public Txt Name,Description;}
public class Ill{public Identifier Identifier;public string Name;public float Strength;}
public class Slot{public Item Item=new Item("wrench");}
public class Spawn{public bool delay;public Action<Item> pending;public bool fail;public Item latest;public int? grade;public void AddItemToSpawnQueue(ItemPrefab p,int pos,Submarine s,object o,int? q,Action<Item> done){latest=new Item();grade=q;if(delay)pending=done;else done(fail?null:latest);}}
public class GameSession{public Mission[] Missions={};public CrewManager CrewManager=new CrewManager();public bool IsRunning=>true; public GameMode GameMode=new SinglePlayerCampaign();public CampaignMode Campaign=>(CampaignMode)GameMode;}
public class Screen{public virtual Camera Cam{get;}=new Camera();public static Screen Selected=>GameMain.GameScreen;}
public class GameScreen:Screen{}
public class Physics{public const float DisplayToRealWorldRatio=.01f;}
public struct Loc{public float Y;public float X;public static Loc operator -(Loc a,Loc b)=>new Loc{X=a.X-b.X};public float Length()=>Math.Abs(X);}
public class Gap:Entity{public static List<Gap> GapList=new List<Gap>{new Gap()};public Structure ConnectedWall=new Structure();public bool IsRoomToRoom;public float Open=.5f;public Hull FlowTargetHull=Hull.HullList[0];}
public class Entity{public Loc WorldPosition;public int Position,ID=1;public static Spawn Spawner=new Spawn();public bool Removed=>false;public Submarine Submarine=>Submarine.MainSub;}
public class OrderPrefab{
 public Identifier Identifier;
 public static OrderPrefab[] Prefabs=Array.ConvertAll(new[]{"wait","repairsystems","fixleaks","rescue","extinguishfires","fightintruders"},x=>new OrderPrefab{Identifier=new Identifier(x)});
}
public class Order{
 public Identifier Identifier;public Order remove;
 public Order(OrderPrefab p,Entity e,Items.Components.ItemComponent t,Character c){Identifier=p.Identifier;}
 public Order WithManualPriority(int priority)=>this;
 public Order GetDismissal()=>new Order(OrderPrefab.Prefabs[0],null,null,null){remove=this};
}
public class HumanAIController{public HumanAIController ObjectiveManager=>this;public object CurrentObjective=>this;}public class Character:Entity{public void GiveTalent(Identifier id,bool b){Info.UnlockedTalents.Add(id);}public object AIController=new HumanAIController();
 public bool IsBot=true;public List<Order> CurrentOrders=new List<Order>();
 public void SetOrder(Order o,bool fresh,bool speak,bool force){if(o.remove==null)CurrentOrders.Add(o);else CurrentOrders.Remove(o.remove);}public bool HasEquippedItem(Item x)=>false;public float GetSkillLevel(Identifier id)=>50;public float Vitality=80,MaxVitality=100;public static List<Character> CharacterList=new List<Character>();public bool Enabled=true,IsOnPlayerTeam,IsHostileToPlayerTeam;public bool throwPut,full;public bool TryPutItemInAnySlot(Item i){if(throwPut)throw new Exception();return !full;}public Item FocusedItem,SelectedItem;public Character FocusedCharacter;public Hull CurrentHull;public Txt SpeciesName;public string Name="Me";public CharacterInfo Info{get;}=new CharacterInfo();
public float Oxygen{get;set;}public float BlurStrength{get;set;}=1;public float DistortStrength{get;set;}=1;public float RadialDistortStrength{get;set;}=1;public float ChromaticAberrationStrength{get;set;}=1;
public float Stun{get;set;}=10;public float Bloodloss{get;set;}=15;public float DisableImpactDamageTimer{get;set;}public CharacterInventory Inventory{get;}=new CharacterInventory();public bool IsHuman=>SpeciesName==null;public bool IsUnconscious=>false;public CharacterTeamType TeamID{get;set;}public static Character Controlled{get;set;}=new Character();public bool IsDead=>false;public bool GodMode{get;set;}public CharacterHealth CharacterHealth{get;}=new CharacterHealth();}
public class CharacterHealth{public Ill[] illness=Array.Empty<Ill>();public Ill[] GetAllAfflictions()=>illness;public bool healed;public void RemoveAllAfflictions(){illness=Array.Empty<Ill>();healed=true;}}
public class Submarine:Entity{public CharacterTeamType TeamID;public static List<Submarine> Loaded=new List<Submarine>();public Submarine Info;public string Type;public Speed Velocity;public bool docked;public Submarine[] DockedTo=>docked?new[]{this}:Array.Empty<Submarine>();public bool ImmuneToBallastFlora{get;set;}public static Submarine MainSub{get;}=new Submarine();public bool GodMode{get;set;}}
public class Structure:Entity{public static List<Structure> WallList=new List<Structure>{new Structure()};public bool HasBody=>true;public int SectionCount=>1;public bool repaired;public float SectionDamage(int i)=>repaired?0:10; public void SetDamage(int i,float f,Character c,bool a,bool b,bool d,bool e){repaired=!Submarine.GodMode;}}
public class Conn12{public List<Conn12> Recipients=new List<Conn12>();public Item Item;public bool IsPower=true,IsOutput;public string Name="power_in";} public class Item:Entity{public List<Conn12> Connections=new List<Conn12>();public bool HasTag(Identifier id)=>false;public Inventory OwnInventory;public Entity GetRootInventoryOwner()=>this;public int[] AllowedSlots={1};public Hull CurrentHull;public string Name="Wrench",Description="tool";public float ConditionPercentage=>100;public Items.Components.Engine engine;public Items.Components.PowerContainer power;public T GetComponent<T>() where T:class{if(typeof(T)==typeof(Items.Components.Powered))return new Items.Components.Powered() as T;return power as T??engine as T;}
 public static List<Item> ItemList=new List<Item>();
 public Item Container{get;set;}public Inventory ParentInventory{get;set;}
 public ItemPrefab Prefab{get;}=new ItemPrefab();
 public Item(string name="a"){Prefab.Identifier=new Identifier(name);}
 public List<Item> children=new List<Item>();
 public IEnumerable<Item> ContainedItemsRecursive=>children;public static Item it=new Item();public static IReadOnlyCollection<Item> RepairableItems=>new Item[]{it};public float Condition{get;set;} public float MaxCondition=>88;}
public class Hull:Entity{public Hull Rect=>this;public int Width=250,Height=150;public Txt DisplayName;public bool IsWetRoom{get;set;}public float Volume{get;set;}=100;public List<FireSource> FireSources{get;}=new List<FireSource>{new FireSource()};public static List<Hull> HullList=new List<Hull>{new Hull()};public float OxygenPercentage{get;set;}public float WaterVolume{get;set;}=1;}
public class CrossThread{public delegate void TaskDelegate();public static void RequestExecutionOnMainThread(TaskDelegate a){a();}}
class Test{
 static MemoryMappedViewAccessor v;
 static void AwaitHud12(Func<string,bool> accept,string name){
 string data="";long end=Environment.TickCount64+2500;
 while(Environment.TickCount64<end){
 Thread.Sleep(35);int seq=v.ReadInt32(236);int n=v.ReadInt32(232);if(n<=0||n>65536)continue;byte[] buf=new byte[n];v.ReadArray(5242880,buf,0,n);if(seq!=v.ReadInt32(236)||n!=v.ReadInt32(232))continue;data=System.Text.Encoding.UTF8.GetString(buf);if(accept(data))return;
 }throw new Exception(name+" frame timeout "+data.Substring(0,Math.Min(data.Length,250)));
 }
 static void Check(bool x){if(!x)throw new Exception("test failed "+v.ReadInt32(0)+" flags "+v.ReadInt32(12));}
 static void Press(int k){v.Write(8,k);Thread.Sleep(310);Check(v.ReadInt32(8)==0);}
 static void Main(string[] args){try{RunTest(args);}catch(Exception ex){Console.WriteLine(ex);Environment.ExitCode=1;}} static void RunTest(string[] args){StartupHook.Initialize();
 using(var m=MemoryMappedFile.OpenExisting(args[0])){
 v=m.CreateViewAccessor();Thread.Sleep(2300);Check(v.ReadInt32(0)==3);
 GameMain.Instance.LoadingScreenOpen=true;Thread.Sleep(450);Check(v.ReadInt32(0)==7&&v.ReadInt32(156)==0);
GUI.DisableHUD=true;GameMain.Instance.LoadingScreenOpen=false;Thread.Sleep(450);Check(v.ReadInt32(0)==5&&v.ReadInt32(156)==0);
GUI.DisableHUD=false;Thread.Sleep(450);Check(v.ReadInt32(0)==3);Console.WriteLine("PASS loading, intro and ready lock");var c=Character.Controlled;c.CharacterHealth.illness=new[]{new Ill{Strength=10,Name="测试伤病"}};
for(int i=1;i<=8;i++){
 Press(i);Check(v.ReadInt32(20)==i&&v.ReadInt32(5310040)==c.ID);
 if(i==1)Check(v.ReadInt32(5310024)==1);
 if(i==2)Check(v.ReadInt32(5310028)==1);
 if(i==3)Check(v.ReadInt32(5310012)==1);
 if(i==4)Check(v.ReadInt32(5310008)==1);
}
Press(3);Check(v.ReadInt32(5310012)==0);
Press(4);Check(v.ReadInt32(5310008)==0);
Console.WriteLine("PASS actor, protection, treatment and wall receipts; zero on repeat");
 Check(v.ReadInt32(12)==51&&c.GodMode&&Submarine.MainSub.GodMode&&c.CharacterHealth.healed&&Structure.WallList[0].repaired&&Item.it.Condition==88&&Hull.HullList[0].OxygenPercentage==100&&Hull.HullList[0].WaterVolume==0&&v.ReadInt32(16)==10000);
 Character.Controlled=new Character();Thread.Sleep(350);Check(!c.GodMode&&Character.Controlled.GodMode);
 Press(1);Press(2);Press(5);Press(6);Check(v.ReadInt32(12)==0&&!Character.Controlled.GodMode&&!Submarine.MainSub.GodMode);
 var invader=new Character{ID=855,TeamID=CharacterTeamType.Team2,IsHostileToPlayerTeam=true,Name="Hostile"};Character.CharacterList.Add(invader);Character.CharacterList.Add(c);Character.CharacterList.Add(new Character{SpeciesName=new Txt{Value="mudraptor"},Name="泥偶迅猛龙",IsHostileToPlayerTeam=true});
var sink12=new Item("coilgunloader"){ID=300};var line12=new Conn12{Item=sink12};line12.Recipients.Add(new Conn12{Item=sink12,Name="power_out"});sink12.Connections.Add(line12);Item.ItemList.Add(sink12);Item.ItemList.Add(new Item("oxygentank"){Condition=50});GameMain.GameSession.Missions=new[]{new Mission{Name=new Txt{Value="演练"}}};v.Write(204,1);Thread.Sleep(1550);
Check(v.ReadInt32(208)>0);Check(v.ReadInt32(5310064)==v.ReadInt32(156));Console.WriteLine("PASS scan bound to actor");
var sweep=new byte[v.ReadInt32(208)];v.ReadArray(4194304,sweep,0,sweep.Length);var report=System.Text.Encoding.UTF8.GetString(sweep);Console.WriteLine(report);Check(report.Contains("Z\tintruder")&&!report.Contains("N\t855\t"));Character.CharacterList.Remove(invader);Console.WriteLine("PASS human boarding signal and crew isolation");Check(report.Contains("W\t300\tcoilgunloader")&&report.Contains("300:power_out\t50"));Console.WriteLine("PASS live wire port and recipient");
Check(report.Contains("mudraptor")&&report.Contains("oxygentank")&&report.Contains("breach")&&report.Contains("L\tcoilgunloader"));Check(report.Contains("H\t")&&report.Contains("D\t"));Check(report.Contains("T\tMe\t3")&&report.Contains("M\t演练\t1200"));GameMain.GameSession.Missions=Array.Empty<Mission>();Check(report.Contains("Q\t1\t演练\t进行中\tMission\t2")&&report.Contains("N\t1\tMe"));Console.WriteLine("PASS crew activity and mission stage");Console.WriteLine("PASS skills + mission reward");var foe10=new Submarine{Info=new Submarine{Type="AIControlled"},TeamID=CharacterTeamType.Team2};Submarine.Loaded.Add(foe10);
 v.Write(228,15);Thread.Sleep(510);int len=v.ReadInt32(232);Check(len>0);byte[] data90=new byte[len];v.ReadArray(5242880,data90,0,len);string h90=System.Text.Encoding.UTF8.GetString(data90);Console.WriteLine(h90);Check(h90.Contains("对方阵营潜艇"));Submarine.Loaded.Clear();Console.WriteLine("PASS opposing sub");Check(h90.Contains("1920\t1080")&&h90.Contains("破口")&&h90.Contains("泥偶迅猛龙"));var enemy90=Character.CharacterList.Find(z=>z.Name=="泥偶迅猛龙");enemy90.WorldPosition=new Loc{X=100,Y=50};GameMain.GameScreen.Cam.Zoom=2;AwaitHud12(s=>s.Contains("1160\t440"),"zoom");data90=new byte[v.ReadInt32(232)];v.ReadArray(5242880,data90,0,data90.Length);Check(System.Text.Encoding.UTF8.GetString(data90).Contains("1160\t440"));GameMain.GameScreen.Cam.Zoom=1;v.Write(228,2);AwaitHud12(s=>!s.Contains("泥偶迅猛龙")&&s.Contains("Me"),"hide foes");data90=new byte[v.ReadInt32(232)];v.ReadArray(5242880,data90,0,data90.Length);Check(!System.Text.Encoding.UTF8.GetString(data90).Contains("泥偶迅猛龙"));string longId=new string('矿',110);var tagged=new Item(longId){Name="LONGID"};Item.ItemList.Add(tagged);
var crowd=new List<Character>();for(int idx=0;idx<240;idx++){var member=new Character{SpeciesName=new Txt{Value="mudraptor"},Name="dummy"};crowd.Add(member);Character.CharacterList.Add(member);}
Item.ItemList.Add(tagged);var second11=new Item("tool11"){Name="SECOND11"};Item.ItemList.Add(second11);var longKey=System.Text.Encoding.UTF8.GetBytes(longId+"\ntool11");v.WriteArray(5308416,longKey,0,longKey.Length);v.Write(240,longKey.Length);v.Write(5308928,3);v.Write(228,17);AwaitHud12(s=>s.Contains("LONGID")&&s.Contains("SECOND11"),"multi-track");data90=new byte[v.ReadInt32(232)];v.ReadArray(5242880,data90,0,data90.Length);Check(System.Text.Encoding.UTF8.GetString(data90).Contains("LONGID"));Check(System.Text.Encoding.UTF8.GetString(data90).Contains("SECOND11"));Item.ItemList.Remove(second11);Console.WriteLine("PASS multi track");Check(v.ReadInt32(5308940)==3);Check(System.Text.Encoding.UTF8.GetString(data90).Contains("×2"));Item.ItemList.Remove(tagged);Console.WriteLine("PASS tracked owner stack");
foreach(var member in crowd)Character.CharacterList.Remove(member);Item.ItemList.Remove(tagged);Console.WriteLine("PASS 110-character item tracking in crowd of 240");v.Write(228,0);Thread.Sleep(330);Check(v.ReadInt32(232)==0);Console.WriteLine("PASS camera, masks, clearing");
var box80=new Item("coilgunammobox");var gun80=Item.ItemList.Find(i=>i.Prefab.Identifier.Value=="coilgunloader");gun80.OwnInventory=new Inventory();gun80.OwnInventory.gear.Add(box80);
Press(42);Check(box80.Condition==88&&v.ReadInt32(220)==1);Press(42);Check(v.ReadInt32(220)==0);
Item.it.Condition=10;Press(41);Check(Item.it.Condition==88&&v.ReadInt32(5310004)==1);v.Write(224,3);Press(43);Check(v.ReadInt32(12)==3);Press(16);Console.WriteLine("PASS ammo + repair + profile");
var h10=Hull.HullList[0];h10.WaterVolume=33;Item.it.Condition=5;v.Write(248,3);Press(44);Check(h10.WaterVolume==33&&Item.it.Condition==88);v.Write(248,16);Press(44);Check(h10.WaterVolume==0&&v.ReadInt32(12)==0&&v.ReadInt32(5310000)==1);h10.FireSources.Add(new FireSource());v.Write(248,4);Press(44);Check(v.ReadInt32(5310016)>0&&h10.FireSources.Count==0);h10.FireSources.Add(new FireSource());Console.WriteLine("PASS changed room, device and fire counts");Console.WriteLine("PASS rescue selective repair and drain");v.Write(204,0);Item.ItemList.Clear();var me=Character.Controlled;
v.Write(192,1);v.Write(184,1);Thread.Sleep(600);Check(v.ReadInt32(128)>0&&v.ReadInt32(136)>0);
void Send(string id,int who=1,int delta=0){v.Write(252,v.ReadInt32(132)+delta);var a=System.Text.Encoding.UTF8.GetBytes(id);v.WriteArray(256,a,0,a.Length);v.Write(148,who);v.Write(172,2);v.Write(176,50);v.Write(180,1);v.Write(152,Environment.TickCount);v.Write(140,a.Length);Thread.Sleep(550);}
Send("wrench",1,-1);Check(v.ReadInt32(144)==-1);Console.WriteLine("PASS reject stale catalog");Send("wrench\nwrench");Check(v.ReadInt32(144)==2&&v.ReadInt32(160)==2&&v.ReadInt32(168)==2&&Entity.Spawner.latest.Condition==44&&Entity.Spawner.grade==2);
Send("bad");Check(v.ReadInt32(144)==-1);Send("wrench",6);Check(v.ReadInt32(144)==-1);
GameMain.Instance.Paused=true;Send("wrench");Check(v.ReadInt32(140)>0);v.Write(140,-1);Thread.Sleep(350);Check(v.ReadInt32(144)==-2);GameMain.Instance.Paused=false;Console.WriteLine("Depot tests PASS"); v.Write(184,0);Thread.Sleep(420);Check(v.ReadInt32(136)==0);
v.Write(140,-1);StartupHook.Step(v,true);Check(v.ReadInt32(140)==0);Thread.Sleep(500);
v.Write(192,1);Thread.Sleep(400);
GameMain.Instance.Paused=true;Send("wrench");Character.Controlled=new Character();Thread.Sleep(400);Check(v.ReadInt32(144)==-2&&v.ReadInt32(140)==0);
Character.Controlled=me;GameMain.Instance.Paused=false;Thread.Sleep(400);
Entity.Spawner.fail=true;Send("wrench");Check(v.ReadInt32(144)==-3);Entity.Spawner.fail=false;
Send("wrench");Check(v.ReadInt32(144)==2);Console.WriteLine("PASS hover cleared, cancel on exit, switch during pause, failed spawn and retry");Entity.Spawner.delay=true;Send("wrench");Check(Entity.Spawner.pending!=null);GameMain.Instance.Paused=true;Thread.Sleep(21200);GameMain.Instance.Paused=false;Thread.Sleep(450);Check(v.ReadInt32(140)>0);
Entity.Spawner.pending(Entity.Spawner.latest);Thread.Sleep(400);Check(v.ReadInt32(144)==2);
Send("wrench");var old=Entity.Spawner.pending;v.Write(140,-1);Thread.Sleep(400);old(Entity.Spawner.latest);Thread.Sleep(200);Check(v.ReadInt32(144)==-2);
Entity.Spawner.delay=false;me.throwPut=true;Send("wrench");Check(v.ReadInt32(144)==-3);me.throwPut=false;
me.full=true;Send("wrench");Check(v.ReadInt32(144)==2&&v.ReadInt32(168)==0);me.full=false;
Console.WriteLine("PASS 21s paused callback, late cancelled callback, inventory exception and full bag");var boat=Submarine.MainSub;
 var motor=new Item(){power=null,Condition=80,engine=new Items.Components.Engine()};Item.ItemList.Add(motor);
 boat.Velocity=new Speed{X=3,Y=1};boat.docked=true;Press(34);Check(boat.Velocity.X==3&&v.ReadInt32(108)==-1);
 boat.docked=false;Press(34);Check(boat.Velocity.X==5&&boat.Velocity.Y==1);
 Press(33);Check(boat.Velocity.X>5&&v.ReadInt32(100)==1);v.Write(5310048,4);Thread.Sleep(420);Check(boat.Velocity.X==4&&boat.Velocity.Y==1);v.Write(5310048,0);Console.WriteLine("PASS cruise speed cap and vertical preservation");
 Press(35);Check(boat.Velocity.X==0&&v.ReadInt32(100)==0);
 boat.Velocity=new Speed{X=-3,Y=1};Press(34);Check(boat.Velocity.X==-3&&v.ReadInt32(108)==-5);
 motor.engine.Force=-70;v.Write(216,20);Press(34);Check(boat.Velocity.X==-7);v.Write(216,10);boat.Velocity=new Speed{X=-3,Y=1};Press(34);Check(boat.Velocity.X==-5);Press(33);Press(16);Check(v.ReadInt32(100)==0);
 Press(36);Check(me.Info.xp==1000);me.Info.xp=0;
 for(int j=37;j<=40;j++){Press(j);Check(v.ReadInt32(108)==2);Press(j);Check(v.ReadInt32(108)==-4);}
 AchievementManager.CheatsEnabled=true;Thread.Sleep(400);Check(v.ReadInt32(104)==1);AchievementManager.CheatsEnabled=false;
 Thread.Sleep(350);Check(v.ReadInt32(104)==0);
 Console.WriteLine("PASS propulsion, reverse, docking, braking, level, upgrade queue + caps, achievement flag");

 var room=Hull.HullList[0];room.WaterVolume=26;me.Oxygen=19;Thread.Sleep(400);
 Check(v.ReadInt32(80)==1&&v.ReadInt32(84)==1&&v.ReadInt32(96)==19&&room.WaterVolume==26);
 room.IsWetRoom=true;Thread.Sleep(350);Check(v.ReadInt32(80)==0);
 room.IsWetRoom=false;room.WaterVolume=0;room.OxygenPercentage=20;Thread.Sleep(350);Check(v.ReadInt32(88)==1);
 room.OxygenPercentage=100;Console.WriteLine("PASS flood, wet room, fire, O2");
 var bag=new Item();me.Inventory.gear.Add(bag);
 var spare=new Item("oxygentank");var oxy=new Item("oxygentank");var fuel=new Item("weldingfueltank");var cell=new Item("batterycell");
 bag.children.AddRange(new[]{oxy,fuel,cell});Item.ItemList.Add(spare);
 var rod=new Item("fuelrod"){Container=new Item("reactor1")};Item.ItemList.Add(rod);
 var group=GameMain.GameSession.CrewManager;var mate=group.mate;
 const int b131=5373952;int seq131=0;
 void Grow(int op,int token,int slot,int val,int result,int delta=0){
  Check(v.ReadInt32(b131)==0);
  v.Write(b131+4,token);v.Write(b131+8,Environment.TickCount);v.Write(b131+12,slot);v.Write(b131+16,val);v.Write(b131+20,v.ReadInt32(b131+52)+delta);v.Write(b131+24,++seq131);Thread.MemoryBarrier();v.Write(b131,op);
  if(!SpinWait.SpinUntil(()=>v.ReadInt32(b131)==0,3000)||v.ReadInt32(b131+32)!=seq131||v.ReadInt32(b131+36)!=result)
    throw new Exception("growth op "+op+" expected "+result+" got "+v.ReadInt32(b131+36)+" failed "+v.ReadInt32(b131+56));
 }
 Check(v.ReadInt32(b131+44)==2);int bot=v.ReadInt32(b131+128);var h=new Identifier("helm");
 Grow(1,bot,0,91,1);Check(mate.Info.Job.GetSkillLevel(h)==91&&me.Info.Job.GetSkillLevel(h)==42.5f);
 Grow(1,bot,0,120,0);Grow(1,bot,0,11,-1,-1);Grow(1,999999,0,5,0);Check(mate.Info.Job.GetSkillLevel(h)==91);
 Console.WriteLine("PASS target lock, same names, invalid stats and stale roster");
 Grow(2,0,0,0,2);Check(me.Info.Job.s.Count==5&&mate.Info.Job.s.Count==5&&group.outsider.Info.Job.s.Count==0);
 Grow(3,0,0,500,2);Grow(5,0,0,3,2);Check(mate.Info.xp==500&&mate.Info.AdditionalTalentPoints==3);
 Grow(4,bot,0,0,1);Check(mate.Info.xp==1000);Grow(6,0,0,0,2);
 Check(me.Info.Job.GetSkillLevel(h)==42.5f&&mate.Info.Job.GetSkillLevel(h)==42.5f&&mate.Info.xp==0&&mate.Info.AdditionalTalentPoints==0);
 Console.WriteLine("PASS team skills XP talents level and exact restore");
 Grow(8,0,0,201,-1);Grow(8,0,0,25,1);mate.Info.xp=10;Thread.Sleep(550);Check(mate.Info.xp==25);Thread.Sleep(320);Check(mate.Info.xp==25);
 Grow(3,bot,0,5,1);Thread.Sleep(360);Check(mate.Info.xp==30);Press(31);Thread.Sleep(350);Check(me.Info.xp==500);me.Info.xp=0;
 Press(16);Check(v.ReadInt32(b131+40)==10);mate.Info.xp+=10;Thread.Sleep(350);Check(mate.Info.xp==40);Grow(6,0,0,0,1);Check(mate.Info.xp==20);mate.Info.xp=10;
 Console.WriteLine("PASS XP multiplier, no recursion, manual exclusion, stop");
 Grow(7,0,0,0,-1);Grow(7,bot,0,0,1);Grow(7,bot,0,0,1);Check(mate.Info.UnlockedTalents.Count==1&&me.Info.UnlockedTalents.Count==0);
 Console.WriteLine("PASS job talents limited to one target, no duplicates");
 Press(13);Thread.Sleep(360);Check(v.ReadInt32(b131+144)==1&&mate.GodMode&&me.GodMode);Press(16);Thread.Sleep(360);Check(!mate.GodMode&&!me.GodMode&&v.ReadInt32(b131+144)==0);
 Console.WriteLine("PASS real protection indicators");
 Grow(8,0,0,15,1);mate.Info.xp++;Thread.Sleep(370);mate.Info.xp++;Thread.Sleep(420);Check(mate.Info.xp==13);
 Grow(8,0,0,10,1);Grow(6,bot,0,0,1);mate.Info.xp=0;
 Console.WriteLine("PASS fractional carry on small XP gains and reset");
 Grow(5,bot,0,100,1);Grow(5,bot,0,1,0);Grow(6,bot,0,0,1);Check(mate.Info.AdditionalTalentPoints==0);
 Grow(3,bot,0,20000,0);Grow(3,bot,0,-5,0);
 Grow(2,0,0,0,2);Grow(6,bot,0,0,1);Check(me.Info.Job.GetSkillLevel(h)==100&&mate.Info.Job.GetSkillLevel(h)==42.5f);Grow(6,0,0,0,1);
 Console.WriteLine("PASS XP and point limits, mixed individual and group restore");
 mate.Info.Job.s["helm"]=114.5f;Grow(2,0,0,0,2);Check(mate.Info.Job.GetSkillLevel(h)==114.5f);
 mate.Info.Job.s["helm"]=117;Grow(6,0,0,0,2);Check(mate.Info.Job.GetSkillLevel(h)==117);mate.Info.Job.s["helm"]=42.5f;
 Grow(1,bot,0,0,1);Grow(1,bot,0,90,1);Grow(6,bot,0,0,1);Check(mate.Info.Job.GetSkillLevel(h)==42.5f);
 Console.WriteLine("PASS above-cap skills untouched and decimal skill baseline");
 Grow(1,bot,1,85,1);mate.Info.UnlockedTalents.Add(new Identifier("learned"));
 Grow(5,bot,0,3,1);Grow(3,bot,0,10,1);mate.Info.UnlockedTalents[1]=new Identifier("other");
 Grow(6,bot,0,0,0);Check(v.ReadInt32(b131+60)==1&&mate.Info.AdditionalTalentPoints==3&&mate.Info.xp==10);
 mate.Info.UnlockedTalents[1]=new Identifier("learned");Grow(6,bot,0,0,1);Check(mate.Info.xp==0&&mate.Info.AdditionalTalentPoints==0);mate.Info.UnlockedTalents.RemoveAt(1);
 Console.WriteLine("PASS exact talent snapshot, blocked point restore and retry");
 Grow(8,0,0,20,1);mate.Info.xp+=20;Thread.Sleep(450);mate.Info.xp+=30;Thread.Sleep(460);
 Check(mate.Info.xp==100);Grow(3,bot,0,40,1);Grow(6,bot,0,0,1);Check(mate.Info.xp==50);
 Grow(8,0,0,10,1);mate.Info.xp=0;Thread.Sleep(340);
 Grow(8,0,0,15,1);mate.Info.xp++;Thread.Sleep(340);Grow(8,0,0,15,1);mate.Info.xp++;Thread.Sleep(340);
 Check(mate.Info.xp==3);Grow(6,bot,0,0,1);Check(mate.Info.xp==2);Grow(8,0,0,10,1);mate.Info.xp=0;
 Console.WriteLine("PASS natural XP retained, repeated multiplier preserves fractions");
 var oldJob=mate.Info.Job;mate.Info.Job=new FakeJob();Thread.Sleep(450);Grow(1,bot,0,88,0);Check(mate.Info.Job.GetSkillLevel(h)==42.5f);mate.Info.Job=oldJob;Thread.Sleep(450);
 Console.WriteLine("PASS replaced job rejects stale target token");


void Dispatch12(int a,int delta=0){
 v.Write(5310076,v.ReadInt32(156)+delta);v.Write(5310080,Environment.TickCount);v.Write(5310072,a);
 for(int j=0;j<70&&v.ReadInt32(5310072)!=0;j++)Thread.Sleep(40);
 Check(v.ReadInt32(5310072)==0&&v.ReadInt32(5310084)>0);
}
mate.CurrentHull=Hull.HullList[0];var fire12=new FireSource();mate.CurrentHull.FireSources.Add(fire12);
v.Write(5310092,1);Dispatch12(7);Check(mate.CurrentOrders.Count==0);v.Write(5310092,0);GameMain.Instance.Paused=true;Dispatch12(7);Check(mate.CurrentOrders.Count==0);GameMain.Instance.Paused=false;Console.WriteLine("PASS cancelled and paused automatic orders");mate.Oxygen=12;Dispatch12(7);Check(mate.CurrentOrders.Count==0);mate.Oxygen=95;Dispatch12(7);Check(mate.CurrentOrders.Count==1);Dispatch12(3);Console.WriteLine("PASS auto skips low oxygen bot then reassigns after recovery");Dispatch12(1);Check(mate.CurrentOrders.Count==1&&mate.CurrentOrders[0].Identifier.Value=="extinguishfires");Check(group.outsider.CurrentOrders.Count==0&&Character.Controlled.CurrentOrders.Count==0);
Console.WriteLine("PASS NPC dispatch fire; controlled and other team excluded");
Dispatch12(2);Check(mate.CurrentOrders.Count==1&&mate.CurrentOrders[0].Identifier.Value=="wait");Dispatch12(3);Check(mate.CurrentOrders.Count==0);
Console.WriteLine("PASS NPC standby and scoped dismissal");
var human12=new Order(OrderPrefab.Prefabs[2],null,null,null);mate.CurrentOrders.Add(human12);Dispatch12(2);Dispatch12(3);Check(mate.CurrentOrders.Count==1&&mate.CurrentOrders[0]==human12);
mate.CurrentOrders.Clear();Dispatch12(1,1);Check(mate.CurrentOrders.Count==0);mate.CurrentHull.FireSources.Remove(fire12);foreach(var flames in Hull.HullList)flames.FireSources.Clear();foreach(var p in new[]{4,5,6}){Dispatch12(p);Check(mate.CurrentOrders.Count==1&&mate.CurrentOrders[0].Identifier.Value==new[]{"fightintruders","fixleaks","rescue"}[p-4]);Dispatch12(3);}Console.WriteLine("PASS three crew profiles and restore");mate.CurrentHull=null;
Console.WriteLine("PASS NPC preserved manual orders and rejected actor switch");
 for(int i=9;i<=14;i++)Press(i);
 Check(oxy.Condition==88&&fuel.Condition==88&&cell.Condition==88&&rod.Condition==88&&spare.Condition==0&&v.ReadInt32(32)==1&&v.ReadInt32(44)==1);
 Check(mate.GodMode&&me.GodMode&&!group.outsider.GodMode&&mate.CharacterHealth.healed&&!group.outsider.CharacterHealth.healed);
 Press(1);Press(13);Check(!mate.GodMode&&me.GodMode);Press(16);
 Check(v.ReadInt32(12)==0&&!me.GodMode);mate.GodMode=true;oxy.Condition=1;Thread.Sleep(300);Check(oxy.Condition==1);
 Press(15);Check(v.ReadInt32(12)==4403&&oxy.Condition==88&&v.ReadInt32(16)==10000);Press(16);Check(mate.GodMode&&!me.GodMode&&!Submarine.MainSub.GodMode);
 var cam=GameMain.GameScreen.Cam;var li=GameMain.LightManager;var sonar=Items.Components.Sonar.SonarList[0];
 var battery=new Item("battery"){power=new Items.Components.PowerContainer()};Item.ItemList.Add(battery);
 var portable=new Items.Components.Sonar();portable.Item.ParentInventory=new Inventory();Items.Components.Sonar.SonarList.Add(portable);for(int n=17;n<=32;n++)Press(n);Check(portable.Range==4000);
 Check(!li.LosEnabled&&!li.LightingEnabled&&Camera.DisableCameraShake&&cam.MinZoom==.2f&&cam.DefaultZoom==.55f&&cam.targetZoom==.55f&&cam.Zoom==.55f&&cam.MaxZoom==4);
 v.Write(5310052,250);v.Write(5310056,200);Thread.Sleep(500);Check(Math.Abs(cam.Zoom-.4f)<.01f&&sonar.Range==8000);v.Write(5310052,0);v.Write(5310056,0);Thread.Sleep(500);Console.WriteLine("PASS custom zoom and sonar reset");Check(sonar.Range==6000&&v.ReadInt32(68)==1&&v.ReadInt32(72)==1&&battery.power.Charge==80&&Hull.HullList[0].FireSources.Count==0&&Submarine.MainSub.ImmuneToBallastFlora);
 Check(me.Oxygen==100&&me.BlurStrength==0&&me.Stun==0&&me.Bloodloss==0&&me.DisableImpactDamageTimer>0&&me.Info.xp==500&&me.Info.AdditionalTalentPoints==1);
 Press(16);Check(li.LosEnabled&&li.LightingEnabled&&!Camera.DisableCameraShake&&cam.MinZoom==.4f&&cam.DefaultZoom==1&&cam.targetZoom==1&&cam.Zoom==1&&cam.MaxZoom==2&&sonar.Range==4000&&!Submarine.MainSub.ImmuneToBallastFlora);
 li.LightingEnabled=false;Press(18);Press(18);Check(!li.LightingEnabled);li.LightingEnabled=true;
 me.Info.AdditionalTalentPoints=100;Press(32);Check(v.ReadInt32(76)==-1&&me.Info.AdditionalTalentPoints==100);
 Console.WriteLine("PASS 16 extra features, zoom, LOS, sonar, battery and limits");
 Press(1);Press(2);
 Character.Controlled=null;Thread.Sleep(330);
 Check(v.ReadInt32(0)==5&&!me.GodMode&&!Submarine.MainSub.GodMode);
 Character.Controlled=me;Thread.Sleep(330);
 Check(v.ReadInt32(12)==3&&me.GodMode&&Submarine.MainSub.GodMode);
  Character.Controlled=null;Thread.Sleep(400);Check(v.ReadInt32(12)==3&&v.ReadInt32(0)==5);
 v.Write(52,1);Thread.Sleep(400);Check(v.ReadInt32(12)==0&&v.ReadInt32(52)==0);
 Character.Controlled=me;Thread.Sleep(400);Check(!me.GodMode&&!Submarine.MainSub.GodMode);
 Press(30);cam.Zoom=3.5f;Press(19);Press(30);Press(19);
 Check(cam.Zoom<=cam.MaxZoom&&cam.targetZoom<=cam.MaxZoom&&cam.DefaultZoom==1);
 cam.Zoom=1;cam.StopMovement();Console.WriteLine("PASS stop during switching + zoom limits");
 v.Write(52,1);Press(7);Check(v.ReadInt32(12)==0&&v.ReadInt32(52)==0&&v.ReadInt32(16)==10000);
 v.Write(60,unchecked(Environment.TickCount-4000));Press(7);Check(v.ReadInt32(16)==10000);
 v.Write(60,0);v.Write(56,1);Press(8);Check(v.ReadInt32(56)==0&&v.ReadInt32(20)==-8);Console.WriteLine("PASS rejected drain has negative acknowledgement");
 Press(1);Press(2);v.Write(64,1);Thread.Sleep(7600);
 Check(v.ReadInt32(0)==6&&!me.GodMode&&!Submarine.MainSub.GodMode);v.Write(64,0);Thread.Sleep(650);
 Check(v.ReadInt32(0)==3&&v.ReadInt32(12)==0);
 Console.WriteLine("PASS no target, restored character, stop priority, stale input, heartbeat loss and reconnect");
 Press(1);Press(17);Press(18);Press(19);Press(20);Press(21);GameMain.Client=new Networking.GameClient();Thread.Sleep(300);Press(7);Check(v.ReadInt32(0)==2&&!Character.Controlled.GodMode&&GameMain.GameSession.Campaign.Bank.Balance==10000);
 Check(li.LosEnabled&&li.LightingEnabled&&cam.Zoom==1&&!Camera.DisableCameraShake&&sonar.Range==4000);GameMain.Client=null;Thread.Sleep(350);Press(2);v.Write(4,-1);Thread.Sleep(350);Check(!Submarine.MainSub.GodMode);
 Console.WriteLine("PASS startup + 16 controls + gear filters + preset + crew isolation + restore + character switch + toggle off + multiplayer lock + shutdown");
 }}}
}

























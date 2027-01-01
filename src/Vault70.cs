using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Xml.Linq;
using System.Diagnostics;
using System.Text;
class VoyageVault {
 public readonly string source,storage;
 public class Copy {
  public string path,name,hash,kind;
  public DateTime time;
  public override string ToString(){return time.ToString("yyyy-MM-dd HH:mm:ss")+"     "+name+"     ·     "+kind;}
 }
 public VoyageVault(string dir,string root){source=Path.GetFullPath(dir);storage=Path.GetFullPath(root);}
 public static VoyageVault Default(){
  string d=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
  return new VoyageVault(Path.Combine(d,"Daedalic Entertainment GmbH","Barotrauma"),Path.Combine(Install.Data,"Backups"));
 }
 static string Digest(byte[] bytes){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-","");}
 static byte[] Read(string file){
  if((File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)throw new IOException("跳过链接文件");
  using(var s=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.Read)){
   if(s.Length>268435456)throw new IOException("存档超过 256 MB");
   using(var b=new MemoryStream()){s.CopyTo(b);return b.ToArray();}
  }
 }
 static void Verify(byte[] bytes){
  if(bytes.Length<32||bytes[0]!=31||bytes[1]!=139)throw new InvalidDataException("存档头不正确");
  bool session=false,sub=false;
  using(var z=new GZipStream(new MemoryStream(bytes),CompressionMode.Decompress))
  using(var b=new BinaryReader(z)){
   long total=0;
   for(int i=0;i<4096;i++){
    var head=b.ReadBytes(4);if(head.Length==0)break;if(head.Length!=4)throw new InvalidDataException();
    int n=BitConverter.ToInt32(head,0);if(n<1||n>2048)throw new InvalidDataException();
    string name=Encoding.Unicode.GetString(b.ReadBytes(2*n));int size=b.ReadInt32();
    if(size<0||size>134217728||(total+=8L+2*n+size)>536870912)throw new InvalidDataException();
    var data=b.ReadBytes(size);if(data.Length!=size)throw new InvalidDataException("存档不完整");
    if(name.EndsWith(".sub",StringComparison.OrdinalIgnoreCase)&&size>0)sub=true;
    if(name.Equals("gamesession.xml",StringComparison.OrdinalIgnoreCase)){
     using(var x=new MemoryStream(data)){var e=XElement.Load(x);session=e.Name.LocalName.Equals("gamesession",StringComparison.OrdinalIgnoreCase);}
    }
   }
   if(!session||!sub||BitConverter.ToUInt32(bytes,bytes.Length-4)!=total)throw new InvalidDataException("存档不完整或版本不匹配");
  }
 }
 public List<Copy> List(){
  var list=new List<Copy>();
  if(!Directory.Exists(storage))return list;
  foreach(var dir in Directory.GetDirectories(storage)){
   string name=Path.GetFileName(dir);
   if(!name.EndsWith(".save",StringComparison.OrdinalIgnoreCase)||(File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0)continue;
   foreach(var f in Directory.GetFiles(dir,"*.bak")){
    var tokens=Path.GetFileNameWithoutExtension(f).Split('_');
    if(tokens.Length!=3||tokens[2].Length!=64)continue;
    list.Add(new Copy{path=f,name=name,kind=tokens[1],time=File.GetLastWriteTime(f),hash=tokens[2]});
   }
  }
  return list.OrderByDescending(x=>x.time).ToList();
 }
 static void Store(string file,byte[] bytes){
  using(var o=new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.None)){o.Write(bytes,0,bytes.Length);o.Flush(true);}
  if(Digest(Read(file))!=Digest(bytes))throw new IOException("备份写入校验失败");
 }
 bool Save(string name,byte[] bytes,string kind){
  var group=Path.Combine(storage,name);Directory.CreateDirectory(group);
  if((File.GetAttributes(group)&FileAttributes.ReparsePoint)!=0)throw new IOException("备份路径不能为链接");
  var hash=Digest(bytes);
  if(kind=="自动"){
   var last=List().FirstOrDefault(x=>x.name==name);
   if(last!=null&&last.hash==hash&&Digest(Read(last.path))==hash)return false;
   if(Directory.GetFiles(group,"*.bak").Length>=200)throw new IOException("已达 200 份，请整理备份目录");
  }
  var file=Path.Combine(group,DateTime.UtcNow.ToString("yyyyMMddHHmmssfffffff")+"_"+kind+"_"+hash+".bak");
  var tmp=file+".tmp";
  try{Store(tmp,bytes);File.Move(tmp,file);}finally{if(File.Exists(tmp))File.Delete(tmp);}
  return true;
 }
 public string Capture(bool manual){
  if(!Directory.Exists(source))return "未找到本地单人存档目录";
  int count=0,ok=0;string error="";
  foreach(var f in Directory.GetFiles(source,"*.save",SearchOption.TopDirectoryOnly)){
   try{
    var bytes=Read(f);Verify(bytes);
    if(Save(Path.GetFileName(f),bytes,manual?"手动":"自动"))count++;ok++;
   }catch(Exception ex){error="    "+Path.GetFileName(f)+" 未备份  "+ex.Message;}
  }
  return DateTime.Now.ToString("HH:mm:ss")+"   检查通过 "+ok+" 个存档，新增 "+count+" 份"+error;
 }
 public static bool Running(){return Process.GetProcessesByName("Barotrauma").Length>0;}
 public void Restore(Copy entry){
  if(Running())throw new IOException("请完全退出游戏后再恢复。");
  var c=List().FirstOrDefault(x=>x.path==entry.path&&x.hash==entry.hash);
  if(c==null)throw new IOException("未找到该备份，请刷新列表。");
  var data=Read(c.path);
  if(Digest(data)!=c.hash)throw new InvalidDataException("备份校验失败，原档未改动。");
  Verify(data);
  if(!Directory.Exists(source))throw new IOException("存档目录不存在。");
  string dest=Path.Combine(source,c.name),temp=Path.Combine(source,".dive-"+Guid.NewGuid().ToString("N")+".tmp");
  var old=File.Exists(dest)?Read(dest):null;
  if(old!=null&&Digest(old)==c.hash)return;
  if(old!=null)Save(c.name,old,"恢复前");
  try{
   Store(temp,data);
   if(Running()||(old!=null&&Digest(Read(dest))!=Digest(old)))throw new IOException("游戏已启动或存档有变化，已停止恢复。");
   if(old==null)File.Move(temp,dest);else File.Replace(temp,dest,null);
   if(Digest(Read(dest))!=c.hash)throw new IOException("恢复后校验失败，请检查恢复前备份。");
  }finally{if(File.Exists(temp))File.Delete(temp);}
 }
}






using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Text.RegularExpressions;
using System.Reflection;
static class Install {
 internal static bool English {
  get {
   var folder=new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory).Name; if(File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"DiveBridge.dll"))&&(folder=="en"||folder=="zh"))return folder=="en"; var args=Environment.GetCommandLineArgs();
   return args.Contains("--en") || (!args.Contains("--zh") && System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName!="zh");
  }
 }
 internal static string Data {get{string path=AppDomain.CurrentDomain.GetData("EuropaMate.TestRoot") as string ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"EuropaMate-13.1");try{Directory.CreateDirectory(path);}catch(UnauthorizedAccessException){}catch(IOException){}return path;}}
 internal static string Library(string path){return Path.Combine(path,"steamapps","common","Barotrauma");}
 internal static string Find(){
  var env=Environment.GetEnvironmentVariable("BAROTRAUMA_DIR");
  if(!String.IsNullOrWhiteSpace(env))return env;
  string steam=null;try{steam=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath","") as string;}catch(System.Security.SecurityException){}catch(UnauthorizedAccessException){}
  if(String.IsNullOrEmpty(steam))steam=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam");
  var candidates=new System.Collections.Generic.List<string>{Library(steam)};
  try{
   foreach(string line in File.ReadLines(Path.Combine(steam,"steamapps","libraryfolders.vdf"))){
    var m=Regex.Match(line,"^\\s*\"path\"\\s*\"([^\"]+)\"",RegexOptions.IgnoreCase);
    if(m.Success)candidates.Add(Library(m.Groups[1].Value.Replace(@"\\",@"\")));
   }
  }catch(IOException){}catch(UnauthorizedAccessException){}
  foreach(var drive in DriveInfo.GetDrives())if(drive.DriveType==DriveType.Fixed)candidates.Add(Library(Path.Combine(drive.Name,"SteamLibrary")));return candidates.FirstOrDefault(x=>Problem(x)=="")??candidates.FirstOrDefault(x=>File.Exists(Path.Combine(x,"Barotrauma.exe")))??"";
 }
 internal static string Problem(string path){
  try{
   if(String.IsNullOrEmpty(path)||!Path.IsPathRooted(path)||!File.Exists(Path.Combine(path,"Barotrauma.exe")))return "Barotrauma not found / 未找到游戏";
   foreach(string file in new[]{"Barotrauma.dll","BarotraumaCore.dll","Content/ContentPackages/Vanilla.xml"})
    if(!File.Exists(Path.Combine(path,file)))return "Missing / 缺少 "+file;
   foreach(var rel in new[]{"Content/Items","Content/Texts/"+(English?"English":"SimplifiedChinese")})if(!Directory.Exists(Path.Combine(path,rel)))return "Missing content / 缺少资料 "+rel;string version=AssemblyName.GetAssemblyName(Path.Combine(path,"Barotrauma.dll")).Version.ToString();
   if(AssemblyName.GetAssemblyName(Path.Combine(path,"Barotrauma.dll")).Name!="Barotrauma" || version!="1.15.41.0")return "Expected / 需要 1.15.41.0    Found / 当前 "+version;
   if(AssemblyName.GetAssemblyName(Path.Combine(path,"BarotraumaCore.dll")).Name!="BarotraumaCore")return "Invalid core / 核心组件不匹配";
   if(new FileInfo(Path.Combine(path,"Barotrauma.exe")).Length==0 || new FileInfo(Path.Combine(path,"Content/ContentPackages/Vanilla.xml")).Length==0)return "Incomplete game files / 游戏文件不完整";
   string lang=Path.Combine(path,"Content","Texts",English?"English":"SimplifiedChinese");
   if(!Directory.EnumerateFiles(lang,"*Vanilla*.xml").Any())return "Missing vanilla text / 缺少原版语言资料";
   return "";
  }catch(Exception){return "Inaccessible or invalid game files / 无法读取有效的游戏文件";}
 }
 internal static bool Check(string path){
  string msg=Problem(path);if(msg=="")return true;
  MessageBox.Show(msg+"\r\nSet BAROTRAUMA_DIR to the game folder. See README.\r\n请设置 BAROTRAUMA_DIR 指向游戏目录。","EuropaMate");return false;
 }
}






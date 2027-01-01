using System;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;
class Router {
 [STAThread] static int Main(){
  string name=Path.GetFileName(Application.ExecutablePath);
  string root=Application.StartupPath;
  string lang=Install.English?"en":"zh";
  string file=Path.Combine(root,lang,name);
  try {
   if(!File.Exists(file))throw new IOException("Extract the entire archive. 请完整解压。");
   Process.Start(new ProcessStartInfo(file,"--"+lang){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(file)});
   return 0;
  }catch(Exception e){MessageBox.Show(e.Message,"EuropaMate");return 1;}
 }
}

using System.Windows.Forms;
[assembly:System.Reflection.AssemblyVersion("13.1.0.0")]class ReadOnlyGuide {
 [System.STAThread] static void Main(){
  Application.EnableVisualStyles();if(!Install.Check(Install.Find()))return;
  Application.Run(new Manual(Install.Find()));
 }
}












using System;
using System.Drawing;
using System.Windows.Forms;
static class WindowFit102{
 public static void FitPanel102(Form form){
  Size desired=form.ClientSize;
  form.Load+=delegate{FitArea102(form,desired,Screen.FromControl(form).WorkingArea);};
 }
 public static void FitArea102(Form form,Size desired,Rectangle area){
  if(area.Contains(form.Bounds))return;
  var frame=new Size(form.Width-form.ClientSize.Width,form.Height-form.ClientSize.Height);
  if(form.Width>area.Width||form.Height>area.Height){
   if(form.MinimumSize.Width>area.Width||form.MinimumSize.Height>area.Height){
    form.MinimumSize=Size.Empty;
    foreach(Control c in form.Controls)c.Anchor=AnchorStyles.Top|AnchorStyles.Left;
    form.MinimumSize=new Size(Math.Min(area.Width,desired.Width+frame.Width),Math.Min(area.Height,desired.Height+frame.Height));
   }
   form.AutoScroll=true;form.AutoScrollMinSize=desired;
   form.Size=new Size(Math.Min(desired.Width+frame.Width,area.Width),Math.Min(desired.Height+frame.Height,area.Height));
  }
  form.Location=new Point(Math.Max(area.Left,Math.Min(form.Left,area.Right-form.Width)),Math.Max(area.Top,Math.Min(form.Top,area.Bottom-form.Height)));
 }

}


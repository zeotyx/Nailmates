using System;using System.Reflection;using System.Drawing;using System.Windows.Forms;
class View{
 [STAThread]static void Main(string[] args){Application.EnableVisualStyles();
 var f=(Form)Assembly.LoadFrom(args.Length>0?args[0]:"build/Nailmates-Setup-0.24.1.exe").GetType("Setup").GetMethod("Window",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
 f.Show();Application.DoEvents();f.ClientSize=new Size(680,484);
 var sky=f.Controls[0];var tick=sky.GetType().GetField("tick");
 Action advance=()=>{System.Threading.Thread.Sleep(120);Application.DoEvents();};
 advance();if((float)tick.GetValue(sky)<=0)throw new Exception("Animation stopped");
 foreach(Control c in f.Controls)if(c.Text=="Motion")((CheckBox)c).Checked=false;
 var now=tick.GetValue(sky);advance();if(!now.Equals(tick.GetValue(sky)))throw new Exception("Motion toggle");
 foreach(Control c in f.Controls)if(c.Text=="Motion")((CheckBox)c).Checked=true;
 foreach(var n in new[]{"setup","version","czech"}){if(n=="version")foreach(Control c in f.Controls)if(c.Text=="Version guide")((Button)c).PerformClick();
 if(n=="czech"){
 foreach(Control c in f.Controls)if(c.Text=="English")((ComboBox)c).SelectedIndex=1;
 bool found=false;foreach(Control c in f.Controls)if(c.Text=="Spustit hru")found=true;
 if(!found)throw new Exception("Translation");}
 Application.DoEvents();using(var b=new Bitmap(680,484)){f.DrawToBitmap(b,new Rectangle(0,0,b.Width,b.Height));b.Save((args.Length>1?args[1]:"docs/images/")+n+".png",System.Drawing.Imaging.ImageFormat.Png);}}
 f.Close();}}

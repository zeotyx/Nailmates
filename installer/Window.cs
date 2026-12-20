using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Linq;

partial class Setup {
 class Sky:Panel {
  public float tick;
  public bool done;
  public Sky(){DoubleBuffered=true;}
  protected override void OnPaint(PaintEventArgs e){
   var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
   g.Clear(Color.FromArgb(22,42,63));
   for(int k=0;k<3;k++)using(var brush=new SolidBrush(Color.FromArgb(17-k*4,33-k*7,53-k*9))){
    for(int x=-50;x<Width;x+=24){
     int y=78+k*14+(int)(14*Math.Sin(x*.034+k)+10*Math.Cos(x*.019));
     g.FillEllipse(brush,x,y,78,115);
    }
    g.FillRectangle(brush,0,108+k*4,Width,40);
   }
   for(int i=0;i<36;i++){
    float x=(i*157)%690+5*(float)Math.Sin(i+tick);
    float y=(i*47+tick*6)%118;
    g.FillEllipse(i%3==0?Brushes.Silver:Brushes.SlateGray,x,y,2,2);
   }
   foreach(int sign in new[]{-1,1}){
    float x=504+sign*(done?7:35+5*(float)Math.Sin(tick));
    float y=57+sign*(done?0:8*(float)Math.Cos(tick));
    for(int r=24;r>3;r-=4)using(var b=new SolidBrush(Color.FromArgb(16,190,228,255)))g.FillEllipse(b,x-r,y-r,r*2,r*2);
    g.FillEllipse(Brushes.AliceBlue,x-4,y-4,8,8);
   }
   using(var font=new Font("Georgia",32))g.DrawString("Nailmates",font,Brushes.AliceBlue,28,21);
   using(var font=new Font("Segoe UI",11))g.DrawString("Hollow Knight   /   1.5.78.11833     •     Windows",font,Brushes.LightSteelBlue,34,78);
  }
 }
 static Form Window(){
  var bg=Color.FromArgb(9,19,35);var light=Color.FromArgb(192,225,244);
  var w=new Form{Text="Nailmates   /   "+Current,ClientSize=new Size(680,484),Font=new Font("Segoe UI",11),BackColor=bg,ForeColor=Color.AliceBlue,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,StartPosition=FormStartPosition.CenterScreen,AutoScaleMode=AutoScaleMode.None};
  w.MinimumSize=w.Size;
  Action<Control,int,int,int,int> add=(c,x,y,a,b)=>{c.SetBounds(x,y,a,b);w.Controls.Add(c);};
  var sky=new Sky();add(sky,0,0,680,119);
  var timer=new Timer{Interval=55};timer.Tick+=delegate{sky.tick+=.05f;sky.Invalidate();};timer.Start();
  Func<int,int,int,Button> button=(x,y,width)=>{
   var b=new Button{FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(20,37,56),UseVisualStyleBackColor=false};
   b.FlatAppearance.BorderColor=Color.FromArgb(75,101,123);add(b,x,y,width,42);return b;};
  var lang=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
  lang.Items.AddRange(new[]{"English","Čeština"});lang.SelectedIndex=0;add(lang,484,138,162,32);
  var versions=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
  versions.Items.AddRange(new[]{Current,"0.21.0"});versions.SelectedIndex=0;add(versions,139,138,115,32);
  var label=new Label();add(label,34,140,100,28);
  var motion=new CheckBox{Checked=true};add(motion,302,135,174,32);
  motion.CheckedChanged+=delegate{timer.Enabled=motion.Checked;};
  var auto=new CheckBox();add(auto,34,179,610,29);
  var info=new Label{UseMnemonic=false,ForeColor=light};add(info,34,220,612,78);
  var bar=new ProgressBar();add(bar,34,301,612,7);
  var diag=button(34,331,146);var relay=button(190,331,146);var guide=button(346,331,146);var remove=button(502,331,144);
  var launch=button(34,408,242);var install=button(290,408,356);
  install.BackColor=light;install.ForeColor=bg;
  bool busy=false,help=false;
  Func<string,string,string> t=(en,cs)=>lang.SelectedIndex==1?cs:en;
  Action draw=()=>{
   label.Text=t("Version","Verze");motion.Text=t("Motion","Animace");
   auto.Text=t("Automatically download the latest 0.21.x when installing","Při instalaci automaticky stáhnout nejnovější verzi 0.21.x");
   diag.Text=t("Check files","Kontrola");relay.Text=t("Test relay","Test spojení");guide.Text=help?t("Open Steam","Otevřít Steam"):t("Version guide","Změna verze");
   remove.Text=t("Uninstall","Odinstalovat");launch.Text=t("Launch game","Spustit hru");install.Text=t("Install Nailmates","Instalovat Nailmates");
   info.Text=help?t("Steam → Library → Hollow Knight → Properties → Game Versions & Betas.\nSelect 1.5.78.11833 (Previous version). Wait for the download, then retry installation.","Steam → Knihovna → Hollow Knight → Vlastnosti → Beta verze.\nVyberte 1.5.78.11833 a po dokončení stahování opakujte instalaci."):
    t("Close Hollow Knight before installing. Setup backs up local saves and checks Modding API 77, HKMP and HkmpPouch. Missing files download automatically.","Před instalací zavřete hru. Instalátor zálohuje uložené pozice a zkontroluje Modding API 77, HKMP a HkmpPouch. Chybějící soubory stáhne.");
  };
  draw();lang.SelectedIndexChanged+=delegate{draw();};
  auto.CheckedChanged+=delegate{versions.Enabled=!auto.Checked;};
  Action steam=()=>{try{Steam();}catch{MessageBox.Show(info.Text);}};
  guide.Click+=delegate{if(help)steam();else{help=true;draw();}};
  Report=(name,p)=>w.BeginInvoke((Action)delegate{info.Text=name+"   "+p+"%";bar.Value=p;});
  foreach(var control in new[]{install,diag,relay,remove,launch})control.Click+=async delegate(object sender,EventArgs args){
   if(busy)return;
   busy=true;sky.done=false;bar.Value=0;
   foreach(Control c in w.Controls)if(c is Button||c is ComboBox||c is CheckBox)c.Enabled=false;
   try{
    info.Text=t("Checking…","Kontrola…");
    if(sender==relay){info.Text=await Task.Run(()=>Relay())?t("Public relay responded.","Veřejný server odpověděl."):t("Unexpected response.","Neznámá odpověď.");return;}
    string root=Find();if(root==null){draw();return;}
    if(sender==launch){Launch(root);info.Text=t("Starting Hollow Knight…","Spouštím Hollow Knight…");return;}
    if(sender==remove){
     if(MessageBox.Show(t("Restore files from before setup? Saves will be kept.","Obnovit původní soubory? Pozice zůstanou uložené.")+"\n"+root,"Nailmates",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes){draw();return;}
     await Task.Run(()=>Uninstall(root));info.Text=t("Original files restored.","Původní soubory obnoveny.");return;
    }
    Selected=versions.Text;
    if(auto.Checked){
     Selected=await Task.Run(()=>Latest());
     if(!versions.Items.Contains(Selected))versions.Items.Add(Selected);
     versions.SelectedItem=Selected;
    }
    Inspect=sender==diag;
    string result;
    try{result=await Task.Run(()=>Install(root));}
    catch(Conflict e){
     if(MessageBox.Show(e.Message,"Nailmates",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes){draw();return;}
     result=await Task.Run(()=>Apply(root,true));
    }
    help=false;draw();info.Text=Inspect?result:t(result,"Nailmates "+Selected+" • Všech 12 souborů ověřeno.");
    if(Inspect&&result.Length>130)MessageBox.Show(result);
    sky.done=!Inspect;sky.Invalidate();bar.Value=100;
   }catch(WrongVersion){help=true;draw();steam();}
   catch(Exception ex){info.Text=t("Setup stopped. Check the details and retry.","Operace zastavena. Zkontrolujte podrobnosti.");MessageBox.Show(ex.Message,"Nailmates");}
   finally{Inspect=false;busy=false;foreach(Control c in w.Controls)c.Enabled=true;versions.Enabled=!auto.Checked;}
  };
  w.FormClosing+=delegate(object s,FormClosingEventArgs e){e.Cancel=busy;};
  w.FormClosed+=delegate{timer.Dispose();Report=delegate{};};
  w.ActiveControl=install;return w;
 }
 [STAThread] static void Main(){Application.EnableVisualStyles();Application.Run(Window());}
}

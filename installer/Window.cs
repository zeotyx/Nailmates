using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Linq;

partial class Setup {
 static readonly Image Vault=Image.FromStream(typeof(Setup).Assembly.GetManifestResourceStream("vault.png"));
 class Choice:Button{
  public bool primary;
  protected override void OnPaint(PaintEventArgs e){
   var g=e.Graphics;
   bool active=Enabled&&(Focused||ClientRectangle.Contains(PointToClient(Cursor.Position)));
   g.Clear(BackColor);
   g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
   using(var pen=new Pen(active||primary?Color.AliceBlue:Color.SlateGray,1)){
    foreach(int side in new[]{1,-1}){
     var state=g.Save();
     if(side==-1){g.TranslateTransform(Width,0);g.ScaleTransform(-1,1);}
     g.DrawBezier(pen,0,21,10,19,6,2,26,2);
     g.DrawBezier(pen,0,21,10,23,6,40,26,40);
     if(active||primary){
      g.DrawLine(pen,26,2,Width/2+1,2);g.DrawLine(pen,26,40,Width/2+1,40);
      g.FillPolygon(Brushes.AliceBlue,new[]{new Point(7,21),new Point(14,18),new Point(20,21),new Point(14,24)});
     }
     g.Restore(state);
    }
   }
   TextRenderer.DrawText(g,Text,Font,ClientRectangle,Enabled?ForeColor:Color.Gray,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding);
  }
  protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);Invalidate();}
  protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);Invalidate();}
 }
 class Sky:Panel {
  public float tick;
  public bool done;
  public Sky(){DoubleBuffered=true;}
  protected override void OnPaint(PaintEventArgs e){
   var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
   g.DrawImage(Vault,0,0,680,484);
   for(int i=0;i<36;i++){
    float x=(i*157)%690+5*(float)Math.Sin(i+tick);
    float y=(i*47+tick*6)%118;
    if(x>180&&x<500)continue;
    g.FillEllipse(i%3==0?Brushes.Silver:Brushes.SlateGray,x,y,2,2);
   }
   foreach(int sign in new[]{-1,1}){
    float x=340+sign*(done?151:200+5*(float)Math.Sin(tick));
    float y=57+sign*(done?0:8*(float)Math.Cos(tick));
    for(int r=24;r>3;r-=4)using(var b=new SolidBrush(Color.FromArgb(16,190,228,255)))g.FillEllipse(b,x-r,y-r,r*2,r*2);
    g.FillEllipse(Brushes.AliceBlue,x-4,y-4,8,8);
   }
   using(var format=new StringFormat{Alignment=StringAlignment.Center}){
    using(var font=new Font("Times New Roman",31))g.DrawString("Nailmates",font,Brushes.White,new PointF(340,27),format);
    using(var font=new Font("Georgia",10))g.DrawString("Hollow Knight   ·   1.5.78.11833   ·   Windows",font,Brushes.Lavender,new PointF(340,78),format);
   }
  }
 }
 static Cursor Pointer(string name,Cursor fallback){
  try{
   using(var stream=typeof(Setup).Assembly.GetManifestResourceStream(name))
    return new Cursor(stream);
  }catch(Exception){return fallback;}
 }
 static readonly Cursor Nail=Pointer("nail.cur",Cursors.Default);
 static readonly Cursor ActiveNail=Pointer("nail-active.cur",Cursors.Hand);
 static Form Window(){
  var bg=Color.FromArgb(6,8,17);var light=Color.FromArgb(215,224,242);
  var w=new Form{Text="Nailmates   /   "+Current,ClientSize=new Size(680,484),Font=new Font("Georgia",11),BackColor=bg,ForeColor=Color.AliceBlue,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,StartPosition=FormStartPosition.CenterScreen,AutoScaleMode=AutoScaleMode.None};
  w.BackgroundImage=new Bitmap(Vault,680,484);w.BackgroundImageLayout=ImageLayout.None;
  w.MinimumSize=w.Size;
  Action<Control,int,int,int,int> add=(c,x,y,a,b)=>{c.SetBounds(x,y,a,b);w.Controls.Add(c);};
  var sky=new Sky();add(sky,0,0,680,132);
  var timer=new Timer{Interval=55};timer.Tick+=delegate{sky.tick+=.05f;sky.Invalidate();};timer.Start();
  Func<int,int,int,Button> button=(x,y,width)=>{
   var b=new Choice{FlatStyle=FlatStyle.Flat,BackColor=bg,UseVisualStyleBackColor=false};
   b.FlatAppearance.BorderColor=Color.FromArgb(75,101,123);add(b,x,y,width,42);return b;};
  var lang=new ComboBox{FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(26,35,54),ForeColor=light,DropDownStyle=ComboBoxStyle.DropDownList};
  lang.Items.AddRange(new[]{"English","Čeština"});lang.SelectedIndex=0;add(lang,484,138,162,32);
  var versions=new ComboBox{FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(26,35,54),ForeColor=light,DropDownStyle=ComboBoxStyle.DropDownList};
  versions.Items.AddRange(new[]{Current,"0.21.0"});versions.SelectedIndex=0;add(versions,139,138,115,32);
  var label=new Label();add(label,34,140,100,28);
  var motion=new CheckBox{Checked=true};add(motion,302,135,174,32);
  motion.CheckedChanged+=delegate{timer.Enabled=motion.Checked;};
  var auto=new CheckBox();add(auto,34,179,610,29);
#if STORE
  var storeNotice=new Label();add(storeNotice,34,179,610,32);
#endif
  var info=new Label{Font=new Font("Segoe UI",11),UseMnemonic=false,ForeColor=light};add(info,34,220,612,78);
  var bar=new ProgressBar{Style=ProgressBarStyle.Continuous,BackColor=bg,ForeColor=light};add(bar,34,301,612,7);
  var diag=button(34,331,146);var relay=button(190,331,146);var guide=button(346,331,146);var remove=button(502,331,144);
  var launch=button(34,408,242);var install=button(290,408,356);
  ((Choice)install).primary=true;install.Font=new Font("Georgia",14);
  bool busy=false,help=false;
  Func<string,string,string> t=(en,cs)=>lang.SelectedIndex==1?cs:en;
  Action draw=()=>{
   label.Text=t("Version","Verze");motion.Text=t("Motion","Animace");
#if STORE
   versions.Visible=auto.Visible=false;
   label.Width=245;
   label.Text="Nailmates "+Current;
   storeNotice.Text=t("Remove the mod here before uninstalling this app from Windows.","Před odinstalováním aplikace odeberte mod zde.");
#else
   auto.Text=t("Automatically download the latest 0.24.x when installing","Při instalaci automaticky stáhnout nejnovější verzi 0.24.x");
#endif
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
#if STORE
    if(sender==install && MessageBox.Show(
      t("Install Nailmates and required mods in this game folder? Setup backs up saves, downloads missing dependencies from GitHub and changes game files.",
        "Nainstalovat Nailmates a potřebné mody do této složky? Instalátor zálohuje pozice, stáhne chybějící soubory z GitHubu a upraví soubory hry.")
      +"\n\n"+root,"Nailmates",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes){draw();return;}
#else
    Selected=versions.Text;
    if(auto.Checked){
     Selected=await Task.Run(()=>Latest());
     if(!versions.Items.Contains(Selected))versions.Items.Add(Selected);
     versions.SelectedItem=Selected;
    }
#endif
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
  w.Cursor=Nail;
  foreach(Control c in w.Controls)
   c.Cursor=c is Button||c is CheckBox||c is ComboBox?ActiveNail:Nail;
  w.ActiveControl=install;return w;
 }
 [STAThread] static void Main(){Application.EnableVisualStyles();Application.Run(Window());}
}

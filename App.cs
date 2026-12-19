using System;
using System.Linq;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
[assembly:AssemblyTitle("枝序思维导图")]
[assembly:AssemblyProduct("Zhixu MindMap")]
[assembly:AssemblyVersion("1.1.0.0")]
class App {
 static string home,bin;
 static bool test;
 [STAThread] static void Main(string[] args) {
  test=args.Length==1 && args[0]=="--self-test";
  try {
   home=Path.Combine(test?Environment.CurrentDirectory:Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),test?"ZhixuTest-"+Guid.NewGuid():"ZhixuMindMap");
   bin=Path.Combine(home,"1.1.0");
   Directory.CreateDirectory(bin);
   var asm=Assembly.GetExecutingAssembly();
   foreach(string name in asm.GetManifestResourceNames()){
    string path=Path.Combine(bin,name);
    using(var s=asm.GetManifestResourceStream(name)){
     if(File.Exists(path)&&File.ReadAllBytes(path).AsSpanEqual(s))continue;
     s.Position=0;
     using(var o=File.Create(path))s.CopyTo(o);
    }
   }
   AppDomain.CurrentDomain.AssemblyResolve+=(o,e)=>{
    string n=new AssemblyName(e.Name).Name;
    return n=="Microsoft.Web.WebView2.Core"||n=="Microsoft.Web.WebView2.WinForms"?Assembly.Load(File.ReadAllBytes(Path.Combine(bin,n+".dll"))):null;
   };
   Application.EnableVisualStyles();
   Application.SetCompatibleTextRenderingDefault(false);
   Run();
  }catch(Exception ex){Fail(ex);}
 }
 static void Fail(Exception e){
  Environment.ExitCode=1;
  if(test)File.WriteAllText("selftest.log",e.ToString());
  else MessageBox.Show("启动失败，请检查 Microsoft Edge WebView2 运行时和本地文件权限。\n"+e.Message,"枝序");
  Application.Exit();
 }
 static void Run(){
  CoreWebView2Environment.SetLoaderDllFolderPath(bin);
  float ratio;
  using(var graphics=Graphics.FromHwnd(IntPtr.Zero))ratio=graphics.DpiX/96f;
  var area=Screen.PrimaryScreen.WorkingArea;
  var f=new Form{Text="枝序 · 思维导图",Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath),StartPosition=FormStartPosition.CenterScreen,
    MinimumSize=new Size(Math.Min(area.Width,(int)(820*ratio)),Math.Min(area.Height,(int)(560*ratio))),
    Size=new Size(Math.Min(area.Width,(int)(1300*ratio)),Math.Min(area.Height,(int)(850*ratio)))};
  var view=new WebView2{Dock=DockStyle.Fill,AllowExternalDrop=true};
  f.Controls.Add(view);
  f.Shown+=async delegate {
   try {
    var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(home,"Profile"));
    await view.EnsureCoreWebView2Async(env);
    var web=view.CoreWebView2;
    var url=new Uri(Path.Combine(bin,"index.html")).AbsoluteUri;
    web.Settings.AreDefaultContextMenusEnabled=false;
    web.Settings.IsZoomControlEnabled=false;
    web.NavigationStarting+=(o,e)=>{if(e.Uri!=url)e.Cancel=true;};
    web.NewWindowRequested+=(o,e)=>e.Handled=true;
    web.WebMessageReceived+=(o,e)=>{
     try {
      if(e.Source!=url)return;
      var parts=e.TryGetWebMessageAsString().Split('|');
      if(parts.Length!=3||!new[]{"pdf","png","md","mm","json"}.Contains(parts[0]))return;
      var data=Convert.FromBase64String(parts[2]);
      if(test){
       File.WriteAllBytes("selftest.pdf",data);
       File.AppendAllText("selftest.log"," PDF OK");f.Close();return;
      }
      f.BeginInvoke(new Action(()=>{
       try{
        using(var dialog=new SaveFileDialog{FileName=Path.GetFileName(parts[1])+"."+parts[0],Filter=parts[0].ToUpper()+"|*."+parts[0],DefaultExt=parts[0],Title="保存导图",OverwritePrompt=true}){
         if(dialog.ShowDialog(f)==DialogResult.OK){
          File.WriteAllBytes(dialog.FileName,data);
          web.ExecuteScriptAsync("msg('已保存')");
         }
        }
       }catch(Exception ex){MessageBox.Show(ex.Message,"保存失败");}
      }));
     }catch(Exception ex){if(test)Fail(ex);else MessageBox.Show(ex.Message);}
    };
    if(test)web.NavigationCompleted+=async(o,e)=>{
     try{var result=await web.ExecuteScriptAsync("(async()=>{await window.readyMap;add(true);ed.value='Test';ed.onblur();let c=document.createElement('canvas');c.width=120;c.height=80;let g=c.getContext('2d');g.fillStyle='red';g.fillRect(0,0,120,80);await insertPhoto(new File([await new Promise(r=>c.toBlob(r))],'test.png',{type:'image/png'}));if(sel.photo)output('PDF');return [items.length,sel.t,!!window.jspdf,!!window.JSZip,devicePixelRatio,innerWidth,innerHeight,cv.width,cv.height]})()");
     File.WriteAllText("selftest.log",result);}catch(Exception err){Fail(err);}
    };
    web.Navigate(url);
   }catch(Exception e){Fail(e);}
  };
  Application.Run(f);
 }
}
static class Bytes {
 public static bool AsSpanEqual(this byte[] bytes,Stream s){
  if(bytes.Length!=s.Length)return false;
  using(var m=new MemoryStream()){s.CopyTo(m);return System.Linq.Enumerable.SequenceEqual(bytes,m.ToArray());}
 }
}





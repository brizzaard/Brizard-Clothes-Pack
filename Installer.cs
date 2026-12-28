using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Web.Script.Serialization;

class Installer {
    const string Name = "brizard-clothes-pack";
    static string vice, game, mods;
    static string Q(string s) { return "\"" + s.TrimEnd('\\') + "\""; }
    static string ReadPath(string label, string path) {
        Console.WriteLine(label + " [" + path + "]");
        string value = (Console.ReadLine() ?? "").Trim().Trim('"');
        return Path.GetFullPath(value == "" ? path : value);
    }
    static byte[] Resource(string name) {
        using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        using (var result = new MemoryStream()) {
            if (stream == null) throw new Exception("Missing embedded file: " + name);
            stream.CopyTo(result);
            return result.ToArray();
        }
    }
    static string Hash(byte[] bytes) {
        using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
    }
    static byte[] Run(string args, bool binary=false) {
        var settings = new ProcessStartInfo(vice,args) { UseShellExecute=false, RedirectStandardOutput=binary };
        using (var process = Process.Start(settings))
        using (var result = new MemoryStream()) {
            if (binary) process.StandardOutput.BaseStream.CopyTo(result);
            process.WaitForExit();
            if (process.ExitCode!=0) throw new Exception("ViceRPF failed: " + args);
            return result.ToArray();
        }
    }
    static string[] Lines() {
        return System.Text.Encoding.UTF8.GetString(Resource("index.txt")).Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries);
    }
    static void Build(string dir) {
        foreach (var line in Lines()) {
            var fields = line.Split(' ');
            string key = fields[0], dest = Path.Combine(dir,key);
            Directory.CreateDirectory(Path.GetDirectoryName(dest));
            byte[] data;
            if (fields.Length==2) data=Resource(Path.GetFileName(key));
            else {
                data=Run("--exe "+Q(Path.Combine(game,"game_scarlett_master.exe"))+" cat "+Q(Path.Combine(game,key)),true);
                if (Hash(data)!=fields[1]) throw new Exception("Game data differs from build 1.0.2.1: "+key);
                foreach(var edit in fields.Skip(3)) {
                    var pair=edit.Split(':');
                    data[int.Parse(pair[0])]=byte.Parse(pair[1]);
                }
            }
            if (Hash(data)!=fields[Math.Min(2,fields.Length-1)]) throw new Exception("Integrity check failed: "+key);
            File.WriteAllBytes(dest,data);
        }
        File.WriteAllBytes(Path.Combine(dir,"vicerpf-mod.json"),Resource("vicerpf-mod.json"));
    }
    public class Mod { public string name {get;set;} public string[] files {get;set;} }
    public class State { public Mod[] mods {get;set;} }
    static void CheckConflicts() {
        var db=Path.Combine(mods,"vicerpf","mods.json");
        if(!File.Exists(db)) return;
        var state=new JavaScriptSerializer().Deserialize<State>(File.ReadAllText(db));
        var keys=new HashSet<string>(Lines().Select(l=>Path.ChangeExtension(l.Split(' ')[0],null)),StringComparer.OrdinalIgnoreCase);
        var conflicts=state.mods.Where(m=>m.name!=Name && m.files.Any(f=>keys.Contains(Path.ChangeExtension(f.Replace('\\','/'),null)))).Select(m=>m.name).ToArray();
        if(conflicts.Length>0) throw new Exception("Shared files detected. No changes made. Conflicting mods: "+string.Join(", ",conflicts));
    }
    static void Execute(string mode) {
        if (!new[]{"install","check","uninstall"}.Contains(mode)) throw new Exception("Choose install, check or uninstall.");
        if(!File.Exists(vice)||!File.Exists(Path.Combine(game,"game_scarlett_master.exe"))) throw new Exception("Check the ViceRPF executable and game folder.");
        if(mode!="check" && Process.GetProcessesByName("vodka").Length!=0) throw new Exception("Close the game first.");
        string suffix=" --mods "+Q(mods)+" --layer vodka";
        if(mode=="uninstall") {
            Run("mod uninstall "+Q(game)+" "+Name+suffix);
            return;
        }
        if(mode=="install") {
            CheckConflicts();
            if(!File.Exists(Path.Combine(mods,"vicerpf_mods.dll"))) throw new Exception("Install the ViceRPF mod loader in your Vodka mods directory first.");
        }
        string dir=Path.Combine(Path.GetTempPath(),"Brizard-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try {
            Console.WriteLine("Building from local game files and verifying hashes...");
            Build(dir);
            Run("mod check "+Q(game)+" "+Q(dir));
            if(mode=="install") {
                CheckConflicts();
                Run("mod install "+Q(game)+" "+Q(dir)+suffix);
            }
        } finally { Directory.Delete(dir,true); }
    }
    static int Main(string[] args) {
        bool menu=args.Length==0;
        try {
            Console.WriteLine("BRIZARD CLOTHES PACK   /   1.4.0");
            Console.WriteLine("Jason / Men     Wade, Madrid, Wotherspoon, Raptors");
            Console.WriteLine("Lucia / Women   667 x Corteiz tracksuit, APESHIT jersey, Bulls jacket");
            string mode;
            if(menu) {
                Console.WriteLine("1  Install or update\n2  Check game files only\n3  Uninstall pack\nEnter  Exit");
                var choice=Console.ReadLine();
                if(choice!="1" && choice!="2" && choice!="3") return 0;
                mode=choice=="1"?"install":choice=="2"?"check":"uninstall";
                var home=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                vice=ReadPath("ViceRPF executable",Path.Combine(home,@"Downloads\vicerpf-v0.9.9-windows-x64\vicerpf-v0.9.9-windows-x64\vicerpf.exe"));
                game=ReadPath("Game folder",@"C:\Games\Grand Theft Auto VI\game");
                mods=ReadPath("Vodka mods folder",Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),@"VodkaLauncher\mods"));
            } else {
                if(args.Length!=4) throw new Exception("Usage: Brizard-Clothes-Pack.exe install|check|uninstall <vicerpf.exe> <game> <mods>");
                mode=args[0];vice=Path.GetFullPath(args[1]);game=Path.GetFullPath(args[2]);mods=Path.GetFullPath(args[3]);
            }
            Execute(mode);
            Console.WriteLine("Success: "+mode);
            return 0;
        } catch(Exception e) { Console.Error.WriteLine("Stopped. "+e.Message);return 1; }
        finally { if(menu){ Console.WriteLine("Press Enter to close."); Console.ReadLine(); } }
    }
}


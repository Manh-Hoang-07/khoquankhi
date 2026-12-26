using System;
using System.IO;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.Loader;

string dir = @"D:\BienBac\Sources\kho_qk\STMAnNinh\STM_AnNinh_Chay_KM_Avigilon\References\Release_X64";
string[] dlls = {
    "Advantech.Adam.dll", "Advantech.Common.dll", "Advantech.Protocol.dll",
    "AForge.Imaging.dll", "AForge.Video.DirectShowExX64.dll", "AForge.VideoExX64.dll", "AForge.Vision.dll",
    "SilverSea.AccessControlX64.dll", "SilverSea.IODeviceX64.dll", "SilverSea.RegistrationX64.dll",
    "SilverSea.SocketsX64.dll", "SilverSea.UntilitiesX64.dll", "SilverSea.Video.ToolsX64.dll",
    "SilverSea.VXVideoPlayer.dll", "SilverSea.FFmpegVideoPlayer.dll", "SilverSea.CameraSDK.dll"
};

// Custom loader context resolving dependencies from the same vendor folder
var ctx = new SimpleContext(dir);

foreach (var d in dlls)
{
    string path = Path.Combine(dir, d);
    Console.WriteLine($"=== {d} ===");
    try
    {
        var asm = ctx.LoadFromAssemblyPath(path);
        // Metadata only: enumerate types via PEReader (no JIT, no dependency resolution)
        using (var fs = File.OpenRead(path))
        using (var pe = new PEReader(fs))
        {
            var md = pe.GetMetadataReader();
            int typeCount = 0, methods = 0, pimethods = 0;
            foreach (var th in md.TypeDefinitions)
            {
                typeCount++;
                var td = md.GetTypeDefinition(th);
                foreach (var mh in td.GetMethods())
                {
                    methods++;
                    var mdef = md.GetMethodDefinition(mh);
                    if ((mdef.Attributes & System.Reflection.MethodAttributes.PinvokeImpl) != 0) pimethods++;
                }
            }
            Console.WriteLine($"  PEReader: types={typeCount} methods={methods} pInvoke={pimethods} (metadata only, no JIT)");
        }
        Console.WriteLine($"  assembly: {asm.FullName}  RT={asm.ImageRuntimeVersion}");
        // Assembly.LoadFile (default context) resolves mscorlib -> System.Private.CoreLib correctly.
        // Enumerate types without touching their base types (no JIT of vendor code).
        try
        {
            var asm2 = Assembly.LoadFile(path);
            int t = 0; int fail = 0;
            foreach (var th in asm2.ManifestModule.GetTypes())
            {
                t++;
                try { _ = th.FullName; } catch { fail++; }
            }
            Console.WriteLine($"  LoadFile: {t} types enumerated, {fail} FullName failures (no JIT/execution)");
        }
        catch (Exception ex) { Console.WriteLine($"  LoadFile failed: {ex.GetType().Name}: {ex.Message}"); }
    }
    catch (BadImageFormatException ex) { Console.WriteLine($"  BADIMAGE: {ex.Message}"); }
    catch (Exception ex) { Console.WriteLine($"  {ex.GetType().FullName}: {ex.Message}"); }
}

sealed class SimpleContext : AssemblyLoadContext
{
    private readonly string _dir;
    public SimpleContext(string dir) : base("VendorCheck", isCollectible: false) { _dir = dir; }
    protected override Assembly Load(AssemblyName name)
    {
        string p = Path.Combine(_dir, name.Name + ".dll");
        if (File.Exists(p)) return LoadFromAssemblyPath(p);
        return null;
    }
    protected override IntPtr LoadUnmanagedDll(string name)
    {
        string p = Path.Combine(_dir, name);
        if (!p.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) p += ".dll";
        return File.Exists(p) ? LoadUnmanagedDllFromPath(p) : IntPtr.Zero;
    }
}

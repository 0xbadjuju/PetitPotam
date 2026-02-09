// One-time tool: run after building PetitPotam.EfsStub.dll (Win32).
// Loads the DLL, calls EfsStub_GetFormatStrings, writes EfsTypeFormat.bin and EfsProcFormat.bin
// to the output directory. Copy these into PetitPotam.CSharp and add as EmbeddedResource.

using System;
using System.IO;
using System.Runtime.InteropServices;

namespace ExtractEfsFormatStrings
{
    static class Program
    {
        static int Main(string[] args)
        {
            string outDir = args.Length > 0 ? args[0] : AppDomain.CurrentDomain.BaseDirectory;
            string dllDir = args.Length > 1 ? args[1] : AppDomain.CurrentDomain.BaseDirectory;

            string path = Path.Combine(dllDir, "PetitPotam.EfsStub.dll");
            if (!File.Exists(path))
            {
                Console.Error.WriteLine("PetitPotam.EfsStub.dll not found at: " + path);
                return 1;
            }

            IntPtr h = LoadLibrary(path);
            if (h == IntPtr.Zero)
            {
                Console.Error.WriteLine("LoadLibrary failed: " + Marshal.GetLastWin32Error());
                return 1;
            }

            IntPtr getFormat = GetProcAddress(h, "EfsStub_GetFormatStrings");
            if (getFormat == IntPtr.Zero)
            {
                Console.Error.WriteLine("GetProcAddress EfsStub_GetFormatStrings failed");
                FreeLibrary(h);
                return 1;
            }

            var deleg = (GetFormatStringsDelegate)Marshal.GetDelegateForFunctionPointer(getFormat, typeof(GetFormatStringsDelegate));
            IntPtr pType, pProc;
            uint typeLen, procLen;
            deleg(out pType, out typeLen, out pProc, out procLen);

            byte[] typeBuf = new byte[typeLen];
            Marshal.Copy(pType, typeBuf, 0, (int)typeLen);
            byte[] procBuf = new byte[procLen];
            Marshal.Copy(pProc, procBuf, 0, (int)procLen);

            FreeLibrary(h);

            string typePath = Path.Combine(outDir, "EfsTypeFormat.bin");
            string procPath = Path.Combine(outDir, "EfsProcFormat.bin");
            File.WriteAllBytes(typePath, typeBuf);
            File.WriteAllBytes(procPath, procBuf);
            Console.WriteLine("Wrote " + typePath + " (" + typeLen + " bytes) and " + procPath + " (" + procLen + " bytes).");
            return 0;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        delegate void GetFormatStringsDelegate(out IntPtr pType, out uint typeLen, out IntPtr pProc, out uint procLen);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern IntPtr LoadLibrary(string lpFileName);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool FreeLibrary(IntPtr hModule);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);
    }
}

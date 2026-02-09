namespace PetitPotam.CSharp
{
    /// <summary>
    /// EFS RPC API to use for the coercion call.
    /// </summary>
    public enum EfsApi
    {
        /// <summary>EfsRpcOpenFileRaw (fixed with CVE-2021-36942)</summary>
        EfsRpcOpenFileRaw = 1,
        /// <summary>EfsRpcEncryptFileSrv</summary>
        EfsRpcEncryptFileSrv = 2,
        /// <summary>EfsRpcDecryptFileSrv</summary>
        EfsRpcDecryptFileSrv = 3,
        /// <summary>EfsRpcQueryUsersOnFile</summary>
        EfsRpcQueryUsersOnFile = 4,
        /// <summary>EfsRpcQueryRecoveryAgents</summary>
        EfsRpcQueryRecoveryAgents = 5,
        /// <summary>EfsRpcRemoveUsersFromFile</summary>
        EfsRpcRemoveUsersFromFile = 6,
        /// <summary>EfsRpcAddUsersToFile</summary>
        EfsRpcAddUsersToFile = 7,
    }
}

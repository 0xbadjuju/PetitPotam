# Plan amendment: API number as enum

**Update to the "Convert PetitPotam.CSharp to a NuGet package" plan:**

- The public API must use an **enum for the EFS API** instead of an `int`.
- Define an enum (e.g. `EfsApi`) with one value per EFS RPC, e.g.:
  - `EfsRpcOpenFileRaw` = 1
  - `EfsRpcEncryptFileSrv` = 2
  - `EfsRpcDecryptFileSrv` = 3
  - `EfsRpcQueryUsersOnFile` = 4
  - `EfsRpcQueryRecoveryAgents` = 5
  - `EfsRpcRemoveUsersFromFile` = 6
  - `EfsRpcAddUsersToFile` = 7
- The public method signature should be:
  - `Run(string captureServerIp, string targetServerIp, EfsApi api)` (or similar)
- Internally map the enum to the 1–7 value when calling existing logic (e.g. cast to int or use a small helper). No need to change `EfsRpcClient.Invoke(IntPtr, string, int)` internally.

/* Provides MIDL_user_allocate and MIDL_user_free for the EFS RPC stub.
   No RPC headers - avoid pulling in rpcndr.h which requires Windows C++ context. */
#include <stdlib.h>

#ifndef __RPC_FAR
#define __RPC_FAR
#endif
#ifndef __RPC_USER
#define __RPC_USER
#endif

void __RPC_FAR* __RPC_USER __stdcall MIDL_user_allocate(size_t cBytes)
{
    return (void __RPC_FAR*)malloc(cBytes);
}

void __RPC_USER __stdcall MIDL_user_free(void __RPC_FAR* p)
{
    free(p);
}

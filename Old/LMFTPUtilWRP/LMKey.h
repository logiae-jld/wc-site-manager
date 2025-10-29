// LMKey.h : Declaration of the CLMKey

#pragma once
#include "resource.h"       // main symbols


// ILMKey
[
	object,
	uuid("B26F6934-B575-42BF-ADFA-6E482B7B6727"),
	dual,	helpstring("ILMKey Interface"),
	pointer_default(unique)
]
__interface ILMKey : IDispatch
{
	[id(1), helpstring("method ValidateKey")] HRESULT ValidateKey([in] BSTR skey, [out,retval] LONG * retcode);
	[id(2), helpstring("method ValidateSerialAndAKey")] HRESULT ValidateSerialAndAKey([in] BSTR sserial, [in] BSTR sakey, [out,retval] LONG * retcode);
	[id(3), helpstring("method ValidateKeyMinMax")] HRESULT ValidateKeyMinMax([in] BSTR sKey, [in] LONG batchmin, [in] LONG batchmax, [out,retval] LONG * retcode);
};



// CLMKey

[
	coclass,
	threading("apartment"),
	vi_progid("LMFTPUtilWRP.LMKey"),
	progid("LMFTPUtilWRP.LMKey.1"),
	version(1.0),
	uuid("0072993C-6C16-4F4C-8C9C-A38A38287B0B"),
	helpstring("LMKey Class")
]
class ATL_NO_VTABLE CLMKey : 
	public IDispatchImpl<ILMKey> 
{
public:
	CLMKey()
	{
	}


	DECLARE_PROTECT_FINAL_CONSTRUCT()

	HRESULT FinalConstruct()
	{
		return S_OK;
	}
	
	void FinalRelease() 
	{
	}

public:
	STDMETHOD(ValidateKey)(BSTR skey, LONG * retcode);
	STDMETHOD(ValidateSerialAndAKey)(BSTR sserial, BSTR sakey, LONG * retcode);
	STDMETHOD(ValidateKeyMinMax)(BSTR sKey, LONG batchmin, LONG batchmax, LONG * retcode);
};


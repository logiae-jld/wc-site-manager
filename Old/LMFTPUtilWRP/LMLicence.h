// LMLicence.h : Declaration of the CLMLicence

#pragma once
#include "resource.h"       // main symbols
#include "licence.hpp"
#include "activation.h"


// ILMLicence
[
	object,
	uuid("2C095039-FF21-4b51-88B1-0B5C68A2FE25"),
	dual,	helpstring("ILMLicence Interface"),
	pointer_default(unique)
]
__interface ILMLicence : IDispatch
{
	[id(1), helpstring("method Dispose")] HRESULT Dispose();
	[id(3), helpstring("method GetLicenceeName")] HRESULT GetLicenceeName([out,retval] BSTR *retval);
	[id(4), helpstring("method GetLicenceeCompany")] HRESULT GetLicenceeCompany([out,retval] BSTR *retval);
	[id(5), helpstring("method GetSerialNumber")] HRESULT GetSerialNumber([out,retval] BSTR *retval);
	[id(6),helpstring("method GetDaysLeft")] HRESULT GetDaysLeft([out,retval] LONG *retval);
	[id(7),helpstring("method GetCode")] HRESULT GetCode([out,retval] BSTR *retval);
	[id(8),helpstring("method SetCode")] HRESULT SetCode([in] BSTR sig, [out, retval] LONG *retval);
	[id(9),helpstring("method IsValid")] HRESULT IsValid([in] LONG allowReset, [out,retval] BOOL *retval);
	[id(10),helpstring("method GetBatchMin")] HRESULT GetBatchMin([out,retval] LONG *retval);
	[id(11),helpstring("method GetBatchMax")] HRESULT GetBatchMax([out,retval] LONG *retval);
	[id(12),helpstring("method GetBatchNumber")] HRESULT GetBatchNumber([out,retval] LONG *retval);
	[id(13),helpstring("method SaveLastID")] HRESULT SaveLastID();
	[id(14), helpstring("method SetActivationData")] HRESULT SetActivationData([in] BSTR exepath, [in] BSTR appname, [in] BSTR guid); 
};



// CLMLicence

[
	coclass,
	threading("apartment"),
	vi_progid("LMFTPUtilWRP.LMLicence"),
	progid("LMFTPUtilWRP.LMLicence.1"),
	version(1.0),
	uuid("D6E64C13-CFB0-4ffd-9303-0501C6C5946E"),
	helpstring("LMLicence Class")
]
class ATL_NO_VTABLE CLMLicence : 
	//public ILMLicence
	public IDispatchImpl<ILMLicence>
{
public:
	CLMLicence()
	{
		pActivation= NULL;
		//pActivation= new ACTIVATION(_T("WC5INIT.LOG"));
		//pActivation= new ACTIVATION(NULL);
	}
	
	~CLMLicence() 
	{
		Dispose();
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
	ACTIVATION *pActivation;

	STDMETHOD(Dispose)();
	STDMETHOD(GetLicenceeName)(BSTR *retval);
	STDMETHOD(GetLicenceeCompany)(BSTR *retval);
	STDMETHOD(GetSerialNumber)(BSTR *retval);
	STDMETHOD(GetDaysLeft)(LONG *retval);
	STDMETHOD(GetCode)(BSTR *retval);
	STDMETHOD(SetCode)(BSTR sig, LONG *retval);
	STDMETHOD(IsValid)(LONG allowReset, BOOL *retval);
	STDMETHOD(GetBatchMin)(LONG *retval);
	STDMETHOD(GetBatchMax)(LONG *retval);
	STDMETHOD(GetBatchNumber)(LONG *retval);
	STDMETHOD(SaveLastID)();
	STDMETHOD(SetActivationData)(BSTR exepath, BSTR appname, BSTR guid); 
};


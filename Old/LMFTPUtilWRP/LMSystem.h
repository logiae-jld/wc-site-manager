// LMSystem.h : Declaration of the CLMSystem

#pragma once
#include "resource.h"       // main symbols


// ILMSystem
[
	object,
	uuid("F30B823A-6751-4a29-94B2-48997DCFD4B2"),
	dual,	helpstring("ILMSystem Interface"),
	pointer_default(unique)
]
__interface ILMSystem : IDispatch
{
	[id(1), helpstring("method Browse")] HRESULT Browse([in] VARIANT *VarHWND, [out] BSTR *bstrPath);
	[id(2), helpstring("method GetIconFromFilename")] HRESULT (GetIconFromFilename)([in] BSTR bstrFilename, [in] BOOL large,[out] LONG *phBitmap,[out] BSTR *bstrDisplayName);
	[id(3), helpstring("method GetIconFromCLSID")] HRESULT (GetIconFromCLSID)([in] LONG clsid,[in] BOOL large,[out] LONG *phBitmap,[out] BSTR *bstrDisplayName);
	[id(4), helpstring("method DeleteBitmap")] HRESULT (DeleteBitmap)([in] LONG phBitmap);
	[id(5), helpstring("method GetIconFromName")] HRESULT (GetIconFromName)([in] BSTR bstrName, [in] BOOL large,[out] LONG *phBitmap);
	[id(6), helpstring("method ShellExecute")] HRESULT (ShellExecute)([in] BSTR bstrVerb, [in] BSTR bstrFilename, [out, retval] LONG *lRet);
	[id(7), helpstring("method GetDisplayNameFromFilename")] HRESULT (GetDisplayNameFromFilename)([in] BSTR bstrFilename, [out] BSTR *bstrDisplayName);	
	[id(8), helpstring("method WinHelp")] HRESULT (WinHelp)([in] VARIANT *VarHWND, [in] BSTR HelpFilename, [in] LONG topic);	
	[id(9), helpstring("method LnkResolve")] HRESULT (LnkResolve)([in] VARIANT *VarHWND, [in] BSTR bstrFilename, [out] BSTR *bstrPathOut);	
};


// CLMSystem

[
	coclass,
	threading("apartment"),
	vi_progid("LMFTPUtilWRP.LMSystem"),
	progid("LMFTPUtilWRP.LMSystem.1"),
	version(1.0),
	uuid("06FE8DE7-2E16-4ba6-B4D3-DF2233850DC8"),
	helpstring("LMSystem Class")
]
class ATL_NO_VTABLE CLMSystem : 
	public IDispatchImpl<ILMSystem> 

{
public:
	CLMSystem()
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

	STDMETHOD(Browse)(VARIANT *VarHWND,BSTR *bstrPath);
	STDMETHOD(GetIconFromFilename)(BSTR bstrFilename, BOOL large, LONG *phBitmap, BSTR *bstrDisplayName);
	STDMETHOD(GetIconFromCLSID)(LONG clsid, BOOL large, LONG *phBitmap, BSTR *bstrDisplayName);
	STDMETHOD(DeleteBitmap)(LONG phBitmap);
	STDMETHOD(GetIconFromName)(BSTR bstrName,BOOL large,LONG *phBitmap); 
	STDMETHOD(ShellExecute)(BSTR bstrVerb,BSTR bstrFilename,LONG *lRet);
	STDMETHOD(GetDisplayNameFromFilename)(BSTR bstrFilename, BSTR *bstrDisplayName);
	STDMETHOD(WinHelp)(VARIANT *VarHWND, BSTR HelpFilename, LONG topic);	
	STDMETHOD(WinHelpClose)(VARIANT *VarHWND, BSTR HelpFilename);
	STDMETHOD(LnkResolve)(VARIANT *VarHWND, BSTR bstrFilename, BSTR *bstrPathOut);
};


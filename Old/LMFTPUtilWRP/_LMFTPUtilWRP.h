

/* this ALWAYS GENERATED file contains the definitions for the interfaces */


 /* File created by MIDL compiler version 8.01.0628 */
/* at Tue Jan 19 03:14:07 2038
 */
/* Compiler settings for _LMFTPUtilWRP.idl:
    Oicf, W1, Zp8, env=Win32 (32b run), target_arch=X86 8.01.0628 
    protocol : dce , ms_ext, c_ext, robust
    error checks: allocation ref bounds_check enum stub_data 
    VC __declspec() decoration level: 
         __declspec(uuid()), __declspec(selectany), __declspec(novtable)
         DECLSPEC_UUID(), MIDL_INTERFACE()
*/
/* @@MIDL_FILE_HEADING(  ) */



/* verify that the <rpcndr.h> version is high enough to compile this file*/
#ifndef __REQUIRED_RPCNDR_H_VERSION__
#define __REQUIRED_RPCNDR_H_VERSION__ 500
#endif

#include "rpc.h"
#include "rpcndr.h"

#ifndef __RPCNDR_H_VERSION__
#error this stub requires an updated version of <rpcndr.h>
#endif /* __RPCNDR_H_VERSION__ */

#ifndef COM_NO_WINDOWS_H
#include "windows.h"
#include "ole2.h"
#endif /*COM_NO_WINDOWS_H*/

#ifndef ___LMFTPUtilWRP_h__
#define ___LMFTPUtilWRP_h__

#if defined(_MSC_VER) && (_MSC_VER >= 1020)
#pragma once
#endif

#ifndef DECLSPEC_XFGVIRT
#if defined(_CONTROL_FLOW_GUARD_XFG)
#define DECLSPEC_XFGVIRT(base, func) __declspec(xfg_virtual(base, func))
#else
#define DECLSPEC_XFGVIRT(base, func)
#endif
#endif

/* Forward Declarations */ 

#ifndef __ILMSystem_FWD_DEFINED__
#define __ILMSystem_FWD_DEFINED__
typedef interface ILMSystem ILMSystem;

#endif 	/* __ILMSystem_FWD_DEFINED__ */


#ifndef __CLMSystem_FWD_DEFINED__
#define __CLMSystem_FWD_DEFINED__

#ifdef __cplusplus
typedef class CLMSystem CLMSystem;
#else
typedef struct CLMSystem CLMSystem;
#endif /* __cplusplus */

#endif 	/* __CLMSystem_FWD_DEFINED__ */


/* header files for imported files */
#include "prsht.h"
#include "MsHTML.h"
#include "MsHtmHst.h"
#include "ExDisp.h"
#include "ObjSafe.h"
#include "shobjidl.h"
#include "shldisp.h"

#ifdef __cplusplus
extern "C"{
#endif 


#ifndef __ILMSystem_INTERFACE_DEFINED__
#define __ILMSystem_INTERFACE_DEFINED__

/* interface ILMSystem */
/* [unique][helpstring][dual][uuid][object] */ 


EXTERN_C const IID IID_ILMSystem;

#if defined(__cplusplus) && !defined(CINTERFACE)
    
    MIDL_INTERFACE("F30B823A-6751-4a29-94B2-48997DCFD4B2")
    ILMSystem : public IDispatch
    {
    public:
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE Browse( 
            /* [in] */ VARIANT *VarHWND,
            /* [out] */ BSTR *bstrPath) = 0;
        
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE GetIconFromFilename( 
            /* [in] */ BSTR bstrFilename,
            /* [in] */ BOOL large,
            /* [out] */ LONG *phBitmap,
            /* [out] */ BSTR *bstrDisplayName) = 0;
        
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE GetIconFromCLSID( 
            /* [in] */ LONG clsid,
            /* [in] */ BOOL large,
            /* [out] */ LONG *phBitmap,
            /* [out] */ BSTR *bstrDisplayName) = 0;
        
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE DeleteBitmap( 
            /* [in] */ LONG phBitmap) = 0;
        
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE GetIconFromName( 
            /* [in] */ BSTR bstrName,
            /* [in] */ BOOL large,
            /* [out] */ LONG *phBitmap) = 0;
        
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE ShellExecuteA( 
            /* [in] */ BSTR bstrVerb,
            /* [in] */ BSTR bstrFilename,
            /* [retval][out] */ LONG *lRet) = 0;
        
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE GetDisplayNameFromFilename( 
            /* [in] */ BSTR bstrFilename,
            /* [out] */ BSTR *bstrDisplayName) = 0;
        
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE WinHelpA( 
            /* [in] */ VARIANT *VarHWND,
            /* [in] */ BSTR HelpFilename,
            /* [in] */ LONG topic) = 0;
        
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE LnkResolve( 
            /* [in] */ VARIANT *VarHWND,
            /* [in] */ BSTR bstrFilename,
            /* [out] */ BSTR *bstrPathOut) = 0;
        
    };
    
    
#else 	/* C style interface */

    typedef struct ILMSystemVtbl
    {
        BEGIN_INTERFACE
        
        DECLSPEC_XFGVIRT(IUnknown, QueryInterface)
        HRESULT ( STDMETHODCALLTYPE *QueryInterface )( 
            ILMSystem * This,
            /* [in] */ REFIID riid,
            /* [annotation][iid_is][out] */ 
            _COM_Outptr_  void **ppvObject);
        
        DECLSPEC_XFGVIRT(IUnknown, AddRef)
        ULONG ( STDMETHODCALLTYPE *AddRef )( 
            ILMSystem * This);
        
        DECLSPEC_XFGVIRT(IUnknown, Release)
        ULONG ( STDMETHODCALLTYPE *Release )( 
            ILMSystem * This);
        
        DECLSPEC_XFGVIRT(IDispatch, GetTypeInfoCount)
        HRESULT ( STDMETHODCALLTYPE *GetTypeInfoCount )( 
            ILMSystem * This,
            /* [out] */ UINT *pctinfo);
        
        DECLSPEC_XFGVIRT(IDispatch, GetTypeInfo)
        HRESULT ( STDMETHODCALLTYPE *GetTypeInfo )( 
            ILMSystem * This,
            /* [in] */ UINT iTInfo,
            /* [in] */ LCID lcid,
            /* [out] */ ITypeInfo **ppTInfo);
        
        DECLSPEC_XFGVIRT(IDispatch, GetIDsOfNames)
        HRESULT ( STDMETHODCALLTYPE *GetIDsOfNames )( 
            ILMSystem * This,
            /* [in] */ REFIID riid,
            /* [size_is][in] */ LPOLESTR *rgszNames,
            /* [range][in] */ UINT cNames,
            /* [in] */ LCID lcid,
            /* [size_is][out] */ DISPID *rgDispId);
        
        DECLSPEC_XFGVIRT(IDispatch, Invoke)
        /* [local] */ HRESULT ( STDMETHODCALLTYPE *Invoke )( 
            ILMSystem * This,
            /* [annotation][in] */ 
            _In_  DISPID dispIdMember,
            /* [annotation][in] */ 
            _In_  REFIID riid,
            /* [annotation][in] */ 
            _In_  LCID lcid,
            /* [annotation][in] */ 
            _In_  WORD wFlags,
            /* [annotation][out][in] */ 
            _In_  DISPPARAMS *pDispParams,
            /* [annotation][out] */ 
            _Out_opt_  VARIANT *pVarResult,
            /* [annotation][out] */ 
            _Out_opt_  EXCEPINFO *pExcepInfo,
            /* [annotation][out] */ 
            _Out_opt_  UINT *puArgErr);
        
        DECLSPEC_XFGVIRT(ILMSystem, Browse)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *Browse )( 
            ILMSystem * This,
            /* [in] */ VARIANT *VarHWND,
            /* [out] */ BSTR *bstrPath);
        
        DECLSPEC_XFGVIRT(ILMSystem, GetIconFromFilename)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *GetIconFromFilename )( 
            ILMSystem * This,
            /* [in] */ BSTR bstrFilename,
            /* [in] */ BOOL large,
            /* [out] */ LONG *phBitmap,
            /* [out] */ BSTR *bstrDisplayName);
        
        DECLSPEC_XFGVIRT(ILMSystem, GetIconFromCLSID)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *GetIconFromCLSID )( 
            ILMSystem * This,
            /* [in] */ LONG clsid,
            /* [in] */ BOOL large,
            /* [out] */ LONG *phBitmap,
            /* [out] */ BSTR *bstrDisplayName);
        
        DECLSPEC_XFGVIRT(ILMSystem, DeleteBitmap)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *DeleteBitmap )( 
            ILMSystem * This,
            /* [in] */ LONG phBitmap);
        
        DECLSPEC_XFGVIRT(ILMSystem, GetIconFromName)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *GetIconFromName )( 
            ILMSystem * This,
            /* [in] */ BSTR bstrName,
            /* [in] */ BOOL large,
            /* [out] */ LONG *phBitmap);
        
        DECLSPEC_XFGVIRT(ILMSystem, ShellExecuteA)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *ShellExecuteA )( 
            ILMSystem * This,
            /* [in] */ BSTR bstrVerb,
            /* [in] */ BSTR bstrFilename,
            /* [retval][out] */ LONG *lRet);
        
        DECLSPEC_XFGVIRT(ILMSystem, GetDisplayNameFromFilename)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *GetDisplayNameFromFilename )( 
            ILMSystem * This,
            /* [in] */ BSTR bstrFilename,
            /* [out] */ BSTR *bstrDisplayName);
        
        DECLSPEC_XFGVIRT(ILMSystem, WinHelpA)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *WinHelpA )( 
            ILMSystem * This,
            /* [in] */ VARIANT *VarHWND,
            /* [in] */ BSTR HelpFilename,
            /* [in] */ LONG topic);
        
        DECLSPEC_XFGVIRT(ILMSystem, LnkResolve)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *LnkResolve )( 
            ILMSystem * This,
            /* [in] */ VARIANT *VarHWND,
            /* [in] */ BSTR bstrFilename,
            /* [out] */ BSTR *bstrPathOut);
        
        END_INTERFACE
    } ILMSystemVtbl;

    interface ILMSystem
    {
        CONST_VTBL struct ILMSystemVtbl *lpVtbl;
    };

    

#ifdef COBJMACROS


#define ILMSystem_QueryInterface(This,riid,ppvObject)	\
    ( (This)->lpVtbl -> QueryInterface(This,riid,ppvObject) ) 

#define ILMSystem_AddRef(This)	\
    ( (This)->lpVtbl -> AddRef(This) ) 

#define ILMSystem_Release(This)	\
    ( (This)->lpVtbl -> Release(This) ) 


#define ILMSystem_GetTypeInfoCount(This,pctinfo)	\
    ( (This)->lpVtbl -> GetTypeInfoCount(This,pctinfo) ) 

#define ILMSystem_GetTypeInfo(This,iTInfo,lcid,ppTInfo)	\
    ( (This)->lpVtbl -> GetTypeInfo(This,iTInfo,lcid,ppTInfo) ) 

#define ILMSystem_GetIDsOfNames(This,riid,rgszNames,cNames,lcid,rgDispId)	\
    ( (This)->lpVtbl -> GetIDsOfNames(This,riid,rgszNames,cNames,lcid,rgDispId) ) 

#define ILMSystem_Invoke(This,dispIdMember,riid,lcid,wFlags,pDispParams,pVarResult,pExcepInfo,puArgErr)	\
    ( (This)->lpVtbl -> Invoke(This,dispIdMember,riid,lcid,wFlags,pDispParams,pVarResult,pExcepInfo,puArgErr) ) 


#define ILMSystem_Browse(This,VarHWND,bstrPath)	\
    ( (This)->lpVtbl -> Browse(This,VarHWND,bstrPath) ) 

#define ILMSystem_GetIconFromFilename(This,bstrFilename,large,phBitmap,bstrDisplayName)	\
    ( (This)->lpVtbl -> GetIconFromFilename(This,bstrFilename,large,phBitmap,bstrDisplayName) ) 

#define ILMSystem_GetIconFromCLSID(This,clsid,large,phBitmap,bstrDisplayName)	\
    ( (This)->lpVtbl -> GetIconFromCLSID(This,clsid,large,phBitmap,bstrDisplayName) ) 

#define ILMSystem_DeleteBitmap(This,phBitmap)	\
    ( (This)->lpVtbl -> DeleteBitmap(This,phBitmap) ) 

#define ILMSystem_GetIconFromName(This,bstrName,large,phBitmap)	\
    ( (This)->lpVtbl -> GetIconFromName(This,bstrName,large,phBitmap) ) 

#define ILMSystem_ShellExecuteA(This,bstrVerb,bstrFilename,lRet)	\
    ( (This)->lpVtbl -> ShellExecuteA(This,bstrVerb,bstrFilename,lRet) ) 

#define ILMSystem_GetDisplayNameFromFilename(This,bstrFilename,bstrDisplayName)	\
    ( (This)->lpVtbl -> GetDisplayNameFromFilename(This,bstrFilename,bstrDisplayName) ) 

#define ILMSystem_WinHelpA(This,VarHWND,HelpFilename,topic)	\
    ( (This)->lpVtbl -> WinHelpA(This,VarHWND,HelpFilename,topic) ) 

#define ILMSystem_LnkResolve(This,VarHWND,bstrFilename,bstrPathOut)	\
    ( (This)->lpVtbl -> LnkResolve(This,VarHWND,bstrFilename,bstrPathOut) ) 

#endif /* COBJMACROS */


#endif 	/* C style interface */




#endif 	/* __ILMSystem_INTERFACE_DEFINED__ */



#ifndef __LMFTPUtilWRP_LIBRARY_DEFINED__
#define __LMFTPUtilWRP_LIBRARY_DEFINED__

/* library LMFTPUtilWRP */
/* [helpstring][uuid][version] */ 


EXTERN_C const IID LIBID_LMFTPUtilWRP;

EXTERN_C const CLSID CLSID_CLMSystem;

#ifdef __cplusplus

class DECLSPEC_UUID("06FE8DE7-2E16-4ba6-B4D3-DF2233850DC8")
CLMSystem;
#endif
#endif /* __LMFTPUtilWRP_LIBRARY_DEFINED__ */

/* Additional Prototypes for ALL interfaces */

unsigned long             __RPC_USER  BSTR_UserSize(     unsigned long *, unsigned long            , BSTR * ); 
unsigned char * __RPC_USER  BSTR_UserMarshal(  unsigned long *, unsigned char *, BSTR * ); 
unsigned char * __RPC_USER  BSTR_UserUnmarshal(unsigned long *, unsigned char *, BSTR * ); 
void                      __RPC_USER  BSTR_UserFree(     unsigned long *, BSTR * ); 

unsigned long             __RPC_USER  VARIANT_UserSize(     unsigned long *, unsigned long            , VARIANT * ); 
unsigned char * __RPC_USER  VARIANT_UserMarshal(  unsigned long *, unsigned char *, VARIANT * ); 
unsigned char * __RPC_USER  VARIANT_UserUnmarshal(unsigned long *, unsigned char *, VARIANT * ); 
void                      __RPC_USER  VARIANT_UserFree(     unsigned long *, VARIANT * ); 

unsigned long             __RPC_USER  BSTR_UserSize64(     unsigned long *, unsigned long            , BSTR * ); 
unsigned char * __RPC_USER  BSTR_UserMarshal64(  unsigned long *, unsigned char *, BSTR * ); 
unsigned char * __RPC_USER  BSTR_UserUnmarshal64(unsigned long *, unsigned char *, BSTR * ); 
void                      __RPC_USER  BSTR_UserFree64(     unsigned long *, BSTR * ); 

unsigned long             __RPC_USER  VARIANT_UserSize64(     unsigned long *, unsigned long            , VARIANT * ); 
unsigned char * __RPC_USER  VARIANT_UserMarshal64(  unsigned long *, unsigned char *, VARIANT * ); 
unsigned char * __RPC_USER  VARIANT_UserUnmarshal64(unsigned long *, unsigned char *, VARIANT * ); 
void                      __RPC_USER  VARIANT_UserFree64(     unsigned long *, VARIANT * ); 

/* end of Additional Prototypes */

#ifdef __cplusplus
}
#endif

#endif



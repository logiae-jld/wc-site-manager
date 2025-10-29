// LMSystem.cpp : Implementation of CLMSystem

#include "stdafx.h"
#include "LMSystem.h"

#include <shlobj.h>
#include "..\LMFTPUtil\STRING.HPP"

HBITMAP ConvertIconToBitmap(HICON hicon)
{
	HDC hdc=GetDC(0);
	HDC memDC=CreateCompatibleDC(hdc);

	int w=32,h=32;
	//int w=48,h=48;
	HBITMAP hBitmap=CreateCompatibleBitmap(hdc,w,h);
	hBitmap = (HBITMAP)SelectObject(memDC, hBitmap);

	HPEN hpen=(HPEN)SelectObject(memDC,GetStockObject(NULL_PEN));
	HBRUSH hbrush=(HBRUSH)SelectObject(memDC,GetStockObject(WHITE_BRUSH));
	Rectangle(memDC,0,0,w+1,h+1);
	hpen=(HPEN)SelectObject(memDC,hpen);
	hbrush=(HBRUSH)SelectObject(memDC,hbrush);

	DrawIcon(memDC,0,0,hicon);
   //DrawIconEx(memDC, 0, 0, hicon, w, h, 0, NULL, DI_NORMAL); 

	hBitmap = (HBITMAP)SelectObject(memDC, hBitmap);
	DeleteDC(memDC);
	ReleaseDC(0,hdc);

	return hBitmap;
}

// CLMSystem

STDMETHODIMP CLMSystem::GetDisplayNameFromFilename(BSTR bstrFilename, BSTR *bstrDisplayName)
{
SHFILEINFO sfi;
char filename[1024];

	BSTRtoString(bstrFilename,filename,1024); 
	SHGetFileInfo(filename,0,&sfi,sizeof(SHFILEINFO),SHGFI_DISPLAYNAME);
	*bstrDisplayName=NewBSTR(sfi.szDisplayName);
	return S_OK;
}

STDMETHODIMP CLMSystem::GetIconFromFilename(BSTR bstrFilename, BOOL large, LONG *phBitmap, BSTR *bstrDisplayName)
{
SHFILEINFO sfi;
char filename[1024];

	*phBitmap=NULL;

	BSTRtoString(bstrFilename,filename,1024); 
	unsigned int flag=SHGFI_DISPLAYNAME | SHGFI_ICON;
	if(large==0) flag|=SHGFI_SMALLICON;
	SHGetFileInfo(filename,0,&sfi,sizeof(SHFILEINFO),flag);
	if(sfi.hIcon==0) return S_OK;
	
	*phBitmap=(LONG)ConvertIconToBitmap(sfi.hIcon);
	*bstrDisplayName=NewBSTR(sfi.szDisplayName);

	DestroyIcon(sfi.hIcon);
	return S_OK;
}

STDMETHODIMP CLMSystem::GetIconFromCLSID(LONG clsid, BOOL large, LONG *phBitmap, BSTR *bstrDisplayName)
{
SHFILEINFO sfi;

//CSIDL_DRIVES = 17  -> My Computer
//CSIDL_DESKTOP = 0  -> Desktop
//CSIDL_NETWORK = 18 -> My Network places
//CSIDL_COMMON_DOCUMENTS = 46  -> Shares Documents
//CSIDL_PERSONAL  = 5  -> My Documents

	*phBitmap=NULL;
	LPITEMIDLIST pIDL;
	unsigned int flag=SHGFI_DISPLAYNAME | SHGFI_ICON | SHGFI_PIDL;
	if(large==0) flag|=SHGFI_SMALLICON;
	SHGetSpecialFolderLocation( 0, clsid, &pIDL);
	SHGetFileInfo((char*)pIDL, 0, &sfi, sizeof(SHFILEINFO), flag);
	if(sfi.hIcon==0) return S_OK;

	*phBitmap=(LONG)ConvertIconToBitmap(sfi.hIcon);
	*bstrDisplayName=NewBSTR(sfi.szDisplayName);

	DestroyIcon(sfi.hIcon);

	return S_OK;
}

STDMETHODIMP CLMSystem::GetIconFromName(BSTR bstrName, BOOL large, LONG *phBitmap)
{
SHFILEINFO sfi;
char name[1024];

	*phBitmap=NULL;

	BSTRtoString(bstrName,name,1024); 
	unsigned int flag=SHGFI_USEFILEATTRIBUTES|SHGFI_ICON;
	if(large==0) flag|=SHGFI_SMALLICON;
	char *cp=strrchr(name,'\\');
	if(cp) cp++;
	else cp=name;
	SHGetFileInfo(cp,0,&sfi,sizeof(SHFILEINFO),flag);
	if(sfi.hIcon==0) return S_OK;
	
	*phBitmap=(LONG)ConvertIconToBitmap(sfi.hIcon);

	DestroyIcon(sfi.hIcon);
	return S_OK;
}

STDMETHODIMP CLMSystem::DeleteBitmap(LONG phBitmap)
{
	DeleteObject((HBITMAP)phBitmap);
	return S_OK;
}

STDMETHODIMP CLMSystem::Browse(VARIANT *VarHWND,BSTR *bstrPath)
{
   BROWSEINFO   xBrowseInfo;
   LPITEMIDLIST pidlTemp;
   LPMALLOC     pMallocObj;
   char szPathTemp[1024];
   char szDispName[1024];

   xBrowseInfo.hwndOwner=(HWND)VarHWND->lVal;
   xBrowseInfo.pidlRoot=NULL;
   xBrowseInfo.pszDisplayName=szDispName;
   xBrowseInfo.lpszTitle="";
   xBrowseInfo.ulFlags=BIF_RETURNONLYFSDIRS;
   xBrowseInfo.lpfn=NULL;
   xBrowseInfo.lParam=NULL;
   xBrowseInfo.iImage=0;

   pidlTemp=SHBrowseForFolder(&xBrowseInfo);
	if(!pidlTemp) {
		*bstrPath=NewBSTR("");
		return S_OK;       
	}

	if(SHGetPathFromIDList(pidlTemp,szPathTemp)) {
		*bstrPath=NewBSTR(szPathTemp);
	}

	SHGetMalloc(&pMallocObj);
	pMallocObj->Free((LPVOID)pidlTemp);
	pMallocObj->Release();

	return S_OK;       
}

STDMETHODIMP CLMSystem::ShellExecute(BSTR bstrVerb,BSTR bstrFilename,LONG *lRet)
{
char filename[1024];
char verb[1024];

	BSTRtoString(bstrFilename,filename,1024); 
	BSTRtoString(bstrVerb,verb,1024); 
	*lRet=(LONG)::ShellExecute(0, verb, filename, 0, 0, SW_NORMAL);
	return S_OK;       
}

STDMETHODIMP CLMSystem::WinHelp(VARIANT *VarHWND, BSTR bstrHelpFilename, LONG topic)
{
char strHelpFilename[4096];

	HWND hwnd=(HWND)VarHWND->lVal;
	BSTRtoString(bstrHelpFilename,strHelpFilename,4096); 

	if(topic==0) ::WinHelpA(hwnd,strHelpFilename,HELP_INDEX,0);
	else ::WinHelpA(hwnd,strHelpFilename,HELP_CONTEXT,topic);

	return S_OK;       
}

STDMETHODIMP CLMSystem::WinHelpClose(VARIANT *VarHWND, BSTR bstrHelpFilename)
{
char strHelpFilename[4096];

	HWND hwnd=(HWND)VarHWND->lVal;
	BSTRtoString(bstrHelpFilename,strHelpFilename,4096); 
	::WinHelpA(hwnd,strHelpFilename,HELP_QUIT,0); 

	return S_OK;       
}

STDMETHODIMP CLMSystem::LnkResolve(VARIANT *VarHWND, BSTR bstrFilename, BSTR *bstrPathOut)
{
HRESULT hres; 
IShellLink* psl; 
char szGotPath[4096]; 
char szDescription[4096]; 
WIN32_FIND_DATA wfd; 

	HWND hwnd=(HWND)VarHWND->lVal;
 
    // Get a pointer to the IShellLink interface. 
    hres = CoCreateInstance(CLSID_ShellLink, NULL, 
        CLSCTX_INPROC_SERVER, IID_IShellLink, (LPVOID *) &psl); 
    if (SUCCEEDED(hres)) { 
        IPersistFile* ppf; 
 
        // Get a pointer to the IPersistFile interface. 
        hres = psl->QueryInterface(IID_IPersistFile, (void**)&ppf); 
        if (SUCCEEDED(hres)) { 
            // Load the shortcut. 
            hres = ppf->Load(bstrFilename, STGM_READ); 
            if (SUCCEEDED(hres)) { 
 
                // Resolve the link. 
                hres = psl->Resolve(hwnd, 0); 
                if (SUCCEEDED(hres)) { 
 
                    // Get the path to the link target. 
                    //hres = psl->GetPath(szGotPath, 4096, (WIN32_FIND_DATA *)&wfd, SLGP_SHORTPATH); 
					hres = psl->GetPath(szGotPath, 4096, (WIN32_FIND_DATA *)&wfd, SLGP_UNCPRIORITY); 
                    if (FAILED(hres)) {
							  *bstrPathOut=NULL;
							  return S_OK;
						  }
 
                    // Get the description of the target. 
                    //hres = psl->GetDescription(szDescription, 4096); 
                    //if (FAILED(hres)) {
					//		  *bstrPathOut=NULL;
					//		  return S_OK;
					//}

					 *bstrPathOut=NewBSTR(szGotPath);
                } 
            } 
        // Release the pointer to the IPersistFile interface. 
        ppf->Release(); 
        } 
    // Release the pointer to the IShellLink interface. 
    psl->Release(); 
    } 
	return S_OK;       
}


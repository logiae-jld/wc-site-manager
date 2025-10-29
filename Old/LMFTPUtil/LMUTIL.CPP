/***************************************************************
 *
 * LMSOFT Technology API file, copyright 1993-1998 by LMSOFT Inc.
 * It is illegal to remove this notice.
 *
 * $Project: Librairie d'utilitaires 32 bits$
 * Version: 2.1
 * Module: UTIL
 * $Workfile: LMUTIL.CPP$
 * $Revision: 34$
 * Created by: Luc Carreau, Pascal Bourque, Paul Bergeron
 * Last modified $Author: Carreau$
 * $Date: 10/18/99 10:40:24$
 * Description: This module provides LMSOFT API functions
 * $NoKeywords$
 *
 ***************************************************************/

//
// NOTE:
// Most of LMSOFT API functions in this file are implemented in the LMNET##.DLL
// The correspondent functions in this file just call the ones in LMNET##.dll
//

#include "windows.h"
#include "winver.h"

#include "lmutil.hpp"
#include "list.h"
#include "string.hpp"

HINSTANCE _hInstance;
HINSTANCE hdll=0;                // Lib handle of LMNET##.DLL

BIDONL *bidonl=NULL;    // A default list of file handles.


/***************************************************************
 *
 * Function    : BIDONL::Exist
 *
 * Description : Checks whether a file handle is already in the list
 *
 * Parameters  : HFILE handle // handle of an open file
 *
 * Returns     : int // 1 : the file handle is in the list
 *                   // 0 : it is not
 *
 ***************************************************************/

int BIDONL::Exist(HFILE handle)
{
int i;

    for(i=0; i<Items(); i++) {
        if((*this)[i].handle!=handle) continue;
        return 1;
    }
    return 0;
}


/***************************************************************
 *
 * Function    : BIDONL::Add
 *
 * Description : Adds a file handle into the list
 *
 * Parameters  : HFILE handle // handle of an open file
 *               char *f      // name of the open file
 *
 * Returns     : void
 *
 ***************************************************************/

void BIDONL::Add(HFILE handle,const char *f)
{
    (*this)+=new BIDON(handle,f);
}


/***************************************************************
 *
 * Function    : BIDONL::Del
 *
 * Description : Removes a file handle from the list
 *
 * Parameters  : HFILE handle // handle of an open file
 *
 * Returns     : void
 *
 ***************************************************************/

void BIDONL::Del(HFILE handle)
{
int i;
BIDON *b;

    for(i=0; i<Items(); i++) {
        if((*this)[i].handle!=handle) continue;
        b=&(*this)[i];
        (*this)-=b;
        delete b;
        return;
    }
}

//#$BlindeOn

//
// NOTE:
// A bug in Windows : while creating or opening files, it happens that
// Windows returns the same handle allocated to another call of
// _lopen or _lcreat functions.
//
// To work around this problem, all open files' handles are saved into a list,
// when Windows tries to return an already-allocated handle, the LMopen
// function repeats opening other temporary files until Windows returns a
// good file handle for the file we wanted to open or create.  Then, temporary
// files are closed and removed from disk.
//

/***************************************************************
 *
 * Function    : LMopen
 *
 * Description : Opens or creates a file.  It also provides a way to working
 *               around a bug in Windows.  See note above for more info.
 *
 *               WATCH OUT : LMopen is different from LMOpen.
 *
 * Parameters  : const char *fname  // name of file to open
 *               int openmode       // READ, READ_WRITE, WRITE,
 *                                  // see Windows API help file
 *
 * Returns     : HFILE // handle of file
 *                     // 0 : fail
 *
 ***************************************************************/

HFILE WINAPI LMopen(const char *fname,int openmode) {
  HFILE hf;
  #define MAXFILETEST 25
  int  count=0;
  HFILE hftab[MAXFILETEST];
  char  *filetab[MAXFILETEST];
  DYNCHAR(szTmpPath, LMMAX_PATH_BUF);

  while(1) {
    SetErrorMode(SEM_NOOPENFILEERRORBOX|SEM_FAILCRITICALERRORS);
    switch(openmode){
        case READ_WRITE:
            hf = (HFILE)CreateFile(fname, GENERIC_READ | GENERIC_WRITE, FILE_SHARE_READ, NULL, OPEN_ALWAYS, FILE_ATTRIBUTE_NORMAL | FILE_FLAG_RANDOM_ACCESS, NULL);
            break;
        case READ:
            hf = (HFILE)CreateFile(fname, GENERIC_READ, FILE_SHARE_READ, NULL, OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL | FILE_FLAG_RANDOM_ACCESS, NULL);
            break;
        case WRITE:
            hf = (HFILE)CreateFile(fname, GENERIC_WRITE, FILE_SHARE_READ, NULL, CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL | FILE_FLAG_RANDOM_ACCESS, NULL);
            break;
        default:
            ASSERT(0);
            hf = (HFILE)INVALID_HANDLE_VALUE;
    }

    if((HANDLE)hf==INVALID_HANDLE_VALUE) return 0;
    if(!bidonl->Exist(hf)) break;

    filetab[count]=new char[LMMAX_PATH_BUF];
    if(!GetTempPath(LMMAX_PATH_BUF,szTmpPath)) ASSERT(0);
    if(!GetTempFileName(szTmpPath, "", 0, filetab[count])) ASSERT(0);
    hftab[count]=(HFILE)CreateFile(filetab[count], GENERIC_WRITE, FILE_SHARE_READ, NULL, CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL | FILE_FLAG_RANDOM_ACCESS, NULL);
    count++;
    if(count>=MAXFILETEST) {
        MessageBox(0,"To many files open","File Error !",0);
        break; }
  }

  for(int i=0; i<count; i++) {
    CloseHandle((HANDLE)hftab[i]);
    DeleteFile(filetab[i]);
    delete[] filetab[i];
  }

  if(hf) bidonl->Add(hf,fname);
  return hf;
}

/***************************************************************
 *
 * Function    : LMclose
 *
 * Description : Closes an open file.
 *
 *               WATCH OUT : LMclose is different from LMClose.
 *
 * Parameters  : HFILE handle // handle of an open file
 *
 * Returns     : void
 *
 ***************************************************************/

void WINAPI LMclose(HFILE handle){
   bidonl->Del(handle);
   CloseHandle((HANDLE)handle);
}

//ret: -1:error, Nb bytes read:success
long  WINAPI LMread(HFILE handle,void *buffer,long size){
   DWORD dwSizeRead;
   if (!ReadFile((HANDLE)handle, (LPVOID)buffer, size, &dwSizeRead, NULL)) {
      return -1;
   }
   return dwSizeRead;
}

//ret: -1:error, Nb bytes written:success
long  LMFTPUtil_API LMwrite(HFILE handle,void *buffer,long size){
   DWORD dwSizeWritten;
   if (!WriteFile((HANDLE)handle, (LPVOID)buffer, size, &dwSizeWritten, NULL)) {
      return -1;
   }
   return dwSizeWritten;
}

//ret: -1:error, Nb bytes written:success
long  LMFTPUtil_API LMwrite(HFILE handle,const char *buffer){
   DWORD dwSizeWritten;
   if (!WriteFile((HANDLE)handle, (LPVOID)buffer, strlen(buffer), &dwSizeWritten, NULL)) {
      return -1;
   }
   return dwSizeWritten;
}

//ret: -1: error, New pos from beg. file: success
long  WINAPI LMseek(HFILE handle,long pos,int method){
   switch(method) {
      case 0:
         return SetFilePointer((HANDLE)handle, pos, NULL, FILE_BEGIN);
      case 1:
         return SetFilePointer((HANDLE)handle, pos, NULL, FILE_CURRENT);
      case 2:
         return SetFilePointer((HANDLE)handle, pos, NULL, FILE_END);
   }
   return HFILE_ERROR;
}

long WINAPI LMGetFileSize(HFILE hFile)
{
   ASSERT(hFile);
   return GetFileSize((HANDLE)hFile, NULL);
}


//ret: 0: error, 1: success
short  WINAPI LMSetFileTime(HFILE hFile, FILETIME ftTime)
{
   return (short)SetFileTime((HANDLE)hFile, &ftTime, &ftTime, &ftTime);
}

//ret: 0: error, 1: success
short  WINAPI LMGetFileTime(HFILE hFile, FILETIME *pftTime)
{
   ASSERT(hFile);
   if (!pftTime) {
      ASSERT(0);
      return 0;
   }

   if (!GetFileTime((HANDLE)hFile, NULL, NULL, pftTime)) {
      return 0;
   }

   return 1;
}

/***************************************************************
 *
 * Function    : LMGetFileVersion
 *
 * Description : Returns information on a file's version.  The file's version
 *               is returned in a packed format... 64 bits... For more info,
 *               see the VS_FIXEDFILEINFO structure in Windows API help.
 *
 * Parameters  : const char *fname  // file name
 *               int &hi            // bits 48 to 63
 *               int &lo            // bits 32 to 47
 *               int &hi2           // bits 16 to 31
 *               int &lo2           // bits 0  to 15
 *               char *desc         // out: buffer for file description
 *
 * Returns     : int // TRUE : success
 *                   // FALSE: fail
 *
 ***************************************************************/

int LMFTPUtil_API LMGetFileVersion(const char *fname,int &hi,int &lo,int &hi2,int &lo2,char *desc)
{
RF rf("Gtieeso");
DWORD dwVerInfoSize;
DWORD dwVerHnd;
char  szGetName[256];
UINT  wVersionLen;
LPSTR lpVersion;
BOOL  bRetCode;

   if(desc) desc[0]=0;

   dwVerInfoSize = GetFileVersionInfoSize((char *)fname, &dwVerHnd);
   if (dwVerInfoSize)
   {
      LPSTR lpstrVffInfo;
      HANDLE hMem;

      hMem = _GlobalAlloc(GMEM_MOVEABLE, dwVerInfoSize);
      lpstrVffInfo = (char *)_GlobalLock(hMem);

      if (GetFileVersionInfo((char *)fname, 0L, dwVerInfoSize, lpstrVffInfo))
      {
         VS_FIXEDFILEINFO *pFileInfo;
         UINT nFileInfoSize;
         if(VerQueryValue(lpstrVffInfo,"\\",(void**)&pFileInfo,&nFileInfoSize)) {

            hi = HIWORD(pFileInfo->dwFileVersionMS);
            lo = LOWORD(pFileInfo->dwFileVersionMS);
            hi2 = HIWORD(pFileInfo->dwFileVersionLS);
            lo2 = LOWORD(pFileInfo->dwFileVersionLS);
         }
      }

      if(desc) {
         strcpy(szGetName,"\\StringFileInfo\\040904E4\\FileDescription");
         wVersionLen = 0;
         lpVersion = NULL;

         bRetCode = VerQueryValue((LPVOID)lpstrVffInfo, (LPSTR)szGetName, (
                                 void FAR *FAR *)&lpVersion, (UINT FAR *)&
                                 wVersionLen);

         if (bRetCode && wVersionLen && lpVersion) strcpy(desc,lpVersion);
      }

      _GlobalUnlock(hMem);
      _GlobalFree(hMem);
      return TRUE;
   }

   return FALSE;
}

HGLOBAL WINAPI _GlobalAlloc(UINT a,DWORD b){
   return GlobalAlloc(a,b);
}

HGLOBAL WINAPI _GlobalFree(HGLOBAL a){
   return GlobalFree(a);
}

LPVOID WINAPI  _GlobalLock(HGLOBAL a){
   return GlobalLock(a);
}

BOOL    WINAPI _GlobalUnlock(HGLOBAL a){
   return GlobalUnlock(a);
}


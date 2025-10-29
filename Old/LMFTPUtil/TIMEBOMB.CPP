#include "windows.h"
#include "string.h"
#include "time.h"
#include "io.h"
#include "stdlib.h"
#include "bitwise.hpp"
#include "shlobj.h"
#include "dyntypes.hpp"
#include "lmtchar.h"
#include "lmutil.hpp"

/************************************************************************
Time Bomb data file format:

   File name is TBINSDT.DAT, located in windows directory.

   300 TCHAR:  name of executable, with bits rotated (zero terminated)
   16  TCHAR:  version of executable, with bits rotated (zero terminated)
   1   time_t: time when software was installed

   TOTAL size of one record: 320 bytes

************************************************************************/

#ifndef _TIMEBOMB_CPP_
#define _TIMEBOMB_CPP_

#define TIMEBOMB_NAMESIZE     300
#define TIMEBOMB_VERSIZE      16
#define TIMEBOMB_RECORDSIZE   ( TIMEBOMB_NAMESIZE + TIMEBOMB_VERSIZE + sizeof(__time32_t))

void TBLogMessage(const TCHAR *msg) {
	//RF rf("TB:LM");
	//

	//TCHAR szBuffer[MAX_PATH];
	//if(!SHGetSpecialFolderPath(HWND_DESKTOP, szBuffer, CSIDL_APPDATA, FALSE)){
	//	MessageBox(0, L"TB:LM --- SHGetSpecialFolderPath FAILED", L"DEBUG", 0);
	//	return;
	//}
	//lmstrcat(szBuffer, _T("\\LMSOFT"));

	//TCHAR szBuffer2[MAX_PATH];
	//GetModuleFileName(0, szBuffer2, MAX_PATH);
	//TCHAR *ptr= lmstrrchr(szBuffer2, _T('\\'));
	//if (ptr) {
	//	lmstrcat(szBuffer, ptr);
	//}
	//lmstrcat(szBuffer, _T("\\"));
	//lmstrcat(szBuffer, L"WC5INIT.LOG");

	//TCHAR filename[MAX_PATH];
	//lmstrcpy(filename, szBuffer);
	//
 //   // Ecrit la ligne dans le fichier
	//FILE *fic= _wfopen(filename, _T("at"));
	//if (!fic) return;

	//SYSTEMTIME st;
	//GetLocalTime(&st);

	//fwprintf(fic, _T("%04d-%02d-%02d %02d:%02d:%02d --- %s\n"), st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond, msg);
	//fclose(fic);
}


short WINAPI LMGetFileTime2(HFILE hFile, FILETIME *pftTime)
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

short  WINAPI LMSetFileTime2(HFILE hFile, FILETIME ftTime)
{
   return (short)SetFileTime((HANDLE)hFile, &ftTime, &ftTime, &ftTime);
}

long  WINAPI LMseek2(HFILE handle,long pos,int method){
   ASSERT(handle);
   switch(method) {
      case 0:
         return SetFilePointer((HANDLE)handle, pos, NULL, FILE_BEGIN);
      break;
      case 1:
         return SetFilePointer((HANDLE)handle, pos, NULL, FILE_CURRENT);
      break;
      case 2:
         return SetFilePointer((HANDLE)handle, pos, NULL, FILE_END);
      break;
   }
   return HFILE_ERROR;
}

long  WINAPI LMread2(HFILE handle,void *buffer,long size){
   ASSERT(handle);
   DWORD dwSizeRead;
   if (!ReadFile((HANDLE)handle, (LPVOID)buffer, size, &dwSizeRead, NULL)) {
      return -1;
   }
   return dwSizeRead;
}

long WINAPI LMGetFileSize2(HFILE hFile)
{
   ASSERT(hFile);
   return GetFileSize((HANDLE)hFile, NULL);
}

BOOL GetTimeBombFilename(TCHAR *szFilename)
{
   if(!szFilename) return FALSE;

   if(!GetWindowsDirectory(szFilename,LMMAX_PATH_BUF)) return FALSE;
   if(szFilename[lmstrlen(szFilename)-1] != '\\') lmstrcat(szFilename,_T("\\"));
   lmstrcat(szFilename,_T("TBINSDT.DAT"));

   return TRUE;
}

void EncryptBuffer(TCHAR *szBuffer, int nBufferSize)
{
   if(!szBuffer) return;
   if(!nBufferSize) return;

   for(int i=0; i < nBufferSize; i++) {
      szBuffer[i] = _crotl(szBuffer[i], (i+1)%7);
   }
}

void DecryptBuffer(TCHAR *szBuffer, int nBufferSize)
{
   if(!szBuffer) return;
   if(!nBufferSize) return;

   for(int i=0; i < nBufferSize; i++) {
      szBuffer[i] = _crotr(szBuffer[i], (i+1)%7);
   }
}

void InitializeRandomBuffer(TCHAR *szBuffer, int nBufferSize)
{
   if(!szBuffer) return;
   if(!nBufferSize) return;

   for(int i=0; i < (nBufferSize / 2); i++) {
      srand(i+1);
      short r = rand();
      if(!r) r++;
      memcpy(szBuffer + (i*2), &r, 2);
   }
}

void GetTimeBombFileStamp(FILETIME *ftFileTime)
{
   if(!ftFileTime) return;

   //keod
   //ftFileTime->ft_tsec = 2;
   //ftFileTime->ft_min = 7;
   //ftFileTime->ft_hour = 1;
   //ftFileTime->ft_day = 22;
   //ftFileTime->ft_month = 8;
   //ftFileTime->ft_year = 16;

   SYSTEMTIME SystemTime;

   SystemTime.wMilliseconds=0;
   SystemTime.wSecond=2;
   SystemTime.wMinute=7;
   SystemTime.wHour=1;
   SystemTime.wDay=22;
   SystemTime.wMonth=8;
   SystemTime.wYear=1980+16;
   SystemTime.wDayOfWeek=4;

   SystemTimeToFileTime(&SystemTime,ftFileTime);
}

BOOL TimeBombInstalled(HFILE fp, const TCHAR *szExeName, const TCHAR *szExeVer)
{
   if(!fp) return FALSE;
   if(!szExeName) return FALSE;
   if(!szExeVer) return FALSE;

   LMseek2(fp,0,0);

   while(TRUE) {
      DYNCHAR(szReadExeName,TIMEBOMB_NAMESIZE); ASSERT(szReadExeName); if(!szReadExeName) return FALSE;

      if(!LMread2(fp,szReadExeName,TIMEBOMB_NAMESIZE)) return FALSE;
      DecryptBuffer(szReadExeName,TIMEBOMB_NAMESIZE);

	  TCHAR msg[10000];
	  lmsprintf(msg, "Product name: %s", szReadExeName);
	  TBLogMessage(msg);

      if(!lmstrnicmp(szReadExeName,szExeName,TIMEBOMB_NAMESIZE)) {
         DYNCHAR(szReadVer,TIMEBOMB_VERSIZE); ASSERT(szReadVer); if(!szReadVer) return FALSE;

         if(!LMread2(fp,szReadVer,TIMEBOMB_VERSIZE)) return FALSE;
         DecryptBuffer(szReadVer,TIMEBOMB_VERSIZE);

		 TCHAR ver[17]= {0};
		 lmstrncpy(ver, szReadVer, TIMEBOMB_VERSIZE / 2);

	 	  lmsprintf(msg, "Product ver: %s", ver);
		  TBLogMessage(msg);

         //if(!lmstrnicmp(szReadVer,szExeVer,TIMEBOMB_VERSIZE)) {
		 if(!lmstrnicmp(szReadVer,szExeVer,2)) { // ALEX 2009, on check juste le major
            if(LMseek2(fp,-(TIMEBOMB_NAMESIZE+TIMEBOMB_VERSIZE),1) == HFILE_ERROR) return FALSE;
            return TRUE;
         }
         else if(LMseek2(fp,TIMEBOMB_RECORDSIZE-TIMEBOMB_NAMESIZE-TIMEBOMB_VERSIZE,1) == HFILE_ERROR) return FALSE;
      }
      else if(LMseek2(fp,TIMEBOMB_RECORDSIZE-TIMEBOMB_NAMESIZE,1) == HFILE_ERROR) return FALSE;
   }

   return FALSE;
}

BOOL InstallTimeBomb(const TCHAR *szExeName, const TCHAR *szExeVer)
{
   DYNCHAR(szTimeBomb,LMMAX_PATH_BUF); ASSERT(szTimeBomb); if(!szTimeBomb) return FALSE;
   if(!GetTimeBombFilename(szTimeBomb)) return FALSE;

   HFILE fp = LMopen(szTimeBomb, READ_WRITE);
   if(fp) {
		if(TimeBombInstalled(fp, szExeName, szExeVer)) { LMclose(fp); return TRUE; }
		LMseek2(fp,0,2);

		// ALEX 2009
		// On vérifie si le fichier a bien un multiple de TIMEBOMB_RECORDSIZE...
		// Sinon on pad pour patcher le problème
		long flen = LMGetFileSize2(fp);
		if(flen % TIMEBOMB_RECORDSIZE) { // ALEX 2009
			BYTE bidon[TIMEBOMB_RECORDSIZE]= {0};
			LMwrite(fp,(LPTSTR)bidon, TIMEBOMB_RECORDSIZE - (flen % TIMEBOMB_RECORDSIZE));
		}
   }
   else {
      fp = LMopen(szTimeBomb, WRITE);
	  if(!fp) {

  	  LPVOID lpMsgBuf;
		FormatMessage( 
			FORMAT_MESSAGE_ALLOCATE_BUFFER | 
			FORMAT_MESSAGE_FROM_SYSTEM | 
			FORMAT_MESSAGE_IGNORE_INSERTS,
			NULL,
			GetLastError(),
			0, // Default language
			(LPTSTR) &lpMsgBuf,
			0,
			NULL 
		);
		// Process any inserts in lpMsgBuf.
		// ...
		// Display the string.
		TCHAR msg[10000];
		lmsprintf(msg, "Could not open TB (error= %s)", lpMsgBuf);
		TBLogMessage(msg);
		// Free the buffer.
		LocalFree( lpMsgBuf );

		  return FALSE;
	  }
   }

   DYNCHAR(szWriteExeName,TIMEBOMB_NAMESIZE); ASSERT(szWriteExeName); if(!szWriteExeName) return FALSE;
   DYNCHAR(szWriteVer,TIMEBOMB_VERSIZE); ASSERT(szWriteVer); if(!szWriteVer) return FALSE;

   lmstrncpy(szWriteExeName,szExeName,TIMEBOMB_NAMESIZE);
   lmstrncpy(szWriteVer,szExeVer,TIMEBOMB_VERSIZE);

   InitializeRandomBuffer(szWriteExeName + lmstrlen(szWriteExeName) + 1,TIMEBOMB_NAMESIZE - lmstrlen(szWriteExeName) - 1);
   InitializeRandomBuffer(szWriteVer + lmstrlen(szWriteVer) + 1,TIMEBOMB_VERSIZE - lmstrlen(szWriteVer) - 1);

   EncryptBuffer(szWriteExeName,TIMEBOMB_NAMESIZE);
   EncryptBuffer(szWriteVer,TIMEBOMB_VERSIZE);

   LMwrite(fp,szWriteExeName,TIMEBOMB_NAMESIZE);
   LMwrite(fp,szWriteVer,TIMEBOMB_VERSIZE);

   __time32_t tmTime = _time32(NULL);
   LMwrite(fp,(LPTSTR)&tmTime,sizeof(__time32_t));

   FILETIME ftFileTime;
   GetTimeBombFileStamp(&ftFileTime);

   LMSetFileTime2(fp, ftFileTime);

   LMclose(fp);
   return TRUE;
}

BOOL TimeBombExpired(const TCHAR *szExeName, const TCHAR *szExeVer, int nDaysAllowed, int *pnDaysLeft)
{
   if(pnDaysLeft) *pnDaysLeft = 0;

   DYNCHAR(szTimeBomb,LMMAX_PATH_BUF); ASSERT(szTimeBomb); if(!szTimeBomb) return TRUE;
   if(!GetTimeBombFilename(szTimeBomb)) return TRUE;

   HFILE fp = LMopen(szTimeBomb,READ);
   if(!fp) {
	  if(pnDaysLeft) *pnDaysLeft = nDaysAllowed;
      //if (!InstallTimeBomb(szExeName,szExeVer)) return TRUE; // Si on arrive pas à l'installer on annule le démo
	  InstallTimeBomb(szExeName,szExeVer);
	  return FALSE;
   }

   if(!TimeBombInstalled(fp, szExeName, szExeVer)) {
      LMclose(fp);
	  if(pnDaysLeft) *pnDaysLeft = nDaysAllowed;
      //if (!InstallTimeBomb(szExeName,szExeVer)) return TRUE; // Si on arrive pas à installer on annule le démo
	  InstallTimeBomb(szExeName,szExeVer);
	  return FALSE;
   }

   FILETIME ftFileTime;
   FILETIME ftFileTimeOk;

   LMGetFileTime2(fp, &ftFileTime);
   GetTimeBombFileStamp(&ftFileTimeOk);

   if(memcmp(&ftFileTime, &ftFileTimeOk, sizeof(FILETIME))) { LMclose(fp); return TRUE; }

   DYNCHAR(szReadExeName,TIMEBOMB_NAMESIZE); ASSERT(szReadExeName); if(!szReadExeName) return TRUE;
   if(!LMread2(fp,szReadExeName,TIMEBOMB_NAMESIZE)) { LMclose(fp); return TRUE; }
   DecryptBuffer(szReadExeName,TIMEBOMB_NAMESIZE);

   if(lmstrnicmp(szReadExeName,szExeName,TIMEBOMB_NAMESIZE)) { LMclose(fp); return TRUE; }

   DYNCHAR(szReadVer,TIMEBOMB_VERSIZE); ASSERT(szReadVer); if(!szReadVer) return TRUE;
   if(!LMread2(fp,szReadVer,TIMEBOMB_VERSIZE)) { LMclose(fp); return TRUE; }
   DecryptBuffer(szReadVer,TIMEBOMB_VERSIZE);

   if(lmstrnicmp(szReadVer,szExeVer,2)) { LMclose(fp); return TRUE; } // ALEX 2009, on check juste le major

   __time32_t tmInstallTime;
   if(!LMread2(fp,&tmInstallTime,sizeof(__time32_t))) { LMclose(fp); return TRUE; }

   __time32_t tmTime = _time32(NULL);

   double dTimeDiff = _difftime32(tmTime,tmInstallTime);

   if(dTimeDiff < 0) { LMclose(fp); return TRUE; }

   dTimeDiff /= 60; // Gives minutes
   dTimeDiff /= 60; // Gives hours
   dTimeDiff /= 24; // Gives days

   int nDaysLeft = (int)((double)nDaysAllowed - dTimeDiff) + 1;
   if(nDaysLeft < 0) nDaysLeft = 0;

   if(pnDaysLeft) *pnDaysLeft = nDaysLeft;

   if(nDaysLeft <= 0) { LMclose(fp); return TRUE; }

   LMclose(fp);
   return FALSE;
}

#endif
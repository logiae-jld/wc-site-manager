/***************************************************************
 *
 * LMSOFT Technology API file, copyright 1993-1998 by LMSOFT Inc.
 * It is illegal to remove this notice.
 *
 * $Project: Librairie d'utilitaires 32 bits$
 * Version: 2.1
 * Module: UTIL
 * $Workfile: LMUTIL.HPP$
 * $Revision: 12$
 * Implemented in: LMUTIL.CPP
 * Created by: Luc Carreau, Pascal Bourque, Paul Bergeron
 * Last modified $Author: Carreau$
 * $Date: 10/18/99 10:39:32$
 * Description: This module provides LMSOFT API functions
 * $NoKeywords$
 *
 ***************************************************************/

#ifndef _LMUTIL_HPP
#define _LMUTIL_HPP

	#include "windows.H"
	#include "DYNTYPES.HPP"
	#include "lmdefine.h"
	#include "list.h"
	#include "string.hpp"

	#ifndef LMMAX_PATH_BUF
	#define LMMAX_PATH_BUF 500
	#endif
	
	#ifndef  READ
	#define READ        0
	#endif
	
	#ifndef  WRITE
	#define WRITE       1
	#endif
	
	#ifndef  READ_WRITE
	#define READ_WRITE  2
	#endif
	
	LMFTPUtil_API void  WINAPI LMclose(HFILE handle);
	LMFTPUtil_API HFILE WINAPI LMopen(const char *fname,int openmode);
	long    WINAPI LMread(HFILE handle,void *buffer,long size);
	long    LMFTPUtil_API LMwrite(HFILE handle,void *buffer,long size);
	long    LMFTPUtil_API LMwrite(HFILE handle,const char *buffer);
	long    WINAPI LMseek(HFILE handle,long pos,int method);
	short   WINAPI LMGetFileTime(HFILE hFile,FILETIME *pftTime);
	short   WINAPI LMSetFileTime(HFILE hFile,FILETIME ftTime);
	long    WINAPI LMGetFileSize(HFILE hFile);
	int 	LMFTPUtil_API LMGetFileVersion(const char *fname,int &hi,int &lo,int &hi2,int &lo2,char *desc);
	HGLOBAL WINAPI _GlobalAlloc(UINT,DWORD);
	HGLOBAL WINAPI _GlobalFree(HGLOBAL);
	LPVOID  WINAPI _GlobalLock(HGLOBAL);
	BOOL    WINAPI _GlobalUnlock(HGLOBAL);

	class BIDON: public LNODE {
    public:
        HFILE handle;            // file handle
        LMSTRING filename;       // file name
        BIDON(HFILE h,const char *f) { handle=h; filename = f; }
        virtual ~BIDON() {filename.Clear();}
	};


	class BIDONL: public LIST {
		public:
			void Add(HFILE handle,const char *f);
			void Del(HFILE handle);
			int  Exist(HFILE handle);
			BIDON &operator[](long index) {           // Index into list
							ASSERT(this);
							return (BIDON &)GetItem(index); }
			virtual ~BIDONL() { Clear(); }
	};

#endif

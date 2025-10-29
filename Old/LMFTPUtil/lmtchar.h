#ifndef _lmtchar
#define _lmtchar

#include "tchar.h"

#ifdef UNICODE
	#define UTCHAR TCHAR
#else
	#define UTCHAR unsigned char
#endif

#define lmitoa _itot
#define lmltoa _ltot
#define lmatoi _tstoi
#define lmatol _tstol
#define lmatof _tstof
#define lmvspritnf _vstprintf
#define lmsprintf _stprintf
#define lmfprintf _ftprintf
#define lmfscanf _ftscanf
#define lmsscanf _stscanf
#define lmstrcpy _tcscpy
#define lmstrlen _tcslen
#define lmstrcat _tcscat
#define lmstrchr _tcschr
#define lmstricmp _tcsicmp
#define lmstrcmp _tcscmp
#define lmstrncmp _tcsnccmp
#define lmstrnicmp _tcsncicmp
#define lmstrncpy _tcsncpy
#define lmstrlwr _tcslwr
#define lmstrupr _tcsupr
#define lmstrstr _tcsstr
#define lmstrrchr _tcsrchr
#define lmfopen _tfopen
#define lmstrtok _tcstok
#define lmunlink _tunlink
#define lmremove _tremove
#define lmrename _trename
#define lmmktemp _tmktemp

		
#endif

#ifndef LM_FTPUTILDEFINE

	#include <windows.h>
	#include <stddef.h>
	
	#ifdef LMFTPUtil_EXPORTS
		#define LMFTPUtil_API __declspec(dllexport)
	#else
		#define LMFTPUtil_API __declspec(dllimport)
	#endif
#endif

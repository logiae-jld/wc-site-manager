/***************************************************************
 *
 * LMSOFT Technology API file, copyright 1993-1998 by LMSOFT Inc.
 * It is illegal to remove this notice.
 *
 * $Project: Librairie d'utilitaires 32 bits$
 * $Workfile: DEBUG.H$
 * Implemented in: DEBUG.CPP
 * Created by: Paul Bergeron
 * Description: Displays an error message on assertion error
 * $NoKeywords$
 *
 **************************************************************/

#ifndef _DEBUG_H
  #define _DEBUG_H

	#define WINDOWS
	//#define ASSDEBUG

	#define RF NULL;
	#define rf(t) NULL;
	
	extern "C" {
	  #define ASSERT(f) f;
	
	/*
	Mega conflict here because the following lines are found in 3 different header
	files... DEBUG.H, LIST.H & BMP.HPP
	*/
	#ifndef _LM_CUSTOM_TYPES
	#define _LM_CUSTOM_TYPES
		typedef unsigned char    byte;
		typedef unsigned short   word;
		typedef unsigned long    dword;
	#endif
	
	}

#endif
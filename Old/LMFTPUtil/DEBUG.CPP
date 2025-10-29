/***************************************************************
 *
 * LMSOFT Technology API file, copyright 1993-1998 by LMSOFT Inc.
 * It is illegal to remove this notice.
 *
 * $Project: Librairie d'utilitaires 32 bits$
 * $Workfile: DEBUG.CPP$
 * Created by: Paul Bergeron
 * Description: Displays an error message on assertion error
 * $NoKeywords$
 *
 ***************************************************************/
#include "debug.h"

#ifdef ASSDEBUG
   #ifdef WINDOWS
      #include "windows.h"
   #elif DOS
      #include <stdio.h>
      #include <alloc.h>
   #endif
   char *ERROR_STR="Assertion error on line %d. In file %s. RF:\n%s\n";
   char ERROR_STR_buf[4096];
   char *ERROR_STR_title="ASSERTION ERROR";
#endif

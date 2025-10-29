#include "windows.h"
#include "lmutil.hpp"

HINSTANCE instance;

/****************************************************

   Function    :  DllMain

   Description :

   Parameters  :  HINSTANCE hInstance
                  DWORD fdwRreason
                  LPVOID plvReserved

   Returns     :

 ***************************************************/

BOOL APIENTRY DllMain( HINSTANCE hInstance, 
                           DWORD fdwRreason,
                           LPVOID plvReserved)
{
extern BIDONL *bidonl;

   switch(fdwRreason) {
		case DLL_PROCESS_ATTACH:
         instance=hInstance;
			bidonl=new BIDONL;
         break;

      case DLL_PROCESS_DETACH:
			bidonl->Clear();
			delete bidonl;
         break;
   }

   return 1;
}



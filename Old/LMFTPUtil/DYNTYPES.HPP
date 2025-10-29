/***************************************************************
 *
 * LMSOFT Technology API file, copyright 1993-1998 by LMSOFT Inc.
 * It is illegal to remove this notice.
 *
 * $Project: Librairie d'utilitaires 32 bits$
 * $Workfile: DYNTYPES.HPP$
 * $Revision: 5$
 * Created by: Pascal Bourque
 * Last modified $Author: Charbonneau$
 * $Date: 08/18/98 14:42:36$
 * Description: Template that cleans automatically an array of 
 *              type class T when going out of the scope
 * $NoKeywords$
 *
 ***************************************************************/

#ifndef _DYNTYPES_HPP_
#define _DYNTYPES_HPP_

#include "debug.h"

template <class T> class TArrayCleaner {
public:
   TArrayCleaner(T* t) {
      t_ = t;
   }
   ~TArrayCleaner() {
      if ( t_ ) {
         delete [] t_;
      }
   }
private:
   T *t_;
};

template <class T> class TCleaner {
public:
   TCleaner(T* t) {
      t_ = t;
   }
   ~TCleaner() {
      if ( t_ ) {
         delete t_;
      }
   }
private:
   T *t_;
};

#define DYNCHAR(varname,size)                      \
    char *varname = new char[size];                \
    ASSERT( varname );                             \
    TArrayCleaner<char> varname##size(varname);

#define DYNARRAY(type,varname,size)                \
    type *varname = new type[size];                \
    ASSERT( varname )                              \
    TArrayCleaner<type> varname##type(varname);

#define DYNTYPE(type,varname)                      \
    type *varname = new type;                      \
    ASSERT( varname )                              \
    TCleaner<type> varname##type(varname);

#endif

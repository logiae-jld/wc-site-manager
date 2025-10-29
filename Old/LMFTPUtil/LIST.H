/***************************************************************
 *
 * LMSOFT Technology API file, copyright 1993-1998 by LMSOFT Inc.
 * It is illegal to remove this notice.
 *
 * $Project: Librairie d'utilitaires 32 bits$
 * Version: 2.1
 * Module: UTIL
 * $Workfile: LIST.H$
 * $Revision: 10$
 * Implemented in: LIST.CPP, HLIST.CPP
 * Created by: Luc Carreau, Pascal Bourque, Paul Bergeron
 * Last modified $Author: Vezeau$
 * $Date: 06/02/98 08:01:00$
 * Description: This file provides base classes for all derived list classes.
 * $NoKeywords$
 *
 ***************************************************************/

#ifndef _LIST_H
  #define _LIST_H

  #include "stdlib.h"
  #include "stdio.h"
  #include "windows.h"

  #include "lmdefine.h"
 #include "debug.h"

extern "C" {
  enum SORT_ORDER {ASCENDING,DESCENDING};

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

  class LMFTPUtil_API LNODE {
  private:
    LNODE  *next;             // next node in the list

    virtual bool operator<=(const LNODE &ln){return (bool)(this<=&ln);}
    virtual bool operator>=(const LNODE &ln){return (bool)(this>=&ln);}
    friend class LMFTPUtil_API LIST;
   public:
    virtual ~LNODE() {}  // "virtual" is important... see user DOC
    void *operator new(size_t size);
    void operator delete(void *ptr);
  };


  class LMFTPUtil_API LIST {
  private:
    LNODE  *dummy_node;    // a dummy node (not used in this module, but
                           // derived classes may use it when they have to
                           // return a reference to a node that is NULL.

    long   items;          // nb nodes in the list
    LNODE  *first;         // the first node
    long   curindex;       // zero-based index of the current node
    LNODE  *curnode;       // current node
  protected:
    int   AddHead(LNODE *node);
    int   AddTail(LNODE *node);
    int   Remove(LNODE *np);
    int   RemoveIndex(long index);
    LNODE &GetItem(long index);
  public:
    LIST();
    virtual ~LIST();
    void  Clear();                                         //deletes all nodes
    long  Items() {return items;};
    int   operator +=(LNODE *node) {return AddTail(node);  };
    int   operator -=(LNODE *node) {return Remove(node);   };//does not free node
    LNODE &operator[](long index)   {return GetItem(index); };
    int   InsertBefore(LNODE *atnode,LNODE *inode);
    int   InsertAfter(LNODE *atnode,LNODE *inode);
    void  Sort(SORT_ORDER);
    int    InList(LNODE *node);
    void *operator new(size_t size);
    void operator delete(void *);

    //beware of these functions they are very dangerous
    void Reset();
    void operator=(LIST &lst);
  };
}

#endif


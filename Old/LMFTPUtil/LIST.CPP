/***************************************************************
 *
 * LMSOFT Technology API file, copyright 1993-1998 by LMSOFT Inc.
 * It is illegal to remove this notice.
 *
 * $Project: Librairie d'utilitaires 32 bits$
 * Version: 2.1
 * Module: UTIL
 * $Workfile: LIST.CPP$
 * $Revision: 6$
 * Created by: Luc Carreau, Pascal Bourque, Paul Bergeron
 * Last modified $Author: Brousseau$
 * $Date: 06/22/98 11:57:14$
 * Description: This file provides base classes for all derived list classes.
 * $NoKeywords$
 *
 ***************************************************************/

#include "list.h"
                                                                               /*
旼컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴커
쿗IST PUBLIC FUNCTIONS                                                       �
읕컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴켸 */

/***************************************************************
 *
 * Function    : LIST::LIST
 *
 * Description : Initializes a LIST base object.
 *
 * Parameters  : None
 *
 * Returns     : N/A
 *
 ***************************************************************/

LIST::LIST(){
  RF rf("CLST");
  dummy_node=(LNODE *)0xB0000000;
  items=0;
  first=NULL;
  curindex=-1;
  curnode=NULL;
}


/***************************************************************
 *
 * Function    : LIST::LIST
 *
 * Description : Cleans up a LIST base object.
 *
 * Parameters  : None
 *
 * Returns     : N/A
 *
 ***************************************************************/

LIST::~LIST(){
  RF rf("DLST");
  Clear();
}


/***************************************************************
 *
 * Function    : LIST::Clear
 *
 * Description : Clears the list.  All nodes are removed and deleted.
 *
 * Parameters  : None
 *
 * Returns     : void
 *
 ***************************************************************/

void LIST::Clear(){
  RF rf("LSTclr");
  LNODE *ln;

  while (first){
    ln=first;
    (*this)-=ln;
    delete ln;
  }
}


/***************************************************************
 *
 * Function    : LIST::InsertBefore
 *
 * Description : Inserts a node before another one into the list
 *
 * Parameters  : LNODE *atnode   // node where to insert
 *               LNODE *inode    // node to insert
 *
 * Returns     : int // 0 : success
 *                   // 1 : fail
 *
 ***************************************************************/

int LIST::InsertBefore(LNODE *atnode,LNODE *inode){
  RF rf("LSTinsbef");
  LNODE *pn,*cn;

  curindex=-1;
  curnode=NULL;

  ASSERT((atnode)&&(inode));      //make sure not null pointers
  ASSERT(!InList(inode));         //make sure inode is not in list
  ASSERT(InList(atnode));         //make sure atnode is in list

  if ((atnode)&&(inode)){
    pn=NULL;
    cn=first;
    while ((cn!=atnode)&&(cn!=NULL)){
      pn=cn;
      cn=cn->next;
    }
    if (cn==atnode){
      inode->next=cn;
      if (pn)
        pn->next=inode;
      else
        first=inode;
      items++;
      return 0;
    }
  }
  return 1;
}


/***************************************************************
 *
 * Function    : LIST::InsertAfter
 *
 * Description : Inserts a node after another one into the list
 *
 * Parameters  : LNODE *atnode   // node where to insert
 *               LNODE *inode    // node to insert
 *
 * Returns     : int // 0 : success
 *                   // 1 : fail
 *
 ***************************************************************/

int LIST::InsertAfter(LNODE *atnode,LNODE *inode){
  RF rf("LSTinsaft");
  curindex=-1;
  curnode=NULL;

  ASSERT((atnode)&&(inode));     //make sure not null pointers
  ASSERT(!InList(inode));        //make sure inode is not in list
  ASSERT(InList(atnode));        //make sure atnode is in list

  if ((atnode)&&(inode)){
    inode->next=atnode->next;
    atnode->next=inode;
    items++;
    return 0;
  }
  return 1;
}


/***************************************************************
 *
 * Function    : LIST::Sort
 *
 * Description : Sorts the list.
 *
 *               The functions LNODE::operator <=, LNODE::operator >= will be
 *               called to compare two nodes.  Derived classes may override
 *               them and perform the comparaison.
 *
 * Parameters  : SORT_ORDER so   // sorting order
 *                               // ASCENDING or DESCENDING
 * Returns     : void
 *
 ***************************************************************/

void LIST::Sort(SORT_ORDER so){
RF rf("LSTsort");
  LNODE head[4];
  LNODE *p, *q, *r, *s, *t,*v;
  long p_cnt, q_cnt, n, outer_toggle, inner_toggle;
  bool res;

  memset(head,0,4*sizeof(LNODE));

  v=first;

  if ((v==0) || (v->next==0)) return;

  p=v;
  head[0].next=p;
  q=v->next;
  head[1].next=q;
  r=v->next->next;
  while(1){
    if (r==0) break;
    p->next=r;
    p=r;
    r=r->next;
    if (r==0) break;
    q->next=r;
    q=r;
    r=r->next;
  }
  p->next= 0;
  q->next=0;

  outer_toggle=0; n=1;

  while(1){
    if (outer_toggle==1){
      p=head[2].next;
      q=head[3].next;
      if (q==0) break;
      r=&head[0];
      s=&head[1];
      outer_toggle=0;
    }
    else {
      p=head[0].next;
      q=head[1].next;
      if (q==0) break;
      r=&head[2];
      s=&head[3];
      outer_toggle=1;
    }
    p_cnt=0;
    q_cnt=0;
    inner_toggle=0;
    while(1){
      inner_toggle^=1;
      t=inner_toggle ? r : s;
      if (p_cnt>=0) p_cnt=n;
      if (q_cnt>=0) q_cnt=n;
      while(1) {
        if ((p)&&(q)) {
          if (so==ASCENDING) res=(*p<=*q);
          else res=(*p>=*q);
        }
        if ((p_cnt>0) && ((q_cnt<1) || (res))) {
          t->next=p;
          t=p;
          p=p->next;
          if (p==0) p_cnt=-1;
          else p_cnt--;
        }
        else {
          if (q_cnt<1) break;
          t->next=q;
          t=q;
          q=q->next;
          if (q==0) q_cnt=-1;
          else q_cnt--;
        }
      }
      if (inner_toggle) r=t;
      else s=t;
      if ((p_cnt<0) && (q_cnt<0)) break;
    }
    r->next=0; s->next=0;
    n=n+n;
  }
  curnode=NULL;
  curindex=-1;
  first=v=p;
}


/***************************************************************
 *
 * Function    : LIST::Reset
 *
 * Description : Clears the list without deleting the Sorts the list.
 *               the nodes are still linked to each other.
 *
 * Parameters  : SORT_ORDER so   // sorting order
 *                               // ASCENDING or DESCENDING
 *
 * Returns     : void
 *
 ***************************************************************/

void LIST::Reset(){
  RF rf("LSTclr");
  first=NULL;
  items=0;
  curnode=NULL;
  curindex=-1;
}

/***************************************************************
 *
 * Function    : LIST::operator =
 *
 * Description : Copies a list.  After copying the list, it is reset.
 *
 * Parameters  : LIST &lst // list to copy
 *
 * Returns     : void
 *
 ***************************************************************/

void LIST::operator=(LIST &lst){
RF rf("LS:oeao");
  Clear();
  items=lst.items;
  first=lst.first;
  curindex=lst.curindex;
  curnode=lst.curnode;
  lst.Reset();
}
                                                                               /*
旼컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴커
쿗IST PROTECTED FUNCTIONS                                                    �
읕컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴켸 */

/***************************************************************
 *
 * Function    : LIST::AddHead
 *
 * Description : Adds a node into the list.  The node is added at the
 *               list's head.
 *
 * Parameters  : LNODE *node  // node to add
 *
 * Returns     : int // 0 : success
 *                   // 1 : fail
 *
 ***************************************************************/

int LIST::AddHead(LNODE *node){
  RF rf("LSTaddhead");

  curindex=-1;
  curnode=NULL;

  ASSERT(node);                  //make sure node is not null
  ASSERT(!InList(node));         //make sure node is not in list

  if (node){
    node->next=first;
    first=node;
    items++;
    return 0;
  }
  return 1;
}


/***************************************************************
 *
 * Function    : LIST::AddTail
 *
 * Description : Adds a node into the list.  The node is added at the
 *               list's tail.
 *
 * Parameters  : LNODE *node  // node to add
 *
 * Returns     : int // 0 : success
 *                   // 1 : fail
 *
 ***************************************************************/

int LIST::AddTail(LNODE *node){
  RF rf("LSTaddtail");

  curindex=-1;
  curnode=NULL;

  ASSERT(node);                  //make sure node is not null
  ASSERT(!InList(node));         //make sure node is not in list

  if (node){
    node->next=NULL;
    if (items)
      (*this)[items-1].next=node;
    else
      first=node;
    items++;
    return 0;
  }
  return 1;
}


/***************************************************************
 *
 * Function    : LIST::Remove
 *
 * Description : Removes a node from the list
 *
 * Parameters  : LNODE *node  // node to remove
 *
 * Returns     : int // 0 : success
 *                   // 1 : fail
 *
 ***************************************************************/

int LIST::Remove(LNODE *node){
  RF rf("LSTremove");
  LNODE *pn,*cn;

  curindex=-1;
  curnode=NULL;

  ASSERT(node);                  //make sure node is not null
  ASSERT(InList(node));          //make sure node is in list

  if (node){
    pn=NULL;
    cn=first;
    while ((cn!=node)&&(cn!=NULL)){
      pn=cn;
      cn=cn->next;
    }
    if (cn==node){
      if (pn)
        pn->next=cn->next;
      else
        first=cn->next;
      items--;
      return 0;
    }
  }
  return 1;
}


/***************************************************************
 *
 * Function    : LIST::RemoveIndex
 *
 * Description : Removes a node from the list
 *
 * Parameters  : long index   // zero-based index of the node to remove
 *                            // it must be >= 0 and < Items().
 *
 * Returns     : int // 0 : success
 *                   // 1 : fail
 *
 ***************************************************************/

int LIST::RemoveIndex(long index){
  RF rf("LSTremidx");
  curindex=-1;
  curnode=NULL;

  ASSERT(index<items);
  return Remove(&(*this)[index]);
}


/***************************************************************
 *
 * Function    : LIST::GetItem
 *
 * Description : Gets a node in the list.  If the node is not in the list,
 *               the program may throw an exception.
 *
 * Parameters  : long index   // zero-based index of the node to get.
 *                            // it must be >= 0 and < Items().
 *
 * Returns     : LNODE & // the node
 *
 ***************************************************************/

LNODE &LIST::GetItem(long index){
  RF rf("LSTgetitm");
  LNODE *cn;
  long i;

  ASSERT(index<items);

  cn=first;
  i=0;

  if (curnode){
    if (curindex==index)
      return *curnode;

    if (curindex<index){
      cn=curnode;
      i=curindex;
    }
  }
  while (i!=index){
    cn=cn->next;
    i++;
  }
  curnode=cn;
  curindex=i;
  return *cn;
}
                                                                               /*
旼컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴커
쿗IST PRIVATE FUNCTIONS                                                      �
읕컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴컴켸 */

/***************************************************************
 *
 * Function    : LIST::InList
 *
 * Description : Checks whether a node is in the list.
 *
 * Parameters  : LNODE *node  // the node
 *
 * Returns     : int // 1 : the node is in the list
 *                   // 0 : it is not
 *
 ***************************************************************/

int LIST::InList(LNODE *node){
  RF rf("LSTinlst");
  LNODE *cn;

  cn=first;
  while ((cn!=NULL)&&(cn!=node)) cn=cn->next;

  if (cn==node)
    return 1;
  else
    return 0;
}


/***************************************************************
 *
 * Function    : LNODE::operator new
 *
 * Description : This function is generally called by C++ compilers.
 *               it allocates the memory needed to store an object of
 *               this type.
 *
 * Parameters  : size_t size  // memory size
 *
 * Returns     : void * // ptr to memory block, NULL if not enough memory
 *
 ***************************************************************/

void *LNODE::operator new(size_t size){
RF rf("lnnew");
  return new char[size];
}


/***************************************************************
 *
 * Function    : LNODE::operator delete
 *
 * Description : This function is generally called by C++ compilers.
 *               it frees the memory where an object of this type was stored.
 *
 * Parameters  : void *ptr // memory block to free
 *
 * Returns     : void
 *
 ***************************************************************/

void LNODE::operator delete(void *ptr){
RF rf("lndel");
  delete ptr;
}


/***************************************************************
 *
 * Function    : LIST::operator new
 *
 * Description : This function is generally called by C++ compilers.
 *               it allocates the memory needed to store an object of
 *               this type.
 *
 * Parameters  : size_t size  // memory size
 *
 * Returns     : void * // ptr to memory block, NULL if not enough memory
 *
 ***************************************************************/

void *LIST::operator new(size_t size){
RF rf("lstnew");
  return new char[size];
}


/***************************************************************
 *
 * Function    : LIST::operator delete
 *
 * Description : This function is generally called by C++ compilers.
 *               it frees the memory where an object of this type was stored.
 *
 * Parameters  : void *ptr // memory block to free
 *
 * Returns     : void
 *
 ***************************************************************/

void LIST::operator delete(void *ptr){
RF rf("lstdel");
  delete ptr;
}

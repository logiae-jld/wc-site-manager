/***************************************************************
 *
 * LMSOFT Technology API file, copyright 1993-1998 by LMSOFT Inc.
 * It is illegal to remove this notice.
 *
 * $Project: Librairie d'utilitaires 32 bits$
 * Version: 2.1
 * Module: UTIL
 * $Workfile: STRING.HPP$
 * $Revision: 15$
 * Implemented in: STRING.CPP
 * Created by: Luc Carreau, Pascal Bourque, Paul Bergeron
 * Last modified $Author: Carreau$
 * $Date: 11/25/99 07:38:44$
 * Description: This file provides a class that manages strings.
 * $NoKeywords$
 *
 ***************************************************************/

#ifndef _LMSTRING_HPP
  #define _LMSTRING_HPP

  #include "windows.h"
  #include "stdlib.h"
  #include "stdio.h"

  #include "lmdefine.h"
  #include "debug.h"
  #include "list.h"

  #ifndef LMMAX_PATH_BUF
   #define LMMAX_PATH_BUF 500
  #endif

  // nTruncPos parameter of Truncate
  #define LMTRUNC_LEFT  0
  #define LMTRUNC_RIGHT 1

  enum _bool {_F,_T};                     // FALSE, TRUE

  class LMFTPUtil_API LMSTRING {
  private:
    char szStackString[LMMAX_PATH_BUF];   // Actual string (string used most of the time unless to small)
    char *cString;                        // Pointer to actual string (szStackString or dynamic if sized asked for is bigger then LMMAX_PATH_BUF)

  public:
    bool caseSensitive;           /* Case sensitivity for comparisons*/

    LMSTRING();                           /* Default constructor*/
    LMSTRING(const LMSTRING&);            /* Copy constructor*/
    LMSTRING& operator=(const LMSTRING&); /* Assignment operator */
    virtual ~LMSTRING();                  /* Destructor*/
    void Clear();

    LMSTRING(const char*);                 /* Constructor for c-string*/
    int length(void) const;                /* string length (not incl. '\0')*/

    int ClearEol(int offset,LMSTRING *str=NULL);
    int RemoveCharAt(int offset,char *ch=NULL);
    int RemoveStringAt(int offset,int width,LMSTRING *str=NULL);
    int InsertStringAt(int offset,const char *str);
    int InsertStringAt(int offset,LMSTRING *str);
    int InsertCharAt(int offset,char ch);
    int ReplaceCharAt(int offset,char ch,char *chd=NULL);
    int ReplaceStringAt(int offset,const char *str,int FinishString = 1);
    int ReplaceStringAt(int offset,LMSTRING *str,int FinishString =1);
    int FindNextWord(int offset);
    int FindPrevWord(int offset);
    int SearchFor(const char*str,int &foundpos,int _from=-1,int _to=-1);
    int SearchFor(LMSTRING &str,int &foundpos,int _from=-1,int _to=-1);
    int SearchRevFor(const char*str,int &foundpos,int _from=-1,int _to=-1);
    int SearchRevFor(LMSTRING &str,int &foundpos,int _from=-1,int _to=-1);
    int Format(const char *szFormatSpecifier, ...);

    LMSTRING toUpper(void);                  /* Convert to upper case*/
    LMSTRING toLower(void);                  /* Convert to lower case*/
    LMSTRING subString(int, int);            /* Substring*/

    LMSTRING rtrim(void);     /* Trim all right spaces*/
    LMSTRING ltrim(void);     /* Trim all left spaces*/
    LMSTRING lrtrim(void);    /* Trim all right and left spaces*/
	 int Truncate(int nMaxLength,int nTruncPos); /*Truncate a tring to a specific size adding "..."*/

    LMSTRING operator+(const LMSTRING&) const; /* Catenation*/

    LMSTRING operator+(const char*) const;   /* Catenation with C-string*/
    LMSTRING& operator+=(const LMSTRING&);   /* Catenation to self*/
    LMSTRING& operator+=(char );             /* Catenation to self*/
    _bool operator==(const LMSTRING&)const;       /* Equality*/
    _bool operator==(const char*)const;           /* Equality with C-string*/
    _bool operator!=(const LMSTRING&)const;       /* Inequality*/
    _bool operator!=(const char*)const;           /* Inequality with C-string*/
    _bool operator<(const LMSTRING&);        /* <*/
    _bool operator<(const char*);            /* < with C-string*/
    _bool operator<=(const LMSTRING&);       /* <=*/
    _bool operator<=(const char*);           /* <= with C-string*/
    _bool operator>(const LMSTRING&);        /* >*/
    _bool operator>(const char*);            /* > with C-string*/
    _bool operator>=(const LMSTRING&);       /* >=*/
    _bool operator>=(const char*);           /* >= with C-string*/
    char& operator[](int) const;             /* index into string (l or r-value)*/
    operator const char *() const;           /* Publish as c-string (used internally, also)*/

    void STRalloc(int size);
    void STRdealloc();
    void *operator new(size_t size);
    void operator delete(void *ptr);

    int  GetWindowText(HWND hwnd);
  };

   //----------------------------------------------------------------
   // LMStringList
   //----------------------------------------------------------------

   class LMFTPUtil_API LMCStringNode : public LNODE {
      public:
         LMSTRING mstrString;
   };

   class LMFTPUtil_API LMCStringNodeList : public LIST {
      public:
         LMCStringNode& operator[](long lIndex) {
         ASSERT(this);
         return (LMCStringNode&)GetItem(lIndex);
      }
   };

   class LMFTPUtil_API LMCStringList {
      private:
         LMCStringNodeList mlstStringNodeList;
      public:
         virtual ~LMCStringList();
         LMSTRING& operator[](long lIndex) {
            ASSERT(this);
            return (LMSTRING &)mlstStringNodeList[lIndex].mstrString;
         }
         BOOL AddString(const char *szString);
         void Clear( void );
         int Items( void );
   };

  /* Operator special cases: when leftmost operand is c-string*/
  LMSTRING LMFTPUtil_API operator+(const char*, const LMSTRING&);  /* Catenation with C-string*/
  _bool LMFTPUtil_API operator==(const char*, const LMSTRING&);   /* Equality with C-string*/
  _bool LMFTPUtil_API operator!=(const char*, const LMSTRING&);   /* Inequality with C-string*/

  char LMFTPUtil_API *LMlrtrim(char *str);
  char LMFTPUtil_API *LMltrim(char *str);
  char LMFTPUtil_API *LMrtrim(char *str);


VOID LMFTPUtil_API FreeBSTR(BSTR bstr);
BSTR LMFTPUtil_API NewBSTR(LMSTRING lmstr);
BSTR LMFTPUtil_API NewBSTR(char * str);
BSTR LMFTPUtil_API NewBSTR(const char * str);
void LMFTPUtil_API BSTRtoString(BSTR bstr,LMSTRING& lmstr);
void LMFTPUtil_API BSTRtoString(BSTR bstr,char *);
void LMFTPUtil_API BSTRtoString(BSTR bstr,char *buffer,long length);


#endif

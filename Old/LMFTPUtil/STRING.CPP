/***************************************************************
 *
 * LMSOFT Technology API file, copyright 1993-1998 by LMSOFT Inc.
 * It is illegal to remove this notice.
 *
 * $Project: Librairie d'utilitaires 32 bits$
 * Version: 2.1
 * Module: UTIL
 * $Workfile: STRING.CPP$
 * $Revision: 24$
 * Created by: Luc Carreau, Pascal Bourque, Paul Bergeron
 * Last modified $Author: Carreau$
 * $Date: 12/06/99 10:09:44$
 * Description: This file provides a class that manages strings.
 * $NoKeywords$
 *
 ***************************************************************/

//
// NOTE:
// - C-STRING : a character pointer as defined in C or C++,
//              that is "char *".
// - STRING   : a LMSTRING object.
//

#include "string.hpp"

#define LMSTRING_BUF LMMAX_PATH_BUF*2


char gszBufferForLMSTRING[LMSTRING_BUF];

//#$BlindeOff

char* strrstr(const char *s1, const char *s2)
{
   int i, j, k, nMaxi = strlen(s1)-1, nMaxj = strlen(s2)-1;
   for (i = nMaxi; i >= 0; i--) {
      k = i;
      if (i >= nMaxj) {
         for (j = nMaxj; j >= 0; j--, k--) {
            if (s1[k] != s2[j]) {
               break;
            } else if (j == 0) {
               return (char*)&s1[k];
            }
         }
      }
   }
   return (char*)NULL;
}

char __stbuf[10]="";                   // Temp buffer for LMSTRING objects that
                                       // are not initialized yet, for those that
                                       // are cleared.

char *sepstring=" \t,=|&*-+/<>~!@$%^&*(){[]';:?#\"";  // characters that separate
                                                      // two strings.

/***************************************************************
 *
 * Function    : LMSTRING::length
 *
 * Description : Returns the length of the string.
 *
 * Parameters  : None
 *
 * Returns     : int // number of characters in the string
 *                   // (the \0 is not included)
 *
 ***************************************************************/

int LMSTRING::length() const {
RF rf("S:Len");
  return ::strlen(cString? cString : "");
}


/***************************************************************
 *
 * Function    : LMSTRING::LMSTRING
 *
 * Description : Default constructor for a LMSTRING object.  The internal
 *               buffer of the string points to a temp buffer.  The string
 *               is NULL (contains no characters).
 *
 * Parameters  : None
 *
 * Returns     : N/A
 *
 ***************************************************************/

LMSTRING::LMSTRING() {
RF rf("S:S1");
  memset(szStackString,0,LMMAX_PATH_BUF);
  cString=szStackString;
  caseSensitive = _F;    // By default, comparaisons are not
                                       // case sensitive
}


/***************************************************************
 *
 * Function    : LMSTRING::LMSTRING
 *
 * Description : Constructor for a LMSTRING object that copies another
 *               LMSTRING object's content.
 *
 * Parameters  : const LMSTRING &s  // object to copy
 *
 * Returns     : N/A
 *
 ***************************************************************/

LMSTRING::LMSTRING(const LMSTRING& s){
RF rf("S:S2");
  memset(szStackString,0,LMMAX_PATH_BUF);
  cString=szStackString;
  STRalloc(s.length()+1);
  if(cString==NULL) exit(-1);
  ::strcpy(cString, s.cString ? s.cString : "");
}


/***************************************************************
 *
 * Function    : LMSTRING::operator =
 *
 * Description : Copies another LMSTRING object's content.
 *
 * Parameters  : const LMSTRING &s  // object to copy
 *
 * Returns     : LMSTRING &   // this string
 *
 ***************************************************************/

LMSTRING& LMSTRING::operator=(const LMSTRING& s){
RF rf("S:=");
//char *tstr;
int i;
  i=s.length();
  STRalloc(i+1);
  if (!cString) {
     ASSERT(0);
     exit(-1);
     return *this;
  }
  ::strcpy(cString,s.cString ? s.cString : "");
  return *this;
}


/***************************************************************
 *
 * Function    : LMSTRING::~LMSTRING
 *
 * Description : Cleans up a LMSTRING object.  Allocated memory block is freed.
 *
 * Parameters  : None
 *
 * Returns     : N/A
 *
 ***************************************************************/

LMSTRING::~LMSTRING() {
RF rf("S:~S");
  STRdealloc();
}


/***************************************************************
 *
 * Function    : LMSTRING::Clear
 *
 * Description : Clears the string.  Allocated memory block is freed.
 *               The internal buffer points to a "" constant c-string.
 *
 * Parameters  : None
 *
 * Returns     : void
 *
 ***************************************************************/

void LMSTRING::Clear(){
RF rf("S:Clr");
  STRdealloc();
}


/***************************************************************
 *
 * Function    : LMSTRING::LMSTRING
 *
 * Description : Constructor for a LMSTRING object that copies a c-string.
 *
 * Parameters  : const char *s   // c-string
 *
 * Returns     : N/A
 *
 ***************************************************************/

LMSTRING::LMSTRING(const char* s) {
RF rf("S:S3");
  memset(szStackString,0,LMMAX_PATH_BUF);
  cString=szStackString;
  if (!s) {
     return;
  }
  STRalloc(::strlen(s)+1);
  if(cString==NULL) {
     ASSERT(0);
     exit(-1);
     return;
  }
  if (cString) {
     ::strcpy(cString, s ? s : "");
  }
}


/***************************************************************
 *
 * Function    : LMSTRING::toUpper
 *
 * Description : Converts the string to into upper case (captital letters).
 *
 * Parameters  : None
 *
 * Returns     : LMSTRING // copy of this string
 *
 ***************************************************************/

LMSTRING LMSTRING::toUpper(void) {
RF rf("S:toUp");
  if (!cString) {
     ASSERT(0);
     return __stbuf;
  }
  return strupr( cString );
}

/***************************************************************
 *
 * Function    : LMSTRING::toLower
 *
 * Description : Converts the string to into lower case
 *
 * Parameters  : None
 *
 * Returns     : LMSTRING // copy of this string
 *
 ***************************************************************/

LMSTRING LMSTRING::toLower(void) {
RF rf("S:toLo");
  if (!cString) {
     ASSERT(0);
     return __stbuf;
  }
  return strlwr( cString );
}


/***************************************************************
 *
 * Function    : LMSTRING::subString
 *
 * Description : Takes a portion of this string and makes a string of it.
 *               An empty string is returned if start > this string's length.
 *
 * Parameters  : int start // position where the portion begins
 *               int end   // position where the portion ends, (must be > start)
 *
 * Returns     : LMSTRING // a string
 *
 ***************************************************************/

LMSTRING LMSTRING::subString(int start, int end){
RF rf("S:subS");
LMSTRING retVal("");
  int subStrLen = end-start+1;
  if (!cString) {
     ASSERT(0);
     retVal;
  }
  if (start>end) {
     ASSERT(0);
     return retVal;
  }
  char *buf = new char[subStrLen+1];
  buf[0] = '\0';
  if ((length()>start)&&((start>=0) && (start<=end))) {  /* Bounds check */
    strncpy( buf, cString ? (cString+start) : __stbuf, subStrLen );
    buf[subStrLen] = '\0';
  }
  retVal = buf;
  delete buf;
  return retVal;
}

/***************************************************************
 *
 * Function    : LMSTRING::rtrim
 *
 * Description : Trim all the right spaces of the string
 *
 * Parameters  : None
 *
 * Returns     : LMSTRING // copy of this string
 *
 ***************************************************************/

LMSTRING LMSTRING::rtrim(void)
{
RF rf("S:rtrim");
int ncar;
   if (!cString) {
      return __stbuf;
   }
   ncar = strlen(cString);
   while (ncar>=0 && (cString[ncar-1] == ' ')) {
       cString[--ncar] = 0;
   }
   return (cString);
}

/***************************************************************
 *
 * Function    : LMSTRING::ltrim
 *
 * Description : Trim all the left spaces of the string
 *
 * Parameters  : None
 *
 * Returns     : LMSTRING // copy of this string
 *
 ***************************************************************/

LMSTRING LMSTRING::ltrim(void)
{
RF rf("S:ltrim");

   if (!cString) {
      ASSERT(0);
      return __stbuf;
   }
   while (cString[0]==' ') {
      RemoveCharAt(0,NULL);
   }

   return (cString);
}

/***************************************************************
 *
 * Function    : LMSTRING::lrtrim
 *
 * Description : Trim all the left and right spaces of the string
 *
 * Parameters  : None
 *
 * Returns     : LMSTRING // copy of this string
 *
 ***************************************************************/

LMSTRING LMSTRING::lrtrim(void)
{
RF rf("S:lrtrim");

   rtrim();
   ltrim();

   return (cString ? cString : __stbuf);
}

/***************************************************************
 *
 * Function    : LMSTRING::TruncateString
 *
 * Description : Truncate a string to fit to a specific length by Adding "..." if
 *               the string don't fit to the specify length.
 *
 * Parameters  : int nMaxLength          // The maximum length of the truncated string
 *               int nTruncPos           // LMTRUNC_LEFT  : Truncate the left of the string
 *                                          LMTRUNC_RIGHT : Truncate the right of the string
 *
 * Returns     : int  // 0 if the string is not modify
 *                       1 if the string is modify
 *
 ***************************************************************/

int LMSTRING::Truncate(int nMaxLength,int nTruncPos)
{
RF rf("LMTrStr");
LMSTRING strNewString;

   if (!cString) {
      ASSERT(0);
      return 0;
   }
	if (strlen(cString) <= (unsigned int)nMaxLength) return 0;

	for (int i=0;i<nMaxLength;i++) {
		if (i<3) {
			strNewString.InsertCharAt(i,'.');
		}
		else {
			if (nTruncPos == LMTRUNC_LEFT) {
				strNewString.InsertCharAt(3,cString[strlen(cString)-(1+(i-3))]);
			}
			else {
				strNewString.InsertCharAt(i-3,cString[i-3]);
			}
		}
	}

	strcpy(cString,strNewString);

	return 1;
}

/***************************************************************
 *
 * Function    : LMSTRING::ClearEol
 *
 * Description : Removes the second portion of this string and returns it.
 *
 * Parameters  : int offset      // where to separate the string.  This value
 *                               // must be between 0 and this string's length.
 *               LMSTRING *str   // string where to put the removed portion
 *                               // Default : NULL
 *
 * Returns     : int // 1 : success
 *                   // 0 : fail
 *
 ***************************************************************/

int LMSTRING::ClearEol(int offset,LMSTRING *str){
RF rf("S:ClrEol");
  if (!cString) {
     ASSERT(0);
     return 0;
  }
  ASSERT(offset>=0);
  if (offset<0) return 0;
  if (::strlen(cString)>=(unsigned int)offset){
    if (str){
      (*str)= &cString[offset];
    }
    cString[offset]=0;
    return 1;
  }
  ASSERT(0);
  return 0;
}


/***************************************************************
 *
 * Function    : LMSTRING::InsertCharAt
 *
 * Description : Inserts a character into this string.
 *
 * Parameters  : int offset   // position where to insert the character. This
 *                            // value must be between 0 and this string's length.
 *               char ch      // character to insert
 *
 * Returns     : int // 1 : success
 *                   // 0 : fail
 *
 ***************************************************************/

int LMSTRING::InsertCharAt(int offset,char ch){
RF rf("S:IChAt");
int len;
  if (!cString) {
     ASSERT(0);
     return 0;
  }
  ASSERT(offset>=0);
  if (offset<0) return 0;
  len=::strlen(cString);
  ASSERT(len>=offset);
  if (len<offset) return 0;
  if (len==offset) (*this)+=ch;
  else{
    (*this)=(*this)+" ";
    cString[len]='\0';
    memmove(&cString[offset+1],&cString[offset],::strlen(&cString[offset])+1);
    cString[offset]=ch;
  }
  ASSERT((unsigned int)(len+1)==::strlen(cString? cString : ""));
  return 1;
}

/***************************************************************
 *
 * Function    : LMSTRING::InsertStringAt
 *
 * Description : Inserts a string into this string.
 *
 * Parameters  : int offset      // position where to insert the string. This value
 *                               // must be between 0 and this string's length.
 *               const char *str // string to insert
 *
 * Returns     : int // 1 : success
 *                   // 0 : fail
 *
 ***************************************************************/

int LMSTRING::InsertStringAt(int offset,const char *str){
RF rf("S:IStA2");
LMSTRING strTmp = str;
   return InsertStringAt(offset,&strTmp);
}
/***************************************************************
 *
 * Function    : LMSTRING::InsertStringAt
 *
 * Description : Inserts a string into this string.
 *
 * Parameters  : int offset // position where to insert the string. This value
 *                          // must be between 0 and this string's length.
 *               LMSTRING *str   // string to insert
 *
 * Returns     : int // 1 : success
 *                   // 0 : fail
 *
 ***************************************************************/

int LMSTRING::InsertStringAt(int offset,LMSTRING *str){
RF rf("S:IStAt");
int lens;
LMSTRING tstr;
  if (!cString) {
     ASSERT(0);
     return 0;
  }
  ASSERT(offset>=0);
  if (offset<0)
    return 0;
  if (!(*str)[0])
    return 0;
  lens=::strlen(cString);
  ASSERT(lens>=offset);
  if (lens<offset)
    return 0;
  ClearEol(offset,&tstr);
  (*this)=(*this)+(*str)+tstr;
  return 1;
}

/***************************************************************
 *
 * Function    : LMSTRING::ReplaceStringAt
 *
 * Description : Replaces a character from the string and
 *               returns the replaced character
 *
 * Parameters  : int offset         // position where to insert the string. This value
 *                                  // must be between 0 and this string's length.
 *               const char *str    // new string
 *               int nFinihString    // Indicate if the new string will finish the string
 *
 * Returns     : int // 1 : success
 *                   // 0 : fail
 *
 ***************************************************************/

int LMSTRING::ReplaceStringAt(int offset,const char *str,int nFinishString){
RF rf("S:RpStAt");
LMSTRING strTmp = str;
   return ReplaceStringAt(offset,&strTmp,nFinishString);
}

/***************************************************************
 *
 * Function    : LMSTRING::ReplaceStringAt
 *
 * Description : Replaces a character from the string and
 *               returns the replaced character
 *
 * Parameters  : int offset       // position where to insert the string. This value
 *                                // must be between 0 and this string's length.
 *               LMSTRING *str    // new string
 *
 * Returns     : int // 1 : success
 *                   // 0 : fail
 *
 ***************************************************************/

int LMSTRING::ReplaceStringAt(int offset,LMSTRING *str,int nFinishString){
RF rf("S:RpStAt");
char *szTmp;
int len;
  if (!cString) {
     ASSERT(0);
     return 0;
  }
  ASSERT(offset>=0);
  ASSERT(str);
  if (!str) return 0;
  if (offset<0) return 0;
  len=::strlen(cString);
  if (len<offset) return 0;
  if (len==offset){
    (*this)+=*str;
  }
  else{
    if (nFinishString || (offset + str->length() > len)) {
      szTmp = new char[strlen(cString)+1];
      strcpy(szTmp,cString);
      STRalloc(offset+str->length()+1);
      szTmp[offset] = 0;
      if (cString) {
         strcpy(cString,szTmp);
         strcat(cString,*str);
      }
      delete szTmp;
    }
    else {
      if (cString) {
         ::strncpy(&cString[offset],(*str),str->length());
      }
    }
  }
  return 1;
}


/***************************************************************
 *
 * Function    : LMSTRING::RemoveStringAt
 *
 * Description : Removes a portion from the string and returns it
 *
 * Parameters  : int offset   // position where to insert the string. This value
 *                            // must be between 0 and this string's length.
 *               int width    // length of the string to remove.
 *               LMSTRING *str// string where the removed string will be put
 *               int FinihString    // Indicate if the new string will finish the string
 *
 * Returns     : int // 1 : success
 *                   // 0 : fail
 *
 ***************************************************************/

int LMSTRING::RemoveStringAt(int offset,int width,LMSTRING *str){
RF rf("S:RmStAt");
LMSTRING tstr;
  if (!cString) {
     ASSERT(0);
     return 0;
  }
  ASSERT(offset>=0);
  if (offset<0) return 0;
  if (offset>length()){
    if (str) str->Clear();
    return 0;
  }
  ClearEol(offset,&tstr);
  if (tstr.length()>width){
    (*this)=(*this)+&tstr[width];
    tstr[width]=0;
  }
  if (str) *str=tstr;
  return 1;
}


/***************************************************************
 *
 * Function    : LMSTRING::ReplaceCharAt
 *
 * Description : Replaces a character from the string and
 *               returns the replaced character
 *
 * Parameters  : int offset// position where to insert the string. This value
 *                         // must be between 0 and this string's length.
 *               char ch   // new character
 *               char *chd // out: old character
 *
 * Returns     : int // 1 : success
 *                   // 0 : fail
 *
 ***************************************************************/

int LMSTRING::ReplaceCharAt(int offset,char ch,char *chd){
RF rf("S:RpChAt");
int len;
  if (!cString) {
     ASSERT(0);
     return 0;
  }
  ASSERT(offset>=0);
  if (offset<0) return 0;
  len=::strlen(cString);
  if (len<offset) return 0;
  if (len==offset){
    if (chd) *chd=0;
    (*this)+=ch;
  }
  else{
    if (chd) *chd=cString[offset];
    cString[offset]=ch;
  }
  return 1;
}

/***************************************************************
 *
 * Function    : LMSTRING::RemoveCharAt
 *
 * Description : Removes a character from the string and returns it
 *
 * Parameters  : int offset// position where to insert the string. This value
 *                         // must be between 0 and this string's length.
 *               char *ch  // out: the removed character
 *
 * Returns     : int // 1 : success
 *                   // 0 : fail
 *
 ***************************************************************/

int LMSTRING::RemoveCharAt(int offset,char *ch){
RF rf("S:RmChAt");
int len;
  if (!cString) {
     ASSERT(0);
     return 0;
  }
  ASSERT(offset>=0);
  if (offset<0) return 0;
  len=::strlen(cString);
  ASSERT(len>offset);
  if (len<=offset) return 0;
  if (ch) *ch=cString[offset];
  memmove(&cString[offset],&cString[offset+1],::strlen(&cString[offset]));
  ASSERT((unsigned int)len==::strlen(cString)+1);
  return 1;
}


/***************************************************************
 *
 * Function    : LMSTRING::FindNextWord
 *
 * Description : Finds the next word in the string.
 *
 * Parameters  : int offset// position where to start. This value
 *                         // must be between 0 and this string's length.
 *
 * Returns     : int // position where the next word begins
 *                   // -1 : fail or no next word found
 *
 ***************************************************************/

int LMSTRING::FindNextWord(int offset){
RF rf("S:FNxW");
  if (!cString) {
     ASSERT(0);
     return -1;
  }
  int len=::strlen(cString);

  offset++;
  if (offset<0) return -1;
  if (offset>=len) return -1;

  while (offset<len){
    if (strchr(sepstring,cString[offset])){
      offset++;
      while (offset<len){
        if (!strchr(sepstring,cString[offset])){
          return offset;
        }
        offset++;
      }
      return -1;
    }
    offset++;
  }

  return -1;
}


/***************************************************************
 *
 * Function    : LMSTRING::FindPrevWord
 *
 * Description : Finds the previous word in the string.
 *
 * Parameters  : int offset// position where to start. This value must be -2
 *                         // or a value between 0 and this string's length.
 *                         // -2 to start at the end of this string.
 *
 * Returns     : int // position where the previous word begins
 *                   // -1 : fail or no previous word found
 *
 ***************************************************************/

int LMSTRING::FindPrevWord(int offset){
RF rf("S:FPrW");
  if (!cString) {
     ASSERT(0);
     return -1;
  }
  int len=::strlen(cString);

  offset--;
  if (offset<-2) return -1;
  if ((offset>=len)||(offset==-2)){
    offset=len-1;
  }
  if (offset==len){
    while (offset>=0){
      if (strchr(sepstring,cString[offset])){
        return offset+1;
      }
      offset--;
    }
    return -1;
  }

  while (offset>=0){
    if (!strchr(sepstring,cString[offset])){
      offset--;
      while (offset>=0){
        if (strchr(sepstring,cString[offset])){
          return offset+1;
        }
        offset--;
      }
      return 0;
    }
    offset--;
  }

  return -1;
}


/***************************************************************
 *
 * Function    : LMSTRING::SearchFor
 *
 * Description : Search for a string in this string.  The search occurs
 *               inside a range (an interval).  Comparaisons are made
 *               according to the internal variable "caseSensitive".
 *
 * Parameters  : const char*str  // string to search for
 *               int &foundpos   // out: pos where str was found
 *               int _from       // begin of the range.
 *               int _to         // end of the range.
 *
 * Returns     : int // 1 : str was found
 *                   // 0 : it wasn't
 *
 ***************************************************************/

int LMSTRING::SearchFor(const char*str,int &foundpos,int _from,int _to)
{
RF rf("S:SeFo2");
LMSTRING strTmp = str;

   return SearchFor(strTmp,foundpos,_from,_to);
}

/***************************************************************
 *
 * Function    : LMSTRING::SearchFor
 *
 * Description : Search for a string in this string.  The search occurs
 *               inside a range (an interval).  Comparaisons are made
 *               according to the internal variable "caseSensitive".
 *
 * Parameters  : LMSTRING &str   // string to search for
 *               int &foundpos   // out: pos where str was found
 *               int _from       // begin of the range.
 *               int _to         // end of the range.
 *
 * Returns     : int // 1 : str was found
 *                   // 0 : it wasn't
 *
 ***************************************************************/

int LMSTRING::SearchFor(LMSTRING &str,int &foundpos,int _from,int _to){
RF rf("S:SeFor");
char *cpe,*cps;
LMSTRING tstr1;
LMSTRING tstr2;

  if (!cString) {
     ASSERT(0);
     return 0;
  }
  foundpos=0;
  if (_from==-1) _from=0;
  if (_to==-1) _to=(::strlen(cString)-1);

  if ((unsigned int)_from>=::strlen(cString)) return 0;

  if (caseSensitive==_T){
    cps=&cString[_from];
    cpe=strstr(cps,str);
    if (!cpe) return 0;

    foundpos=(long)cpe-(long)cps+_from;
    if (foundpos > _to) return 0;
    if (foundpos+str.length()-1 > _to) return 0;
  }
  else{
    tstr1=(*this);
    tstr1.toUpper();

    tstr2=str;
    tstr2.toUpper();
    if (!tstr2.cString || !tstr1.cString) {
       foundpos = 0;
       return 0;
    }

    cps=&tstr1.cString[_from];
    cpe=strstr(cps,tstr2);
    if (!cpe) return 0;

    foundpos=(long)cpe-(long)cps+_from;
    if (foundpos > _to) return 0;
    if (foundpos+str.length()-1 > _to) return 0;
  }

  return 1;
}

/***************************************************************
 *
 * Function    : LMSTRING::SearchRevFor
 *
 * Description : Search for a string in this string.  The search occurs
 *               inside a range (an interval).  Comparaisons are made
 *               according to the internal variable "caseSensitive".
 *
 * Parameters  : const char*str  // string to search for
 *               int &foundpos   // out: pos where str was found
 *               int _from       // begin of the range.
 *               int _to         // end of the range.
 *
 * Returns     : int // 1 : str was found
 *                   // 0 : it wasn't
 *
 ***************************************************************/

int LMSTRING::SearchRevFor(const char*str,int &foundpos,int _from,int _to)
{
RF rf("S:SeFo2");
LMSTRING strTmp = str;

   return SearchRevFor(strTmp,foundpos,_from,_to);
}

/***************************************************************
 *
 * Function    : LMSTRING::SearchRevFor
 *
 * Description : Search for a string in this string.  The search occurs
 *               inside a range (an interval).  Comparaisons are made
 *               according to the internal variable "caseSensitive".
 *
 * Parameters  : LMSTRING &str   // string to search for
 *               int &foundpos   // out: pos where str was found
 *               int _from       // begin of the range.
 *               int _to         // end of the range.
 *
 * Returns     : int // 1 : str was found
 *                   // 0 : it wasn't
 *
 ***************************************************************/

int LMSTRING::SearchRevFor(LMSTRING &str,int &foundpos,int _from,int _to){
RF rf("S:SeFor");
char *cpe,*cps;
LMSTRING tstr1;
LMSTRING tstr2;

  if (!cString) {
     ASSERT(0);
     return 0;
  }
  foundpos=0;
  if (_from==-1) _from=0;
  if (_to==-1) _to=(::strlen(cString)-1);

  if ((unsigned int)_from>=::strlen(cString)) return 0;

  if (caseSensitive==_T){
    tstr1=(*this);
    if (!tstr1.cString) {
       foundpos = 0;
       return 0;
    }
    tstr1.ReplaceCharAt(_to+1,0);
    cps= (&tstr1.cString[_from]);
    cpe=strrstr(cps,str);
    if (!cpe) return 0;

    foundpos=(long)cpe-(long)cps+_from;
    if (foundpos > _to) return 0;
    if (foundpos+str.length()-1 > _to) return 0;
  }
  else{
    tstr1=(*this);
    tstr1.toUpper();

    tstr2=str;
    tstr2.toUpper();
    if (!tstr2.cString || !tstr1.cString) {
       foundpos = 0;
       return 0;
    }

    tstr1.ReplaceCharAt(_to+1,0);
    cps= (&tstr1.cString[_from]);
    cpe=strrstr(cps,tstr2);
    if (!cpe) return 0;

    foundpos=(long)cpe-(long)cps+_from;
    if (foundpos > _to) return 0;
    if (foundpos+str.length()-1 > _to) return 0;
  }

  return 1;
}


/***************************************************************
 *
 * Function    : LMSTRING::Format
 *
 * Description : Formats the string like sprintf.
 *
 * Parameters  : in const chart *szFormat  //Format specifier passed to vsprintf
 *               in ...                    //Argument list passed to vsprintf
 *
 * Returns     : 1:success 0:failure
 *
 ***************************************************************/

int LMSTRING::Format(const char *szFormatSpecifier, ...)
{
RF rf("S:Form");
   ASSERT(gszBufferForLMSTRING); if(!gszBufferForLMSTRING) return 0;
   va_list argList;
   va_start(argList, szFormatSpecifier);
   vsprintf(gszBufferForLMSTRING, szFormatSpecifier, argList);
   va_end(argList);
   *this = gszBufferForLMSTRING;
   return 1;
}

/***************************************************************
 *
 * Function    : LMSTRING::operator +
 *
 * Description : Concatenates two strings.
 *
 * Parameters  : const LMSTRING &s  // other string
 *
 * Returns     : LMSTRING // new string
 *
 ***************************************************************/

LMSTRING LMSTRING::operator+(const LMSTRING& s) const {
RF rf("S:+1");
  char *buf =new char[s.length()+length()+1];
  if(buf==NULL) exit(-1);
  ::strcpy(buf, cString ? cString : "");
  ::strcat(buf, s.cString ? s.cString : "");
  LMSTRING retval(buf);
  delete buf;
  return retval;
}


/***************************************************************
 *
 * Function    : LMSTRING::operator +
 *
 * Description : Concatenates a string and a c-string.
 *
 * Parameters  : const char *s   // the c-string
 *
 * Returns     : LMSTRING // new string
 *
 ***************************************************************/

LMSTRING LMSTRING::operator+(const char* s) const {
RF rf("S:+2");
  return *this + LMSTRING(s);
}


/***************************************************************
 *
 * Function    : LMSTRING::operator +=
 *
 * Description : Concatenates this string with another one.
 *
 * Parameters  : const char *s   // the other string
 *
 * Returns     : LMSTRING & // this string
 *
 ***************************************************************/

LMSTRING& LMSTRING::operator+=(const LMSTRING& s){
RF rf("S:+=1");
  *this = *this + s;
  return *this;
}


/***************************************************************
 *
 * Function    : LMSTRING::operator +=
 *
 * Description : Concatenates this string with a character
 *
 * Parameters  : char *c   // the character
 *
 * Returns     : LMSTRING & // this string
 *
 ***************************************************************/

LMSTRING& LMSTRING::operator+=(char c){
RF rf("S:+=2");
char d[2];
  d[1]=0;
  d[0]=c;
  return (*this)+=d;
}



/***************************************************************
 *
 * Function    : LMSTRING::operator ==
 *
 * Description : Checks whether this string and another one are equal.
 *
 *               Comparaisons are made according the state of the internal
 *               variable "caseSensitive".
 *
 * Parameters  : const LMSTRING &s  // the other string
 *
 * Returns     : _bool  // LMSTRING::_T : the strings are equal
 *                      // LMSTRING::_F : they're not
 *
 ***************************************************************/

_bool LMSTRING::operator==(const LMSTRING& s) const {
RF rf("S:==1");
  if (!cString || !s.cString) {
     ASSERT(0);
     return (_bool)0;
  }
  if( caseSensitive )
    return (_bool) !strcmp( (const char*) *this, (const char*) s );
  else
    return (_bool) !strcmpi( (const char*) *this, (const char*) s );
}


/***************************************************************
 *
 * Function    : LMSTRING::operator ==
 *
 * Description : Checks whether this string and a c-string are equal.
 *
 *               Comparaisons are made according the state of the internal
 *               variable "caseSensitive".
 *
 * Parameters  : const char *s  // the c-string
 *
 * Returns     : _bool  // LMSTRING::_T : this string and the c-string are equal
 *                      // LMSTRING::_F : they're not
 *
 ***************************************************************/

_bool LMSTRING::operator==(const char* s) const {
RF rf("S:==2");
  return (*this==LMSTRING(s));
}


/***************************************************************
 *
 * Function    : LMSTRING::operator !=
 *
 * Description : Checks whether this string and another one are different.
 *
 *               Comparaisons are made according the state of the internal
 *               variable "caseSensitive".
 *
 * Parameters  : const LMSTRING &s  // the other string
 *
 * Returns     : _bool  // LMSTRING::_T : the strings are different
 *                      // LMSTRING::_F : they're not
 *
 ***************************************************************/

_bool LMSTRING::operator!=(const LMSTRING& s) const {
RF rf("S:!=1");
  if (!cString || !s.cString) {
     ASSERT(0);
     return (_bool)0;
  }
  if( caseSensitive )
    return (_bool) strcmp( (const char*) *this, (const char*) s );
  else
    return (_bool) strcmpi( (const char*) *this, (const char*) s );
}


/***************************************************************
 *
 * Function    : LMSTRING::operator !=
 *
 * Description : Checks whether this string and a c-string are different.
 *
 *               Comparaisons are made according the state of the internal
 *               variable "caseSensitive".
 *
 * Parameters  : const char *s  // the c-string
 *
 * Returns     : _bool  // LMSTRING::_T : this string and the c-string are different
 *                      // LMSTRING::_F : they're not
 *
 ***************************************************************/

_bool LMSTRING::operator!=(const char* s) const {
RF rf("S:!=2");
  return (*this!=LMSTRING(s));
}


/***************************************************************
 *
 * Function    : LMSTRING::operator <
 *
 * Description : Checks whether this string is less than another one.
 *
 *               Comparaisons are made according the state of the internal
 *               variable "caseSensitive".
 *
 * Parameters  : const LMSTRING &s  // the other string
 *
 * Returns     : _bool  // LMSTRING::_T : this string is less
 *                      // LMSTRING::_F : it is not
 *
 ***************************************************************/

_bool LMSTRING::operator<(const LMSTRING& s) {
RF rf("S:<1");
  if (!cString || !s.cString) {
     ASSERT(0);
     return (_bool)0;
  }
  if( caseSensitive )
    return (_bool) ( strcmp( (const char*) *this, (const char*) s ) < 0 );
  else
    return (_bool) ( strcmpi( (const char*) *this, (const char*) s ) < 0 );
}


/***************************************************************
 *
 * Function    : LMSTRING::operator <
 *
 * Description : Checks whether this string is less than a c-string.
 *
 *               Comparaisons are made according the state of the internal
 *               variable "caseSensitive".
 *
 * Parameters  : const char *s  // the c-string
 *
 * Returns     : _bool  // LMSTRING::_T : this string is less
 *                      // LMSTRING::_F : it is not
 *
 ***************************************************************/

_bool LMSTRING::operator<(const char* s) {
RF rf("S:<2");
  return (*this<LMSTRING(s));
}


/***************************************************************
 *
 * Function    : LMSTRING::operator <=
 *
 * Description : Checks whether this string is less or equal than another one.
 *
 *               Comparaisons are made according the state of the internal
 *               variable "caseSensitive".
 *
 * Parameters  : const LMSTRING &s  // the other string
 *
 * Returns     : _bool  // LMSTRING::_T : this string is less or equal
 *                      // LMSTRING::_F : it is greater
 *
 ***************************************************************/

_bool LMSTRING::operator<=(const LMSTRING& s) {
RF rf("S:<=1");
  return (_bool) (*this < s || *this == s);
}


/***************************************************************
 *
 * Function    : LMSTRING::operator <=
 *
 * Description : Checks whether this string is less or equal than a c-string.
 *
 *               Comparaisons are made according the state of the internal
 *               variable "caseSensitive".
 *
 * Parameters  : const char *s  // the c-string
 *
 * Returns     : _bool  // LMSTRING::_T : this string is less or equal
 *                      // LMSTRING::_F : it is greater
 *
 ***************************************************************/

_bool LMSTRING::operator<=(const char* s) {
RF rf("S:<=2");
  return (*this<=LMSTRING(s));
}


/***************************************************************
 *
 * Function    : LMSTRING::operator >
 *
 * Description : Checks whether this string is greater than another one.
 *
 *               Comparaisons are made according the state of the internal
 *               variable "caseSensitive".
 *
 * Parameters  : const LMSTRING &s  // the other string
 *
 * Returns     : _bool  // LMSTRING::_T : this string is greater
 *                      // LMSTRING::_F : it is not
 *
 ***************************************************************/

_bool LMSTRING::operator>(const LMSTRING& s) {
RF rf("S:>1");
  if (!cString || !s.cString) {
     ASSERT(0);
     return (_bool)0;
  }
  if( caseSensitive )
    return (_bool) ( strcmp( (const char*) *this, (const char*) s ) > 0 );
  else
    return (_bool) ( strcmpi( (const char*) *this, (const char*) s ) > 0 );
}


/***************************************************************
 *
 * Function    : LMSTRING::operator >
 *
 * Description : Checks whether this string is greater than a c-string.
 *
 *               Comparaisons are made according the state of the internal
 *               variable "caseSensitive".
 *
 * Parameters  : const char *s  // the c-string
 *
 * Returns     : _bool  // LMSTRING::_T : this string is greater
 *                      // LMSTRING::_F : it is not
 *
 ***************************************************************/

_bool LMSTRING::operator>(const char* s) {
RF rf("S:>2");
  return (*this>LMSTRING(s));
}


/***************************************************************
 *
 * Function    : LMSTRING::operator >=
 *
 * Description : Checks whether this string is greater or equal than another one.
 *
 *               Comparaisons are made according the state of the internal
 *               variable "caseSensitive".
 *
 * Parameters  : const LMSTRING &s  // the other string
 *
 * Returns     : _bool  // LMSTRING::_T : this string is greater or equal
 *                      // LMSTRING::_F : it is less
 *
 ***************************************************************/

_bool LMSTRING::operator>=(const LMSTRING& s) {
RF rf("S:>=1");
  return (_bool) (*this > s || *this == s);
}


/***************************************************************
 *
 * Function    : LMSTRING::operator >=
 *
 * Description : Checks whether this string is greater or equal than a c-string.
 *
 *               Comparaisons are made according the state of the internal
 *               variable "caseSensitive".
 *
 * Parameters  : const char *s  // the c-string
 *
 * Returns     : _bool  // LMSTRING::_T : this string is greater or equal
 *                      // LMSTRING::_F : it is less
 *
 ***************************************************************/

_bool LMSTRING::operator>=(const char* s) {
RF rf("S:>=2");
  return (*this>=LMSTRING(s));
}


/***************************************************************
 *
 * Function    : LMSTRING::operator []
 *
 * Description : Returns a reference to a character in this string
 *               WATCH OUT : if i is not <= 0 and < this string's length, the
 *               return value refers a character in the temporary buffer of
 *               this class (the temporary buffer must not be modified).
 *
 * Parameters  : int i  // position of the character.
 *
 * Returns     : char & // ref to the char
 *
 ***************************************************************/

char& LMSTRING::operator[](int i) const {
RF rf("S:[]");
  if (!cString) {
     ASSERT(0);
     return __stbuf[0];
  }
  return ( ( i>=0 && i<length() ) ? ((char*)cString)[i] : __stbuf[0] );
}


/***************************************************************
 *
 * Function    : LMSTRING::operator const char *
 *
 * Description : A type conversion operator used to convert a string into
 *               a constant c-string.
 *
 * Parameters  : None
 *
 * Returns     : const char * (default) // ptr to buffer
 *
 ***************************************************************/

LMSTRING::operator const char *() const {
RF rf("S:co ch*");
  if (!cString) {
     ASSERT(0);
     return __stbuf;
  }
  return cString;
}


/***************************************************************
 *
 * Function    : operator +
 *
 * Description : Concatenates a c-string with a string.
 *
 * Parameters  : const char *s1     // the c-string
 *               const LMSTRING &s2 // the string
 *
 * Returns     : LMSTRING  // new string
 *
 ***************************************************************/

LMSTRING operator+(const char* s1, const LMSTRING& s2) {
RF rf("S:+3");
  return LMSTRING(s1) + s2;
}


/***************************************************************
 *
 * Function    : operator ==
 *
 * Description : Checks whether a c-string is equal to a string.
 *
 * Parameters  : const char *s1     // the c-string
 *               const LMSTRING &s2 // the string
 *
 * Returns     : _bool  // LMSTRING::_T : the c-string is equal
 *                      // LMSTRING::_F : it is not
 *
 ***************************************************************/

_bool operator==(const char* s1, const LMSTRING& s2) {
RF rf("S:==3");
  return LMSTRING(s1) == s2;
}


/***************************************************************
 *
 * Function    : operator !=
 *
 * Description : Checks whether a c-string is different to a string.
 *
 * Parameters  : const char *s1     // the c-string
 *               const LMSTRING &s2 // the string
 *
 * Returns     : _bool  // LMSTRING::_T : the c-string is different
 *                      // LMSTRING::_F : it is not
 *
 ***************************************************************/

_bool operator!=(const char* s1, const LMSTRING& s2) {
RF rf("S:!=3");
  return LMSTRING(s1) != s2;
}


/***************************************************************
 *
 * Function    : operator <
 *
 * Description : Checks whether a c-string is less than a string.
 *
 * Parameters  : const char *s1     // the c-string
 *               const LMSTRING &s2 // the string
 *
 * Returns     : _bool  // LMSTRING::_T : the c-string is less
 *                      // LMSTRING::_F : it is not
 *
 ***************************************************************/

_bool operator<(const char* s1, const LMSTRING& s2) {
RF rf("S:<3");
  return LMSTRING(s1) < s2;
}


/***************************************************************
 *
 * Function    : operator <=
 *
 * Description : Checks whether a c-string is less than or equal to a string.
 *
 * Parameters  : const char *s1     // the c-string
 *               const LMSTRING &s2 // the string
 *
 * Returns     : _bool  // LMSTRING::_T : the c-string is less or equal
 *                      // LMSTRING::_F : it is greater
 *
 ***************************************************************/

_bool operator<=(const char* s1, const LMSTRING& s2) {
RF rf("S:<=3");
  return LMSTRING(s1) <= s2;
}


/***************************************************************
 *
 * Function    : operator >
 *
 * Description : Checks whether a c-string is greater than a string.
 *
 * Parameters  : const char *s1     // the c-string
 *               const LMSTRING &s2 // the string
 *
 * Returns     : _bool  // LMSTRING::_T : the c-string is greater
 *                      // LMSTRING::_F : it is not
 *
 ***************************************************************/

_bool operator>(const char* s1, const LMSTRING& s2) {
RF rf("S:>3");
  return LMSTRING(s1) > s2;
}


/***************************************************************
 *
 * Function    : operator >=
 *
 * Description : Checks whether a c-string is greater than or equal to a string.
 *
 * Parameters  : const char *s1     // the c-string
 *               const LMSTRING &s2 // the string
 *
 * Returns     : _bool  // LMSTRING::_T : the c-string is greater or equal
 *                      // LMSTRING::_F : it is less
 *
 ***************************************************************/

_bool operator>=(const char* s1, const LMSTRING& s2) {
RF rf("S:>=3");
  return LMSTRING(s1) >= s2;
}

/***************************************************************
 *
 * Function    : LMSTRING::GetWindowText
 *
 * Description : Copy the text of the specified window's title bar
 *               to the buffer.
 *
 * Parameters  : HWND hwnd  // Handle of the window where we get the text
 *
 * Returns     : int // The length, in characters, of the copied string
 *
 ***************************************************************/

int LMSTRING::GetWindowText(HWND hwnd)
{
RF rf("S:GWT");
int rc;
long lLength;
char *szBuffer;

   lLength = GetWindowTextLength(hwnd);
   szBuffer = new char[lLength+2];
   rc = ::GetWindowText(hwnd,szBuffer,lLength+1);
   *this=szBuffer;
   delete szBuffer;
   return rc;
}

/***************************************************************
 *
 * Function    : LMSTRING::STRalloc
 *
 * Description : Allocates memory for the internal buffer.
 *
 * Parameters  : int size  // size of mem block to allocate
 *
 * Returns     : void
 *
 ***************************************************************/

void LMSTRING::STRalloc(int size){
RF rf("S:STRal");
  STRdealloc();
  cString = szStackString;
  if (size >= LMMAX_PATH_BUF) {
     cString=new char[size];
     if (!cString) {
        ASSERT(0);
        exit(-1);
     }
  }
}

/***************************************************************
 *
 * Function    : LMSTRING::STRdealloc
 *
 * Description : Frees the memory block used by the internal buffer.
 *
 * Parameters  : None
 *
 * Returns     : void
 *
 ***************************************************************/

void LMSTRING::STRdealloc(){
RF rf("S:STRdal");
  memset(szStackString,0,LMMAX_PATH_BUF);
  if (!cString) return;
  if (cString!=__stbuf && cString!=szStackString) {
     delete cString;
  }
  cString=szStackString;
}


/***************************************************************
 *
 * Function    : LMSTRING::operator new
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

void *LMSTRING::operator new(size_t size){
RF rf("S:new");
  return new char[size];
}

/***************************************************************
 *
 * Function    : LMSTRING::operator delete
 *
 * Description : This function is generally called by C++ compilers.
 *               it frees the memory where an object of this type was stored.
 *
 * Parameters  : void *ptr // memory block to free
 *
 * Returns     : void
 *
 ***************************************************************/

void LMSTRING::operator delete(void *ptr){
RF rf("S:del");
  delete ptr;
}

BOOL LMCStringList::AddString(const char *szString)
{
LMCStringNode *pString;

   if (!szString) {
      return FALSE;   
   }

   pString = new LMCStringNode();
   if (!pString) {
      return FALSE;   
   }

   pString->mstrString = szString;
   mlstStringNodeList += pString;
   
   return TRUE;
}

void LMCStringList::Clear( void )
{
   mlstStringNodeList.Clear();
}

int LMCStringList::Items( void )
{
   return mlstStringNodeList.Items(); 
}

LMCStringList::~LMCStringList()
{
   mlstStringNodeList.Clear();
}

/***********************************************************************
 *
 * Function :  LMrtrim
 *
 * Description : Trim all right spaces in a NULL terminate string
 *
 * Parameters : char *str  // Input string to trim and output string
 *                           after trim
 *
 * Returns : char *  // string after trim
 *
 ***********************************************************************/

char *LMrtrim(char *str)
{
RF rf("LMRTRIM");
int ncar;

   ncar=strlen(str);
   while (ncar>=0 && str[ncar-1] == ' ') {
       str[--ncar] = 0;
   }

   return (str);
}

/***********************************************************************
 *
 * Function :  LMltrim
 *
 * Description : Trim all left spaces in a NULL terminate string
 *
 * Parameter : char *str  // Input string to trim and output string
 *                           after trim
 *
 * Return : char *  // string after trim
 *
 ***********************************************************************/

char *LMltrim(char *str)
{
RF rf("LTRIM");
int x=0;

   if (strlen(str)==0) return (str);

   while (str[x++]==' ') {
      memmove(&str[0],&str[1],::strlen(&str[1])+1);
   }

   return (str);
}

/***********************************************************************
 *
 * Function :  LMlrtrim
 *
 * Description : Trim all right and left spaces in a NULL
 *               terminate string
 *
 * Parameters : char *str  // Input string to trim and output string
 *                            after trim
 *
 * Returns : char *  // string after trim
 *
 ***********************************************************************/

char *LMlrtrim(char *str)
{
RF rf("*lrtrim");
  return(LMltrim(LMrtrim(str)));
}

VOID FreeBSTR(BSTR bstr) 
{ 
   SysFreeString(bstr); 
}

BSTR NewBSTR(LMSTRING lmstr) 
{
	return NewBSTR((const char *)lmstr);
}

BSTR NewBSTR(char * str) 
{
	return NewBSTR((const char *)str);
}

BSTR NewBSTR(const char * str) 
{ 
wchar_t	*pwstr;

	pwstr=new wchar_t[strlen(str)+1];
	MultiByteToWideChar(CP_ACP, 0, str, strlen(str)+1, pwstr,strlen(str)+1); 
	BSTR bstr = SysAllocString(pwstr); 
	delete pwstr;
   if (!bstr) return NULL;

   return bstr; 
} 

void BSTRtoString(BSTR bstr,LMSTRING& lmstr)
{
	lmstr="";
	if(!bstr) return;
	char *buffer=new char[LMMAX_PATH_BUF];
	ASSERT(buffer);
	WideCharToMultiByte(CP_ACP,0,bstr,wcslen(bstr)+1,buffer,LMMAX_PATH_BUF,NULL,NULL);
	lmstr=buffer;
}

void BSTRtoString(BSTR bstr,char *buffer)
{
	if(buffer) buffer[0]=0;
	if(!bstr) return;
	WideCharToMultiByte(CP_ACP,0,bstr,wcslen(bstr)+1,buffer,LMMAX_PATH_BUF,NULL,NULL);
}

void BSTRtoString(BSTR bstr,char *buffer,long length)
{
	if(buffer) buffer[0]=0;
	if(!bstr) return;
	WideCharToMultiByte(CP_ACP,0,bstr,wcslen(bstr)+1,buffer,length,NULL,NULL);
}

//#$BlindeOn



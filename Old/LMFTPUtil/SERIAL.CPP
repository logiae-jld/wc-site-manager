
#ifndef SERIAL_CPP_
#define SERIAL_CPP_

//#include "enumprop.hpp"
#include "io.h"
#include "stdio.h"
#include "stdlib.h"
#include "string.h"
#include "dyntypes.hpp"
#include "bitwise.hpp"

#include "lmutil.hpp"
#include "encode.hpp"
#include "encode.cpp"

typedef struct SERIE {
   char licence[15];
   char key[15];
   char nom[101];
   char cie[101];
}SERIE;

typedef struct BATCHINFO {
   long  batchnumber;
   long  min;
   long  max;
   char  isclient;
   char  isadmin;
   char  server[50];
}BATCHINFO;

class CFILEW {
   private:
      HFILE fp;
   public:
      CFILEW(const char *filename,int mod);
      ~CFILEW();
      int write(const void *buffer,int len);
      int read(void *buffer,int len);
      int write_code(int fct,const void *buffer,int len);
      int read_code(int fct,void *buffer,int len);
      long length();
      int isopen() { if(fp) return 1;
                     else return 0;  }
      long seek(long pos,int method);
};


CFILEW::CFILEW(const char *filename,int mode)
{
RF rf("CFL::FL");

    switch(mode){
      case READ_WRITE:
        fp=_lopen(filename,OF_READWRITE|OF_SHARE_DENY_NONE);
        break;
      case READ:
        fp=_lopen(filename,OF_READ|OF_SHARE_DENY_NONE);
        break;
      case WRITE:
        fp=_lcreat(filename,0);
        break;
      default:
        fp=HFILE_ERROR;
    }
    if(fp == HFILE_ERROR) fp = NULL;
}

CFILEW::~CFILEW()
{
RF rf("CFL:~FL");
   if(fp) _lclose(fp);
   fp = NULL;
}

int CFILEW::write(const void *buffer,int len)
{
RF rf("CFL::rt");
   if(!fp) return 0;
   if(!buffer) return 0;
   return _hwrite(fp,(const char *)buffer,len);
}

int CFILEW::read(void *buffer,int len)
{
RF rf("CFLE:ra");
   if(!fp) return 0;
   if(!buffer) return 0;
   return _hread(fp,buffer,len);
}

long CFILEW::seek(long pos,int method)
{
RF rf("CFLSK");
   if(!fp) return 0;
   return _llseek(fp,pos,method);
}

int CFILEW::write_code(int fct,const void *buf,int len)
{
RF rf("CIEwi_o");
int   i;
char  c,rot;
char  *buffer;

   if(!fp) return 0;
   if(!buf) return 0;
   buffer=new char[len];
   memcpy(buffer,(char *)buf,len);

   for(i=0; i<len; i++) {
      c=buffer[i];
      if(fct==0) {
         rot=(char)(i%8);
         c=_crotl(c,rot);
      }
      else if(fct>=1 && fct<8) {
         rot=(char)fct;
         c=_crotl(c,rot);
      }
      else if(fct==8) {
         rot=(char)(i%8);
         c=_crotr(c,rot);
      }
      else if(fct>=9 && fct<16) {
         fct-=8;
         rot=(char)fct;
         c=_crotr(c,rot);
      }
      buffer[i]=c;
   }

   len=write(buffer,len);
   delete buffer;
   return len;
}

int CFILEW::read_code(int fct,void *buf,int len)
{
RF rf("CIE:a_o");
int   i;
char  c,rot;
char  *buffer;

   if(!fp) return 0;
   if(!buf) return 0;

   len=read(buf,len);
   buffer=(char *)buf;

   for(i=0; i<len; i++) {
      c=buffer[i];
      if(fct==0) {
         rot=(char)(i%8);
         c=_crotr(c,rot);
      }
      else if(fct>=1 && fct<8) {
         rot=(char)fct;
         c=_crotr(c,rot);
      }
      else if(fct==8) {
         rot=(char)(i%8);
         c=_crotl(c,rot);
      }
      else if(fct>=9 && fct<16) {
         fct-=8;
         rot=(char)fct;
         c=_crotl(c,rot);
      }
      buffer[i]=c;
   }
   return len;
}

long CFILEW::length()
{
   if(!fp) return -1;

#ifdef WIN32
   BY_HANDLE_FILE_INFORMATION fi;
   GetFileInformationByHandle((HANDLE)fp,&fi);
   return fi.nFileSizeLow;
#else
   return filelength(fp);
#endif
}
//--------------------------------------------------------------------

#define HDR_SIZE 250
#define BUF_SIZE (HDR_SIZE * 2)

/***************************************************************
 *
 * Function    : ReadSerie
 *
 * Description : Reads in the registry the SERIE structure.
 *
 * Parameters  : const char *szKeyName //in: Key name
 *               SERIE &serie          //out: Serie information
 *
 * Returns     : int   // 1 : success
 *                     // 0 : fail
 *
 ***************************************************************/
int ReadSerie(const char *szKeyName,SERIE &serie)
{
   HKEY hKey;
   DWORD dwType, dwSize;

   //ReadInReg. (Binary)
   if(RegOpenKeyEx(HKEY_LOCAL_MACHINE,szKeyName,NULL,KEY_READ,&hKey) != ERROR_SUCCESS) {
      return 0;
   }
   dwSize = sizeof(serie);
   if (RegQueryValueEx(hKey,"Serial",NULL,&dwType,(LPBYTE)&serie,&dwSize) != ERROR_SUCCESS) {
      RegCloseKey(hKey);
      return 0;
   }
   if (dwType != REG_BINARY) {
      RegCloseKey(hKey);
      return 0;
   }
   RegCloseKey(hKey);
   decode((char *)&serie,sizeof(serie));

   return 1;
}

/***************************************************************
 *
 * Function    : WriteSerie
 *
 * Description : Writes in the registry the SERIE structure.
 *
 * Parameters  : const char *szKeyName //in: Key name
 *               SERIE &serie          //out: Serie information
 *
 * Returns     : int   // 1 : success
 *                     // 0 : fail
 *
 ***************************************************************/
int WriteSerie(const char *szKeyName,SERIE &serie)
{
   HKEY hKey;
   DWORD dwDisposition;

   encode((char *)&serie,sizeof(serie));
   //WriteInReg. (Binary)
   if(RegCreateKeyEx(HKEY_LOCAL_MACHINE,szKeyName,NULL,NULL,REG_OPTION_NON_VOLATILE,KEY_ALL_ACCESS,NULL,&hKey,&dwDisposition) != ERROR_SUCCESS) {
      return 0;
   }
   if (RegSetValueEx(hKey,"Serial",NULL,REG_BINARY,(LPBYTE)&serie,sizeof(serie)) != ERROR_SUCCESS) {
      RegCloseKey(hKey);
      return 0;
   }
   RegCloseKey(hKey);

   return 1;
}

int ReadBatchInfo(const char *filename,BATCHINFO &batchinfo)
{
CFILEW fp(filename,READ);
long  len;
DYNCHAR(buffer,BUF_SIZE); ASSERT(buffer);
DYNCHAR(header,HDR_SIZE); ASSERT(header);
char  *cp=NULL;
long  i,j;

   header[0]='L';
   header[1]='M';
   header[2]='S';
   header[3]='O';
   header[4]='F';
   header[5]='T';
   header[6]='-';
   header[7]='B';
   header[8]='I';
   header[9]='P';

   fp.read(&buffer[HDR_SIZE],HDR_SIZE);

   len=fp.length();
   for(i=HDR_SIZE; i<len; i+=HDR_SIZE) {
      memmove(buffer,&buffer[HDR_SIZE],HDR_SIZE);
      fp.read(&buffer[HDR_SIZE],HDR_SIZE);
      for(j=0; j<HDR_SIZE; j++) {
         if(!memcmp(&buffer[j],header,9)) {
            cp=&buffer[j];
            break; }
      }
      if(cp) break;
   }

   if(!cp) return 0;

   memcpy(&batchinfo,cp+10,sizeof(batchinfo));
   decode((char *)&batchinfo,sizeof(batchinfo));

   return 1;
}

int WriteBatchInfo(const char *filename,BATCHINFO &batchinfo)
{
CFILEW fp(filename,READ_WRITE);
long  len;
DYNCHAR(buffer,BUF_SIZE); ASSERT(buffer);
DYNCHAR(header,HDR_SIZE); ASSERT(header);
char  *cp=NULL;
long  i,j;

   memset(header,'2',HDR_SIZE);
   header[0]='L';
   header[1]='M';
   header[2]='S';
   header[3]='O';
   header[4]='F';
   header[5]='T';
   header[6]='-';
   header[7]='B';
   header[8]='I';
   header[9]='P';

   fp.read(&buffer[HDR_SIZE],HDR_SIZE);

   len=fp.length();
   for(i=HDR_SIZE; i<len; i+=HDR_SIZE) {
      memmove(buffer,&buffer[HDR_SIZE],HDR_SIZE);
      fp.read(&buffer[HDR_SIZE],HDR_SIZE);
      for(j=0; j<HDR_SIZE; j++) {
         if(!memcmp(&buffer[j],header,HDR_SIZE)) {
            cp=&buffer[j];
            break; }
      }
      if(cp) break;
   }
   if(!cp) return 0;

   len=j+i-HDR_SIZE+10;
   fp.seek(len,SEEK_SET);

   encode((char *)&batchinfo,sizeof(batchinfo));
   fp.write(&batchinfo,sizeof(batchinfo));

   return 1;
}

#endif

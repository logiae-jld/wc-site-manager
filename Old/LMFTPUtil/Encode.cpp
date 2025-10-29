#ifndef _ENCODECPP
#define _ENCODECPP

#include "stdlib.h"
#include "bitwise.hpp"

void encode(char *buffer,int len)
{
int i;
char c;

   for(i=0; i<len; i++) {
      c=buffer[i];
      c=_crotl(c,2);
      buffer[i]=c; }
}

void decode(char *buffer,int len)
{
int i;
char c;

   for(i=0; i<len; i++) {
      c=buffer[i];
      c=_crotr(c,2);
      buffer[i]=c; }
}
#endif



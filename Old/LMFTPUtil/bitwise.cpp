#include <stdlib.h>
#include "lmdefine.h"

char LMFTPUtil_API _crotl(char c, int n)
{
unsigned int ic=(unsigned int)(unsigned char)c;
unsigned int val=(ic<<24)|(ic<<16)|(ic<<8)|ic;

	return _rotl(val,n);
}

char LMFTPUtil_API _crotr(char c, int n)
{
unsigned int ic=(unsigned int)(unsigned char)c;
unsigned int val=(ic<<24)|(ic<<16)|(ic<<8)|ic;

	return _rotr(val,n);
}


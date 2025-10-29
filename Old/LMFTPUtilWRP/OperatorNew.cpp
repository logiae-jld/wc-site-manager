#include "stdafx.h"

void * cdecl operator new(size_t size)
{
  unsigned int *ptr;
  ptr=(unsigned int *)malloc(size);
  if (ptr){
    memset(ptr,0,size);
    return (void *)ptr;
  }
}


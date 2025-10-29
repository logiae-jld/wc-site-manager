/***************************************************************
 *
 * LMSOFT Technology API file, copyright 1993-1998 by LMSOFT Inc.
 * It is illegal to remove this notice.
 *
 * $Project: Librairie d'utilitaires 32 bits$
 * Version: 2.1
 * Module: Activation key
 * $Workfile: KEY.CPP$
 * $Revision: 4$
 * Created by: Pascal Bourque & Yann St-Germain
 * Last modified $Author: Demers$
 * $Date: 02/04/98 10:03:48$
 * Description: Management of a activation key.
 * $NoKeywords$
 *
 ***************************************************************/

//#include <math.h>
#include "windows.h"
#include <stdio.h>
#include <stdlib.h>

#ifndef KEY_CPP_
#define KEY_CPP_

//----------------------------------------------------------------------
//  Prototypes
//----------------------------------------------------------------------

char* BuildString(const unsigned long number, char *string);
extern "C" char* far pascal SKeyFromLSerial(const unsigned long serial, char *key);
extern "C" char* far pascal SKeyFromSSerial(const char *serial, char *key);
extern "C" unsigned long far pascal LKeyFromLSerial(const unsigned long serial);
extern "C" unsigned long far pascal LKeyFromSSerial(const char *serial);
unsigned long BuildNb(const char *string);

/***************************************************************
 *
 * Function    : LKeyFromLSerial
 *
 * Description : Get the activation key relative to a serial number.
 *               Input  : long
 *               Output : long
 *
 * Parameters  : const unsigned long serial  //  The serial number
 *
 * Returns     : long  // The activation key.
 *
 ***************************************************************/

extern "C" unsigned long far pascal LKeyFromLSerial(const unsigned long serial)
{
   unsigned long key = 0, ONE = 1;
   int i;
   for (i = 0; i < 16; i++) {
      key += (ONE << (15-i)) * !(serial & (ONE << i));
   }
   for (i = 16; i < 32; i++) {
      key += (ONE << (31-i+16)) * !(serial & (ONE << i));
   }
   return key;
}

/***************************************************************
 *
 * Function    : LKeyFromSSerial
 *
 * Description : Get the activation key relative to a serial number.
 *               Input  : char * (Format: "999-9999-99")
 *               Output : long
 *
 * Parameters  : const char *serial  //  The serial number
 *
 * Returns     : long  // The activation key.
 *
 ***************************************************************/

extern "C" unsigned long far pascal LKeyFromSSerial(const char *serial)
{
   if (!serial) {
      return -1;
      //But -1 can be valid !!!!
   }
   return LKeyFromLSerial(BuildNb(serial));
}

/***************************************************************
 *
 * Function    : SKeyFromLSerial
 *
 * Description : Get the activation key relative to a serial number.
 *               Input  : long
 *               Output : char * (Format: "999-9999-99")
 *
 * Parameters  : const unsigned long serial  // The serial number
 *               char *key                   // Pointer to the output key 
 *                                              string
 *
 * Returns     : char*  // Pointer to the activation key string
 *
 ***************************************************************/

extern "C" char* far pascal SKeyFromLSerial(const unsigned long serial, char *key)
{
   if (!key) {
      key[0] = '\0';
      return key;
      //But -1 can be valid !!!!
   }
   return BuildString(LKeyFromLSerial(serial), key);
}

/***************************************************************
 *
 * Function    : SKeyFromSSerial
 *
 * Description : Get the activation key relative to a serial number.
 *               Input  : char * (Format: "999-9999-99")
 *               Output : char * (Format: "999-9999-99")
 *
 * Parameters  : const char *serial  // The serial number
 *               char *key           // Pointer to the output key string
 *
 * Returns     : 
 *
 ***************************************************************/

extern "C" char* far pascal SKeyFromSSerial(const char *serial, char *key)
{
   if (!serial || !key) {
      key[0] = '\0';
      return key;
      //But -1 can be valid !!!!
   }
   return BuildString((LKeyFromLSerial(BuildNb(serial))), key);
}

/***************************************************************
 *
 * Function    : BuildString
 *
 * Description : Build a string from a unsigned long value in "9999-9999-99"
 *               format.
 *
 * Parameters  : const unsigned long number  // The input value to format
 *               char *string                // Pointer to the output string
 *
 * Returns     : char *  // Poiter to the output string
 *
 ***************************************************************/

char* BuildString(const unsigned long number, char *string)
{
   char sNumber[11], tmp[11];
   short i, j = 0;

   sprintf(sNumber, "%lu", number);
   for (i = 0; i < 10; i++) {
      if (i < 10 - strlen(sNumber)) {
         tmp[i] = '0';
      }
      else {
         tmp[i] = sNumber[j++];
      }
   }
   tmp[10] = '\0';
   for (j = 0, i = 0; i < 13; i++) {
      if (i != 4 && i != 9) {
         string[i] = tmp[j++];
      }
      else {
         string[i] = '-';
      }
   }
   string[12] = '\0';
   return string;
}

/***************************************************************
 *
 * Function    : BuildNb
 *
 * Description : Get the unsignesd long value from a string in "9999-9999-99"
 *               format.
 *
 * Parameters  : const char *string  // The input string.
 *
 * Returns     : unsigned long  // The unsigned long value of the string.
 *
 ***************************************************************/

unsigned long BuildNb(const char *string)
{
   char sNumber[11];
   short i, j = 0;

   for (i = 0; i < 13; i++) {
      if (i != 4 && i != 9) {
         sNumber[j++] = string[i];
      }
   }
   sNumber[10] = '\0';
   return atol(sNumber);
}

/***************************************************************
 *
 * Function    : GetLongDoubleFromString
 *
 * Description : Get the long double value from a string in "9999-9999-99"
 *               format.
 *
 * Parameters  : const char *string  // The input string
 *
 * Returns     : long double  // The long double value of the string
 *
 ***************************************************************/

long double GetLongDoubleFromString(const char *string)
{
   char sNumber[11];
   short i, j = 0;
   long double valld;

   for (i = 0; i < 13; i++) {
      if (i != 4 && i != 9) {
         sNumber[j++] = string[i];
      }
   }
   sNumber[10] = '\0';

   //return _atold(sNumber);
   sscanf(sNumber,"%lf",&valld);
   return valld;
}

#endif

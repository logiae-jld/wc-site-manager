/***************************************************************
 *
 * LMSOFT Technology API file, copyright 1993-1998 by LMSOFT Inc.
 * It is illegal to remove this notice.
 *
 * $Project: Librairie d'utilitaires 32 bits$
 * Version: 2.2
 * Module: Encode
 * $Workfile: encode.hpp$
 * $Revision: 1$
 * Created by: Yann St-Germain
 * Last modified $Author: St-Germain$
 * $Date: 06/18/98 08:44:14$
 * Description:Functions to encode/decode a password.
 * $NoKeywords$
 *
 ***************************************************************/

#ifndef __LUTL_ENCODE_HPP
#define __LUTL_ENCODE_HPP

void encode(char *buffer,int len);
void decode(char *buffer,int len);

#endif

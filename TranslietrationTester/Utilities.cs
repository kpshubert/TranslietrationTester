using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace TranslietrationTester
{
    internal static class Utilities
    {
        public static bool IsPossibleTransliteration(string fromStringIn, string toStringIn)
        {
            var returnValue = true;

            returnValue = fromStringIn != null && toStringIn != null && fromStringIn.Length == toStringIn.Length;

            if (returnValue && !string.IsNullOrWhiteSpace(toStringIn) && !string.IsNullOrWhiteSpace(fromStringIn)) {
                {
                    var transliterationMapDict = new Dictionary<string, string>();

                    for (var currentChar = 0; currentChar < fromStringIn.Length; currentChar++)
                    {
                        //check to see if a translation exists for the current from character
                        //check to see whether the current to character is a value in the dictionary
                        var fromCharKeyExists = transliterationMapDict.ContainsKey(fromStringIn[currentChar].ToString());
                        if (fromCharKeyExists)
                        {
                            //check to see if the toChar is what's mapped
                            returnValue = toStringIn[currentChar].ToString() == transliterationMapDict[fromStringIn[currentChar].ToString()];
                            if (!returnValue)
                            {
                                break;
                            }
                        }
                        else
                        {
                            returnValue = !transliterationMapDict.ContainsValue(toStringIn[currentChar].ToString());
                            if (returnValue)
                            {
                                transliterationMapDict.Add(fromStringIn[currentChar].ToString(), toStringIn[currentChar].ToString());
                            }
                            else
                            {
                                //the to character already exists and DOES NOT map to the from character
                                break;
                            }
                        }
                    }
                }
            }
            return returnValue;
        }
    }
}

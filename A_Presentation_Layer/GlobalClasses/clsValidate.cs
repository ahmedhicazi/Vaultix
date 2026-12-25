using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A_Presentation_Layer.GlobalClasses
{
    internal class clsValidate
    {
        public static bool IsValidText(string txt)
        {
            return !string.IsNullOrEmpty(txt);
        }

        public static bool IsNullOrEmptyAndHasWhitespace(string text)
        {
            return string.IsNullOrEmpty(text) || text.Contains(" ");
        }

      
    }
}

using B_Business_Layer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A_Presentation_Layer
{
    internal static class GlobalData
    {
        public static User CurrentUser { get; set; }

        public static byte[] VaultKey {  get; set; }
    }
}

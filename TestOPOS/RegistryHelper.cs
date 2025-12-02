using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckOutSolution
{
    class RegistryHelper
    {
      
        public static List<string> GetLDNFromReg()
        {
            List<string> ldnList = new List<string>();
            string path = @"SOFTWARE\OLEforRetail\ServiceOPOS\POSPrinter";

            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(path))
            {
                if (key != null)
                {
                    foreach (var name in key.GetSubKeyNames())
                    {
                        ldnList.Add(name);
                    }
                }
            }

            return ldnList;
        }

    }
}

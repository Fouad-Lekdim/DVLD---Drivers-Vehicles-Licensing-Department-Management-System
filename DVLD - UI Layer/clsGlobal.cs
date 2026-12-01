using DVLD___Business_Layer;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    public static class clsGlobal
    {
        public static clsUser LoggedInUser {  get; set; }

        public static string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
        public static string RegUsername = "Username";
        public static string RegPassword = "Password";
    }
}

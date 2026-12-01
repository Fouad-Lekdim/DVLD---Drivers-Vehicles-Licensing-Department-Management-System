using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD___SandBox
{
    public class clsRememberedLogin
    {
        public string username { get; set; }
        public string password { get; set; }
    }
    public class Program
    {
        static void DeleteCredentialsFromWinRig()
        {
            string keyPath = @"SOFTWARE\DVLD";
            string valueName = "RememberedLogin";


            try
            {
                // Open the registry key in read/write mode with explicit registry view
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
                {
                    using (RegistryKey key = baseKey.OpenSubKey(keyPath, true))
                    {
                        if (key != null)
                        {
                            // Delete the specified value
                            key.DeleteValue(valueName);


                            Console.WriteLine($"Successfully deleted value '{valueName}' from registry key '{keyPath}'");
                        }
                        else
                        {
                            Console.WriteLine($"Registry key '{keyPath}' not found");
                        }
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("UnauthorizedAccessException: Run the program with administrative privileges.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }
        static void Main(string[] args)
        {
            //clsRememberedLogin _RememberedLogin 
            //    = new clsRememberedLogin
            //{
            //    username = "Foufou99",
            //    password = "1999"
            //};

            //string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
            //string valueName = "RememberedLogin";

            //try
            //{
            //    Registry.SetValue(keyPath, valueName, _RememberedLogin);
            //    Console.WriteLine("Value written to registry Successfully!");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Error message: {ex.ToString()}");
            //}

            DeleteCredentialsFromWinRig();
        }
    }
}

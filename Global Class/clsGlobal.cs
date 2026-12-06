using DVLD_Business;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Global_Class
{
    //internal static class clsGlobal // Global class to hold global variables and methods
    //{

    //    public static clsUser CurrentUser;

    //    public static bool RememberUsernameAndPassword(string Username, string Password)
    //    {

    //        try
    //        {
    //            //this will get the current project directory folder.
    //            //string currentDirectory = System.IO.Directory.GetCurrentDirectory();


    //            // Define the path to the text file where you want to save the data
    //            string filePath = Application.StartupPath + "\\data.txt";


    //            //incase the username is empty, delete the file
    //            if (Username == "" && File.Exists(filePath))
    //            {
    //                File.Delete(filePath);
    //                return true;

    //            }

    //            // concatonate username and passwrod withe seperator.
    //            string dataToSave = Username + "#//#" + Password;

    //            // Create a StreamWriter to write to the file
    //            using (StreamWriter writer = new StreamWriter(filePath))
    //            {
    //                // Write the data to the file
    //                writer.WriteLine(dataToSave);

    //                return true;
    //            }
    //        }

    //        catch (Exception ex)
    //        {
    //            MessageBox.Show($"An error occurred: {ex.Message}");
    //            return false;
    //        }

    //    }

    //    public static bool GetStoredCredential(ref string Username, ref string Password)
    //    {
    //        //this will get the stored username and password and will return true if found and false if not found.
    //        try
    //        {
    //            //gets the current project's directory
    //           // string currentDirectory = System.IO.Directory.GetCurrentDirectory();

    //            // Path for the file that contains the credential.
    //            string filePath = Application.StartupPath + "\\data.txt";


    //            // Check if the file exists before attempting to read it
    //            if (File.Exists(filePath))
    //            {
    //                // Create a StreamReader to read from the file
    //                using (StreamReader reader = new StreamReader(filePath))
    //                {
    //                    // Read data line by line until the end of the file
    //                    string line;
    //                    while ((line = reader.ReadLine()) != null)
    //                    {
    //                        Console.WriteLine(line); // Output each line of data to the console
    //                        string[] result = line.Split(new string[] { "#//#" }, StringSplitOptions.None);

    //                        Username = result[0];
    //                        Password = result[1];
    //                    }
    //                    return true;
    //                }
    //            }
    //            else
    //            {
    //                return false;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            MessageBox.Show($"An error occurred: {ex.Message}");
    //            return false;
    //        }

    //    }
    //}

    public static class clsGlobal
    {
        public static clsUser CurrentUser;

        private static string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";

        public static void RememberUsernameAndPassword(string username, string password)
        {
            try
            {
                Registry.SetValue(keyPath, "UserName", username);
                Registry.SetValue(keyPath, "Password", password);
            }
            catch
            {
            }
        }

        public static bool GetStoredCredential(ref string username, ref string password)
        {
            try
            {
                object user = Registry.GetValue(keyPath, "UserName", null);
                object pass = Registry.GetValue(keyPath, "Password", null);

                if (user != null && pass != null)
                {
                    username = user.ToString();
                    password = pass.ToString();
                    return true;
                }
            }
            catch
            {
            }

            return false;
        }
    }
}







using System.Transactions;
using SevenZipExtractor;
using CsvHelper;
using System.Xml.Linq;
using System.Globalization;
using Microsoft.VisualBasic.FileIO;
using System.Runtime.CompilerServices;

namespace Password_Manager
{
    internal class Program
    {


        static List<Login> loginList = new List<Login>();

        static void Main(string[] args)
        {
            string entryPassword;
            int clearData;
            clearData = 0;

            while (true)   //add this to understand first time install to ask for password
            {               // also add a csv file to read entry password, clear count, timeout timer
                //entry password = first line of program data
                entryPassword = EntryPassword();

                if (entryPassword == null)
                {
                    PasswordCheck:
                    string entryCheck;

                    Console.Clear();                                                            //send to password section with that asking for two times
                    Console.WriteLine("Enter a admin password to enter for the the futue\nDon't forget because there is no retrievel, you will be locked out\n");
                    entryPassword = ValidatePassword();

                    Console.WriteLine("Retype the password exactly below:\n");
                    entryCheck = Console.ReadLine();

                    if (entryCheck == entryPassword)
                    {
                        //add the file path for the program to write it
                        string filePath = @"C:\Users\Conne\source\repos\Password Manager\PMinfo.csv";
                        
                        StreamWriter writer = new StreamWriter(filePath);

                        writer.WriteLine(entryPassword);

                        writer.Close();
                        
                        Console.WriteLine("Password is set, if you are confused on the what the options do go to the help page\nPress enter to go to the menu\n");
                    }
                    else
                    {
                        Console.WriteLine("Incorect the two passwords don't match, press enter to start again");
                        Console.ReadLine();
                        goto PasswordCheck;
                    }

                    
                    break;
                }
                else
                {
                    while (true)
                    {
                        string userInput;
                        Console.WriteLine("Enter the admin password to access the terminal"); 
                        userInput = Console.ReadLine();

                        if (userInput == entryPassword)
                        {
                            Console.Clear();
                            break;

                        }
                        else 
                        {

                            Console.WriteLine("Incorect Password, please try again\n");
                            clearData++;                            // need to add a timeout feature and if timeout three times it clears the file, but if login succesfull will clear the clear data counter
                            if (clearData > 3)
                            {
                                ClearData();    //check
                            }
                            else
                            {
                                continue; //change to time out
                            }

                        }
                    }
                    Console.Clear();
                    ShowMenu();  //clear pm file of clear
                    

                }
                //else
                //{
                //    Console.WriteLine("Inccorect Password, please try again\n");
                //    clearData++;
                //    if (clearData < 3)
                //    {
                //        continue;   //check
                //    }
                //    else
                //    {
                //        ClearData(); //change to time out
                //    }
                //}
            }
            
            ShowMenu();  // clear pm file of clear
        }

        static void ShowMenu()
        { 
            loginList = GetLogin();
            
            while (true)
            {

                string bookLogo = "      __...--~~~~~-._   _.-~~~~~--...__\r\n    //               `V'               \\\\ \r\n   //                 |                 \\\\ \r\n  //__...--~~~~~~-._  |  _.-~~~~~~--...__\\\\ \r\n //__.....----~~~~._\\ | /_.~~~~----.....__\\\\\r\n====================\\\\|//====================";

                string header = "\r\n\r\n __  __           _   _        ____                                     _ \r\n|  \\/  |_   _ ___| |_(_) ___  |  _ \\ __ _ ___ _____      _____  _ __ __| |\r\n| |\\/| | | | / __| __| |/ __| | |_) / _` / __/ __\\ \\ /\\ / / _ \\| '__/ _` |\r\n| |  | | |_| \\__ \\ |_| | (__  |  __/ (_| \\__ \\__ \\\\ V  V / (_) | | | (_| |\r\n|_|  |_|\\__, |___/\\__|_|\\___| |_|   \\__,_|___/___/ \\_/\\_/ \\___/|_|  \\__,_|\r\n|  \\/  ||___/ _ __   __ _  __ _  ___ _ __                                 \r\n| |\\/| |/ _` | '_ \\ / _` |/ _` |/ _ \\ '__|                                \r\n| |  | | (_| | | | | (_| | (_| |  __/ |                                   \r\n|_|  |_|\\__,_|_| |_|\\__,_|\\__, |\\___|_|                                   \r\n                          |___/                                           \r\n\r\n";



                Console.Write(bookLogo);
                Console.Write(header);

                string menuChoice;
                Console.WriteLine("\n1| Add new login\n\n2| View current list\n\n3| Search by application name\n\n4| Load from csv file\n\n5| Delete a login\n\n6| Exit Program");
                Console.Write("\nType options 1-6 |  ");
                menuChoice = Console.ReadLine();
                Console.Clear();

                switch (menuChoice)
                {
                    case "1":
                        
                        AddAgain:
                        loginList.Add(AddLogin());

                        while (true)
                        {
                            Console.WriteLine("If you have more to add press 'y' or 'x' to exit");
                            string addAgain = Console.ReadLine();
                            if (addAgain == "y")
                            {
                                goto AddAgain;
                            }
                            else if (addAgain == "x")
                            {
                                Console.Clear();
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Incorect response\n");
                            }

                        }


                        break;

                    case "2":
                        
                        ViewAgain:
                        ViewList();

                        while (true)
                        {
                            Console.WriteLine("To view the list again press 'y' or 'x' to exit");
                            string listAgain = Console.ReadLine();
                            if (listAgain == "y")
                            {
                                goto ViewAgain;
                            }
                            else if (listAgain == "x")
                            {
                                Console.Clear ();
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Incorect response\n");
                            }
                            
                        }
                        

                        break;

                    case "3":
                        
                        SearchAgain:
                        var searchresults = SearchByApplication(loginList);

                        while (true)
                        {
                            Console.WriteLine("To view the list again press 'y' or 'x' to exit");
                            string searchAgain = Console.ReadLine();
                            if (searchAgain == "y")
                            {
                                goto SearchAgain;
                            }
                            else if (searchAgain == "x")
                            {
                                Console.Clear();
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Incorect response\n");
                            }

                        }


                        break;

                    case "4":
                        LoadFromFile();

                        break;

                    case "5":
                        DeleteEntry();

                        break;//add case for deleting

                    case "6":
                        ExitProgram();

                        break;

                    default:
                        Console.Clear();
                        Console.WriteLine("Invalid Option, please try again\n");
                        break;
                }

            }

        }

        public static string EntryPassword()
        {
            //Will use the relative file path over the hardcoded method
            string pmFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PMinfo.csv");
            string entryPassword;

            using (StreamReader reader = new StreamReader(pmFilePath))
            {
                entryPassword = reader.ReadLine();
            }

            return entryPassword;

        }

        public static void ClearResetCount()
        {
            string clearResetCount;


        }
        public static void ClearData()
        {
            //enter code here to clear all data and to make the program close
        }
        public static void DeleteEntry()
        {
            while (true)
            {
                Console.WriteLine("Enter the code number of the entry you with to delete\nIf you want to go back to menu press 'x'\nIf you want to go to Search press 's'");
                string deleteEntry = Console.ReadLine();

                if (deleteEntry == "x") 
                {
                    Console.Clear();
                    ShowMenu();
                }
                else if (deleteEntry == "s") 
                {
                    Console.Clear();
                    var searchresults = SearchByApplication(loginList);
                }
                else
                {
                    int codeToDelete;
                    if (int.TryParse(deleteEntry, out codeToDelete))
                    {
                        var entryToDelete = loginList.FirstOrDefault(entry => entry.EntryNmber == codeToDelete);
                        if (entryToDelete != null)
                        {
                            // Remove the entry from the list
                            loginList.Remove(entryToDelete);

                            // Read all lines from the CSV file
                            List<string> lines = File.ReadAllLines(@"C:\Users\Conne\source\repos\Password Manager\LoginData.csv").ToList();

                            // Find the line corresponding to the entry to be deleted
                            string lineToDelete = lines.FirstOrDefault(line => line.StartsWith($"{entryToDelete.application},{entryToDelete.specialCase},{entryToDelete.email},{entryToDelete.userName},{entryToDelete.password}"));

                            if (lineToDelete != null)
                            {
                                // Remove the line from the list of lines
                                lines.Remove(lineToDelete);

                                // Write the modified lines back to the CSV file
                                File.WriteAllLines(@"C:\Users\Conne\source\repos\Password Manager\LoginData.csv", lines);
                            }
                            else
                            {
                                Console.WriteLine("Entry not found in the CSV file.");
                            }

                            Console.WriteLine("Entry deleted successfully.");
                            // You may choose to break the loop here if you want to exit after deletion
                        }
                        else
                        {
                            Console.WriteLine("Entry with the provided code number does not exist.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid code number or 'x' to go back to the menu.");
                    }
                }

            }

        }

       

        public static List<Login> GetLogin()   //add sevenzip and password
        {
            List<Login> LoginData = new List<Login>();

            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LoginData.csv");

            StreamReader reader = new StreamReader(filePath);

            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                string[] lineData = line.Split(",");

                Login login = new Login();

                login.application = lineData[0];
                login.specialCase = lineData[1];
                login.email = lineData[2];
                login.userName = lineData[3];
                login.password = lineData[4];

                LoginData.Add(login);
            }

            reader.Close();
            return LoginData;
        }

        public static Login AddLogin()
        {
            Login login = new Login();

            Console.WriteLine("Enter the the name of service");
            login.application = Console.ReadLine();

            Console.WriteLine("Any unique method required, if none enter NA\nFor example AT&T for Max");
            login.specialCase = Console.ReadLine();

            Console.WriteLine("Enter the email used for service");
            login.email = Console.ReadLine();

            Console.WriteLine("Enter the user name of the service");
            login.userName = Console.ReadLine();

            login.password = ValidatePassword();  //add one forcing a special character and uppercase letter

            

            Console.WriteLine("Login added. Press enter to return to the main menu.");
            Console.ReadLine();
            Console.Clear();   
            
            return login;
        }

        public static string ValidatePassword()
        {
            string password;

            while (true)
            {
                Console.WriteLine("Enter a password thats at least 8 characters long, one uppercase letter, and one special character");
                password = Console.ReadLine();
                
                while (!IsValidPassword(password))
                {
                    Console.WriteLine("Invalid password, please try again:\n");
                    password = Console.ReadLine();
                }

                Console.WriteLine("Password is valid");
                break;

            }
            return password;
        }

        static bool IsValidPassword(string password)
        {
            if (password.Length < 8)
            {
                return false;
            }

            bool hasUpperCase = false;
            bool hasSpecialChar = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) 
                {
                    hasUpperCase = true;
                }
                if (char.IsLetterOrDigit(c))
                {
                    hasSpecialChar = true;
                }
            }

            return hasUpperCase && hasSpecialChar;
        }



        public static void ViewList()
        {
            Console.Clear();

            if (loginList.Count == 0)
            {
                Console.WriteLine("Error: There are no logins in the list.\nPress enter to return to menu");
                Console.ReadLine();
                Console.Clear();
            }
            else
            {
                Console.WriteLine("All of the following services login data listed below:\n");
                foreach (Login login in loginList)
                {
                    Console.WriteLine(login.ToString());
                }
                Console.WriteLine("\nPress enter to return to the main menu");
                Console.ReadLine();
                Console.Clear();
            }
        }

        public static List<Login> SearchByApplication(List<Login> loginList)
        {
            Console.Clear();
            Console.WriteLine("Type the name of the service you are looking for below:");
            string searchApplication = Console.ReadLine().ToLower();

            var results = new List<Login>();
            foreach (var login in loginList)
            {
                if (login.application.ToLower().Contains(searchApplication))
                {
                    results.Add(login);
                }
            }

            // Display results
            if (results.Count == 0)
            {
                Console.WriteLine("No matches found.\nPress enter to return to the menu.");
            }
            else
            {
                Console.WriteLine("\nSearch results:");
                foreach (var login in results)
                {
                    Console.WriteLine(login.ToString());
                }
                Console.WriteLine("\nPress enter to return to the menu.");
            }
            Console.ReadLine();
            Console.Clear();

            return results;
        }

        public static List<Login> LoadFromFile()
        {

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Enter the path of the CSV file below to add to inventory or enter 'x' to leave\n\nMake sure the data have no errors or the filepath is correct\n\nMake sure there are no quotation marks when pasting\n\nFor example here is a filepath: C:\\Users\\Conne\\source\\repos\\18- Final\\ElectronicsInventory.csv\n");
                string filePath = Console.ReadLine();

                if (filePath == "x")
                {
                    break;
                }


                if (File.Exists(filePath))
                {
                    try
                    {
                        using (StreamReader reader = new StreamReader(filePath))
                        {
                            while (!reader.EndOfStream)
                            {
                                string line = reader.ReadLine();
                                string[] lineData = line.Split(',');

                                if (lineData.Length >= 5) // Ensure there are enough columns
                                {
                                    Login login = new Login
                                    {
                                        application = lineData[0],
                                        specialCase = lineData[1],
                                        email = lineData[2],
                                        userName = lineData[3],
                                        password = lineData[4]
                                    };

                                    loginList.Add(login);
                                }
                                else
                                {
                                    Console.WriteLine("Error: Incorrect data format in file.");
                                    break; // Exit reading loop if there's an error
                                }
                            }
                        }

                        Console.WriteLine("File successfully read and data added to the inventory.");
                        break; // Exit the while loop if the file is successfully read
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error reading file: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine("File path does not exist. Please try again.");
                }

                Console.WriteLine("Press Enter to try again.");
                Console.ReadLine();
            }

            return loginList;
        }

        public static void ExitProgram()
        {
            while (true)
            {
                Console.WriteLine("If you wish to save changes press 'y' or x if you don't wish to save progress ");
                string save = Console.ReadLine();

                if( save == "y")
                {
                    Console.Clear();
                    Console.WriteLine("Saving Progress...");
                    Thread.Sleep(3000);

                    // Specify the path for saving the inventory data
                    string LoginData = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LoginData.csv");
                    ;

                    // Write inventory data to CSV file
                    StreamWriter writer = new StreamWriter(LoginData);
                    foreach (Login login in loginList)
                    {
                        writer.WriteLine($"{login.application},{login.specialCase},{login.email},{login.userName},{login.password}");
                    }
                    writer.Close();

                    Console.WriteLine("Saved Succefully, press enter to continue");
                    Console.ReadLine();   //error here
                    Console.Clear();
                    break;
                }
                else if(save == "x")
                {
                    Console.Clear();
                    break;
                }
                else
                {
                    Console.WriteLine("Incorrect please try again");
                }
            }
            
            while (true)
            {
                Console.WriteLine("To exit program press 'y' or press 'x' to leave program");
                string exit = Console.ReadLine();

                if( exit == "y")
                {
                    Console.Clear();
                    Console.WriteLine("Exiting the program. Goodbye!");
                    Environment.Exit(0); // Terminates the application with exit code 0
                }
                else if (exit == "x")
                {
                    Console.Clear() ;
                    ShowMenu();
                    
                }

            }
           
            



        }





    }
}

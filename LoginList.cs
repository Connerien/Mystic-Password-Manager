using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Password_Manager
{
    internal class Login
    {
        private static int counter = 0;
        private int entryNumber;
        
        private string Application;
        private string SpecialCase;
        private string Email;
        private string UserName;
        private string Password;


        public Login()
        {
            counter++;
            entryNumber = counter;
        }
        
        public int EntryNmber
        {
            get { return entryNumber; }
        }

        public string application
        {
            get { return Application; }

            set { Application = value; }
        }

        public string specialCase
        {
            get { return SpecialCase; }

            set { SpecialCase = value; }
        }

        public string email
        {
            get { return Email; }

            set { Email = value; }
        }

        public string userName
        {
            get { return UserName; }

            set { UserName = value; }
        }

        public string password
        {
            get { return Password; }
            
            set { Password = value; }
        }

        public override string ToString()
        {
            return $"Code Number: {entryNumber}\nService: {application}\nSpecial Case: {specialCase}\nEmail: {email}\nUsername: {userName}\nPassword: {password}";
        }
    }
}

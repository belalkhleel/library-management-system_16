using library_management_system.logic.person;
using library_management_system.models.Person;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace library_management_system.logic.dashpord
{
    static internal class dashpordLogic
    {
        private static Person? user = null;
        private static List<String> defaultDashpord=new List<String> { "Login", "Exit" };
        private static List<String> adminDashpord = new List<String> { "Add New Member", "Browse Library", "Search for Items", "Logout" ,"Exit" };
        private static List<String> memberDashpord = new List<String> { "Browse Library", "Search for Items", "Logout", "Exit" };
        static private List<String> dashpordOptions = defaultDashpord;

        static public void dashboard()
        {
          while (true)
            {
                Console.WriteLine("===== Library Management System =====");
                foreach (String option in dashpordOptions)
                {
                    Console.WriteLine($"{dashpordOptions.IndexOf(option) + 1}. {option}");
                }
                int  intChoice = int.TryParse(Console.ReadLine()??"0", out intChoice) ? intChoice : 0;
                if(intChoice < 1 || intChoice > dashpordOptions.Count)
                {
                    Console.WriteLine("Invalid option selected. Please try again.");
                    continue;
                }
                String choice = dashpordOptions[intChoice - 1];
                if (choice == "Login")
                {
                   Login();

                }
                else if (choice == "Add New Member")
                {
                    // Add new member
                    addNewMember();

                }
                else if (choice == "Browse Library")
                {
                    Console.WriteLine("Browse Library selected.");
                    // Call browse library function here
                }
                else if (choice == "Search for Items")
                {
                    Console.WriteLine("Search for Items selected.");
                    // Call search function here
                }
                else if (choice == "Logout")
                {
                    Logout();
                }
                else if (choice == "Exit")
                {
                    Console.WriteLine("Exiting the program.");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option selected. Please try again.");
                    // Handle invalid input
                }
            }
        }

        static private void Login()
        {
            Console.WriteLine("Enter email:");
            string email = Console.ReadLine() ?? "";
            Console.WriteLine("Enter password:");
            string password = Console.ReadLine() ?? "";
            user = personLogic.Login(email, password);

            if (user!= null)
            {
                Console.WriteLine($"Login successful. Welcome, {user.Name}!");
                if(user.Role == RolePerson.Admin)
                {
                    dashpordOptions = adminDashpord;
                }
                else if (user.Role == RolePerson.Member)
                {
                    dashpordOptions = memberDashpord;
                }
                return;
            }
            else Console.WriteLine("Login failed. Please try again.");

        }

        static private void addNewMember()
        {
            Console.WriteLine("Enter name:");
            string name = Console.ReadLine() ?? "";
            Console.WriteLine("Enter email:");
            string email = Console.ReadLine() ?? "";
            Console.WriteLine("Enter password:");
            string password = Console.ReadLine() ?? "";
            personLogic.RegisterNewMember(name, email, password);
        }

        static private void Logout()
        {
            user = personLogic.Logout();
            dashpordOptions = defaultDashpord;
            Console.WriteLine("Logged out successfully.");
        }

    }
}

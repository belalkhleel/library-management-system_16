using library_management_system.models.Person;

namespace library_management_system
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Library Management System =====\r\n\r\n" +
                "1. Login\r\n" +
                "2. Register New Member\r\n" +
                "3. Browse Library\r\n" +
                "4. Search for Items\r\n" +
                "5. Exit");
            int choice = int.TryParse(Console.ReadLine(), out choice) ? choice : 0;

            Console.WriteLine("You selected option: " + choice);
            if (choice == 1)
            {
                Console.WriteLine("Enter email:");
                string email = Console.ReadLine();
                Console.WriteLine("Enter password:");
                string password = Console.ReadLine();

                Person member = new Member("1", "John Doe", email, password);

            }
            else if (choice == 2)
            {
                Console.WriteLine("Register New Member selected.");
                // Call register function here
            }
            else if (choice == 3)
            {
                Console.WriteLine("Browse Library selected.");
                // Call browse library function here
            }
            else if (choice == 4)
            {
                Console.WriteLine("Search for Items selected.");
                // Call search function here
            }
            else if (choice == 5)
            {
                Console.WriteLine("Exiting the program.");
                // Exit the program
            }
            else
            {
                Console.WriteLine("Invalid option selected. Please try again.");
                // Handle invalid input
            }
        }
    }
}

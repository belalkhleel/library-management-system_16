using library_management_system.models.Person;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace library_management_system.logic.person
{
   static internal class personLogic
    {

        static public List<Person> Users = new List<Person>();

      
        static personLogic(){
            Users.AddRange(
                new List<Person>
                {
                    new Admin("1", "Admin User", "admin@gmail.com", "admin123"),
                    new Member("2", "John Doe", "john@gmail.com", "john123") }
                );
        }
        public static Person? Login(String email, String password)
        {

            if(!Users.Exists(u => u.Email == email && u.Password == password))
            {
                Console.WriteLine("Invalid email or password.");
                return null;
            }
            else if(Users.Exists(u => u.Email == email && u.Password == password && u.Role == RolePerson.Admin))
            {
                return Users.Find(u => u.Email == email && u.Password == password && u.Role == RolePerson.Admin);
            }
            else if (Users.Exists(u => u.Email == email && u.Password == password && u.Role == RolePerson.Member))
            {
               
                return Users.Find(u => u.Email == email && u.Password == password && u.Role == RolePerson.Member);
            }
            Console.WriteLine("Login successful.");
            return null;
        }

        static public void RegisterNewMember(String name, String email, String password)
        {
            if (Users.Exists(u => u.Email != email))
            {
                Person newMember = new Member(Guid.NewGuid().ToString(), name, email, password);
                Users.Add(newMember);
                Console.WriteLine("New member added successfully.");
            }
            else
            {
                Console.WriteLine("Email already exists. Please use a different email.");
            }


        }

        static public Person ? Logout()
        {
            Console.WriteLine("Logging out...");

            return null;
            // Perform any necessary cleanup or session termination here
        }


    }
}

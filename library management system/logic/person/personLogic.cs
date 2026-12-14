using library_management_system.models.Person;
using System;
using System.Collections.Generic;
using System.Text;

namespace library_management_system.logic.person
{
   static internal class personLogic
    {

        static List<Person> Users = new List<Person>();

        static personLogic()
        {
            Users.AddRange<String,dynamic>(
                )
        }

        public static Person? Login(Person user)
        {
            
            if (User.Email == user.Email && User.Password == user.Password)
            {
                Console.WriteLine("Login successful.");
                if (User.Role == RolePerson.Admin)
                {
                    Console.WriteLine("Welcome, Admin!");
                    return new Admin(User.Id, User.Name, User.Email, User.Password);
                }
                else if (User.Role == RolePerson.Member)
                {
                    Console.WriteLine("Welcome, Member!");
                    return new Member(User.Id, User.Name, User.Email, User .Password);
                }
            }
            else
            {
                Console.WriteLine("Invalid email or password.");
                return null;
            }
            return null;
        }

    }
}

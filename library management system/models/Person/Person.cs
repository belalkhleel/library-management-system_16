using System;
using System.Collections.Generic;
using System.Text;

namespace library_management_system.models.Person
{
    enum RolePerson
    {
        Admin,
        Member
    }
    abstract internal class Person
    {
        public String Id { set; get; }
        public String Name { set; get; }
        public String Email { set; get; }
        public String Password { set; get; }
        public RolePerson Role { set; get; }

        public Person(String id, String name = "", String email = "", String password = "1234")
        {
            this.Id = id;
            this.Name = name;
            this.Email = email;
            this.Password = password;
            this.Role = RolePerson.Member;
        }


 
        public void registerNewMember(String name, String email, String password)
        {
            this.Name = name;
            this.Email = email;
            this.Password = password;
            this.Role = RolePerson.Member;
            Console.WriteLine("Registration successful.");
            
            // Call member dashboard function here
        }






    }
}

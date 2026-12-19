using System;
using System.Collections.Generic;
using System.Text;

namespace library_management_system.models.Person
{
    internal class Admin : Member
    {
        public Admin(String id, String name, String email, String password) : base(id, name, email, password)
        {
            this.Role = RolePerson.Admin;
        }
    }
}

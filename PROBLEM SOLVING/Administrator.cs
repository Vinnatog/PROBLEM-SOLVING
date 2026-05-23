using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserNameSpace
{
    public class Administrator : User
    {
        private string admin_name;


        public Administrator(string id, string pass, string name) : base(id, pass)
        {
            admin_name = name;
        }
        public void updatePassword(string newPassword)
        {
            user_password = newPassword;
        }
        public void updateAdminName(string name)
        {
            admin_name = name;
        }

    }
}

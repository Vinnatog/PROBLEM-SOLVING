using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserNameSpace
{
    public class User 
    {
        private string user_id;
        protected string user_password;


        public User(string id, string pass)
        {
            user_id = id;
            user_password = pass;
        }
        
        public string User_id
        {
            get { return user_id; }
            set { user_id = value; }
        }
        public string User_password
        {
            get { return user_password; }
            set { user_password = value; }
        }
        public bool Equals(string id, string pass)
        {
            if (id == user_id && pass == user_password)
            {
                return true;
            }
            else
            {
                return false;

            }
        }
            public void updatePassword(string newPassword)
        {
            user_password = newPassword;
        }
    }
    }

   

    




using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace STM_KhaiThac_AnNinh
{
    public class UserCollection : CollectionBase
    {
        // Constructor
        public UserCollection()
        {

        }

        public User this[int index]
        {
            get { return (User)InnerList[index]; }
        }

        // Add
        public void Add(User user)
        {
            InnerList.Add(user);
        }

        // Remove
        public void Remove(User user)
        {
            InnerList.Remove(user);
        }

        // Get User by it's login
        public User GetUserByLogin(string login)
        {
            foreach (User user in InnerList)
            {
                if (user.Login == login)
                {
                    return user;
                }
            }
            return null;
        }

        // Get User by it's Name
        public User GetUserByName(string name)
        {
            foreach (User user in InnerList)
            {
                if (user.Name == name)
                {
                    return user;
                }
            }
            return null;
        }
        // Get User by it's ID
        public User GetUserByID(int ID)
        {
            foreach (User user in InnerList)
            {
                if (user.ID == ID)
                {
                    return user;
                }
            }
            return null;
        }
        // Get user by it's login and it's password
        public User GetUser(string login, string password)
        {
            foreach (User user in InnerList)
            {
                if (user.Login == login && user.Password == password)
                {
                    return user;
                }
            }
            return null;
        }

        public User GetUserWeb(string webLogin, string webPassword)
        {
            foreach (User user in InnerList)
            {
                if (user.WebLogin == webLogin && user.WebPassword == webPassword)
                {
                    return user;
                }
            }
            return null;
        }
        // Get user admin
        public User GetUserAdmin()
        {
            foreach (User user in InnerList)
            {
                if (user.IdNhomUser == 0)
                {
                    return user;
                }
            }
            return null;
        }


    }
}

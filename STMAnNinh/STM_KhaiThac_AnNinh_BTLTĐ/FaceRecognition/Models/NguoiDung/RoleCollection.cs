using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace STM_KhaiThac_AnNinh.Models.NguoiDung
{
    public class RoleCollection : CollectionBase
    {
        // Constructor
        public RoleCollection()
        {

        }

        public Role this[int index]
        {
            get { return (Role)InnerList[index]; }
        }

        // Add
        public void Add(Role user)
        {
            InnerList.Add(user);
        }

        // Remove
        public void Remove(Role user)
        {
            InnerList.Remove(user);
        }

        // Get User by it's Name
        public Role GetRoleByName(string name)
        {
            foreach (Role user in InnerList)
            {
                if (user.RoleName == name)
                {
                    return user;
                }
            }
            return null;
        }
        // Get User by it's ID
        public Role GetRoleById(int ID)
        {
            foreach (Role user in InnerList)
            {
                if (user.ID == ID)
                {
                    return user;
                }
            }
            return null;
        }
    }
}

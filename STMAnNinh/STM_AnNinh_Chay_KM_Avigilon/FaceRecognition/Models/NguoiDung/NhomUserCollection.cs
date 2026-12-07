using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace STM_AnNinh.Models.NguoiDung
{
    public class NhomUserCollection : CollectionBase
    {
        // Constructor
        public NhomUserCollection()
        {

        }

        public NhomUser this[int index]
        {
            get { return (NhomUser)InnerList[index]; }
        }

        // Add
        public void Add(NhomUser user)
        {
            InnerList.Add(user);
        }

        // Remove
        public void Remove(NhomUser user)
        {
            InnerList.Remove(user);
        }

        // Get User by it's Name
        public NhomUser GetNhomUserByName(string name)
        {
            foreach (NhomUser user in InnerList)
            {
                if (user.TenNhom == name)
                {
                    return user;
                }
            }
            return null;
        }
        // Get User by it's ID
        public NhomUser GetNhomUserByID(int ID)
        {
            foreach (NhomUser user in InnerList)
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

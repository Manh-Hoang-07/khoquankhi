using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace STM_KhaiThac_AnNinh.Models.DoiTuong
{
    public class LichMoCuaCollection : CollectionBase
    {
        // contructor
        public LichMoCuaCollection()
        {

        }

        public LichMoCua this[int index]
        {
            get { return (LichMoCua)InnerList[index]; }
        }

        // Add
        public void Add(LichMoCua theKhach)
        {
            InnerList.Add(theKhach);
        }

        // Remove
        public void Remove(LichMoCua theKhach)
        {
            InnerList.Remove(theKhach);
        }

        // Get ticket by it's id
        public LichMoCua GetLichMoCuaByID(Int64 id)
        {
            foreach (LichMoCua ticket in InnerList)
            {
                if (ticket.ID == id)
                {
                    return ticket;
                }
            }
            return null;
        }

        // Get ticket by it's name
        public LichMoCua GetLichMoCuaByTenLich(string name)
        {
            foreach (LichMoCua theKhach in InnerList)
            {
                if (theKhach.TenLich == name)
                {
                    return theKhach;
                }
            }
            return null;
        }
    }
}

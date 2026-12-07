using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace STM_KhaiThac_AnNinh.Models.DoiTuong
{
    public class NhanVienCollection : CollectionBase
    {
        // contructor
        public NhanVienCollection()
        {

        }

        public NhanVien this[int index]
        {
            get { return (NhanVien)InnerList[index]; }
        }

        // Add
        public void Add(NhanVien theKhach)
        {
            InnerList.Add(theKhach);
        }

        // Remove
        public void Remove(NhanVien theKhach)
        {
            InnerList.Remove(theKhach);
        }

        public NhanVien GetNhanVienByMSNV(string msnv)
        {
            if (!string.IsNullOrEmpty(msnv))
            {
                foreach (NhanVien ticket in InnerList)
                {
                    if (ticket.MaSoNhanVien == msnv)
                    {
                        return ticket;
                    }
                }
            }
            return null;
        }
        // Get ticket by it's id
        public NhanVien GetNhanVienByID(Int64 id)
        {
            foreach (NhanVien ticket in InnerList)
            {
                if (ticket.ID == id)
                {
                    return ticket;
                }
            }
            return null;
        }

        // Get ticket by it's name
        public NhanVien GetNhanVienByName(string name)
        {
            foreach (NhanVien theKhach in InnerList)
            {
                if (theKhach.HoTen == name)
                {
                    return theKhach;
                }
            }
            return null;
        }
        public NhanVien GetNhanVienByBienSo(string name)
        {
            foreach (NhanVien theKhach in InnerList)
            {
                if (theKhach.BienSo == name)
                {
                    return theKhach;
                }
            }
            return null;
        }
        public NhanVien GetNhanVienByADAcount(string adAcount)
        {
            foreach (NhanVien theKhach in InnerList)
            {
                if (theKhach.ADAcount == adAcount)
                {
                    return theKhach;
                }
            }
            return null;
        }
    }
}

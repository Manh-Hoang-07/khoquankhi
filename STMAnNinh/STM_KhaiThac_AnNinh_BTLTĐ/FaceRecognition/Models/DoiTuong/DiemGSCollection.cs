using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace STM_KhaiThac_AnNinh.Models.DoiTuong
{
    public class DiemGSCollection : CollectionBase
    {
        // Constructor
        public DiemGSCollection()
        {

        }

        public DiemGS this[int index]
        {
            get { return (DiemGS)InnerList[index]; }
        }

        // Add
        public void Add(DiemGS diemGiamSat)
        {
            InnerList.Add(diemGiamSat);
        }

        // Remove
        public void Remove(DiemGS diemGiamSat)
        {
            InnerList.Remove(diemGiamSat);
        }

        // Get DiemGiamSat by it's ID
        public DiemGS GetDiemGiamSatByID(int id)
        {
            foreach (DiemGS diemGiamSat in InnerList)
            {
                if (diemGiamSat.ID == id)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }

        public DiemGS GetDiemGiamSatByMaSoDiemGS(Int64 masoDiemGS)
        {
            foreach (DiemGS diemGiamSat in InnerList)
            {
                if (diemGiamSat.MaSoDiemGS == masoDiemGS)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }

        public DiemGS GetDiemGiamSatByTenDiemGS(string tenDiemGS)
        {
            foreach (DiemGS diemGiamSat in InnerList)
            {
                if (diemGiamSat.TenDiemGS == tenDiemGS)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }
    }
}

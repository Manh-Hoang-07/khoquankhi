using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace STM_KhaiThac_AnNinh.Models.DoiTuong
{
    public class DiemGiamSatCollection : CollectionBase
    {
        // Constructor
        public DiemGiamSatCollection()
        {

        }

        public DiemGiamSat this[int index]
        {
            get { return (DiemGiamSat)InnerList[index]; }
        }

        // Add
        public void Add(DiemGiamSat diemGiamSat)
        {
            InnerList.Add(diemGiamSat);
        }

        // Remove
        public void Remove(DiemGiamSat diemGiamSat)
        {
            InnerList.Remove(diemGiamSat);
        }

        // Get DiemGiamSat by it's ID
        public DiemGiamSat GetDiemGiamSatByID(int id)
        {
            foreach (DiemGiamSat diemGiamSat in InnerList)
            {
                if (diemGiamSat.ID == id)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }
        public DiemGiamSat GetDiemGiamSatByMaSoDiemGS(Int64 masoDiemGS)
        {
            foreach (DiemGiamSat diemGiamSat in InnerList)
            {
                if (diemGiamSat.MaSoDiemGS == masoDiemGS)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }
        public DiemGiamSat GetDiemGiamSatByMoTaDiemGS(string motaDiemGS)
        {
            foreach (DiemGiamSat diemGiamSat in InnerList)
            {
                if (diemGiamSat.MoTaDiemGS == motaDiemGS)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using STM_CanhBao.Core.Common;

namespace STM_CanhBao.Models.Domain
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

        // Get user by Ma so diem va ma so huong
        public DiemGiamSat GetDiemGiamSatByMaSo(TenLoaiGiamSat tenLoaiGiamSat, int MaSoDiemGS, int MaSoHuongGS)
        {
            foreach (DiemGiamSat diemGiamSat in InnerList)
            {
                if (diemGiamSat.LoaiGiamSat == tenLoaiGiamSat && diemGiamSat.MaSoDiemGS == MaSoDiemGS && diemGiamSat.MaSoHuongGS == MaSoHuongGS)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }
        // Get user by Ma so diem va ma so huong
        public DiemGiamSat GetDiemGiamSatByMaSo(TenLoaiGiamSat tenLoaiGiamSat, int MaSoDiemGS)
        {
            foreach (DiemGiamSat diemGiamSat in InnerList)
            {
                if (diemGiamSat.LoaiGiamSat == tenLoaiGiamSat && diemGiamSat.MaSoDiemGS == MaSoDiemGS)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }
        // Get user by MoTa diem va MoTa huong
        public DiemGiamSat GetDiemGiamSatByMoTa(TenLoaiGiamSat tenLoaiGiamSat, string MoTaDiemGS, string MoTaHuongGS)
        {
            foreach (DiemGiamSat diemGiamSat in InnerList)
            {
                if (diemGiamSat.LoaiGiamSat == tenLoaiGiamSat && diemGiamSat.MoTaDiemGS == MoTaDiemGS && diemGiamSat.MoTaHuongGS == MoTaHuongGS)
                {
                    return diemGiamSat;
                }
            }            
            return null;
        }
        // Get user by MoTa diem
        public DiemGiamSat GetDiemGiamSatByMoTa(TenLoaiGiamSat tenLoaiGiamSat, string MoTaDiemGS)
        {
            foreach (DiemGiamSat diemGiamSat in InnerList)
            {
                if (diemGiamSat.LoaiGiamSat == tenLoaiGiamSat && diemGiamSat.MoTaDiemGS == MoTaDiemGS)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }
    }
}

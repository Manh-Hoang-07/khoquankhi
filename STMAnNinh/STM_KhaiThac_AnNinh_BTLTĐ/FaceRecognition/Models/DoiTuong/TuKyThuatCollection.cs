using Nest;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM_KhaiThac_AnNinh.Models.DoiTuong
{
    public class TuKyThuatCollection : CollectionBase
    {
        // Constructor
        public TuKyThuatCollection()
        {

        }

        public TuKyThuatObject this[int index]
        {
            get { return (TuKyThuatObject)InnerList[index]; }
        }

        // Add
        public void Add(TuKyThuatObject diemGiamSat)
        {
            InnerList.Add(diemGiamSat);
        }

        // Remove
        public void Remove(TuKyThuatObject diemGiamSat)
        {
            InnerList.Remove(diemGiamSat);
        }

        // Get DiemGiamSat by it's ID
        public TuKyThuatObject GetTuKyThuatByID(int id)
        {
            foreach (TuKyThuatObject diemGiamSat in InnerList)
            {
                if (diemGiamSat.ID == id)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }

        public TuKyThuatObject GetTuKyThuatByViTri(string ViTri)
        {
            foreach (TuKyThuatObject diemGiamSat in InnerList)
            {
                if (diemGiamSat.ViTri == ViTri)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }
    }

    public class MayTinhCollection : CollectionBase
    {
        // Constructor
        public MayTinhCollection()
        {

        }

        public MayTinhObject this[int index]
        {
            get { return (MayTinhObject)InnerList[index]; }
        }

        // Add
        public void Add(MayTinhObject diemGiamSat)
        {
            InnerList.Add(diemGiamSat);
        }

        // Remove
        public void Remove(MayTinhObject diemGiamSat)
        {
            InnerList.Remove(diemGiamSat);
        }

        // Get DiemGiamSat by it's ID
        public MayTinhObject GetMayTinhByID(int id)
        {
            foreach (MayTinhObject diemGiamSat in InnerList)
            {
                if (diemGiamSat.ID == id)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }

        public MayTinhObject GetMayTinhByIPMayTinh(string ipMayTinh)
        {
            foreach (MayTinhObject diemGiamSat in InnerList)
            {
                if (diemGiamSat.IPMayTinh == ipMayTinh)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }
        public MayTinhObject GetMayTinhByTenMayTinh(string tenMayTinh)
        {
            foreach (MayTinhObject diemGiamSat in InnerList)
            {
                if (diemGiamSat.TenMayTinh == tenMayTinh)
                {
                    return diemGiamSat;
                }
            }
            return null;
        }
    }
}

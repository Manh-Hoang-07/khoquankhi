using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace STM_AnNinh.Models
{
    public class JsonAnhKhuonMat
    {
        // constructor
        public JsonAnhKhuonMat()
        {
            fileAnh = "";
            anhChinh = false;
        }
        public string fileAnh { get; set; }
        public bool anhChinh { get; set; }
    }

    public class JsonLuaChonCamera
    {
        // constructor
        public JsonLuaChonCamera()
        {
            isCam1 = false;
            isCam2 = false;
            isCam3 = false;
            isCam4 = false;
            isCam5 = false;
            isCam6 = false;
            isCam7 = false;
            isCam8 = false;
            isCam9 = false;
            isCam10 = false;

            chonIO1 = -1;
            chonIO2 = -1;
            chonIO3 = -1;
            chonIO4 = -1;
            chonIO5 = -1;
            chonIO6 = -1;
            chonIO7 = -1;
            chonIO8 = -1;
            chonIO9 = -1;
            chonIO10 = -1;

            ioDauRaDieuKhien1 = -1;
            ioDauRaDieuKhien2 = -1;
            ioDauRaDieuKhien3 = -1;
            ioDauRaDieuKhien4 = -1;
            ioDauRaDieuKhien5 = -1;
            ioDauRaDieuKhien6 = -1;
            ioDauRaDieuKhien7 = -1;
            ioDauRaDieuKhien8 = -1;
            ioDauRaDieuKhien9 = -1;
            ioDauRaDieuKhien10 = -1;

        }

        public bool isCam1 { get; set; }
        public bool isCam2 { get; set; }
        public bool isCam3 { get; set; }
        public bool isCam4 { get; set; }
        public bool isCam5 { get; set; }
        public bool isCam6 { get; set; }
        public bool isCam7 { get; set; }
        public bool isCam8 { get; set; }
        public bool isCam9 { get; set; }
        public bool isCam10 { get; set; }

        public int chonIO1 { get; set; }
        public int chonIO2 { get; set; }
        public int chonIO3 { get; set; }
        public int chonIO4 { get; set; }
        public int chonIO5 { get; set; }
        public int chonIO6 { get; set; }
        public int chonIO7 { get; set; }
        public int chonIO8 { get; set; }
        public int chonIO9 { get; set; }
        public int chonIO10 { get; set; }

        public int ioDauRaDieuKhien1 { get; set; }
        public int ioDauRaDieuKhien2 { get; set; }
        public int ioDauRaDieuKhien3 { get; set; }
        public int ioDauRaDieuKhien4 { get; set; }
        public int ioDauRaDieuKhien5 { get; set; }
        public int ioDauRaDieuKhien6 { get; set; }
        public int ioDauRaDieuKhien7 { get; set; }
        public int ioDauRaDieuKhien8 { get; set; }
        public int ioDauRaDieuKhien9 { get; set; }
        public int ioDauRaDieuKhien10 { get; set; }


    }

    public class JsonLuaChonIODevice
    {
        // constructor
        public JsonLuaChonIODevice()
        {
            isIO1 = false;
            isIO2 = false;
            isIO3 = false;
            isIO4 = false;
            isIO5 = false;
            isIO6 = false;
            isIO7 = false;
            isIO8 = false;
            isIO9 = false;
            isIO10 = false;

        }

        public bool isIO1 { get; set; }
        public bool isIO2 { get; set; }
        public bool isIO3 { get; set; }
        public bool isIO4 { get; set; }
        public bool isIO5 { get; set; }
        public bool isIO6 { get; set; }
        public bool isIO7 { get; set; }
        public bool isIO8 { get; set; }
        public bool isIO9 { get; set; }
        public bool isIO10 { get; set; }

    }

    public class JsonLichMoCua
    {
        // constructor
        public JsonLichMoCua()
        {
            dateTimeFrom = "";
            dateTimeTo = "";
        }
        public string dateTimeFrom { get; set; }
        public string dateTimeTo { get; set; }
    }

    public class SuaTenThongTin
    {
        // constructor
        public SuaTenThongTin()
        {
            tenCu = "";
            tenMoi = "";
        }
        public string tenCu { get; set; }
        public string tenMoi { get; set; }
    }

    public class ToaDo
    {
        // Constructor
        public ToaDo()
        {
            x = -1;
            y = -1;
            w = -1;
            h = -1;
            score = 0;
            fileanh = "";
            sex = "";
            age = 0;
            isMatTrucDien = false;
        }

        public int x { get; set; }
        public int y { get; set; }
        public int w { get; set; }
        public int h { get; set; }
        public double score { get; set; }
        public string fileanh { get; set; }
        public string sex { get; set; }
        public int age { get; set; }
        public bool isMatTrucDien { get; set; }
    }

    public class ListDateTimeTimKiem
    {
        // constructor
        public ListDateTimeTimKiem()
        {
            dateTimeFrom = DateTime.Now;
            dateTimeTo = DateTime.Now;
        }

        public DateTime dateTimeFrom { get; set; }
        public DateTime dateTimeTo { get; set; }
    }
}

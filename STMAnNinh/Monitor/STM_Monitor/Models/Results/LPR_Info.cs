using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;

namespace STM_Monitor.Models.Results
{
    public class LPR_Info
    {
        // constructor
        public LPR_Info()
        {

        }

        public string cmd = "";
        public DateTime[] eventDateTimes = null;
        public string clientIP = "";

        public string[] imagePaths = null;
        public Bitmap[] images = null;
        public Bitmap[] plateImages = null;
        public string[] plateNumbers = null;
        public int[] recognizeTimes = null;


        public bool[] isRecognizes = null;
    }
}

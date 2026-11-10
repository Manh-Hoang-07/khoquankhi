using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace STM_AnNinh
{
    public class DiskInfomation
    {
        [DllImport("kernel32")]

        public static extern int GetDiskFreeSpace(

        string lpRootPathName,

        out int lpSectorsPerCluster,

        out int lpBytesPerSector,

        out int lpNumberOfFreeClusters,

        out int lpTotalNumberOfClusters

        );

        [DllImport("kernel32")]

        public static extern int GetDiskFreeSpaceEx(

        string lpDirectoryName,

        ref long lpFreeBytesAvailable,

        ref long lpTotalNumberOfBytes,

        ref long lpTotalNumberOfFreeBytes

        );

        public void GetFree(ref double lpFreeGBsAvailable, ref double lpTotalNumberOfGBs)
        {
            long lpFreeBytesAvailable = 0;

            long lpTotalNumberOfBytes = 0;

            long lpTotalNumberOfFreeBytes = 0;

            int bRC = GetDiskFreeSpaceEx(Configuration.imageFolder, ref lpFreeBytesAvailable, ref

            lpTotalNumberOfBytes, ref lpTotalNumberOfFreeBytes);

            lpFreeGBsAvailable = ConvertBytesToGigabytes(lpFreeBytesAvailable);
            lpTotalNumberOfGBs = ConvertBytesToGigabytes(lpTotalNumberOfBytes);
        }
        double ConvertBytesToGigabytes(long bytes)
        {
            return (double)bytes / (1024 * 1024 * 1024);
        }
    }
}

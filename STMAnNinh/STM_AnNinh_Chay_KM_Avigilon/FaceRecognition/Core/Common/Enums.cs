using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace STM_AnNinh.Core.Common
{
    public enum LaneDirectionType
    {
        IN = 0,
        OUT = 1
    }

    // Get Lane Direction Type
    public class LaneDirectionTypes
    {
        public static LaneDirectionType GetType(string laneDirectionType)
        {
            return (LaneDirectionType)Enum.Parse(typeof(LaneDirectionType), laneDirectionType, true);
        }

        public static LaneDirectionType GetType(int index)
        {
            return (LaneDirectionType)index;
        }

        public static string GetVNString(LaneDirectionType laneDirectionType)
        {
            if (laneDirectionType == LaneDirectionType.IN)
                return "VÀO";
            else
                return "RA";
        }

        public static string GetVNString(string laneDirectionTypeString)
        {
            if (laneDirectionTypeString == "IN")
                return "VÀO";
            else
                return "RA";
        }
    }






















}


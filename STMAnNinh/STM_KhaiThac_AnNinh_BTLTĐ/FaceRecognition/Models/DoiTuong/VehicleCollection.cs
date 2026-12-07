using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace STM_KhaiThac_AnNinh.Models.DoiTuong
{
    public class VehicleCollection : CollectionBase
    {
        // constructor
        public VehicleCollection()
        {

        }

        public Vehicle this[int index]
        {
            get { return (Vehicle)InnerList[index]; }
        }

        // Add
        public void Add(Vehicle vehicle)
        {
            InnerList.Add(vehicle);
        }

        // Remove
        public void Remove(Vehicle vehicle)
        {
            InnerList.Remove(vehicle);
        }

        // Get Vehicle by it's ID
        public Vehicle GetVehicleByID(int id)
        {
            foreach (Vehicle vehicle in InnerList)
            {
                if (vehicle.ID == id)
                {
                    return vehicle;
                }
            }
            return null;
        }

        // Get Vehicle by it's plate number
        public Vehicle GetVehicleByPlateNumber(string plateNumber)
        {
            foreach (Vehicle vehicle in InnerList)
            {
                if (vehicle.PlateNumber == plateNumber)
                {
                    return vehicle;
                }
            }
            return null;
        }
    }
}

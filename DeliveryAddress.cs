using System;
using System.Collections.Generic;
using System.Text;

namespace Session06Task
{
    #region 1. Create a DeliveryAddress struct with:-
    //• City of type string.
    //• Street of type string.
    //• BuildingNumber of type int.
    //• A constructor that initializes all fields.
    //• A GetFullAddress() method that returns the complete address as one string.
    //Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that
    //the original did not change.

    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;

        }

        public string GetFullAddress()
        {
            return $"{City}, {Street}, {BuildingNumber}";
        }



    }


    #endregion

}

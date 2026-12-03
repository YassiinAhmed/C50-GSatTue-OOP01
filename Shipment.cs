using System;
using System.Collections.Generic;
using System.Text;

namespace Session06Task
{
    
    #region 2.Ceate a Shipment struct
    //The struct should contain the following private fields:
    //● TrackingCode
    //● Description
    //● Weight
    //● DeliveryFee

    //It should also contain a public property:
    //● Destination(DeliveryAddress)


    //Apply proper encapsulation using public properties with the following validation rules:
    //● TrackingCode cannot be null, empty, or whitespace.
    //● Description cannot be null, empty, or whitespace.
    //● Weight must be greater than 0.
    //● DeliveryFee must be greater than 0.
    //● If an invalid value is assigned, keep the previous valid value.


    //Add the following properties:
    //● TrackingCode: read-only from outside the struct.
    //● Description: read/write property with validation.
    //● Weight: read/write property with validation.
    //● DeliveryFee: public getter and private setter.
    //● Destination: public read/write property.
    //● EstimatedCost: a calculated property that returns: DeliveryFee + (Weight × 5)
    //The EstimatedCost value must be calculated when requested and must not be stored in a separate field


    public struct Shipment{
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;

       

        public string TrackingCode
        {
            get { 
                return trackingCode; 
            }
          private set {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }

        public string Description
        {
            get
            {
                return description; 
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;

                }
            }
        }
        public double Weight { get { return weight; }
            set {
                     if(value > 0)
                     {
                      weight = value;
                     } 
             } 
        }
        public decimal DeliveryFee{ 
            get { return deliveryFee; }
            private set 
            {
                if (value > 0)
                {
                    deliveryFee= value;

                }
            
            }
        }
        public DeliveryAddress Destination { get; set; }
        public decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }

        #region 2. Add constructor overloading to Shipment:
        //• The first constructor receives only trackingCode.
        //• The first constructor uses default values: Description = "Unknown", Weight = 1, DeliveryFee = 50, and a
        //default destination.
        //• The second constructor receives trackingCode, description, weight, deliveryFee, and destination.
        //• Each constructor must initialize the object with valid data


        public Shipment(string trackingcode)
        {
            trackingCode = trackingcode;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = default;
        }



        public Shipment(string trackingcode, string descrip, double weightt, decimal deliveryFees, DeliveryAddress dest)
        {
            trackingCode = trackingcode;
            description = descrip;
            weight = weightt;
            deliveryFee = deliveryFees;
            Destination = dest;
        }

        #endregion




        #region 3. Add the following methods to Shipment:
        //• UpdateDeliveryFee(decimal newFee) : updates the fee only when newFee is greater than 0.
        //• PrintShipment() : prints all shipment information, including the estimated cost.

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

       
        public void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight);
            Console.WriteLine("Delivery Fee: " + DeliveryFee);
            Console.WriteLine("Destination: " + Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost);
        }


        #endregion


    }







    #endregion

}

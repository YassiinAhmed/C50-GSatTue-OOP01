using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Security.Principal;

namespace Session06Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            // Question 1

            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            // Answer : Modifying the copy doesn't affect the original variable because a struct is a Value Type.
            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            // Answer: Modifying the object through one variable affects the other because a class is a Reference Type.
            #endregion
            #region Question 2
            //Question 2

            //a) a) Identify at least three problems with this design from an encapsulation perspective.
            // Answer:-

            // All fields are public, so they can be accessed and modified directly.
            //There is no validation for Description.
            //Weight can accept negative or zero values.
            //DeliveryFee can accept negative or invalid values.
            //The design violates Encapsulation.

            //b) b) How can private fields and public properties improve this design?
            // Answer:-

            //Private fields prevent direct access from outside the struct
            //Public properties control access to the fields.
            //Properties allow validation before assigning values.
            //Invalid values can be rejected while keeping the previous valid value.

            #endregion
            #region Part 02 : Practical Smart Delivery Management System
            #region 1. Create a DeliveryAddress struct with:-
            //• City of type string.
            //• Street of type string.
            //• BuildingNumber of type int.
            //• A constructor that initializes all fields.
            //• A GetFullAddress() method that returns the complete address as one string.
            //Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that
            //the original did not change.
            //DeliveryAddress deliveryAddress1 = new DeliveryAddress("Cairo","Merghany", 144);


            //DeliveryAddress deliveryAddress2 = deliveryAddress1;
            //deliveryAddress2.City = "Alex";
            //Console.WriteLine(deliveryAddress1.GetFullAddress()); // Cairo, Merghany, 144

            //Console.WriteLine(deliveryAddress2.GetFullAddress()); // Alex, Merghany, 144

            #endregion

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


    #endregion
    #endregion

}
    }
}

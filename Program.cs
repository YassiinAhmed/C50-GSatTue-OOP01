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


        }
    }
}

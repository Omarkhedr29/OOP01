using System.Security.Principal;

namespace OOP01
{
    internal class Program
    {
        static void Main()
        {
            //Part 01 : Theoretical Questions

            #region Question01
            // a)	 What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            // sol : If the copy is modified, it does not affect the original variable. This is because the two variables are independent of each other after the copy operation because DeliveryAddress is a value type

            // b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            // sol : If one variable modifies the object, the other variable will see the change because both variables refer to the same object in memory since Customer is a reference type
            #endregion

            #region Question02
            //a) Identify at least three problems with this design from an encapsulation perspective.
            // sol : 1 - No Validation: Anyone can assign invalid values
            //       2 - No Data Protection: Fields are public, meaning they can be modified directly from anywhere
            //       3 - No Read-Only Option: You cannot make these fields read-only for outside code

            //b) How can private fields and public properties improve this design?
            // sol : Enable Validation (get) - Data Hiding (private) - Read-Only Access (set)
            #endregion


        }
    }
}

using Microsoft.VisualBasic;
using OOP01.Struct;
using System.Diagnostics;
using System.Net;
using System.Security.Principal;
using System.Threading.Channels;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

            //Part 02 : Practical

            //User Story: You are building a simple Smart Delivery Management System for a delivery company.The system man - ages shipment data, delivery addresses, prices, and shipment searching.Build it as a Console Application that reads data from the user and prints shipment information.

            //What you need to build :

            #region DeliveryAddress
            //1.Create a DeliveryAddress struct with :
            //  •	City of type string.
            //  •	Street of type string.
            //  •	BuildingNumber of type int.
            //  •	A constructor that initializes all fields.
            //  •	A GetFullAddress() method that returns the complete address as one string.
            //Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that the original did not change.

            //DeliveryAddress myAddress01 = new DeliveryAddress("New York", "5th Avenue", 123);
            //DeliveryAddress myAddress02 = myAddress01;
            //myAddress01.city = "kafr El Sheikh";
            //myAddress02.street = "1st Street";
            //myAddress02.buildingNumber = 456;
            //Console.WriteLine("Original Address: " + myAddress01.GetFullAddress());
            //Console.WriteLine("Copied Address: " + myAddress02.GetFullAddress());
            #endregion


        }
    }
}

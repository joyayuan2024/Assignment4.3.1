// Write a program in C# Sharp to calculate and print the Electricity bill of a given customer.
// The customer id, name and KWh (units) consumed by the user should be input from the keyboard and display the total amount to pay to the customer.
// The formula is as follows:
// Unit Charge/unit up to 199 @1.20/unit
// 200 and above but less than 400 @1.50/unit
// 400 and above but less than 600 @1.80/unit
// 600 and above @2.00/unit
// If bill exceeds $ 400 then a surcharge of 15% will be charged.
// Test Data : 1001 James 800
// Expected Output : Customer IDNO :1001 C
// ustomer Name :James unit Consumed :800 Amount Charges @$ 2.00 per unit : 1600.00 Surcharge Amount : 240.00 Net Amount Paid By the Customer : 1840.00

using System;
using System.Runtime.ExceptionServices;

class ElectricityBill
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter customer ID: ");
        int customerId = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter customer name: ");
        string customerName = Console.ReadLine();
        Console.WriteLine("Enter unit consumed: ");
        int units = Convert.ToInt32(Console.ReadLine());

        double chargePerUnit;
        double maxTier1 = 199 * 1.2;
        double maxTier2 = 200 * 1.5 + maxTier1;
        double maxTier3 = 200 * 1.8 + maxTier1 + maxTier2;
        double amountCharges, surcharge = 0, netAmount;

        // Calculate amount charges based on charge per unit
        if (units < 200)
        {
            chargePerUnit = 1.2;
            amountCharges = units * chargePerUnit;
        }

        else if (units >= 200 && units < 400)
        {
            chargePerUnit = 1.5;
            amountCharges = units * chargePerUnit + maxTier1;
        }

        else if (units >= 400 && units < 600)
        { 
            chargePerUnit = 1.8;
            amountCharges = units * chargePerUnit + maxTier2;
        }
        else
        { chargePerUnit = 2.0;
            amountCharges = units * chargePerUnit + maxTier1 + maxTier3;
        }

        // Calculate total
        amountCharges = units * chargePerUnit;

        if (amountCharges > 400)
            surcharge = amountCharges * 0.15;

        netAmount = amountCharges + surcharge;

        // Output
        Console.WriteLine("\nCustomer ID No.: {0}", customerId);
        Console.WriteLine("Customer name: {0}", customerName);
        Console.WriteLine("Units consumed: {0}", units);
        Console.WriteLine("Amount Charges @${0:F2} per unit: {1:F2}", chargePerUnit, amountCharges);
        Console.WriteLine("Surcharge Amount: {0:F2}", surcharge);
        Console.WriteLine("Net Amount Paid By the Customer: {0:F2}", netAmount);
    }
};
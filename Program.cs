using Mission03Assignment;
using System;
using System.Collections.Generic;

internal class Program
{
    private static void Main(string[] args)
    {
        string menuInput;
        List<FoodItem> foodList = new List<FoodItem>();

        while (true)
        {
            //Print the menu out and grab response
            menuInput = printMenuGrabResponse();

            //Add food items
            if (menuInput == "1")
            {
                addFoodItems(foodList);
            }

            //Delete food items
            if (menuInput == "2")
            {
                deleteFoodItems(foodList);
            }

            //Print list of current food items
            if (menuInput == "3")
            {
                printListOfFoodItems(foodList);
            }

            //Exit the program
            if (menuInput == "4")
            {
                break;
            }
        }

    }

    public static string printMenuGrabResponse() {
        while (true)
        {
            Console.WriteLine("\n1. Add Food Items\n2. Delete Food Items\n3. Print List of Current Food Items\n4. Exit the Program");
            string menuInput = Console.ReadLine();

            //validation
            if (menuInput == "1" || menuInput == "2" || menuInput == "3" || menuInput == "4")
            {
                return menuInput;
            }
            else
            {
                Console.WriteLine("Invalid Input. Please try again!\n");
            }
        }

    }

    public static void addFoodItems(List<FoodItem> foodList) {
        string invalidReason;

        while (true){
            invalidReason = "";
            Console.WriteLine("\nEnter the name of the food item: ");
            string itemName = Console.ReadLine();

            Console.WriteLine("Enter the category for " + itemName + ": ");
            string itemCategory = Console.ReadLine();

            Console.WriteLine("Enter the quantity for " + itemName + ": ");
            string itemQuantityStr = Console.ReadLine();
            //validating its a number
            if (!int.TryParse(itemQuantityStr, out int itemQuantity))
            {
                invalidReason = "Please select a number.";
                goto InvalidInputLabel;
            }
            else {
                //making sure it's positive
                if (int.Parse(itemQuantityStr) <= 0) {
                    invalidReason = "Please select a positive number.";
                    goto InvalidInputLabel;
                }
            }

            Console.WriteLine("Enter the expiration date for " + itemName + " (YYYY-MM-DD): ");
            string itemExpirationStr = Console.ReadLine();
            //validating its a correct date (in the expected format)
            if (!DateTime.TryParse(itemExpirationStr, out DateTime itemExpiration)) {
                invalidReason = "Please select a valid date in the (YYYY-MM-DD) format.";
                goto InvalidInputLabel;
            }

            //worked
            Console.WriteLine("\n" + itemName + " added successfully!");
            FoodItem fi = new FoodItem(itemName, itemCategory, itemQuantity, itemExpiration);
            foodList.Add(fi);
            break;


            //didn't work
            InvalidInputLabel:
            Console.WriteLine("Invalid Input - " + invalidReason);

        }
    }

    public static void deleteFoodItems(List<FoodItem> foodList)
    {

        while (true)
        {
            //print available options
            Console.WriteLine("\nAll Food Items:");
            Console.WriteLine("Enter the number of the item you would like to delete. Enter 0/nothing to exit without deleting");
            for (int i = 0; i < foodList.Count; i++)
            {
                Console.WriteLine((i + 1) + ": " + foodList[i].Name);
            }

            //selecting what to delete
            Console.WriteLine("Item to delete: ");
            string itemToDeleteStr = Console.ReadLine();
            //if its empty or 0 
            if (string.IsNullOrEmpty(itemToDeleteStr) || itemToDeleteStr == "0") {
                //leave without deleting
                break;
            }
            if (int.TryParse(itemToDeleteStr, out int itemToDeleteInt))
            {
                //check to see its in the range
                if (itemToDeleteInt - 1 >= 0 && itemToDeleteInt - 1 < foodList.Count) {
                    foodList.RemoveAt(itemToDeleteInt - 1);
                    break;
                }
            }
            Console.WriteLine("Invalid input, please try again");

        }

    }

    public static void printListOfFoodItems(List<FoodItem> foodList)
    {
        Console.WriteLine("\nAll Food Items: ");
        for (int i = 0; i < foodList.Count; i++) {
            Console.WriteLine("\nItem Name: " + foodList[i].Name);
            Console.WriteLine("Item Category: " + foodList[i].Category);
            Console.WriteLine("Item Quantity: " + foodList[i].Quantity + " units");
            Console.WriteLine("Item Expiration Date: " + foodList[i].Expiration.ToString("yyyy-MM-dd"));
        }
    }
}
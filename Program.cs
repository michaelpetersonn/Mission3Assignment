
using Mission3Assignment;

namespace Mission3Assignment;
public class Program
{
    public static void Main(string[] args)
    {
        List<FoodItemTools>
            foodList = new List<FoodItemTools>(); //we are creating our new instance of the FoodItemTools method
        bool exit = false;

        while (!exit) // while loop that runs until we exit the program with number 4
        {
            //this is our menu
            Console.WriteLine("Food Bank Inventory Menu:");
            Console.WriteLine("Enter 1 to add a food item: ");
            Console.WriteLine("Enter 2 to delete a food item: ");
            Console.WriteLine("Enter 3 to see quantity of a food item: ");
            Console.WriteLine("Enter 4 to Exit");

            string userInput = Console.ReadLine(); //we take the input from the user with what option they want to explore

            if (userInput == "1") 
            {
                string foodName; //foodName is attached to our properties
                while (true)
                {
                    Console.Write("Enter the item name: ");
                    foodName = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrWhiteSpace(foodName))
                        break;
                    Console.WriteLine("You need to enter a food name. Please try again.");
                }

                string foodCategory; //we store the category as string from our properties
                while (true)
                {
                    Console.WriteLine("Enter the category of food item: ");
                    foodCategory = Console.ReadLine()?.Trim(); //trim any spaces after the name
                    if (!string.IsNullOrWhiteSpace(foodCategory))
                        break;
                    Console.WriteLine("Food Category needs a name. Enter in another category.");
                }

                int quantity;
                while (true)
                {
                    Console.WriteLine("Enter the quantity of food item:"); 
                    if (int.TryParse(Console.ReadLine(), out quantity) && quantity > 0) //we use try parse because it is a number 
                        break;
                    Console.WriteLine("Invalid quantity. Enter a positive number.");
                }

                DateTime expirationDate;
                while (true)
                {
                    Console.Write("Enter expiration date (yyyy-mm-dd): ");
                    if (DateTime.TryParse(Console.ReadLine(), out expirationDate)) //I'm checking to see if input are a valid date
                        break;
                    Console.WriteLine("That's not the correct format. Please try again.");
                }

                FoodItemTools newItem = new FoodItemTools(foodName, foodCategory, quantity, expirationDate); //we are making a new instance
                foodList.Add(newItem);

            }
            else if (userInput == "2")
            {
                if (foodList.Count == 0)
                {
                    Console.WriteLine("The current food inventory is empty. Please try again or add another item.");
                    continue; //if the count or length of list is equal to 0 then we have the user try again
                }

                Console.WriteLine("\n--- Current Inventory ---");
                for (int i = 0; i < foodList.Count; i++) //we loop through items in the list as long as it is less than total length
                {
                    Console.WriteLine($"{i + 1}. {foodList[i].foodName} ({foodList[i].quantity} units)");
                }

                int deleteIndex;
                while (true)
                {
                    Console.Write("Enter the number of the item to delete: ");
                    if (int.TryParse(Console.ReadLine(), out deleteIndex) &&
                        deleteIndex > 0 && deleteIndex <= foodList.Count) //we read number input which we have to change with parse and we only delete if the number is in the valid range
                        break;
                    Console.WriteLine("Invalid input. Enter a valid item number.");
                }

                Console.WriteLine($"Item '{foodList[deleteIndex - 1].foodName}' was removed from inventory.");
                foodList.RemoveAt(deleteIndex - 1); //item is deleted by subtracting one from the index
            }


            else if (userInput == "3")
            {
                if (foodList.Count == 0) //checks length of list
                {
                    Console.WriteLine("The current food inventory is empty. Please try again.");
                }
                else
                {
                    Console.WriteLine("Current Inventory:");
                    foreach (var item in foodList) //output each item in the list
                    {
                        string expired = item.expirationDate < DateTime.Now ? " | This item is unfortunately expired!" : ""; //message is displayed if entered date is less than current date.
                        Console.WriteLine($"{item.foodName} | {item.foodCategory} | Quantity: {item.quantity} | Expiration: {item.expirationDate:yyyy-MM-dd}{expired}"); //output
                    }
                    
                }
            }
            else if (userInput == "4")
                {
                    exit = true;
                    Console.WriteLine("Ending program. Thank you :)");
                }
                else
                {
                    Console.WriteLine("Invalid Input. Please enter a number between 1 through 4"); //must enter valid number
                }
            }
        }
    }




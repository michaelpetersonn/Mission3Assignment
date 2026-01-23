
using System;

namespace Mission3Assignment;

public class FoodItemTools //class
{
    public string foodName { get; set; } //properties that set our variables and defining what they do
    public string foodCategory { get; set; } //get = read value set = change value
    public int quantity { get; set; }
    public DateTime expirationDate { get; set; }

    public FoodItemTools(string foodName, string foodCategory, int quantity, //initialize the objects
        DateTime expirationDate) //this is our constructor based off our class and used for creating new instance
    {
        this.foodName = foodName; //parameter and current object
        this.foodCategory = foodCategory; //assigning properties of variables in the constructor
        this.quantity = quantity;
        this.expirationDate = expirationDate;
    }
}

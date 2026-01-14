using System;
using System.Collections.Generic;
using System.Text;

namespace Mission03Assignment
{
    public class FoodItem
    {
        public string Name;
        public string Category;
        public int Quantity;
        public DateTime Expiration;
        
        //constructor
        public FoodItem(string itemName, string itemCategory, int itemQuantity, DateTime itemExpiration) { 
            Name = itemName;
            Category = itemCategory;
            Quantity = itemQuantity;
            Expiration = itemExpiration.Date;

        }
    }
}

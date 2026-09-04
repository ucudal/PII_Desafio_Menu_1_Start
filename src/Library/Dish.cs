using System;

namespace Ucu.Poo.Restaurant
{
    public class Dish
    {
        public string Name { get; set; }
        public bool IsVegetarian { get; set; }
        private decimal price;

        public decimal Price
        {
            get { return price; }
            set
            {
                if (value >= 0) price = value;
                else throw new ArgumentException("El precio no puede ser negativo");
            }
        }

        public Dish(string name, double price, bool isVegetarian)
        {
            Name = name;
            Price = (decimal)price;
            IsVegetarian = isVegetarian;
        }
    }
}

using System;

namespace Ucu.Poo.Restaurant
{
    public class Program
    {
        public static void Main()
        {
            Menu menu=new Menu();

            Dish burger=new Dish("burger",5.99,false);
            Dish salad=new Dish("salad",4.99,false);

            menu.AddDish(burger);
            menu.AddDish(salad);

            Table oneTable=new Table(1);
            Waiter waiter=new Waiter("John");

            waiter.AssignTable(oneTable);
            oneTable.Occupy();

            waiter.TakeOrder(oneTable, burger);
            Console.WriteLine($"La mesa {oneTable} está ocupada: {oneTable.IsOccupied}" + $"y la atiende: {waiter.Name}");
            
            oneTable.Free();

            Console.WriteLine($"La mesa {oneTable.Number} esta ocupada: {oneTable.IsOccupied}");
        }
    }
}


    


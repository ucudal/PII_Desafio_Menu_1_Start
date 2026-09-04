using System;

namespace Ucu.Poo.Restaurant
{
    public class Program
    {
        public static void Main()
        {
            
            Menu menu = new Menu();
            Dish burger = new Dish("burger", 5.99, false);
            Dish salad = new Dish("Salad", 4.99, true);
            menu.AddDish(burger);
            menu.AddDish(salad);

            
            Table oneTable = new Table(1);
            Waiter waiter = new Waiter("John");
            
            waiter.AssignTable(oneTable);
            oneTable.Occupy();
            
            
            waiter.TakeOrder(oneTable, burger);
            waiter.TakeOrder(oneTable, salad);
            
            
            Console.WriteLine(
                $"La mesa {oneTable.Number} está ocupada: {oneTable.IsOccupied} " +
                $"y la atiende: {waiter.Name}");
            
            
            Console.WriteLine($"El costo total acumulado en la Mesa {oneTable.Number} es: ${oneTable.GetTotal()}");
                
            
            oneTable.Free();
            
            
            Console.WriteLine(
                $"La mesa {oneTable.Number} está ocupada: {oneTable.IsOccupied}");

            


            TakeAwayOrder deliveryOrder = new TakeAwayOrder("Felipe");
            deliveryOrder.AddDish(burger); 
            
            Console.WriteLine($"[Take Away] Órden registrada a nombre de: {deliveryOrder.CustomerName}");
            Console.WriteLine($"Total a pagar por el pedido para llevar: ${deliveryOrder.GetTotal()}");
        }
    }
}



    


using System;

namespace Ucu.Poo.Restaurant
{
    public class Waiter
    {
        public string Name { get; set; }
        private Table assignedTable;

        public Waiter(string name)
        {
            Name = name;
        }

        public void AssignTable(Table table)
        {
            assignedTable = table;
        }

        public void TakeOrder(Table table, Dish dish)
        {
            table.AddToOrder(dish);
            Console.WriteLine($"[Mozo {Name}] Pedido anotado: {dish.Name} para Mesa {table.Number}.");
        }
    }
}

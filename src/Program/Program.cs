using System;

namespace Ucu.Poo.Restaurant
{
    public class Dish
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        private decimal precio;
        public bool esta_pronto { get; set; }

        public decimal Precio
        {
            get { return precio; }
            set
            {
                if (value >= 0) precio = value;
                else throw new ArgumentException("El precio no puede ser negativo");
            }
        }

        public Dish(string nombre, double precio, bool estaPronto)
        {
            Nombre = nombre;
            Precio = (decimal)precio;
            esta_pronto = estaPronto;
            Descripcion = "sin descripción";
        }
    }

    public class Menu
    {
        private Dish[] lista_de_platos;
        private int Contador_platos;

        public Menu()
        {
            lista_de_platos = new Dish[10];
            Contador_platos = 0;
        }

        public void AddDish(Dish nuevo_plato)
        {
            if (Contador_platos < lista_de_platos.Length)
            {
                lista_de_platos[Contador_platos] = nuevo_plato;
                Contador_platos++;
            }
            else
            {
                Console.WriteLine("El menú está lleno");
            }
        }
    }

    // --- NUEVA CLASE: TABLE ---
    public class Table
    {
        public int Number { get; set; }
        public bool IsOccupied { get; private set; } // El estado solo se cambia con métodos internos

        public Table(int number)
        {
            Number = number;
            IsOccupied = false; // Por defecto nace libre
        }

        public void Occupy()
        {
            IsOccupied = true;
        }

        public void Free()
        {
            IsOccupied = false;
        }
    }

    // --- NUEVA CLASE: WAITER ---
    public class Waiter
    {
        public string Name { get; set; }
        private Table assignedTable; // Guarda la mesa que tiene a cargo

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
            // Aquí puedes agregar lógica en el futuro para guardar el pedido,
            // por ahora el método cumple con la firma que te pide el Main.
            Console.WriteLine($"[Pedido] El mozo {Name} tomó nota: {dish.Nombre} para la mesa {table.Number}.");
        }
    }

    public class Program
    {
        public static void Main()
        {
            // Código de platos y menú
            Dish burger = new Dish("burger", 5.99, false);
            Dish salad = new Dish("Salad", 4.99, false);
            Menu menu = new Menu();
            menu.AddDish(burger);
            menu.AddDish(salad);

            // --- CÓDIGO NUEVO INTEGRADO Y DESCOMENTADO ---
            Table oneTable = new Table(1);
            Waiter waiter = new Waiter("John");
            
            waiter.AssignTable(oneTable);
            oneTable.Occupy();
            waiter.TakeOrder(oneTable, burger);
            
            Console.WriteLine(
                $"La mesa {oneTable.Number} está ocupada: {oneTable.IsOccupied} " +
                $"y la atiende: {waiter.Name}");
                
            oneTable.Free();
            
            Console.WriteLine(
                $"La mesa {oneTable.Number} está ocupada: {oneTable.IsOccupied}");
        }
    }
}

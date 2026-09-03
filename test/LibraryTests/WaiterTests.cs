//------------------------------------------------------------------------------
// <copyright file="WaiterTests.cs" company="Universidad Católica del Uruguay">
//     Copyright (c) Programación II. Derechos reservados.
// </copyright>
//------------------------------------------------------------------------------
using System;
using NUnit.Framework;

namespace Ucu.Poo.Restaurant.Tests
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
}
    /* Quita los siguientes comentarios para probar tu solución */
    // [TestFixture]
    // public class WaiterTests
    // {
    //     [Test]
    //     public void Constructor_WithValidParameters_SetsProperties()
    //     {
    //         const string name = "John Doe";
    //         Waiter waiter = new Waiter(name);

    //         Assert.That(waiter.Name, Is.EqualTo(name));
    //     }

    //     [Test]
    //     public void TakeOrder_WithValidParameters_TakesOrder()
    //     {
    //         Waiter waiter = new Waiter("Jane Doe");
    //         Table table = new Table(1);
    //         waiter.AssignTable(table);
    //         Dish dish = new Dish("Salad", 5.99, true);
    //         table.Occupy();

    //         waiter.TakeOrder(table, dish);

    //         Assert.That(table.HasOrders(), Is.True);
    //     }
    // }
}
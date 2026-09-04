using System;
using NUnit.Framework;
using Ucu.Poo.Restaurant;

namespace Ucu.Poo.Restaurant.Tests
{
    [TestFixture]
    public class TableTests
    {
        [Test]
        public void IsOccupied_WithOccupiedTable_ReturnsTrue()
        {
            Table table = new Table(1);
            table.Occupy();
            Assert.That(table.IsOccupied, Is.True);
        }

        [Test]
        public void HasOrders_BeforeAddOrder_ReturnsFalse()
        {
            Table table = new Table(1);
            Assert.That(table.HasOrders(), Is.False);
        }

        [Test]
        public void HasOrders_AfterAddOrder_ReturnsTrue()
        {
            Table table = new Table(1);
            table.Occupy();
            Dish dish = new Dish("Salad", 5.99, true);
            table.AddToOrder(dish);

            Assert.That(table.HasOrders(), Is.True);
        }

        [Test]
        public void Free_WithOccupiedTable_SetsIsOccupiedToFalseAndEmptiesOrder()
        {
            Table table = new Table(1);
            table.Occupy();
            Dish dish = new Dish("Salad", 5.99, true);
            table.AddToOrder(dish);

            table.Free();

            Assert.That(table.IsOccupied, Is.False);
            Assert.That(table.HasOrders(), Is.False);
        }
    }
}

            

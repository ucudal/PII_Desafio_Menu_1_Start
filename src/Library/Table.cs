//------------------------------------------------------------------------------
// <copyright file="Table.cs" company="Universidad Católica del Uruguay">
//     Copyright (c) Programación II. Derechos reservados.
// </copyright>
//------------------------------------------------------------------------------

using System.Collections;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa una mesa en el restaurante.
    /// </summary>
    public class Table
    {
        private ArrayList order = new ArrayList();

        /// <summary>
        /// Number of the table
        /// </summary>
        public int Number{ get; set; }

        /// <summary>
        /// Shows if the table is occupied
        /// </summary>
        public bool IsOccupied{ get; set; }

        /// <summary>
        /// Checks if the table has orders
        /// </summary>
        /// <returns></returns>
        public bool HasOrders()
        {
            return this.order.Count > 0;
        }

        /// <summary>
        /// Changes the table to occupied
        /// </summary>
        public void Occupy()
        {
            this.IsOccupied = true;
        }

        /// <summary>
        /// Changes the table to free and clears the orders
        /// </summary>
        public void Free()
        {
            this.IsOccupied = false;
            this.order.Clear();
        }

        /// <summary>
        /// Adds an order to the table
        /// </summary>
        /// <param name="dish"></param>
        public void AddToOrder(Dish dish)
        {
            this.order.Add(dish);
        }

        /// <summary>
        /// Creates an instanse of the class Table
        /// </summary>
        /// <param name="number"></param>
        public Table(int number)
        {
            this.Number = number;
            this.IsOccupied = false;
        }
    }
}
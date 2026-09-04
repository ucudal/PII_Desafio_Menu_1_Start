using System;

namespace Ucu.Poo.Restaurant
{
    public class Table
    {
        public int Number { get; set; }
        public bool IsOccupied { get; private set; }
        private Dish[] pedidosMesa;
        private int contadorPedidos;

        public Table(int number)
        {
            Number = number;
            IsOccupied = false;
            pedidosMesa = new Dish[20];
            contadorPedidos = 0;
        }

        public void Occupy()
        {
            IsOccupied = true;
        }

        public void Free()
        {
            IsOccupied = false;
            for (int i = 0; i < pedidosMesa.Length; i++)
            {
                pedidosMesa[i] = null;
            }
            contadorPedidos = 0;
        }

        public void AddToOrder(Dish dish)
        {
            if (contadorPedidos < pedidosMesa.Length)
            {
                pedidosMesa[contadorPedidos] = dish;
                contadorPedidos++;
            }
        }

        public bool HasOrders()
        {
            return contadorPedidos > 0;
        }

        // --- NUEVO MÉTODO EXIGIDO POR EXPERT ---
        public double GetTotal()
        {
            decimal total = 0;
            for (int i = 0; i < contadorPedidos; i++)
            {
                total += pedidosMesa[i].Price;
            }
            return (double)total; // Se castea a double como pide la letra del problema
        }
    }
}


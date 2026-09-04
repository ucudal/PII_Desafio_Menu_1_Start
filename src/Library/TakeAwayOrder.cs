using System;

namespace Ucu.Poo.Restaurant
{
    
    public class TakeAwayOrder
    {
        public string CustomerName { get; set; }
        private Dish[] pedidosParaLlevar;
        private int contadorPedidos;

        public TakeAwayOrder(string customerName)
        {
            CustomerName = customerName;
            pedidosParaLlevar = new Dish[20];
            contadorPedidos = 0;
        }

        public void AddDish(Dish dish)
        {
            if (contadorPedidos < pedidosParaLlevar.Length)
            {
                pedidosParaLlevar[contadorPedidos] = dish;
                contadorPedidos++;
            }
        }

        public double GetTotal()
        {
            decimal total = 0;
            for (int i = 0; i < contadorPedidos; i++)
            {
                total += pedidosParaLlevar[i].Price;
            }
            return (double)total;
        }
    }
}


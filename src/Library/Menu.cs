using System;

namespace Ucu.Poo.Restaurant
{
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

        public Dish GetDishByName(string name)
        {
            for (int i = 0; i < Contador_platos; i++)
            {
                if (lista_de_platos[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return lista_de_platos[i];
                }
            }
            return null;
        }

        public void RemoveDish(Dish plato_a_remover)
        {
            int indiceEncontrado = -1;

            for (int i = 0; i < Contador_platos; i++)
            {
                if (lista_de_platos[i] == plato_a_remover)
                {
                    indiceEncontrado = i;
                    break;
                }
            }

            if (indiceEncontrado != -1)
            {
                for (int i = indiceEncontrado; i < Contador_platos - 1; i++)
                {
                    lista_de_platos[i] = lista_de_platos[i + 1];
                }
                lista_de_platos[Contador_platos - 1] = null;
                Contador_platos--;
            }
        }
    }
}


//------------------------------------------------------------------------------
// <copyright file="MenuTests.cs" company="Universidad Católica del Uruguay">
//     Copyright (c) Programación II. Derechos reservados.
// </copyright>
//------------------------------------------------------------------------------

using System;
using System.Reflection.Metadata.Ecma335;
using NUnit.Framework;

namespace Ucu.Poo.Restaurant.Tests
{
    public class Menu
    {
        private Dish[] lista_de_platos;
        private int Contador_platos;

        public Menu()
        {
            lista_de_platos= new Dish[10];
            Contador_platos=0;
        }
        public void AddDish(Dish nuevo_plato)
        {
            if (Contador_platos<lista_de_platos.Length)
            {
                lista_de_platos[Contador_platos]=nuevo_plato;
                Contador_platos++;
            }
            else
            {
                Console.WriteLine("El menú está lleno");
            }
        }
        public Dish GetDishByName(string name)
        {
            for (int i=0; i<Contador_platos; i++)
            {
                if (lista_de_platos[i].Nombre.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return lista_de_platos[i];
                }
            }
            return null;
        }
        public void RemoveDish(Dish plato_a_remover)
        {
            int indice_encontrado = -1;
            for (int i=0; i<Contador_platos; i++)
            {
                if (lista_de_platos[i]==plato_a_remover)
                {
                    indice_encontrado=i;
                    break;
                }
            }
            if (indice_encontrado != -1)
            {
                for (int i=indice_encontrado; i<Contador_platos-1; i++)
                {
                    lista_de_platos[i]=lista_de_platos[i+1];
                }
                lista_de_platos[Contador_platos-1]=null;
                Contador_platos--;
            }
        }
    }
}
    /* Quita los siguientes comentarios para probar tu solución */
    // [TestFixture]
    // public class MenuTests
    // {
    //     [Test]
    //     public void AddDish_WithValidDish_AddsDish()
    //     {
    //         const string name = "Salad";
    //         Dish dish = new Dish(name, 5.99, true);
    //         Menu menu = new Menu();

    //         menu.AddDish(dish);

    //         Dish foundDish = menu.GetDishByName(name);
    //         Assert.That(foundDish, Is.EqualTo(dish));
    //     }

    //     [Test]
    //     public void RemoveDish_WithValidDish_RemovesDish()
    //     {
    //         const string name = "Salad";
    //         Dish dish = new Dish(name, 5.99, true);
    //         Menu menu = new Menu();

    //         menu.AddDish(dish);
    //         menu.RemoveDish(dish);

    //         Dish foundDish = menu.GetDishByName(name);
    //         Assert.That(foundDish, Is.Null);
    //     }

    //     [Test]
    //     public void GetDishByName_WithInvalidDish_ReturnsNull()
    //     {
    //         const string name = "Salad";
    //         Dish dish = new Dish(name, 5.99, true);
    //         Menu menu = new Menu();
    //         menu.AddDish(dish);

    //         Dish foundDish = menu.GetDishByName("Burger");

    //         Assert.That(foundDish, Is.Null);
    //     }
    // }
}
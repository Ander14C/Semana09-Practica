using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Semana09_Practica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Arbol arbol = new Arbol();
            Nodo raiz = null;

            int op;

            do
            {
                Console.WriteLine("\n----- MENU ARBOL BINARIO -----");
                Console.WriteLine("1. Generar árbol (20 números)");
                Console.WriteLine("2. Mostrar árbol (InOrden)");
                Console.WriteLine("3. Mostrar número de niveles");
                Console.WriteLine("4. Mostrar nodos de un nivel");
                Console.WriteLine("5. Eliminar nodo");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");

                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        arbol.Generar(ref raiz);
                        Console.WriteLine("Árbol generado correctamente.");
                        break;

                    case 2:
                        Console.WriteLine("\nÁrbol InOrden:");
                        arbol.InOrden(raiz);
                        break;

                    case 3:
                        Console.WriteLine("Número de niveles: " + arbol.Altura(raiz));
                        break;

                    case 4:
                        Console.Write("Ingrese nivel: ");
                        int nivel = int.Parse(Console.ReadLine());

                        Console.WriteLine("Nodos del nivel " + nivel + ":");
                        arbol.MostrarNivel(raiz, nivel);
                        break;

                    case 5:
                        Console.Write("Ingrese valor a eliminar: ");
                        int valor = int.Parse(Console.ReadLine());

                        raiz = arbol.Eliminar(raiz, valor);
                        Console.WriteLine("Nodo eliminado (si existía).");
                        break;
                }

            } while (op != 0);
        }
    }
}

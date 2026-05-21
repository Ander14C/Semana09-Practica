using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Arbol
    {
        public Nodo raiz = null;

        public void Insertar(ref Nodo raiz, int valor)
        {
            if (raiz == null)
            {
                Nodo nuevo = new Nodo();
                nuevo.dato = valor;
                raiz = nuevo;
            }
            else
            {
                if (valor < raiz.dato)
                {
                    Insertar(ref raiz.izq, valor);
                }
                else if (valor > raiz.dato)
                {
                    Insertar(ref raiz.der, valor);
                }
            }
        }
        public void Generar(ref Nodo raiz)
        {
            Random r = new Random();
            int[] usados = new int[20];
            int count = 0;

            while (count < 20)
            {
                int num = r.Next(1, 1001);
                bool existe = false;

                for (int i = 0; i < count; i++)
                {
                    if (usados[i] == num)
                    {
                        existe = true;
                        break;
                    }
                }

                if (!existe)
                {
                    usados[count] = num;
                    Insertar(ref raiz, num);
                    count++;
                }
            }
        }
        public void InOrden(Nodo raiz)
        {
            if (raiz != null)
            {
                InOrden(raiz.izq);
                Console.WriteLine(raiz.dato);
                InOrden(raiz.der);
            }
        }
        public int Altura(Nodo raiz)
        {
            if (raiz == null)
                return 0;

            int izq = Altura(raiz.izq);
            int der = Altura(raiz.der);

            return 1 + (izq > der ? izq : der);
        }
        public void MostrarNivel(Nodo raiz, int nivel)
        {
            if (raiz == null)
                return;

            if (nivel == 1)
            {
                Console.WriteLine(raiz.dato);
            }
            else
            {
                MostrarNivel(raiz.izq, nivel - 1);
                MostrarNivel(raiz.der, nivel - 1);
            }
        }
        public Nodo Eliminar(Nodo raiz, int valor)
        {
            if (raiz == null)
                return null;

            if (valor < raiz.dato)
                raiz.izq = Eliminar(raiz.izq, valor);
            else if (valor > raiz.dato)
                raiz.der = Eliminar(raiz.der, valor);
            else
            {
                // nodo hoja
                if (raiz.izq == null && raiz.der == null)
                    return null;

                // un hijo
                if (raiz.izq == null)
                    return raiz.der;

                if (raiz.der == null)
                    return raiz.izq;

                // dos hijos
                Nodo sucesor = raiz.der;
                while (sucesor.izq != null)
                    sucesor = sucesor.izq;

                raiz.dato = sucesor.dato;
                raiz.der = Eliminar(raiz.der, sucesor.dato);
            }

            return raiz;
        }
    }
}

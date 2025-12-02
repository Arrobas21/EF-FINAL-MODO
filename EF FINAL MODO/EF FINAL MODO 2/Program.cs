using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EF_FINAL_MODO_2.Program;

namespace EF_FINAL_MODO_2
{
    internal class Program
    {
        public class Nodo 
        {
            public int dato;
            public Nodo izq;
            public Nodo der;
            public Nodo(int dato) 
            {
                this.dato = dato;
                izq = null;
                der = null;
            }

        }

        public class ArbolBB
        {
            public Nodo raiz;

            public ArbolBB() { raiz = null; }

            public void Insertar(int valor) 
            {
                Nodo nuevo = new Nodo(valor);
                if (raiz == null) raiz = nuevo;
                else 
                {
                    Nodo ante = null, recorrido = raiz;
                    while (recorrido != null) 
                    {
                        ante = recorrido;
                        if (nuevo.dato < recorrido.dato) recorrido = recorrido.izq;
                        else recorrido = recorrido.der;
                    }
                    if (nuevo.dato < ante.dato) ante.izq = nuevo;
                    else ante.der = nuevo;
                }
            }
            public bool Eliminar(int valor) 
            {
                // tres cosas, nodo para recorrer, nodo para identificar al padre y un bool para ver si es hijo izq 
                Nodo reco = raiz;
                Nodo padre = raiz;
                bool HijoI = true;
                while (reco.dato != valor) 
                {
                    padre = reco;
                    if (valor < reco.dato)
                    {
                        HijoI = true;
                        reco = reco.izq;
                    }
                    else 
                    {
                        HijoI = false;
                        reco = reco.der;
                    }
                }
                //sin hijos
                if (reco.izq == null && reco.der == null)
                {
                    if (reco == raiz) raiz = null;
                    else if (HijoI) padre.izq = null;
                    else padre.der = null;
                }
                //tiene hijo izq
                else if (reco.der == null) 
                {
                    if (reco == raiz) raiz = reco.izq;
                    else if (HijoI) padre.izq = reco.izq;
                    else padre.der = reco.izq;
                }
                //tiene hijo der
                else if (reco.izq == null) 
                {
                    if (reco == raiz) raiz = reco.der;
                    else if (HijoI) padre.izq = reco.der;
                    else padre.der = reco.der;
                }
                else 
                {
                    //necesito un metodo para tener un reemplazo y comparar
                    Nodo reemplazo = ObtenerReemplazo(reco);
                    if (reco == raiz) raiz = reemplazo;
                    if (HijoI) padre.izq = reemplazo;
                    else padre.der = reemplazo;
                
                }
                return true;
            }

            public bool Buscar(int valor)
            {
                Nodo actual = raiz;
                while (actual != null)
                {
                    if (actual.dato == valor) return true;
                    else if (valor < actual.dato) actual = actual.izq;
                    else actual = actual.der;
                }
                return false;
            }

            public void BFS() 
            {
                Queue<Nodo> cola = new Queue<Nodo>();
                if (raiz == null) Console.WriteLine("Arbol BB vacio");
                else 
                {
                    Nodo reco = raiz;
                    cola.Enqueue(reco);
                    while (cola.Count != 0) 
                    {
                        reco = cola.Dequeue();
                        Console.Write(reco.dato+" ");
                        if (reco.izq != null) cola.Enqueue(reco.izq);
                        if (reco.der != null) cola.Enqueue(reco.der);   
                    }
                }
            
            }

            public bool ArbolBalanceado(Nodo reco) 
            {
                if (reco == null)
                    return true;

                int alturaIzq = AlturaArbol(reco.izq);
                int alturaDer = AlturaArbol(reco.der);

                if (Math.Abs(alturaIzq - alturaDer) > 1)
                    return false;

                return ArbolBalanceado(reco.izq) && ArbolBalanceado(reco.der); // se cambia el nodo reco para que recorra mas abajo y verifique bien si es balanceado hasta que sea null
            }

            private void PreOrden(Nodo r) // R I D
            {
                if (r != null)
                {
                    Console.Write(r.dato + " ");
                    PreOrden(r.izq);
                    PreOrden(r.der);
                }
            }

            public void PreOrden() 
            {
                PreOrden(raiz);
            }

            private void InOrden(Nodo r) // I - R - D
            {
                InOrden(r.izq);
                Console.Write(r.dato+" ");
                InOrden(r.der);
            
            } 

            public void InOrden() 
            {
                InOrden(raiz);
            
            }

            private void PostOrden(Nodo r) // I - D - R
            {
                PostOrden(r.izq);
                PostOrden(r.der);
                Console.Write(r.dato+" ");
            
            }

            public void PostOrden() 
            {
                PostOrden(raiz);
            
            }
            public Nodo ObtenerReemplazo(Nodo NodoReemplazo) 
            {
                Nodo padre = NodoReemplazo;
                Nodo reemplazo = NodoReemplazo;
                Nodo reco = NodoReemplazo.der; // una vez a la derecha
                while (reco != null) // se busca el valor mas pequeño del primer derecha
                {
                    padre = reemplazo;
                    reemplazo = reco;
                    reco = reco.izq;
                }
                if (reemplazo != NodoReemplazo) //si no es el hijo derecho inmediato
                {
                    padre.izq = reemplazo.der;
                    reemplazo.der = NodoReemplazo.der;
                }
                return reemplazo;
            }

            public int AlturaArbol(Nodo reco)
            {
                if (reco == null) return 0;

                int alturaIzq = AlturaArbol(reco.izq);
                int alturaDer = AlturaArbol(reco.der);

                return 1 + Math.Max(alturaIzq, alturaDer);
            }

        }

        static void Main(string[] args)
        {
            int op;
            string continuar;
            ArbolBB arbol = new ArbolBB();
            do
            {
                do
                {
                    Console.WriteLine("Arbol Binario de Busqueda");
                    Console.WriteLine("-------------------------");
                    Console.WriteLine("1. Insertar");
                    Console.WriteLine("2. Eliminar");
                    Console.WriteLine("3. Buscar");
                    Console.WriteLine("4. Recorrer PreOrden");
                    Console.WriteLine("5. Recorrer InOrden");
                    Console.WriteLine("6. Recorrer PostOrden");
                    Console.WriteLine("7. Altura del Arbol");
                    Console.WriteLine("8. Recorrido BFS");
                    Console.WriteLine("9. Verificar si el Arbol está balanceado");
                    Console.WriteLine("0. Salir");
                    Console.WriteLine("-------------------------");
                    Console.WriteLine("Seleccione una opción: ");
                    op = int.Parse(Console.ReadLine());
                    switch (op)
                    {
                        case 0:
                            Console.WriteLine("Saliendo...");
                            break;
                        case 1:
                            Console.WriteLine("Ingrese el valor a insertar: ");
                            int valorInsertar = int.Parse(Console.ReadLine());
                            arbol.Insertar(valorInsertar);
                            Console.WriteLine("Valor insertado.");
                            break;
                        case 2:
                            Console.WriteLine("Ingrese el valor a eliminar: ");
                            int valorEliminar = int.Parse(Console.ReadLine());
                            bool eliminado = arbol.Eliminar(valorEliminar);
                            if (eliminado) Console.WriteLine("Valor eliminado.");
                            else Console.WriteLine("Valor no encontrado.");
                            break;
                        case 3:
                            Console.WriteLine("Ingrese el valor a buscar: ");
                            int valorBuscar = int.Parse(Console.ReadLine());
                            if (arbol.Buscar(valorBuscar)) Console.WriteLine("Valor encontrado.");
                            else Console.WriteLine("Valor no encontrado.");
                            break;
                        case 4:
                            Console.WriteLine("Recorrido PreOrden:");
                            arbol.PreOrden();
                            break;
                        case 5:
                            Console.WriteLine("Recorrido InOrden:");
                            arbol.InOrden();
                            break;
                        case 6:
                            Console.WriteLine("Recorrido PostOrden:");
                            arbol.PostOrden();
                            break;
                        case 7:
                            int altura = arbol.AlturaArbol(arbol.raiz);
                            Console.WriteLine("Altura del Arbol: " + altura);
                            break;
                        case 8:
                            Console.WriteLine("Recorrido BFS:");
                            arbol.BFS();
                            break;
                        case 9:
                            if (arbol.ArbolBalanceado(arbol.raiz))
                                Console.WriteLine("El árbol está balanceado.");
                            else
                                Console.WriteLine("El árbol no está balanceado.");
                            break;
                    }
                    Console.WriteLine("\n¿Desea continuar? (s/n): ");
                    continuar = Console.ReadLine();
                    Console.Clear();
                } while (continuar.ToLower() == "s");

            } while (op != 0);


        }
    }
}

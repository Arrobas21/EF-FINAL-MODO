using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace EF_FINAL_MODO_3
{
    internal class Program
    {

        public class Grafo
        {
            int _Ve;
            LinkedList<int>[] ListaAdyacencia; // vecinos de los valores
            int[,] MatrizAdyacencia; // matriz de dist de i a j
            public Grafo(int V)
            {
                ListaAdyacencia = new LinkedList<int>[V];
                for (int i = 0; i < V; i++)
                {
                    ListaAdyacencia[i] = new LinkedList<int>();
                }
                MatrizAdyacencia = new int[V, V];
                _Ve = V;
            }

            // RECORRIDOS BFS Y DFS 
            public void AgregarAristaLista(int v, int w)
            {
                ListaAdyacencia[v].AddLast(w);
            }

            public void AgregarAristaMatriz(int v , int w, int j) 
            {
                MatrizAdyacencia[v, w] = j;
                MatrizAdyacencia[w, v] = j;
            }

            public void BFS(int s)
            {
                bool[] visitado = new bool[_Ve];
                Queue<int> cola = new Queue<int>();
                visitado[s] = true;
                cola.Enqueue(s);
                while (cola.Count != 0)
                {
                    s = cola.Peek();
                    Console.WriteLine(s + " ");
                    cola.Dequeue();
                    LinkedList<int> lista = ListaAdyacencia[s];
                    foreach (int i in lista)
                    {
                        if (!visitado[i]) //si el valor no fue visitado
                        {
                            visitado[i] = true;
                            cola.Enqueue(i); // se agrega a la cola cada elemento de la lista 
                        }
                    }
                }
            }
            public void DFS(int s)
            {
                bool[] visitado = new bool[_Ve];
                Stack<int> pila = new Stack<int>();
                visitado[s] = true;
                pila.Push(s);
                while (pila.Count != 0)
                {
                    s = pila.Peek();
                    Console.WriteLine(s + " ");
                    pila.Pop();
                    LinkedList<int> lista = ListaAdyacencia[s];
                    foreach (var i in lista)
                    {
                        if (!visitado[i])
                        {
                            visitado[i] = true;
                            pila.Push(i);
                        }
                    }
                }
            }

            // D I J K S T R A

            public int MinDistancia(int[] distancia, bool[] visitado)
            {
                int min = 9999, index = -1;
                for (int i = 0; i < _Ve; i++)
                {
                    if (distancia[i] < min && !visitado[i])
                    {
                        min = distancia[i];
                        index = i;
                    }
                }
                return index;
            }

            public void ImprimirDistancias(int[] distancia)
            {
                Console.WriteLine("Vertice\t\tDistancia");
                for (int i = 0; i < _Ve; i++)
                {
                    Console.Write(i + "\t\t" + distancia[i] + "\n");
                }

            }

            public void Dijkstra(int[,] matrizAdyacencia, int origen)
            {
                int[] distancia = new int[_Ve];
                bool[] visitado = new bool[_Ve];
                for (int i = 0; i < _Ve; i++)
                {
                    distancia[i] = 9999;
                    visitado[i] = false;
                }
                distancia[origen] = 0;
                for (int i = 0; i < _Ve; i++)
                {
                    int minIndex = MinDistancia(distancia, visitado);
                    visitado[minIndex] = true;
                    for (int j = 0; j < _Ve; j++)
                    {
                        if (distancia[minIndex] != 9999 && matrizAdyacencia[minIndex, j] > 0 && !visitado[j] && distancia[minIndex] + matrizAdyacencia[minIndex, j] < distancia[j])
                            distancia[j] = distancia[minIndex] + matrizAdyacencia[minIndex, j];
                    }
                }
                ImprimirDistancias(distancia);
            }


            // F L O Y D  W A R S H A L L 

            public void Visualizar_Grafo(int[,]distancia) 
            {
                for ( int i  = 0; i < _Ve; i++) 
                {
                    for (int j = 0; i <  _Ve; j++) 
                    {
                        Console.Write(distancia[i, j]+" ");
                    }
                    Console.WriteLine();
                }
            }

            public void Floyd_Warshall(int[,]matriz) 
            {
                matriz = MatrizAdyacencia;

                int[,]distancia = new int[_Ve, _Ve];

                for (int i  = 0; i < _Ve; ++i)  // copiar matriz original
                {
                    for (int j = 0; i <  _Ve; j++) 
                    {
                        distancia[i, j] = matriz[i, j];
                    }
                }
                for ( int k = 0; k < _Ve; k++) // for intermedio - inicio - final
                {
                    for ( int i =  0; i < _Ve; i++) 
                    {
                        for ( int j  = 0; j < _Ve; j++) 
                        {
                            if (distancia[i, k] != 9999 && distancia[k, j] != 9999 && distancia[i, k] + distancia[k, j] < distancia[i, j]) 
                                distancia[i, j] = distancia[i, k] + distancia[k, j];
                        }
                    }
                }
                Visualizar_Grafo(distancia);

            }

            // P R I M

            public void PRIM() 
            {
                int[] dist = new int[_Ve];
                int[] nodo = new int[_Ve];
                bool[] visitado = new bool[_Ve];
                for ( int i = 0; i < _Ve; i++) 
                {
                    nodo[i] = 9999;
                    visitado[i] = false;
                }
                nodo[0] = 0;
                for (int i = 0; i < _Ve; i++)
                {
                    int minIndex = MinDistancia(nodo, visitado);
                    visitado[minIndex] = true;
                    for (int v = 0; v < _Ve; v++)
                    {
                        if (MatrizAdyacencia[minIndex, v] != 0 && !visitado[v] && MatrizAdyacencia[minIndex, v] < nodo[v])
                        {
                            dist[v] = minIndex;
                            nodo[v] = MatrizAdyacencia[minIndex, v];
                        }
                    }

                }
                int suma = 0;
                Console.WriteLine("Vértice\t\tDistancia");
                for (int i = 1; i < _Ve; i++)
                {

                    Console.WriteLine(dist[i] + "---" + i + "\t\t" + MatrizAdyacencia[i, dist[i]]);
                    suma += MatrizAdyacencia[i, dist[i]];
                }
                Console.WriteLine("La dist. + corta para unir todos los nodos es: " + suma);
            }

            




        }

        static void Main(string[] args)
        {
            Grafo graf = new Grafo(10); //Cambiar valores despues
            int op;
            string continuar;
            do
            {
                do
                {
                    Console.WriteLine("GRAFOS");
                    Console.WriteLine("-------");
                    Console.WriteLine("1.Dijsktra");
                    Console.WriteLine("2.Floyd-Warshall");
                    Console.WriteLine("3.Prim");
                    Console.WriteLine("4. Recorridos en Grafos (BFS y DFS)");
                    Console.WriteLine("5. Salir");
                    Console.WriteLine("Seleccione una opción: ");
                    op = int.Parse(Console.ReadLine());

                    switch (op)
                    {
                        case 1: break;
                        case 2: break;
                        case 3: break;
                        case 4:
                            Console.WriteLine("BFS");
                            graf.BFS(1);
                            Console.WriteLine("\nDFS");
                            graf.DFS(1);
                            break;
                        case 5:
                            Console.WriteLine("Saliendo...");
                            break;
                        default: break;
                    }
                    Console.WriteLine("Desea continuar? (s/n): ");
                    continuar = Console.ReadLine();
                } while (continuar.ToLower() == "s");
            } while (op != 5);

        }
    }
}

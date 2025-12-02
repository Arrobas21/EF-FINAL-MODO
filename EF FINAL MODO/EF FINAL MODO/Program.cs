using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EF_FINAL_MODO
{
    internal class Program
    {

        public class Nodo
        {
            public int dato;
            public Nodo siguiente;
            public Nodo Anterior; // para lista doblemente enlazada
            public Nodo(int dato)
            {
                this.dato = dato;
                this.siguiente = null;
                this.Anterior = null;
            }
        }

        // Lista Enlazada Simple
        public class ListaEnlazada 
        {
            public Nodo primero = null;
            public Nodo ultimo = null;
            public void Agregar(int num)
            {
                Nodo nuevo = new Nodo(num);
                if (primero == null)
                {
                    primero = nuevo;
                    ultimo = nuevo;
                    ultimo.siguiente = null;
                }
                else
                {
                    ultimo.siguiente = nuevo;
                    ultimo = nuevo;
                    ultimo.siguiente = null;
                }
            }

            public bool Buscar(int num)
            {
                if (primero == null) return false;
                Nodo actual = primero;
                while (actual != null)
                {
                    if (actual.dato == num) return true;
                    actual = actual.siguiente;
                }
                return false;

            }

            public bool Eliminar(int num)
            {
                Nodo actual = primero;
                while (actual != null)
                {
                    if (actual.dato == num)
                    {
                        if (primero == ultimo) primero = ultimo = null;
                        else if (actual == primero)
                        {
                            primero = primero.siguiente;
                            return true;
                        }
                        else
                        {
                            Nodo temp = primero;
                            while (temp.siguiente != actual) temp = temp.siguiente;

                            if (actual == ultimo)
                            {
                                ultimo = temp;
                            }

                            temp.siguiente = actual.siguiente; // desconecta el nodo
                                                               // actual.siguiente = null; // opcional
                            return true;
                        }

                    }
                    actual = actual.siguiente;
                }
                return false;

            }

            public void Mostrar()
            {
                if (primero == null)
                {
                    Console.WriteLine("La lista está vacía.");
                    return;
                }
                Nodo actual = primero;
                while (actual != null)
                {
                    Console.Write(actual.dato + "-->");
                    actual = actual.siguiente;
                }
            }

            public bool Modificar(int num, int numNuevo)
            {
                Nodo actual = primero;
                Nodo temp = primero;
                while (temp != null)
                {
                    if (temp.dato != numNuevo) temp = temp.siguiente;
                    else return false;
                }
                while (actual != null)
                {
                    if (actual.dato == num)
                    {
                        actual.dato = numNuevo;
                        return true;
                    }
                    actual = actual.siguiente;
                }
                return false;
            }
            public void Vaciar()
            {
                primero = null;
                ultimo = null;
            }

        }

        // Lista Doblemente Enlazada

        public class ListaDoblementeEnlazada
        {
            Nodo primero = null;
            Nodo ultimo = null;
            public void AgregarInicio(int num)
            {
                Nodo nuevo = new Nodo(num);
                if (primero == null)
                {
                    primero = nuevo;
                    ultimo = nuevo;
                }
                else
                {
                    nuevo.siguiente = primero;
                    primero.Anterior = nuevo;
                    primero = nuevo;
                }
            }
            public void AgregarFinal(int num)
            {
                Nodo nuevo = new Nodo(num);
                if (primero == null)
                {
                    primero = nuevo;
                    ultimo = nuevo;
                }
                else
                {
                    ultimo.siguiente = nuevo;
                    nuevo.Anterior = ultimo;
                    ultimo = nuevo;
                }
            }

            public void Mostrar()
            {
                if ( primero == null)
                {
                    Console.WriteLine("La lista está vacía.");
                    return;
                }
                Nodo actual = primero;
                while (actual != null)
                {
                    Console.Write(actual.dato + " <---> ");
                    actual = actual.siguiente;
                }
            }

            public bool Buscar(int num)
            {
                Nodo actual = primero;
                while (actual != null)
                {
                    if (actual.dato == num) return true;
                    actual = actual.siguiente;
                }
                return false;
            }

            public bool Eliminar(int num)
            {
                Nodo actual = primero;
                while (actual != null)
                {
                    if (primero == ultimo) primero = ultimo = null;
                    else if (actual == primero)
                    {
                        primero = primero.siguiente;
                        primero.Anterior = null;
                        return true;

                    }
                    else if (actual == ultimo)
                    {
                        ultimo = ultimo.Anterior;
                        ultimo.siguiente = null;
                        return true;
                    }
                    else
                    {

                        actual.Anterior.siguiente = actual.siguiente;
                    }
                    actual = actual.siguiente;
                }
                return false;
            }

            public bool Modificar(int num, int temp)
            {
                Nodo actual = primero;
                Nodo busqueda = primero;
                while (busqueda != null)
                {
                    if (busqueda.dato != temp) busqueda = busqueda.siguiente;
                    else return false;
                }
                while (actual != null)
                {
                    if (actual.dato == num)
                    {
                        actual.dato = temp;
                        return true;
                    }
                    actual = actual.siguiente;
                }
                return false;
            }

            public void Vaciar()
            {
                primero = null;
                ultimo = null;
            }
        }

        // Lista Circular
        public class ListaCircular
        {
            Nodo primero = null;
            Nodo ultimo = null;

            public void Agregar(int num) 
            {
                Nodo nuevo = new Nodo(num);
                if (primero == null)
                {
                    primero = nuevo;
                    ultimo = nuevo;
                    ultimo.siguiente = primero; // Apunta al primero para hacerla circular
                }
                else
                {
                    ultimo.siguiente = nuevo;
                    ultimo = nuevo;
                    ultimo.siguiente = primero; // Mantiene la circularidad
                }

            }

            public void Mostrar() 
            {
                if ( primero == null)
                {
                    Console.WriteLine("La lista está vacía.");
                    return;
                }
                Nodo actual = primero;
                do
                { 
                    Console.Write(actual.dato + "-->");
                    actual = actual.siguiente;

                } while (actual != primero);
                Console.WriteLine("(vuelve al primero: " + primero.dato + ")");

        }

            public bool Buscar(int num) 
            {
                if (primero == null) return false;
                Nodo actual = primero;
                do
                {
                    if (actual.dato == num) return true;
                    actual = actual.siguiente;
                } while (actual != primero);
                return false;
            }

            public bool Eliminar(int num) 
            {
                if (primero == null) return false;
                Nodo actual = primero;
                Nodo anterior = ultimo;
                do
                {
                    if (actual.dato == num) 
                    {
                        if (primero == ultimo)
                        {
                            primero = null;
                            ultimo = null;
                            return true;
                        
                        } 
                        else if (actual == primero) 
                        {
                            primero = primero.siguiente;
                            ultimo.siguiente = primero;
                            return true;
                        }
                        else if (actual == ultimo) 
                        {
                            anterior.siguiente = primero;
                            ultimo = anterior;
                            return true;
                        }
                        else
                        {
                            anterior.siguiente = actual.siguiente;
                            return true;
                        }
                    }
                    anterior = actual;
                    actual = actual.siguiente;

                } while (actual != primero);
                return false;
            }
            public bool Modificar(int num, int temp)
            {
                Nodo actual = primero;
                Nodo busqueda = primero;
                do 
                {
                    if (busqueda.dato != temp) busqueda = busqueda.siguiente;
                    else return false;

                } while (busqueda != primero);
                do 
                {
                    if (actual.dato == num)
                    {
                        actual.dato = temp;
                        return true;
                    }
                    actual = actual.siguiente;
                } while (actual != primero);
                return false;
            }
            public void Vaciar()
            {
                primero = null;
                ultimo = null;
            }
        }

        // Pila
        public class Pila
        {
            Nodo cima = null;

            public void Apilar(int num)
            {
                Nodo nuevo = new Nodo(num);
                if (cima == null) 
                {
                    cima = nuevo;
                }
                else
                {
                    nuevo.siguiente = cima;
                    cima = nuevo;

                }
            }

            public void Desapilar() 
            {
                if (cima == null)
                {
                    Console.WriteLine("La pila está vacía.");
                    return;
                }
                cima = cima.siguiente;
            }
            public void Mostrar()
            {
                if (cima == null)
                {
                    Console.WriteLine("La pila está vacía.");
                    return;
                }
                Nodo actual = cima;
                while (actual != null)
                {
                    Console.WriteLine(actual.dato);
                    actual = actual.siguiente;
                }
            }

            public bool buscar(int num) 
            {
                if (cima == null) return false;
                Nodo actual = cima;
                while (actual != null)
                {
                    if (actual.dato == num) return true;
                    actual = actual.siguiente;
                }
                return false;
            }
            public void Tope() 
            {
                if (cima == null)
                {
                    Console.WriteLine("La pila está vacía.");
                    return;
                }
                Console.WriteLine("El tope de la pila es: " + cima.dato);
            }
            public void Vaciar() 
            {
                cima = null;
            }

        }
        public class Cola
        {
            Nodo primero = null;
            Nodo ultimo = null;

            public void Encolar(int num)
            {
                Nodo nuevo = new Nodo(num);
                if (primero == null) 
                {
                    primero = nuevo;
                    ultimo = nuevo;
                }
                else
                {
                    ultimo.siguiente = nuevo;
                    ultimo = nuevo;
                }

            }

            public void Desencolar() 
            {
                if (primero == null) 
                {
                    Console.WriteLine("La cola está vacía.");
                    return;
                }
                primero = primero.siguiente;
            }

            public void Mostrar()
            {
                if (primero == null)
                {
                    Console.WriteLine("La cola está vacía.");
                    return;
                }
                Nodo actual = primero;
                while (actual != null)
                {
                    Console.WriteLine(actual.dato);
                    actual = actual.siguiente;
                }
            }
            public void Vaciar()
            {
                primero = null;
                ultimo = null;
            }
            public void Frente()
            {
                if (primero == null)
                {
                    Console.WriteLine("La cola está vacía.");
                    return;
                }
                Console.WriteLine("El frente de la cola es: " + primero.dato);
            }
            public bool buscar(int num)
            {
                if (primero == null) return false;
                Nodo actual = primero;
                while (actual != null)
                {
                    if (actual.dato == num) return true;
                    actual = actual.siguiente;
                }
                return false;
            }

        }


        static void Main(string[] args)
        {
            ListaEnlazada lista = new ListaEnlazada();
            ListaDoblementeEnlazada listaDoblemente = new ListaDoblementeEnlazada();
            ListaCircular listacircular = new ListaCircular();
            Pila pila = new Pila();
            Cola cola = new Cola();
            int estructura, opcion;
            string continuar;

            do
            {
                Console.WriteLine("****Listas, Pilas y Colas *****");
                Console.WriteLine("*1.- Lista Simple             *");
                Console.WriteLine("*2.- Lista Doble              *");
                Console.WriteLine("*3.- Lista Circular           *");
                Console.WriteLine("*4.- Pila                     *");
                Console.WriteLine("*5.- Cola                     *");
                Console.WriteLine("*6.- Salir                    *");
                Console.WriteLine("*******************************");
                Console.Write("Ingrese una opcion: ");
                estructura = int.Parse(Console.ReadLine());

                switch (estructura)
                {
                    case 1: // Lista Simple
                        do
                        {
                            Console.WriteLine("****Lista Enlazada*****");
                            Console.WriteLine("*1.- Agregar          *");
                            Console.WriteLine("*2.- Buscar           *");
                            Console.WriteLine("*3.- Eliminar         *");
                            Console.WriteLine("*4.- Mostrar          *");
                            Console.WriteLine("*5.- Modificar        *");
                            Console.WriteLine("*6.- Salir            *");
                            Console.WriteLine("***********************");
                            Console.Write("Ingrese una opcion: ");
                            opcion = int.Parse(Console.ReadLine());

                            switch (opcion)
                            {
                                case 1:
                                    Console.Write("Ingrese un nodo: ");
                                    int num = int.Parse(Console.ReadLine());
                                    if (!int.TryParse(num.ToString(), out int resultado))
                                    {
                                        Console.WriteLine("Entrada inválida. Ingrese un número entero.");
                                        break;
                                    }
                                    if (lista.Buscar(num))
                                    {
                                        Console.WriteLine("Nodo ya existe");
                                        break;
                                    }
                                    lista.Agregar(num);
                                    Console.WriteLine("Nodo agregado");
                                    break;

                                case 2:
                                    Console.Write("Ingrese nodo a buscar: ");
                                    int numbuscar = int.Parse(Console.ReadLine());
                                    if (!int.TryParse(numbuscar.ToString(), out int resultadoBuscar))
                                    {
                                        Console.WriteLine("Entrada inválida. Ingrese un número entero.");
                                        break;
                                    }
                                    Console.WriteLine(lista.Buscar(numbuscar) ? "Nodo encontrado" : "Nodo no encontrado");
                                    break;

                                case 3:
                                    Console.Write("Ingrese nodo a eliminar: ");
                                    int numeliminar = int.Parse(Console.ReadLine());
                                    if (!int.TryParse(numeliminar.ToString(), out int resul))
                                    {
                                        Console.WriteLine("Entrada inválida. Ingrese un número entero.");
                                        break;
                                    }
                                    Console.WriteLine(lista.Eliminar(numeliminar) ? "Nodo eliminado" : "Nodo no encontrado");
                                    break;

                                case 4:
                                    lista.Mostrar();
                                    break;

                                case 5:
                                    Console.Write("Ingrese nodo a modificar: ");
                                    int nummodificar = int.Parse(Console.ReadLine());
                                    Console.Write("Ingrese nuevo valor: ");
                                    int numNuevo = int.Parse(Console.ReadLine());
                                    if (!int.TryParse(nummodificar.ToString(), out int resulMod) ||
                                        !int.TryParse(numNuevo.ToString(), out int resulNew))
                                    {
                                        Console.WriteLine("Entrada inválida. Ingrese un número entero.");
                                        break;
                                    }
                                    Console.WriteLine(lista.Modificar(nummodificar, numNuevo)
                                        ? "Nodo modificado"
                                        : "Nodo no encontrado o el nuevo valor ya existe");
                                    break;

                                case 6:
                                    lista.Vaciar();
                                    break; // salir del menú de lista

                                default:
                                    Console.WriteLine("Opción no válida");
                                    break;
                            }

                            Console.Write("\nDesea continuar con Lista Simple? (s/n): ");
                            continuar = Console.ReadLine();
                            Console.Clear();

                        } while (opcion != 6 && continuar.ToLower() == "s");
                        lista.Vaciar();
                        break;

                    case 2:
                        do
                        {
                            Console.WriteLine("****Lista Doblemente Enlazada*****");
                            Console.WriteLine("*1.- Agregar al Inicio           *");
                            Console.WriteLine("*2.- Agregar al Final            *");
                            Console.WriteLine("*3.- Buscar                      *");
                            Console.WriteLine("*4.- Eliminar                    *");
                            Console.WriteLine("*5.- Mostrar                     *");
                            Console.WriteLine("*6.- Modificar                   *");
                            Console.WriteLine("*7.- Salir                       *");
                            Console.WriteLine("**********************************");
                            Console.Write("Ingrese una opcion: ");
                            opcion = int.Parse(Console.ReadLine());
                            switch (opcion)
                            {
                                case 1:
                                    Console.Write("Ingrese un nodo para agregar al inicio: ");
                                    int numInicio = int.Parse(Console.ReadLine());
                                    if (listaDoblemente.Buscar(numInicio))
                                    {
                                        Console.WriteLine("Nodo ya existe");
                                        break;
                                    }
                                    listaDoblemente.AgregarInicio(numInicio);
                                    Console.WriteLine("Nodo agregado al inicio");
                                    break;
                                case 2:
                                    Console.Write("Ingrese un nodo para agregar al final: ");
                                    int numFinal = int.Parse(Console.ReadLine());
                                    if (listaDoblemente.Buscar(numFinal))
                                    {
                                        Console.WriteLine("Nodo ya existe");
                                        break;
                                    }
                                    listaDoblemente.AgregarFinal(numFinal);
                                    Console.WriteLine("Nodo agregado al final");
                                    break;
                                case 3:
                                    Console.Write("Ingrese nodo a buscar: ");
                                    int numbuscar = int.Parse(Console.ReadLine());
                                    Console.WriteLine(listaDoblemente.Buscar(numbuscar) ? "Nodo encontrado" : "Nodo no encontrado");
                                    break;
                                case 4:
                                    Console.Write("Ingrese nodo a eliminar: ");
                                    int numeliminar = int.Parse(Console.ReadLine());
                                    Console.WriteLine(listaDoblemente.Eliminar(numeliminar) ? "Nodo eliminado" : "Nodo no encontrado");
                                    break;
                                case 5: 
                                    listaDoblemente.Mostrar();
                                    break;
                                case 6:
                                    Console.Write("Ingrese nodo a modificar: ");
                                    int nummodificar = int.Parse(Console.ReadLine());
                                    Console.Write("Ingrese nuevo valor: ");
                                    int numNuevo = int.Parse(Console.ReadLine());
                                    Console.WriteLine(listaDoblemente.Modificar(nummodificar, numNuevo)
                                        ? "Nodo modificado"
                                        : "Nodo no encontrado o el nuevo valor ya existe");
                                    break;
                                case 7:
                                    listaDoblemente.Vaciar();
                                    break; // salir del menú de lista doble
                                default:
                                    Console.WriteLine("Opción no válida");
                                    break;
                            }
                            Console.Write("\nDesea continuar con Lista Doble? (s/n): ");
                            continuar = Console.ReadLine();
                            Console.Clear();

                        } while (opcion != 7 && continuar.ToLower() == "s");
                        listaDoblemente.Vaciar();
                        break;

                    case 3:
                        do 
                        {
                            Console.WriteLine("****Lista Circular*****");
                            Console.WriteLine("*1.- Agregar          *");
                            Console.WriteLine("*2.- Buscar           *");
                            Console.WriteLine("*3.- Eliminar         *");
                            Console.WriteLine("*4.- Mostrar          *");
                            Console.WriteLine("*5.- Modificar        *");
                            Console.WriteLine("*6.- Salir            *");
                            Console.WriteLine("***********************");
                            Console.Write("Ingrese una opcion: ");
                            opcion = int.Parse(Console.ReadLine());
                            switch (opcion)
                            {
                                case 1:
                                     Console.WriteLine("Ingrese un nodo: ");
                                    int num = int.Parse(Console.ReadLine());
                                    if (!int.TryParse(num.ToString(), out int resultado))
                                    {
                                        Console.WriteLine("Entrada inválida. Ingrese un número entero.");
                                        break;
                                    }
                                    if (listacircular.Buscar(num))
                                    {
                                        Console.WriteLine("Nodo ya existe");
                                        break;
                                    }
                                    listacircular.Agregar(num);
                                    Console.WriteLine("Nodo agregado");
                                    break;
                                case 2:
                                    Console.Write("Ingrese nodo a buscar: ");
                                    int numbuscar = int.Parse(Console.ReadLine());
                                    if (!int.TryParse(numbuscar.ToString(), out int resultadoBuscar))
                                    {
                                        Console.WriteLine("Entrada inválida. Ingrese un número entero.");
                                        break;
                                    }
                                    Console.WriteLine(listacircular.Buscar(numbuscar) ? "Nodo encontrado" : "Nodo no encontrado");
                                    break;
                                case 3:
                                    Console.WriteLine("Ingrese nodo a eliminar: ");
                                    int numeliminar = int.Parse(Console.ReadLine());
                                    if (!int.TryParse(numeliminar.ToString(), out int resul))
                                    {
                                        Console.WriteLine("Entrada inválida. Ingrese un número entero.");
                                        break;
                                    }
                                    Console.WriteLine(listacircular.Eliminar(numeliminar) ? "Nodo eliminado" : "Nodo no encontrado");
                                    break;
                                case 4:
                                    listacircular.Mostrar();
                                    break;
                                case 5:
                                    Console.WriteLine("Ingrese nodo a modificar: ");
                                    int nummodificar = int.Parse(Console.ReadLine());
                                    Console.WriteLine("Ingrese nuevo valor: ");
                                    int numNuevo = int.Parse(Console.ReadLine());
                                    if (!int.TryParse(nummodificar.ToString(), out int resulMod) ||
                                        !int.TryParse(numNuevo.ToString(), out int resulNew))
                                    {
                                        Console.WriteLine("Entrada inválida. Ingrese un número entero.");
                                        break;
                                    }
                                    Console.WriteLine(listacircular.Modificar(nummodificar, numNuevo)
                                        ? "Nodo modificado"
                                        : "Nodo no encontrado o el nuevo valor ya existe");
                                    break;
                                case 6:
                                    listacircular.Vaciar();
                                    break;
                                default:
                                    Console.WriteLine("Opción no válida");
                                    break;
                            }
                            Console.Write("\nDesea continuar con Lista Circular? (s/n): ");
                            continuar = Console.ReadLine();
                            Console.Clear();

                        }while (opcion != 6 && continuar.ToLower() == "s");
                        break;

                    case 4:
                        do 
                        {
                            Console.WriteLine("*********Pila*********");
                            Console.WriteLine("*1.- Apilar          *");
                            Console.WriteLine("*2.- Desapilar       *");
                            Console.WriteLine("*3.- Mostrar         *");
                            Console.WriteLine("*4.- Tope            *");
                            Console.WriteLine("*5.- Salir           *");
                            Console.WriteLine("*********************");
                            Console.Write("Ingrese una opcion: ");
                            opcion = int.Parse(Console.ReadLine());
                            switch (opcion)
                            {
                                case 1:
                                    Console.WriteLine("Ingrese un nodo para apilar: ");
                                    int num = int.Parse(Console.ReadLine());
                                    if (!int.TryParse(num.ToString(), out int resultado))
                                    {
                                        Console.WriteLine("Entrada inválida. Ingrese un número entero.");
                                        break;
                                    }
                                    if (pila.buscar(num))
                                    {
                                        Console.WriteLine("Nodo ya existe");
                                        break;
                                    }
                                    pila.Apilar(num);
                                    Console.WriteLine("Nodo apilado");
                                    break;
                                case 2:
                                    pila.Desapilar();
                                    Console.WriteLine("Nodo desapilado");
                                    break;
                                case 3:
                                    pila.Mostrar();
                                    break;
                                case 4:
                                    pila.Tope();
                                    break;
                                case 5:
                                    pila.Vaciar();
                                    break;
                                default:
                                    Console.WriteLine("Opción no válida");
                                    break;
                            
                            }
                            Console.WriteLine("\nDesea continuar con Pila? (s/n): ");
                            continuar = Console.ReadLine();
                            Console.Clear();

                        } while (opcion != 5 && continuar.ToLower() == "s") ;
                        break;

                    case 5:
                        do
                        {
                            Console.WriteLine("*********Cola*********");
                            Console.WriteLine("*1.- Encolar         *");
                            Console.WriteLine("*2.- Desencolar      *");
                            Console.WriteLine("*3.- Mostrar         *");
                            Console.WriteLine("*4.- Frente          *");
                            Console.WriteLine("*5.- Salir           *");
                            Console.WriteLine("**********************");
                            Console.WriteLine("Ingresé una opcion: ");
                            opcion = int.Parse(Console.ReadLine());

                            switch (opcion) 
                            {
                                case 1:
                                    Console.WriteLine("Ingresé un nodo a la cola: ");
                                    int num = int.Parse(Console.ReadLine());
                                    if (!int.TryParse(num.ToString(), out int result))
                                    {
                                        Console.WriteLine("Entrada inválida. Ingrese un número entero.");
                                        break;
                                    }
                                    if (cola.buscar(num)) 
                                    {
                                        Console.WriteLine("Nodo ya existe");
                                        break;
                                    }
                                    cola.Encolar(num);
                                    Console.WriteLine("Nodo encolado");
                                    break;
                                case 2:
                                    cola.Desencolar();
                                    Console.WriteLine("Nodo desencolado");
                                    break;
                                case 3:
                                    cola.Mostrar();
                                    break;
                                case 4:
                                    cola.Frente();
                                    break;
                                case 5:
                                    cola.Vaciar();
                                    break;
                                default: break;
                            }
                            Console.WriteLine("\nDesea continuar con la cola? (s/n): ");
                            continuar = Console.ReadLine();
                            Console.Clear();
                        } while (opcion != 5 && continuar.ToLower() == "s");
                        break;
                    case 6:
                        Environment.Exit(0);
                        break;

                    default:
                        Console.WriteLine("Opción no válida");
                        break;
                }

            } while (estructura != 6);

        }
    }
}     
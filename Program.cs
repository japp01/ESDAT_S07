using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace s7 {
    internal class Program {
        static void Main(string[] args) {
            //crear una calculadora post fija
            //debe pedirse al usuario que ingrese un numero o un signo de operacion: +, -, *, /
            //si es un numero se agrega a la pila
            //si es una operacion, se quitan los 2 ultimo numneros de la pila,
            //se les opera y el resultado se devuelve a la pila. Ese resultado se mostrara en pantalla

            Pila p = new Pila();
            while (true) {
                Console.WriteLine("Ingresar numero o signo (+ - * /):");
                Console.Write("> ");
                string input = Console.ReadLine();
                int resultado = 0;
                bool esValido = false;
                if (int.TryParse(input, out int number)) {
                    p.Agrega(number);
                } else if(p.Cima.Siguiente != null) {
                    if (input == "+") {
                        resultado = p.Cima.Dato + p.Cima.Siguiente.Dato;
                        esValido = true;
                    } else if (input == "-") {
                        esValido = true;
                        resultado = p.Cima.Dato - p.Cima.Siguiente.Dato;
                    } else if (input == "*") {
                        esValido = true;
                        resultado = p.Cima.Dato * p.Cima.Siguiente.Dato;
                    } else if (input == "/") {
                        esValido = true;
                        resultado = p.Cima.Dato / p.Cima.Siguiente.Dato;
                    }

                    if (esValido) {
                        p.Elimina();
                        p.Elimina();
                        p.Agrega(resultado);
                        Console.WriteLine(resultado);
                    }
                }
            }
        }
    }
}
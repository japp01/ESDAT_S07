using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace s7 {
    internal class Pila {
        public Nodo Cima { get; set; }

        public Pila() { }
        public Pila(int dato) {
            Cima = new Nodo(dato);
        }

        internal void Agrega(int valor) {
            Nodo nuevo = new Nodo(valor);

            if (Cima == null) {
                Cima = nuevo;
            } else {
                Nodo temp = Cima;

                while (temp.Siguiente != null) {
                    temp = temp.Siguiente;
                }

                temp.Siguiente = nuevo;
            }
        }
        internal void Elimina() {
            if(Cima == null) {
                return;
            }else if(Cima.Siguiente == null) {
                Cima = null;
            } else {
                Cima = Cima.Siguiente;
            }
        }
    }
}

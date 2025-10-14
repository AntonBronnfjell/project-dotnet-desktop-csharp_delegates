using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegadoEamndasnmdas
{
    class claseChacas
    {
        /// <summary>
        /// Se crea delegado en el que se va a usar el metodo, RECUERDEN, el delegado tiene que llevar el tipo de dato del evento (void, int, etc)
        /// y el parametro del evento en el que se va a usar.
        /// </summary>
        public delegate void DelegadoPadre(string parametro);

        /// <summary>
        /// Es el delegado evento que enviara los datos fuera de la clase.
        /// </summary>
        public event DelegadoPadre DelegadoHijoEvento;

        /// <summary>
        /// Metodo en el que se va usar en el delegado, procuren se sea la operacion principal.
        /// </summary>
        public void Metodo(string parametro)
        {
            /// Pongan sus operaciones para el evento.

            /// Se llama a DELEGADO-EVENTO.
            DelegadoHijoEvento("a");
        }
    }
}

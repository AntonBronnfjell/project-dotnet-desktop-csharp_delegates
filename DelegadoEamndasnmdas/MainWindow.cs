using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DelegadoEamndasnmdas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();      
        }

        private void button1_Click(object sender, EventArgs e)
        {
            claseChacas laClase = new claseChacas();

            /// Relacionas el DELEGADO-EVENTO al metodo como evento que a su vez recibira el parametro, procurando += , no = .
            laClase.DelegadoHijoEvento += Evento;


            /// Llamas el evento factor que hara toda la labor y que llamara el DELEGADO-EVENTO.
            laClase.Metodo("Los parametros a agregar.");
        }

        /// <summary>
        /// El metodo que recibira los parametros y que funcionara como evento, RECUERDEN QUE LOS PARAMETROS TIENE QUE LLEVAR EL DELEGADO PADRE.
        /// </summary>
        public void Evento(string parametro)
        {
            MessageBox.Show(parametro);
        }
    }
}

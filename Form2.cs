using System;
using System.Windows.Forms;

namespace Parcial_2_Convensor_de_monedas
{
    public partial class Form2 : Form
    {
        //Para acceder a la lista de opciones desde el Form1
        public CheckedListBox ListaOpciones { get { return checkedListBox1; } }

        // Constructor que recibe la moneda de origen para filtrar las opciones
        public Form2(string monedaOrigen)
        {
            InitializeComponent();
            // Lista de todas las monedas disponibles
            string[] todasLasMonedas = {
                "USD - Dólar estadounidense",
                "MXN - Peso mexicano",
                "CAD - Dólar canadiense",
                "EUR - Euro",
                "JPY - Yen japonés"
            };
            // Limpiar el CheckedListBox y agregar
            // solo las monedas que no son la moneda de origen
            checkedListBox1.Items.Clear();
            foreach (string moneda in todasLasMonedas)
            {
                if (moneda != monedaOrigen)
                {
                    checkedListBox1.Items.Add(moneda);
                }
            }
        }
        // Evento para el botón Aceptar
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        // Evento para el botón Cancelar
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
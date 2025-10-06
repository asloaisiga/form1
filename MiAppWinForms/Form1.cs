using System;
using System.Windows.Forms;

namespace EjemploFormulario
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string color = comboColores.SelectedItem?.ToString() ?? "ninguno";
            MessageBox.Show($"Hola {nombre}, tu color favorito es {color}.");
        }
    }
}

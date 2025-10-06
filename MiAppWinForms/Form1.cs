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

        // Evento del botón
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            var nombre = txtNombre.Text?.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Por favor, escribe tu nombre 🙏", "Falta el nombre",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNombre.Focus();
                return;
            }

            var color = comboColores.SelectedItem?.ToString() ?? "sin seleccionar";
            MessageBox.Show($"¡Hola {nombre}! Tu color favorito es {color}.",
                "Saludos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

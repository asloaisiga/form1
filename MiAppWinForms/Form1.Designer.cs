using System;
using System.Windows.Forms;

namespace EjemploFormulario
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitulo;
        private Label lblDescripcion;
        private Label lblNombre;
        private Label lblColor;
        private TextBox txtNombre;
        private ComboBox comboColores;
        private Button btnMostrar;
        private ToolTip toolTip1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.lblTitulo = new Label();
            this.lblDescripcion = new Label();
            this.lblNombre = new Label();
            this.lblColor = new Label();

            this.txtNombre = new TextBox();
            this.comboColores = new ComboBox();
            this.btnMostrar = new Button();

            this.toolTip1 = new ToolTip(this.components);

            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(124, 21);
            this.lblTitulo.Text = "¡Bienvenido!";

            // lblDescripcion
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Location = new System.Drawing.Point(20, 42);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(325, 15);
            this.lblDescripcion.Text = "Ingresa tu nombre y elige tu color favorito para continuar.";

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(20, 78);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(56, 15);
            this.lblNombre.Text = "Nombre:";

            // txtNombre
            this.txtNombre.Location = new System.Drawing.Point(120, 75);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(220, 23);
            this.toolTip1.SetToolTip(this.txtNombre, "Escribe aquí tu nombre (ej. Ana, Luis).");

            // lblColor
            this.lblColor.AutoSize = true;
            this.lblColor.Location = new System.Drawing.Point(20, 116);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(86, 15);
            this.lblColor.Text = "Color favorito:";

            // comboColores
            this.comboColores.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboColores.Items.AddRange(new object[] {
                "Rojo",
                "Verde",
                "Azul",
                "Amarillo",
                "Morado",
                "Negro",
                "Blanco"
            });
            this.comboColores.Location = new System.Drawing.Point(120, 113);
            this.comboColores.Name = "comboColores";
            this.comboColores.Size = new System.Drawing.Size(220, 23);
            this.toolTip1.SetToolTip(this.comboColores, "Selecciona tu color favorito.");

            // btnMostrar
            this.btnMostrar.Location = new System.Drawing.Point(120, 154);
            this.btnMostrar.Name = "btnMostrar";
            this.btnMostrar.Size = new System.Drawing.Size(220, 30);
            this.btnMostrar.Text = "Mostrar saludo";
            this.toolTip1.SetToolTip(this.btnMostrar, "Haz clic o presiona Enter para ver tu saludo.");
            this.btnMostrar.UseVisualStyleBackColor = true;
            this.btnMostrar.Click += new EventHandler(this.btnMostrar_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(370, 210);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblColor);
            this.Controls.Add(this.comboColores);
            this.Controls.Add(this.btnMostrar);
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Formulario de ejemplo";
            this.AcceptButton = this.btnMostrar;   // Enter ejecuta el botón
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

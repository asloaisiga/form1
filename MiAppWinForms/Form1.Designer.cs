namespace EjemploFormulario
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtNombre;
        private ComboBox comboColores;
        private Button btnMostrar;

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
            this.txtNombre = new TextBox();
            this.comboColores = new ComboBox();
            this.btnMostrar = new Button();
            this.SuspendLayout();

            // txtNombre
            this.txtNombre.Location = new System.Drawing.Point(30, 30);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(200, 23);

            // comboColores
            this.comboColores.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboColores.Items.AddRange(new object[] {
                "Rojo",
                "Verde",
                "Azul"
            });
            this.comboColores.Location = new System.Drawing.Point(30, 70);
            this.comboColores.Name = "comboColores";
            this.comboColores.Size = new System.Drawing.Size(200, 23);

            // btnMostrar
            this.btnMostrar.Location = new System.Drawing.Point(30, 110);
            this.btnMostrar.Name = "btnMostrar";
            this.btnMostrar.Size = new System.Drawing.Size(200, 30);
            this.btnMostrar.Text = "Mostrar mensaje";
            this.btnMostrar.Click += new EventHandler(this.btnMostrar_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.ClientSize = new System.Drawing.Size(284, 161);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.comboColores);
            this.Controls.Add(this.btnMostrar);
            this.Name = "Form1";
            this.Text = "Formulario de ejemplo";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

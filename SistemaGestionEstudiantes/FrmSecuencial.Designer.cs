namespace SistemaGestionEstudiantes
{
    partial class FrmSecuencial
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtMatricula;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtCarrera;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.TextBox txtListado;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnListar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtMatricula = new TextBox();
            txtNombre = new TextBox();
            txtCarrera = new TextBox();
            txtBuscar = new TextBox();
            txtListado = new TextBox();
            btnGuardar = new Button();
            btnBuscar = new Button();
            btnListar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(136, 26);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(100, 27);
            txtMatricula.TabIndex = 3;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(136, 67);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 27);
            txtNombre.TabIndex = 4;
            // 
            // txtCarrera
            // 
            txtCarrera.Location = new Point(136, 110);
            txtCarrera.Name = "txtCarrera";
            txtCarrera.Size = new Size(100, 27);
            txtCarrera.TabIndex = 5;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(30, 160);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(150, 27);
            txtBuscar.TabIndex = 6;
            // 
            // txtListado
            // 
            txtListado.Location = new Point(30, 230);
            txtListado.Multiline = true;
            txtListado.Name = "txtListado";
            txtListado.Size = new Size(350, 120);
            txtListado.TabIndex = 7;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(300, 30);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 43);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(200, 160);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 64);
            btnBuscar.TabIndex = 9;
            btnBuscar.Text = "Buscar";
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnListar
            // 
            btnListar.Location = new Point(300, 160);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(75, 41);
            btnListar.TabIndex = 10;
            btnListar.Text = "Listar";
            btnListar.Click += btnListar_Click;
            // 
            // label1
            // 
            label1.Location = new Point(30, 30);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            label1.Text = "Matrícula";
            // 
            // label2
            // 
            label2.Location = new Point(30, 70);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 1;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.Location = new Point(30, 110);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 2;
            label3.Text = "Carrera";
            // 
            // FrmSecuencial
            // 
            ClientSize = new Size(438, 419);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(txtMatricula);
            Controls.Add(txtNombre);
            Controls.Add(txtCarrera);
            Controls.Add(txtBuscar);
            Controls.Add(txtListado);
            Controls.Add(btnGuardar);
            Controls.Add(btnBuscar);
            Controls.Add(btnListar);
            Name = "FrmSecuencial";
            Text = "Archivo Secuencial";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
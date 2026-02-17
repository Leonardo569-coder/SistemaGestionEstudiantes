namespace SistemaGestionEstudiantes
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnSecuencial;
        private System.Windows.Forms.Button btnIndexado;
        private System.Windows.Forms.Button btnDirecto;
        private System.Windows.Forms.Label lblTitulo;
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnSecuencial = new System.Windows.Forms.Button();
            this.btnIndexado = new System.Windows.Forms.Button();
            this.btnDirecto = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(70, 30);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(360, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Sistema Gestión de Estudiantes";

            // btnSecuencial
            this.btnSecuencial.Location = new System.Drawing.Point(150, 100);
            this.btnSecuencial.Name = "btnSecuencial";
            this.btnSecuencial.Size = new System.Drawing.Size(200, 40);
            this.btnSecuencial.TabIndex = 1;
            this.btnSecuencial.Text = "Archivo Secuencial";
            this.btnSecuencial.UseVisualStyleBackColor = true;
            this.btnSecuencial.Click += new System.EventHandler(this.btnSecuencial_Click);


            // btnIndexado
            this.btnIndexado.Location = new System.Drawing.Point(150, 160);
            this.btnIndexado.Name = "btnIndexado";
            this.btnIndexado.Size = new System.Drawing.Size(200, 40);
            this.btnIndexado.TabIndex = 2;
            this.btnIndexado.Text = "Archivo Indexado";
            this.btnIndexado.UseVisualStyleBackColor = true;
            this.btnIndexado.Click += new System.EventHandler(this.btnIndexado_Click);

            // btnDirecto
            this.btnDirecto.Location = new System.Drawing.Point(150, 220);
            this.btnDirecto.Name = "btnDirecto";
            this.btnDirecto.Size = new System.Drawing.Size(200, 40);
            this.btnDirecto.TabIndex = 3;
            this.btnDirecto.Text = "Archivo Directo";
            this.btnDirecto.UseVisualStyleBackColor = true;
            this.btnDirecto.Click += new System.EventHandler(this.btnDirecto_Click);

            // FrmPrincipal
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 320);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.btnSecuencial);
            this.Controls.Add(this.btnIndexado);
            this.Controls.Add(this.btnDirecto);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Archivos";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    }
    #endregion
}   

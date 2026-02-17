using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestionEstudiantes
{
    public partial class FrmDirecto : Form
    {
        string path = "directo.dat";
        int tamañoRegistro = 100;
        public FrmDirecto()
        {
            InitializeComponent();
        }

        private void FrmDirecto_Load(object sender, EventArgs e)
        {

        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            int matricula = int.Parse(txtMatricula.Text);
            int posicion = matricula % 100;

            FileStream fs = new FileStream(path, FileMode.OpenOrCreate);
            BinaryWriter bw = new BinaryWriter(fs);

            fs.Seek(posicion * tamañoRegistro, SeekOrigin.Begin);

            bw.Write(matricula);
            bw.Write(txtNombre.Text);
            bw.Write(txtCarrera.Text);

            bw.Close();
            fs.Close();

            MessageBox.Show("Guardado en posición directa: " + posicion);
            Limpiar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int matricula = int.Parse(txtBuscar.Text);
            int posicion = matricula % 100;

            if (!File.Exists(path))
            {
                MessageBox.Show("Archivo no existe");
                return;
            }

            FileStream fs = new FileStream(path, FileMode.Open);
            BinaryReader br = new BinaryReader(fs);

            fs.Seek(posicion * tamañoRegistro, SeekOrigin.Begin);

            try
            {
                int mat = br.ReadInt32();
                string nombre = br.ReadString();
                string carrera = br.ReadString();

                if (mat == matricula)
                    MessageBox.Show("Encontrado:\n" + mat + " | " + nombre + " | " + carrera);
                else
                    MessageBox.Show("No encontrado");
            }
            catch
            {
                MessageBox.Show("Registro vacío");
            }

            br.Close();
            fs.Close();
        }

        private void Limpiar()
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtCarrera.Clear();
        }
    }
}

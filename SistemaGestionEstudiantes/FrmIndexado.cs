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
    public partial class FrmIndexado : Form
    {
        string dataPath = "datos.txt";
        string indexPath = "indice.txt";
        public FrmIndexado()
        {
            InitializeComponent();
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            FileStream fs = new FileStream(dataPath, FileMode.Append);
            StreamWriter sw = new StreamWriter(fs);

            long posicion = fs.Position;

            sw.WriteLine(txtMatricula.Text + "|" +
                         txtNombre.Text + "|" +
                         txtCarrera.Text);

            sw.Close();
            fs.Close();

            File.AppendAllText(indexPath,
                txtMatricula.Text + "|" + posicion + Environment.NewLine);

            MessageBox.Show("Guardado con índice");
            Limpiar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!File.Exists(indexPath))
            {
                MessageBox.Show("No existe índice");
                return;
            }

            string[] indices = File.ReadAllLines(indexPath);

            foreach (string linea in indices)
            {
                string[] partes = linea.Split('|');

                if (partes[0] == txtBuscar.Text)
                {
                    long posicion = long.Parse(partes[1]);

                    FileStream fs = new FileStream(dataPath, FileMode.Open);
                    fs.Seek(posicion, SeekOrigin.Begin);

                    StreamReader sr = new StreamReader(fs);
                    string registro = sr.ReadLine();

                    MessageBox.Show("Encontrado:\n" + registro);

                    sr.Close();
                    fs.Close();
                    return;
                }
            }

            MessageBox.Show("No encontrado");
        }

        private void Limpiar()
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtCarrera.Clear();
        }
    
        private void FrmIndexado_Load(object sender, EventArgs e)
        {

        }
    }
}

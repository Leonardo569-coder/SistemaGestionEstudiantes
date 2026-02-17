using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Windows.Forms;


namespace SistemaGestionEstudiantes
{
    public partial class FrmSecuencial : Form
    {
            string path = "secuencial.txt";

            public FrmSecuencial()
            {
                InitializeComponent();
            }

            private void btnGuardar_Click(object sender, EventArgs e)
            {
                File.AppendAllText(path,
                    txtMatricula.Text + "|" +
                    txtNombre.Text + "|" +
                    txtCarrera.Text + Environment.NewLine);

                MessageBox.Show("Estudiante guardado correctamente");
                Limpiar();
            }

            private void btnBuscar_Click(object sender, EventArgs e)
            {
                if (!File.Exists(path))
                {
                    MessageBox.Show("Archivo no existe");
                    return;
                }

                string[] lineas = File.ReadAllLines(path);

                foreach (string linea in lineas)
                {
                    if (linea.StartsWith(txtBuscar.Text + "|"))
                    {
                        MessageBox.Show("Encontrado:\n" + linea);
                        return;
                    }
                }

                MessageBox.Show("No encontrado");
            }

            private void btnListar_Click(object sender, EventArgs e)
            {
                if (File.Exists(path))
                    txtListado.Text = File.ReadAllText(path);
            }

            private void Limpiar()
            {
                txtMatricula.Clear();
                txtNombre.Clear();
                txtCarrera.Clear();
            }
        }
    }
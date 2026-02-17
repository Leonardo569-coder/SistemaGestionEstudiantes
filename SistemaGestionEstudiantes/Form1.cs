using System;
using System.Windows.Forms;

namespace SistemaGestionEstudiantes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnSecuencial_Click(object sender, EventArgs e)
        {
            FrmSecuencial frm = new FrmSecuencial();
            frm.ShowDialog();
        }

        private void btnIndexado_Click(object sender, EventArgs e)
        {
            FrmIndexado frm = new FrmIndexado();
            frm.ShowDialog();
        }

        private void btnDirecto_Click(object sender, EventArgs e)
        {
            FrmDirecto frm = new FrmDirecto();
            frm.ShowDialog();
        }
    }
}

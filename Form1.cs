using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_EmilioZamorano_01c_ia_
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

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string nombre = textBox1.Text.Trim(); // Obtener y limpiar espacios

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Por favor, ingresa tu nombre.",
                                "Validación",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                textBox1.BackColor = Color.LightPink; // Pinta en rojo si está vacío
            }
            else
            {
                textBox1.BackColor = Color.White; // Restaura color normal
                MessageBox.Show("¡Hola " + nombre + "!",
                                "Saludo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            textBox1.Clear(); // Limpia el TextBox
            textBox1.BackColor = Color.White;
        }
    }
}

using Productos.Dao;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Productos.Formularios
{
    public partial class FrmArreglo : Form
    {
        public FrmArreglo()
        {
            InitializeComponent();
        }

        private void tbEdad_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                agregar();
            }
        }

        public void agregar()
        {
            try
            {
                if (int.TryParse(tbEdad.Text, out int edad) && edad > 0) { EdadDao.edades[EdadDao.pos++] = edad; int valor = EdadDao.pos / 5 * 100; pbCapacidad.Value = valor; }
                else MessageBox.Show("Solo se permiten numero enteros", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IndexOutOfRangeException)
            {
                MessageBox.Show("No se puede agregr mas elementos", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Utileria();
                CalcularPromedio();
                CalcularMayores();
                CalcularMenores();
            }
        }

        public void Utileria()
        {
            tbEdad.Clear();
            tbEdad.Focus();
            mostrarEdades();
        }

        public void mostrarEdades()
        {
            lbEdades.DataSource = null;
            lbEdades.DataSource = EdadDao.edades;
            lbEdades.Refresh();
        }

        private void FrmArreglo_Load(object sender, EventArgs e)
        {
            mostrarEdades();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            agregar();
        }

        private void CalcularPromedio()
        {
            if (EdadDao.pos > 0)
            {
                int suma = 0;
                for (int i = 0; i < EdadDao.pos; i++)
                {
                    suma += EdadDao.edades[i];
                }
                double promedio = (double)suma / EdadDao.pos;
                lblPromedio.Text = "Promedio: " + promedio.ToString("F2");
            }
            else
            {
                lblPromedio.Text = "Promedio: 0";
            }
        }
        private void CalcularMayores()
        {
            if (EdadDao.pos > 0)
            {
                int mayores = 0;
                for (int i = 0; i < EdadDao.pos; i++)
                {
                    if (EdadDao.edades[i] >= 18)
                    {
                        mayores++;
                    }
                }
                lblMayoresEdad.Text = "Mayores de edad: " + mayores;
                lblCantidadMenores.Text = "Menores de edad: " + (EdadDao.pos - mayores);
            }
            else
            {
                lblMayoresEdad.Text = "Mayores de edad: 0";
                lblCantidadMenores.Text = "Menores de edad: 0";
            }
        }
        private void CalcularMenores()
        {
            if (EdadDao.pos > 0)
            {
                int menores = 0;
                for (int i = 0; i < EdadDao.pos; i++)
                {
                    if (EdadDao.edades[i] < 18)
                    {
                        menores++;
                    }
                }
                lblCantidadMenores.Text = "Menores de edad: " + menores;
                lblMayoresEdad.Text = "Mayores de edad: " + (EdadDao.pos - menores);
            }
            else
            {
                lblCantidadMenores.Text = "Menores de edad: 0";
                lblMayoresEdad.Text = "Mayores de edad: 0";
            }
        }
    }
}

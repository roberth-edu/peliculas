using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using modelos;

namespace peliculas
{
    public partial class frmPeliculas : Form
    {
        public frmPeliculas()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }



        private void frmPeliculas_Load(object sender, EventArgs e)
        {
            MostrarPeliculas();

        }
        private void MostrarPeliculas()
        {
            dgvPeliculas.DataSource = null;
            dgvPeliculas.DataSource = modelos.peliculas.CargarPeliculas();


        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar el nombre de la película", "Error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDirector.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del director", "Error");
                return;
            }

            if (dptFecha.Value > DateTime.Now)
            {
                MessageBox.Show("La fecha de lanzamiento no puede ser futura", "Error");
                return;
            }
            modelos.peliculas peliculas = new modelos.peliculas();
            peliculas.Nombre = txtNombre.Text;
            peliculas.Director = txtDirector.Text;
            peliculas.FechaLanzamiento = dptFecha.Value;
            peliculas.agregarPelicula();
            MostrarPeliculas();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            int id = int.Parse(dgvPeliculas.CurrentRow.Cells[0].Value.ToString());
            modelos.peliculas peliculas = new modelos.peliculas();
            if (peliculas.eliminarPelicula(id) == true)
            {
                MessageBox.Show("pelicula eliminada correctamente");
                MostrarPeliculas();
            }
            else
            {
                MessageBox.Show("error pelotudo");
            }


        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar el nombre de la película", "Error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDirector.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del director", "Error");
                return;
            }

            if (dptFecha.Value > DateTime.Now)
            {
                MessageBox.Show("La fecha de lanzamiento no puede ser futura", "Error");
                return;
            }
            modelos.peliculas peliculas = new modelos.peliculas();
            peliculas.Nombre = txtNombre.Text;
            peliculas.Director = txtDirector.Text;
            peliculas.FechaLanzamiento = dptFecha.Value;
            peliculas.Id = int.Parse(dgvPeliculas.CurrentRow.Cells[0].Value.ToString());
            if (peliculas.actualizarPeli()==true)
            {
                MessageBox.Show("pelicula actualizada correctamente");
                MostrarPeliculas();
            }
            else
            {
                MessageBox.Show("tiren paro");
            }

        }

        private void dgvPeliculas_DoubleClick(object sender, EventArgs e)
        {
            txtNombre.Text = dgvPeliculas.CurrentRow.Cells[1].Value.ToString();
            txtDirector.Text = dgvPeliculas.CurrentRow.Cells[2].Value.ToString();
            dptFecha.Value = DateTime.Parse(dgvPeliculas.CurrentRow.Cells[3].Value.ToString());


        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvPeliculas.DataSource = null;
                dgvPeliculas.DataSource = modelos.peliculas.buscarPelicula(txtBuscar.Text);
            }
            catch (Exception es)
            {

                MessageBox.Show("error" + es);
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dgvPeliculas.DataSource = null;
                dgvPeliculas.DataSource = modelos.peliculas.buscarPelicula(txtBuscar.Text);
            }
            catch (Exception es)
            {

                MessageBox.Show("error" + es);
            }
        }
    }
}

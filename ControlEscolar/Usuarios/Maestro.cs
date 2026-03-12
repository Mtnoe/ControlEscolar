using GestorEscolar.CapaPresentacion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestorEscolar
{
    public partial class Maestro : Form
    {
        public Maestro()
        {
            InitializeComponent();

            // Esto hace que la ventana de inicio cargue automáticamente al entrar
            AbrirFormularioHijo(new FormsInicio());
        }

        // Variable para recordar qué ventana está abierta actualmente en el panel
        private Form formularioActivo = null;

        // Función para abrir cualquier ventana adentro del panel gris
        private void AbrirFormularioHijo(Form formularioHijo)
        {
            // 1. Si ya hay una ventana abierta, la cerramos para hacer espacio
            if (formularioActivo != null)
            {
                formularioActivo.Close();
            }

            formularioActivo = formularioHijo;

            // 2. Le quitamos los bordes de ventana normal de Windows
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;

            // 3. Le decimos que se estire para llenar todo el panel gris
            formularioHijo.Dock = DockStyle.Fill;

            // 4. ¡La metemos al panel contenedor!
            this.panelContenedor.Controls.Add(formularioHijo);
            this.panelContenedor.Tag = formularioHijo;
            formularioHijo.BringToFront();

            // 5. La mostramos
            formularioHijo.Show();
        }

        private void Maestro_Load(object sender, EventArgs e)
        {

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            // Mandamos a llamar a nuestra nueva ventana FormInicio
            AbrirFormularioHijo(new FormsInicio());
        }

        private void btnAlumnos_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormAlumnos());
        }

        private void Maestro_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                Application.Exit();
            }
            catch (Exception)
            {
                System.Environment.Exit(0);
            }
        }

        private void btnMaterias_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormMaterias());
        }

        private void btnCalificaciones_Click(object sender, EventArgs e)
        {

        }

        private void btnAsistencias_Click(object sender, EventArgs e)
        {

        }

        private void btnReportes_Click(object sender, EventArgs e)
        {

        }
    }
}

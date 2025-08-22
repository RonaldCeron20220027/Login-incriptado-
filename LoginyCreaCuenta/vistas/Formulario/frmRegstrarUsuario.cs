using BCrypt.Net;
using Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vistas.Formulario
{
    public partial class frmRegstrarUsuario : UserControl
    {
        public frmRegstrarUsuario()
        {
            InitializeComponent();
        }

      

        private void cargarRoles()
        {
            cbRol.DataSource = null;
            cbRol.DataSource =Usuario.cargarRol();
            cbRol.DisplayMember = "Nombre";
            cbRol.ValueMember = "Id_Roles";


            //cbRol.DataSource = Usuario.cargarRol(); // <-- debe devolver un DataTable
            //cbRol.DisplayMember = "Nombre";
            //cbRol.ValueMember = "Id_Roles";
        }

        private void btnCrearCuenta_Click(object sender, EventArgs e)
        {
            Usuario user = new Usuario();
            user.Nombre = txtNombre.Text;
            user.Email = txtCorreo.Text;
            user.Clave = BCrypt.Net.BCrypt.HashPassword(txtpass.Text);
            user.RolId = Convert.ToInt32(cbRol.SelectedValue);
            if (user.RegistrarUsuario())
            { MessageBox.Show("Usuario registrado: Bienvenido" + user.Nombre); }
        }

        private void frmRegstrarUsuario_Load(object sender, EventArgs e)
        {
            cargarRoles();
        }
    }
}

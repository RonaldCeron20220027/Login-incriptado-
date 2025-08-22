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
    public partial class frmPrincipalRegistro : Form
    {
        frmRegstrarUsuario frmRegstrarUsuario = new frmRegstrarUsuario();
        frnLogin frnLogin = new frnLogin();
        public frmPrincipalRegistro()
        {
            InitializeComponent();
        }

        private void btncrearCuenta_Click(object sender, EventArgs e)
        {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Controls.Add(frmRegstrarUsuario);
        }

        private void btnInicarsesion_Click(object sender, EventArgs e)
        {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Controls.Add(frnLogin);
        }

        private void frmPrincipalRegistro_Load(object sender,EventArgs e)
        {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Controls.Add(frnLogin);
        }
    }
}

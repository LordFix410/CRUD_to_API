using Capa_Datos;
using Capa_Entidad;
using Capa_Negocio;
using CRUD.elementos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CRUD
{
    public partial class frmCrud : Form
    {
        public frmCrud()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {


        }

        private void frmCrud_Load(object sender, EventArgs e)
        {
            //Dejar txtId con id 0:
            txtId.Text = "0";
            //Llenar combo para genero:
            cboGenero.Items.Add(new Combo() { value = 1, text = "MASCULINO"});
            cboGenero.Items.Add(new Combo() { value = 0, text = "FEMENINO"});

            cboGenero.DisplayMember = "text";
            cboGenero.ValueMember = "value";
            cboGenero.SelectedIndex = 0;

            //llenar combobox PUESTOS
            CN_Puestos puestos = new CN_Puestos();
            List<Puesto> lista = puestos.listar();
            foreach(Puesto iten in lista)
            {
                cboPuesto.Items.Add(new Combo() { value = iten.idPuesto, text = iten.puesto});
            }
            cboPuesto.DisplayMember = "text";
            cboPuesto.ValueMember= "value";
            cboPuesto.SelectedIndex = 0;

            //llenar datagrid Usuarios
            List<Usuario> item = new CN_Usuarios().Lista();
            foreach (Usuario iten in item)
            {
                dgvDatos.Rows.Add(new object[] {
                    iten.idUsuario,
                    iten.nombre,
                    iten.apellido,
                    iten.genero ? "MASCULINO":"FEMENINO",
                    iten.puesto.puesto,
                    iten.contra });
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (txtContra.Text != txtConfCont.Text)
            {
               MessageBox.Show("Contraseña Incorrecta", "Mensaje del sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            //Creamos el usuario para luego ser usado para crearlo o editarlo
            Usuario usuario = new Usuario()
            {
                idUsuario = Convert.ToInt32(txtId.Text),
                nombre = txtNombre.Text.ToUpper(),
                apellido = txtApellido.Text.ToUpper(),
                genero = Convert.ToInt32(((Combo)cboGenero.SelectedItem).value) == 1 ? true : false,
                puesto = new Puesto() { idPuesto = Convert.ToInt32(((Combo)cboPuesto.SelectedItem).value) },
                contra = txtContra.Text
            };
            //variable para obtener la respuesta de cualquiera de los dos:
            string mensaje = string.Empty;

            //validamos si el usuario se creara, o editara
            if (txtId.Text == "0")
            {
                int idUsuarioGenerado = new CN_Usuarios().Registrar(usuario, out mensaje);
                MessageBox.Show(mensaje, "MENSAJE DEL SISTEMA", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //LLENAMOS DATA
                if(idUsuarioGenerado != 0)
                {
                    dgvDatos.Rows.Add(
                    idUsuarioGenerado,
                    txtNombre.Text,
                    txtApellido.Text,
                    cboGenero.Text,
                    cboPuesto.Text,
                    txtContra.Text);
                }
            }
            else//para editar usuario
            {
                bool respuesta = new CN_Usuarios().Editar(usuario, out mensaje);
                MessageBox.Show(mensaje, "MENSAJE DEL SISTEMA", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (respuesta)
                {
                    int indice = Convert.ToInt32(txtIndice.Text);
                    dgvDatos.Rows[indice].Cells["cID"].Value = txtId.Text;
                    dgvDatos.Rows[indice].Cells["cNombre"].Value = txtNombre.Text;
                    dgvDatos.Rows[indice].Cells["cApellido"].Value = txtApellido.Text;
                    dgvDatos.Rows[indice].Cells["cContraseña"].Value = txtContra.Text;
                    dgvDatos.Rows[indice].Cells["cGenero"].Value = cboGenero.Text;
                    dgvDatos.Rows[indice].Cells["cPuesto"].Value = cboPuesto.Text;
                }
            }
            Limpiartxt();
        }

        private void dtgDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtgDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int indice = e.RowIndex;
            if(indice != -1)
            {
                txtId.Text = Convert.ToString(dgvDatos.Rows[indice].Cells["cID"].Value);
                txtNombre.Text = Convert.ToString(dgvDatos.Rows[indice].Cells["cNombre"].Value);
                txtApellido.Text = Convert.ToString(dgvDatos.Rows[indice].Cells["cApellido"].Value);
                cboGenero.SelectedIndex = cboGenero.FindString(Convert.ToString(dgvDatos.Rows[indice].Cells["cGenero"].Value));
                cboPuesto.SelectedIndex = cboPuesto.FindStringExact(Convert.ToString(dgvDatos.Rows[indice].Cells["cPuesto"].Value));
                txtContra.Text = Convert.ToString(dgvDatos.Rows[indice].Cells["cContraseña"].Value);
                txtConfCont.Text = txtContra.Text;
                txtIndice.Text = Convert.ToString(indice);
            }
        }
        private void Limpiartxt()
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtConfCont.Text = "";
            txtContra.Text = "";
            txtId.Text = "0";
            cboGenero.SelectedIndex = 0;
            cboPuesto.SelectedIndex = 0;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiartxt();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            

            if(MessageBox.Show("DESEA ELIMINAR EL USUARIO?", "MENSAJE DEL SISTEMA", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                int id = Convert.ToInt32(txtId.Text);
                string mensaje = string.Empty;
                bool respuesta = new CN_Usuarios().Eliminar(id, out mensaje);
                MessageBox.Show(mensaje, "MENSAJE DEL SISTEMA", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiartxt();

                dgvDatos.Rows.RemoveAt(Convert.ToInt32(txtIndice.Text));
            }
        }
    }
}
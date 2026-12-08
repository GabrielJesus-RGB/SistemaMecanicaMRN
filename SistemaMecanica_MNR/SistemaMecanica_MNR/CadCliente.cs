using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaMecanica_MNR
{
    public partial class CadCliente : Form
    {
        public CadCliente()
        {
            InitializeComponent();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void CadCliente_Load(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            //validação do campo Nome
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("O campo Código é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTelefone.Text))
            {
                MessageBox.Show("O campo Telefone é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefone.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("O campo E-mail é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEndereco.Text))
            {
                MessageBox.Show("O campo Endereço é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEndereco.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCEP.Text))
            {
                MessageBox.Show("O campo CEP é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCEP.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRua.Text))
            {
                MessageBox.Show("O campo Rua é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRua.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNumero.Text))
            {
                MessageBox.Show("O campo Número é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumero.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtBairro.Text))
            {
                MessageBox.Show("O campo Bairro é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBairro.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCidade.Text))
            {
                MessageBox.Show("O campo Cidade é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCidade.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPais.Text))
            {
                MessageBox.Show("O campo País é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPais.Focus();
                return;
            }
            //Validação do Gernero
            if (!rbtMasculino.Checked && !rbtFeminino.Checked && !rbtOutros.Checked)
            {
                MessageBox.Show("Selecione uma opção!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            if (cbEstado.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cbEstado.Text)) ;
            {
                MessageBox.Show("Selecione um Estado!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }   
    }
}

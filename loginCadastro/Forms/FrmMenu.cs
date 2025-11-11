using loginCadastro.DAO;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using loginCadastro.Forms;

namespace loginCadastro.Forms
{
    public partial class FrmMenu : Form
    {
        private ClienteDAO clienteDAO;
        private TextBox txtPesquisa;
        private Button btnPesquisar;

        public FrmMenu()
        {
            InitializeComponent();
            clienteDAO = new ClienteDAO();
            ConfigurarFormulario();
        }

        private void ConfigurarFormulario()
        {
            AdicionarCampoPesquisa();

            btnCriar.Click += btnCriar_Click;
            btnEditar.Click += btnEditar_Click;
            btnPesquisar.Click += btnPesquisar_Click;
            dgvLista.SelectionChanged += dgvLista_SelectionChanged;

            // Carregar dados iniciais
            CarregarClientes();
        }

        private void AdicionarCampoPesquisa()
        {
            // Label de pesquisa
            Label lblPesquisa = new Label();
            lblPesquisa.Text = "Pesquisar por CPF:";
            lblPesquisa.Location = new Point(160, 25);
            lblPesquisa.Size = new Size(130, 25);
            lblPesquisa.Font = new Font("Franklin Gothic Medium", 10F, FontStyle.Bold);
            lblPesquisa.ForeColor = Color.FromArgb(196, 115, 208);
            this.Controls.Add(lblPesquisa);

            // Campo de texto para pesquisa
            txtPesquisa = new TextBox();
            txtPesquisa.Location = new Point(295, 25);
            txtPesquisa.Size = new Size(160, 25);
            txtPesquisa.Font = new Font("Microsoft Sans Serif", 10F);
            this.Controls.Add(txtPesquisa);

            // Botão pesquisar
            btnPesquisar = new Button();
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.Location = new Point(465, 25);
            btnPesquisar.Size = new Size(90, 25);
            btnPesquisar.BackColor = Color.FromArgb(196, 115, 208);
            btnPesquisar.ForeColor = Color.White;
            btnPesquisar.Font = new Font("Franklin Gothic Medium", 9F, FontStyle.Bold);
            btnPesquisar.FlatStyle = FlatStyle.Flat;
            btnPesquisar.FlatAppearance.BorderSize = 0;
            this.Controls.Add(btnPesquisar);
        }

        private void CarregarClientes()
        {
            try
            {
                DataTable clientes = clienteDAO.ListarParaGrid();
                dgvLista.DataSource = clientes;
                ConfigurarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar clientes: {ex.Message}", "Erro",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarGrid()
        {
            if (dgvLista.Columns.Count > 0)
            {
                dgvLista.Columns["id"].Visible = false;
                dgvLista.Columns["nome_completo"].HeaderText = "Nome Completo";
                dgvLista.Columns["cpf"].HeaderText = "CPF";
                dgvLista.Columns["celular"].HeaderText = "Celular";
                dgvLista.Columns["email"].HeaderText = "E-mail";
                dgvLista.Columns["endereco"].HeaderText = "Endereço";
                dgvLista.Columns["status"].HeaderText = "Status";
                dgvLista.Columns["nome_completo"].Width = 200;
                dgvLista.Columns["cpf"].Width = 120;
                dgvLista.Columns["celular"].Width = 120;
                dgvLista.Columns["email"].Width = 150;
                dgvLista.Columns["endereco"].Width = 180;
                dgvLista.Columns["status"].Width = 100;
            }
        }

        private void btnCriar_Click(object sender, EventArgs e)
        {
            FrmClientes formCliente = new FrmClientes();
            formCliente.ShowDialog();
            CarregarClientes();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvLista.SelectedRows.Count > 0)
            {
                int clienteId = Convert.ToInt32(dgvLista.SelectedRows[0].Cells["id"].Value);

                FrmClientes formCliente = new FrmClientes();
                formCliente.CarregarClienteParaEdicao(clienteId);
                formCliente.ShowDialog();
                CarregarClientes();
            }
            else
            {
                MessageBox.Show("Selecione um cliente para editar!", "Aviso",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            string cpf = txtPesquisa.Text.Trim();

            if (string.IsNullOrEmpty(cpf))
            {
                CarregarClientes();
                return;
            }

            try
            {
                DataTable clientes = clienteDAO.PesquisarPorCpf(cpf);
                dgvLista.DataSource = clientes;
                ConfigurarGrid();

                if (clientes.Rows.Count == 0)
                {
                    MessageBox.Show("Nenhum cliente encontrado com este CPF!", "Aviso",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao pesquisar: {ex.Message}", "Erro",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvLista_SelectionChanged(object sender, EventArgs e)
        {
            btnEditar.Enabled = dgvLista.SelectedRows.Count > 0;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}

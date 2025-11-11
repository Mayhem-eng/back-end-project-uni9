using loginCadastro.DAO;
using loginCadastro.Models;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace loginCadastro
{
    public partial class FrmClientes : Form
    {
        private ClienteDAO clienteDAO;
        private int clienteIdAtual = 0;

        public FrmClientes()
        {
            InitializeComponent();
            clienteDAO = new ClienteDAO();
            ConfigurarFormulario();
        }

        private void ConfigurarFormulario()
        {
            this.Size = new Size(820, 500);
            this.Text = "Sistema de Cadastro de Clientes";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Configurar eventos
            //btnCriar.Click += btnCriar_Click;
            //btnEditar.Click += btnEditar_Click;
            //btnDeletar.Click += btnDeletar_Click;
            //btnLimpar.Click += btnLimpar_Click;
            //btnPesquisar.Click += btnPesquisar_Click;
            //gridClientes.SelectionChanged += gridClientes_SelectionChanged;
            //btnSair.Click += btnSair_Click;

            //// Carregar dados iniciais
            //CarregarClientes();
        }

        private void CarregarClientes()
        {
            try
            {
                DataTable clientes = clienteDAO.ListarParaGrid();
                //gridClientes.DataSource = clientes;

                //ConfigurarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar clientes: {ex.Message}", "Erro",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //private void ConfigurarGrid()
        //{
        //    if (gridClientes.Columns.Count > 0)
        //    {
        //        gridClientes.Columns["id"].Visible = false;
        //        gridClientes.Columns["nome_completo"].HeaderText = "Nome Completo";
        //        gridClientes.Columns["cpf"].HeaderText = "CPF";
        //        gridClientes.Columns["celular"].HeaderText = "Celular";
        //        gridClientes.Columns["email"].HeaderText = "E-mail";
        //        gridClientes.Columns["endereco"].HeaderText = "Endereço";
        //        gridClientes.Columns["status"].HeaderText = "Status";

        //        // Ajustar largura das colunas
        //        gridClientes.Columns["nome_completo"].Width = 150;
        //        gridClientes.Columns["cpf"].Width = 100;
        //        gridClientes.Columns["celular"].Width = 100;
        //        gridClientes.Columns["email"].Width = 120;
        //        gridClientes.Columns["endereco"].Width = 150;
        //        gridClientes.Columns["status"].Width = 80;
        //    }
        //}

        private void btnCriar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                try
                {
                    Cliente cliente = new Cliente
                    {
                        NomeCompleto = txtNomeCliente.Text.Trim(),
                        CPF = txtCpf.Text.Trim(),
                        Celular = txtCelular.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        Endereco = txtEndereco.Text.Trim(),
                        Status = "Ativo"
                    };

                    if (clienteDAO.Cadastrar(cliente))
                    {
                        MessageBox.Show("Cliente cadastrado com sucesso!", "Sucesso",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimparCampos();
                        CarregarClientes();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao cadastrar cliente: {ex.Message}", "Erro",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (clienteIdAtual == 0)
            {
                MessageBox.Show("Selecione um cliente para editar!", "Aviso",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ValidarCampos())
            {
                try
                {
                    Cliente cliente = new Cliente
                    {
                        Id = clienteIdAtual,
                        NomeCompleto = txtNomeCliente.Text.Trim(),
                        CPF = txtCpf.Text.Trim(),
                        Celular = txtCelular.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        Endereco = txtEndereco.Text.Trim(),
                        //Status = cmbStatus.Text
                    };

                    if (clienteDAO.Atualizar(cliente))
                    {
                        MessageBox.Show("Cliente atualizado com sucesso!", "Sucesso",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimparCampos();
                        CarregarClientes();
                        clienteIdAtual = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao atualizar cliente: {ex.Message}", "Erro",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDeletar_Click(object sender, EventArgs e)
        {
            if (clienteIdAtual == 0)
            {
                MessageBox.Show("Selecione um cliente para deletar!", "Aviso",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resultado = MessageBox.Show("Tem certeza que deseja deletar este cliente?\n\nO cliente será marcado como 'Cancelado'.",
                                          "Confirmação",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    if (clienteDAO.Excluir(clienteIdAtual))
                    {
                        MessageBox.Show("Cliente deletado com sucesso!", "Sucesso",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimparCampos();
                        CarregarClientes();
                        clienteIdAtual = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao deletar cliente: {ex.Message}", "Erro",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }


        //habilitar botao de pesquisa


        //private void btnPesquisar_Click(object sender, EventArgs e)
        //{
        //    string cpf = txtNomeCliente.Text.Trim();

        //    if (string.IsNullOrEmpty(cpf))
        //    {
        //        CarregarClientes();
        //        return;
        //    }

        //    try
        //    {
        //        DataTable clientes = clienteDAO.PesquisarPorCpf(cpf);
        //        gridClientes.DataSource = clientes;
        //        ConfigurarGrid();

        //        if (clientes.Rows.Count == 0)
        //        {
        //            MessageBox.Show("Nenhum cliente encontrado com este CPF!", "Aviso",
        //                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Erro ao pesquisar cliente: {ex.Message}", "Erro",
        //                      MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}


        //grid dos clientes - ajustar
        //private void gridClientes_SelectionChanged(object sender, EventArgs e)
        //{
        //    if (gridClientes.SelectedRows.Count > 0)
        //    {
        //        DataGridViewRow linha = gridClientes.SelectedRows[0];
        //        clienteIdAtual = Convert.ToInt32(linha.Cells["id"].Value);

        //        // Buscar dados completos do cliente
        //        Cliente cliente = clienteDAO.BuscarPorId(clienteIdAtual);

        //        if (cliente != null)
        //        {
        //            txtNomeCliente.Text = cliente.NomeCompleto;
        //            txtCpf.Text = cliente.CPF;
        //            txtCelular.Text = cliente.Celular;
        //            txtEmail.Text = cliente.Email;
        //            txtEndereco.Text = cliente.Endereco;
        //            cbStatus.Text = cliente.Status;
        //        }
        //    }
        //}

        private void btnSair_Click(object sender, EventArgs e)
        {
            var resultado = MessageBox.Show("Deseja realmente sair do sistema?", "Confirmação",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtNomeCliente.Text.Trim()))
            {
                MessageBox.Show("Por favor, preencha o nome completo!", "Aviso",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomeCliente.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtCpf.Text.Trim()))
            {
                MessageBox.Show("Por favor, preencha o CPF!", "Aviso",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCpf.Focus();
                return false;
            }

            return true;
        }

        private void LimparCampos()
        {
            txtNomeCliente.Clear();
            txtCpf.Clear();
            txtCelular.Clear();
            txtEmail.Clear();
            txtEndereco.Clear();
            txtNomeCliente.Clear();
            //cmbStatus.Text = "Ativo";
            clienteIdAtual = 0;
            //gridClientes.ClearSelection();
            //txtNome.Focus();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Application.Exit();
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmClientes));
            this.txtNomeCliente = new System.Windows.Forms.TextBox();
            this.lblNomeCliente = new System.Windows.Forms.Label();
            this.lblCpf = new System.Windows.Forms.Label();
            this.lblCelular = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEndereco = new System.Windows.Forms.Label();
            this.txtCpf = new System.Windows.Forms.MaskedTextBox();
            this.txtCelular = new System.Windows.Forms.MaskedTextBox();
            this.txtEndereco = new System.Windows.Forms.TextBox();
            this.lblSituacaoCadastral = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.CheckBox();
            this.lblUF = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnCadastrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNomeCliente
            // 
            this.txtNomeCliente.Location = new System.Drawing.Point(469, 84);
            this.txtNomeCliente.Name = "txtNomeCliente";
            this.txtNomeCliente.Size = new System.Drawing.Size(367, 22);
            this.txtNomeCliente.TabIndex = 0;
            // 
            // lblNomeCliente
            // 
            this.lblNomeCliente.AutoSize = true;
            this.lblNomeCliente.BackColor = System.Drawing.Color.Transparent;
            this.lblNomeCliente.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(115)))), ((int)(((byte)(208)))));
            this.lblNomeCliente.Location = new System.Drawing.Point(472, 46);
            this.lblNomeCliente.Name = "lblNomeCliente";
            this.lblNomeCliente.Size = new System.Drawing.Size(169, 25);
            this.lblNomeCliente.TabIndex = 2;
            this.lblNomeCliente.Text = "Nome do Cliente";
            // 
            // lblCpf
            // 
            this.lblCpf.AutoSize = true;
            this.lblCpf.BackColor = System.Drawing.Color.Transparent;
            this.lblCpf.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCpf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(115)))), ((int)(((byte)(208)))));
            this.lblCpf.Location = new System.Drawing.Point(472, 124);
            this.lblCpf.Name = "lblCpf";
            this.lblCpf.Size = new System.Drawing.Size(49, 25);
            this.lblCpf.TabIndex = 3;
            this.lblCpf.Text = "CPF";
            // 
            // lblCelular
            // 
            this.lblCelular.AutoSize = true;
            this.lblCelular.BackColor = System.Drawing.Color.Transparent;
            this.lblCelular.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCelular.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(115)))), ((int)(((byte)(208)))));
            this.lblCelular.Location = new System.Drawing.Point(610, 124);
            this.lblCelular.Name = "lblCelular";
            this.lblCelular.Size = new System.Drawing.Size(80, 25);
            this.lblCelular.TabIndex = 5;
            this.lblCelular.Text = "Celular";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(115)))), ((int)(((byte)(208)))));
            this.lblEmail.Location = new System.Drawing.Point(472, 193);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(72, 25);
            this.lblEmail.TabIndex = 7;
            this.lblEmail.Text = "E-mail";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(469, 221);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(367, 22);
            this.txtEmail.TabIndex = 8;
            // 
            // lblEndereco
            // 
            this.lblEndereco.AutoSize = true;
            this.lblEndereco.BackColor = System.Drawing.Color.Transparent;
            this.lblEndereco.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndereco.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(115)))), ((int)(((byte)(208)))));
            this.lblEndereco.Location = new System.Drawing.Point(468, 264);
            this.lblEndereco.Name = "lblEndereco";
            this.lblEndereco.Size = new System.Drawing.Size(100, 25);
            this.lblEndereco.TabIndex = 9;
            this.lblEndereco.Text = "Endereço";
            // 
            // txtCpf
            // 
            this.txtCpf.Location = new System.Drawing.Point(469, 152);
            this.txtCpf.Mask = "000.000.000-00";
            this.txtCpf.Name = "txtCpf";
            this.txtCpf.Size = new System.Drawing.Size(99, 22);
            this.txtCpf.TabIndex = 10;
            // 
            // txtCelular
            // 
            this.txtCelular.Location = new System.Drawing.Point(604, 152);
            this.txtCelular.Mask = "(00)00000-0000";
            this.txtCelular.Name = "txtCelular";
            this.txtCelular.Size = new System.Drawing.Size(108, 22);
            this.txtCelular.TabIndex = 11;
            // 
            // txtEndereco
            // 
            this.txtEndereco.Location = new System.Drawing.Point(465, 304);
            this.txtEndereco.Name = "txtEndereco";
            this.txtEndereco.Size = new System.Drawing.Size(371, 22);
            this.txtEndereco.TabIndex = 12;
            this.txtEndereco.TextChanged += new System.EventHandler(this.txtEndereco_TextChanged);
            // 
            // lblSituacaoCadastral
            // 
            this.lblSituacaoCadastral.AutoSize = true;
            this.lblSituacaoCadastral.BackColor = System.Drawing.Color.Transparent;
            this.lblSituacaoCadastral.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSituacaoCadastral.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(115)))), ((int)(((byte)(208)))));
            this.lblSituacaoCadastral.Location = new System.Drawing.Point(599, 340);
            this.lblSituacaoCadastral.Name = "lblSituacaoCadastral";
            this.lblSituacaoCadastral.Size = new System.Drawing.Size(193, 25);
            this.lblSituacaoCadastral.TabIndex = 13;
            this.lblSituacaoCadastral.Text = "Situação Cadastral";
            // 
            // cbStatus
            // 
            this.cbStatus.AutoSize = true;
            this.cbStatus.BackColor = System.Drawing.Color.Transparent;
            this.cbStatus.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(115)))), ((int)(((byte)(208)))));
            this.cbStatus.Location = new System.Drawing.Point(608, 368);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(82, 29);
            this.cbStatus.TabIndex = 14;
            this.cbStatus.Text = "Ativo";
            this.cbStatus.UseVisualStyleBackColor = false;
            // 
            // lblUF
            // 
            this.lblUF.AutoSize = true;
            this.lblUF.BackColor = System.Drawing.Color.Transparent;
            this.lblUF.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUF.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(115)))), ((int)(((byte)(208)))));
            this.lblUF.Location = new System.Drawing.Point(472, 340);
            this.lblUF.Name = "lblUF";
            this.lblUF.Size = new System.Drawing.Size(36, 25);
            this.lblUF.TabIndex = 15;
            this.lblUF.Text = "UF";
            // 
            // comboBox1
            // 
            this.comboBox1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBox1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Acre",
            "Alagoas",
            "Amapá",
            "Amazonas",
            "Bahia",
            "Ceará",
            "Distrito Federal",
            "Espírito Santo",
            "Goiás",
            "Maranhão",
            "Mato Grosso",
            "Mato Grosso do Sul",
            "Minas Gerais",
            "Pará",
            "Paraíba",
            "Paraná",
            "Pernambuco",
            "Piauí",
            "Rio de Janeiro",
            "Rio Grande do Norte",
            "Rio Grande do Sul",
            "Rondônia",
            "Roraima",
            "Santa Catarina",
            "São Paulo",
            "Sergipe",
            "Tocantins"});
            this.comboBox1.Location = new System.Drawing.Point(469, 368);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(64, 24);
            this.comboBox1.TabIndex = 16;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::loginCadastro.Properties.Resources.telaMenu;
            this.pictureBox1.Location = new System.Drawing.Point(2, -4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(448, 450);
            this.pictureBox1.TabIndex = 17;
            this.pictureBox1.TabStop = false;
            // 
            // btnCadastrar
            // 
            this.btnCadastrar.Location = new System.Drawing.Point(504, 466);
            this.btnCadastrar.Name = "btnCadastrar";
            this.btnCadastrar.Size = new System.Drawing.Size(100, 40);
            this.btnCadastrar.TabIndex = 18;
            this.btnCadastrar.Text = "Salvar";
            this.btnCadastrar.UseVisualStyleBackColor = true;
            // 
            // FrmClientes
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(848, 535);
            this.Controls.Add(this.btnCadastrar);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.lblUF);
            this.Controls.Add(this.cbStatus);
            this.Controls.Add(this.lblSituacaoCadastral);
            this.Controls.Add(this.txtEndereco);
            this.Controls.Add(this.txtCelular);
            this.Controls.Add(this.txtCpf);
            this.Controls.Add(this.lblEndereco);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblCelular);
            this.Controls.Add(this.lblCpf);
            this.Controls.Add(this.lblNomeCliente);
            this.Controls.Add(this.txtNomeCliente);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmClientes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Clientes";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (ValidarCamposCadastro())
            {
                try
                {
                    Cliente cliente = new Cliente
                    {
                        NomeCompleto = txtNomeCliente.Text.Trim(),
                        CPF = txtCpf.Text.Replace(".", "").Replace("-", "").Trim(),
                        Celular = txtCelular.Text.Replace("(", "").Replace(")", "").Replace("-", "").Trim(),
                        Email = txtEmail.Text.Trim(),
                        Endereco = txtEndereco.Text.Trim() + " - " + comboBox1.Text,
                        Status = cbStatus.Checked ? "Ativo" : "Inativo"
                    };

                    if (clienteDAO.Cadastrar(cliente))
                    {
                        MessageBox.Show("Cliente cadastrado com sucesso!", "Sucesso",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close(); // Fecha o formulário após cadastro
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao cadastrar cliente: {ex.Message}", "Erro",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Validação específica para o cadastro
        private bool ValidarCamposCadastro()
        {
            if (string.IsNullOrEmpty(txtNomeCliente.Text.Trim()))
            {
                MessageBox.Show("Por favor, preencha o nome completo!", "Aviso",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomeCliente.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtCpf.Text.Trim()) || !txtCpf.MaskCompleted)
            {
                MessageBox.Show("Por favor, preencha o CPF corretamente!", "Aviso",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCpf.Focus();
                return false;
            }

            return true;
        }

        // Método para carregar dados quando for edição
        public void CarregarClienteParaEdicao(int clienteId)
        {
            try
            {
                Cliente cliente = clienteDAO.BuscarPorId(clienteId);
                if (cliente != null)
                {
                    txtNomeCliente.Text = cliente.NomeCompleto;
                    txtCpf.Text = cliente.CPF;
                    txtCelular.Text = cliente.Celular;
                    txtEmail.Text = cliente.Email;

                    // Separar endereço e UF se necessário
                    if (cliente.Endereco.Contains(" - "))
                    {
                        string[] partes = cliente.Endereco.Split(new string[] { " - " }, StringSplitOptions.None);
                        txtEndereco.Text = partes[0];
                        if (partes.Length > 1) comboBox1.Text = partes[1];
                    }
                    else
                    {
                        txtEndereco.Text = cliente.Endereco;
                    }

                    cbStatus.Checked = cliente.Status == "Ativo";
                    btnCadastrar.Text = "Atualizar";
                    this.Text = "Editar Cliente";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar cliente: {ex.Message}", "Erro",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEndereco_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
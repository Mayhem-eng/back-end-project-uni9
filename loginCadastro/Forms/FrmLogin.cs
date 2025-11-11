using loginCadastro.Forms;
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace loginCadastro
{
    public partial class FrmLogin : Form
    {
        // visibilidade da senha
        private bool senhaVisivel = false;
        private Image olhoAberto;
        private Image olhoFechado;

        //tentativas senha
        private int tentativasRestantes = 3;
        private DateTime? tempoBloqueio = null;
        private string usuarioBloqueado = "";
        private const int TEMPO_BLOQUEIO_SEGUNDOS = 60; 



        public FrmLogin()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        private void ConfigurarFormulario()
        {
            this.Size = new Size(800, 450);
            this.AutoScaleMode = AutoScaleMode.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            CarregarImagensOlho();
            ConfigurarBotaoSenha();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = true;
            lblErros.Text = "";

            timerBloqueio = new System.Windows.Forms.Timer();
            timerBloqueio.Interval = 1000;
            timerBloqueio.Tick += timerBloqueio_Tick;

            // verificar se há bloqueio ativo
            CarregarEstadoBloqueio();
            VerificarBloqueio();
        }

        private void CarregarImagensOlho()
        {
            olhoAberto = Properties.Resources.iconVisivel;
            olhoFechado = Properties.Resources.iconInvisivel;
        }

        private void ConfigurarBotaoSenha()
        {
            btnVerSenha.Image = olhoFechado;
            btnVerSenha.SizeMode = PictureBoxSizeMode.StretchImage;
            btnVerSenha.Cursor = Cursors.Hand;
        }

        private void btnVerSenha_Click(object sender, EventArgs e)
        {
            senhaVisivel = !senhaVisivel;

            if (senhaVisivel)
            {
                btnVerSenha.Image = olhoAberto;
                txtSenha.UseSystemPasswordChar = false;
            }
            else
            {
                btnVerSenha.Image = olhoFechado;
                txtSenha.UseSystemPasswordChar = true;
            }
        }

        private bool ValidarLogin(string usuario, string senha)
        {
            ConexaoBD conexaoBD = new ConexaoBD();

            try
            {
                if (conexaoBD.Conectar())
                {
                    string query = "SELECT senha FROM administradores WHERE usuario = @usuario";

                    using (MySqlCommand comando = new MySqlCommand(query, conexaoBD.ObterConexao()))
                    {
                        comando.Parameters.AddWithValue("@usuario", usuario);

                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string hashSalvo = reader["senha"].ToString();
                                // CORRETO: VerificarHash(senhaDigitada, hashSalvo)
                                return Criptografia.VerificarHash(senha, hashSalvo);
                            }
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                lblErros.Text = $"Erro ao conectar com o banco: {ex.Message}";
                return false;
            }
            finally
            {
                conexaoBD.Desconectar();
            }
        }
        private void btnEntrar_Click_1(object sender, EventArgs e)
        {
            // verifica se está bloqueado antes de processar o login
            if (tempoBloqueio.HasValue) return;

            string usuario = txtUsuario.Text.Trim();
            string senha = txtSenha.Text;

            // validação básica dos campos
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(senha))
            {
                lblErros.Text = "Por favor, preencha todos os campos!";
                return;
            }

            // valida no banco de dados
            if (ValidarLogin(usuario, senha))
            {
                lblErros.Text = "";

                // resetar tentativas em caso de sucesso
                tentativasRestantes = 3;
                SalvarEstadoBloqueio();

                try
                {
                    FrmMenu formMenu = new FrmMenu();
                    formMenu.FormClosed += (s, args) => this.Close();
                    formMenu.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao abrir o menu: {ex.Message}", "Erro",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Show();
                }
            }
            else
            {
                RegistrarTentativaFalha(usuario);
            }
        }

        // registra tentativas falhas e gerencia bloqueio
        private void RegistrarTentativaFalha(string usuario)
        {
            tentativasRestantes--;

            if (tentativasRestantes > 0)
            {
                if (tentativasRestantes == 1)
                {
                    lblErros.Text = $"Usuário ou senha incorretos! Última tentativa.";
                }
                else
                {
                    lblErros.Text = $"Usuário ou senha incorretos! Restam {tentativasRestantes} tentativas.";
                }
            }
            else
            {
                IniciarBloqueio(usuario);
            }
        }

        // inicia o bloqueio do usuário
        private void IniciarBloqueio(string usuario)
        {
            tempoBloqueio = DateTime.Now.AddSeconds(TEMPO_BLOQUEIO_SEGUNDOS);
            usuarioBloqueado = usuario;

            lblErros.Text = $"Usuário bloqueado. Aguarde {TEMPO_BLOQUEIO_SEGUNDOS} segundos!";
            DesabilitarCampos();

            // Garante que o timer está configurado e inicia
            timerBloqueio.Interval = 1000;
            timerBloqueio.Start();

            // salvar estado
            SalvarEstadoBloqueio();
        }

        // verifica e gerencia o estado de bloqueio
        private void VerificarBloqueio()
        {
            if (tempoBloqueio.HasValue)
            {
                TimeSpan tempoRestante = tempoBloqueio.Value - DateTime.Now;

                if (tempoRestante.TotalSeconds > 0)
                {
                    // ainda bloqueado - atualiza contagem e inicia timer
                    int segundosRestantes = (int)tempoRestante.TotalSeconds;
                    lblErros.Text = $"Usuário bloqueado. Aguarde {segundosRestantes} segundos.";
                    DesabilitarCampos();

                    // Inicia o timer se não estiver rodando
                    if (!timerBloqueio.Enabled)
                    {
                        timerBloqueio.Start();
                    }
                }
                else
                {
                    // bloqueio expirado - libera acesso
                    LiberarAcesso();
                }
            }
        }

        // libera o acesso após bloqueio expirado
        private void LiberarAcesso()
        {
            tempoBloqueio = null;
            usuarioBloqueado = "";
            tentativasRestantes = 3;

            HabilitarCampos();
            lblErros.Text = "Bloqueio expirado. Tente novamente.";
            SalvarEstadoBloqueio();
        }

        // timer para atualizar contagem do bloqueio
        // timer para atualizar contagem do bloqueio EM TEMPO REAL
        private void timerBloqueio_Tick(object sender, EventArgs e)
        {
            if (tempoBloqueio.HasValue)
            {
                TimeSpan tempoRestante = tempoBloqueio.Value - DateTime.Now;
                int segundosRestantes = (int)tempoRestante.TotalSeconds;

                if (segundosRestantes > 0)
                {
                    lblErros.Text = $"Usuário bloqueado. Aguarde {segundosRestantes} segundos.";
                }
                else
                {
                    timerBloqueio.Stop();
                    LiberarAcesso();
                }
            }
            else
            {
                timerBloqueio.Stop();
            }
        }

        // habilita/desabilita campos do formulário
        private void DesabilitarCampos()
        {
            txtUsuario.Enabled = false;
            txtSenha.Enabled = false;
            btnEntrar.Enabled = false;
            btnVerSenha.Enabled = false;
        }

        private void HabilitarCampos()
        {
            txtUsuario.Enabled = true;
            txtSenha.Enabled = true;
            btnEntrar.Enabled = true;
            btnVerSenha.Enabled = true;
        }

        // persistência do estado de bloqueio
        private void SalvarEstadoBloqueio()
        {
            Properties.Settings.Default.TempoBloqueio = tempoBloqueio.HasValue ? tempoBloqueio.Value : DateTime.MinValue;
            Properties.Settings.Default.UsuarioBloqueado = usuarioBloqueado;
            Properties.Settings.Default.TentativasRestantes = tentativasRestantes;
            Properties.Settings.Default.Save();
        }

        private void CarregarEstadoBloqueio()
        {
            DateTime tempoSalvo = Properties.Settings.Default.TempoBloqueio;
            if (tempoSalvo > DateTime.Now && tempoSalvo != DateTime.MinValue)
            {
                tempoBloqueio = tempoSalvo;
                usuarioBloqueado = Properties.Settings.Default.UsuarioBloqueado;
                tentativasRestantes = Properties.Settings.Default.TentativasRestantes;
            }
        }

        private void lblEsqueciSenha_Click(object sender, EventArgs e)
        {
            // implementar recuperação de senha (ou pelo menos exibir um texto informando para entrar em contato c/ suporte
        }

        private void iconUsuario_Click(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }
    }
}
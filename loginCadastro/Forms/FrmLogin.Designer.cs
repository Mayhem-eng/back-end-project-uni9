namespace loginCadastro
{
    partial class FrmLogin
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblSenha = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtSenha = new System.Windows.Forms.TextBox();
            this.btnEntrar = new System.Windows.Forms.Button();
            this.lblEsqueciSenha = new System.Windows.Forms.Label();
            this.lblErros = new System.Windows.Forms.Label();
            this.timerBloqueio = new System.Windows.Forms.Timer(this.components);
            this.btnVerSenha = new System.Windows.Forms.PictureBox();
            this.iconSenha = new System.Windows.Forms.PictureBox();
            this.fundoLogin = new System.Windows.Forms.PictureBox();
            this.iconUsuario = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.btnVerSenha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconSenha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fundoLogin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconUsuario)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(115)))), ((int)(((byte)(208)))));
            this.lblUsuario.Location = new System.Drawing.Point(562, 47);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(85, 25);
            this.lblUsuario.TabIndex = 1;
            this.lblUsuario.Text = "Usuário";
            // 
            // lblSenha
            // 
            this.lblSenha.AutoSize = true;
            this.lblSenha.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSenha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(115)))), ((int)(((byte)(208)))));
            this.lblSenha.Location = new System.Drawing.Point(564, 134);
            this.lblSenha.Name = "lblSenha";
            this.lblSenha.Size = new System.Drawing.Size(71, 25);
            this.lblSenha.TabIndex = 2;
            this.lblSenha.Text = "Senha";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsuario.Location = new System.Drawing.Point(534, 75);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(166, 27);
            this.txtUsuario.TabIndex = 3;
            // 
            // txtSenha
            // 
            this.txtSenha.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSenha.Location = new System.Drawing.Point(534, 161);
            this.txtSenha.Name = "txtSenha";
            this.txtSenha.Size = new System.Drawing.Size(166, 27);
            this.txtSenha.TabIndex = 4;
            // 
            // btnEntrar
            // 
            this.btnEntrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(115)))), ((int)(((byte)(208)))));
            this.btnEntrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEntrar.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntrar.ForeColor = System.Drawing.Color.White;
            this.btnEntrar.Location = new System.Drawing.Point(567, 206);
            this.btnEntrar.Name = "btnEntrar";
            this.btnEntrar.Size = new System.Drawing.Size(107, 41);
            this.btnEntrar.TabIndex = 5;
            this.btnEntrar.Text = "Entrar";
            this.btnEntrar.UseVisualStyleBackColor = false;
            this.btnEntrar.Click += new System.EventHandler(this.btnEntrar_Click_1);
            // 
            // lblEsqueciSenha
            // 
            this.lblEsqueciSenha.AutoSize = true;
            this.lblEsqueciSenha.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblEsqueciSenha.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEsqueciSenha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(33)))), ((int)(((byte)(21)))));
            this.lblEsqueciSenha.Location = new System.Drawing.Point(534, 337);
            this.lblEsqueciSenha.Name = "lblEsqueciSenha";
            this.lblEsqueciSenha.Size = new System.Drawing.Size(166, 25);
            this.lblEsqueciSenha.TabIndex = 10;
            this.lblEsqueciSenha.Text = "Esqueci a senha";
            this.lblEsqueciSenha.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEsqueciSenha.Click += new System.EventHandler(this.lblEsqueciSenha_Click);
            // 
            // lblErros
            // 
            this.lblErros.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErros.ForeColor = System.Drawing.Color.Red;
            this.lblErros.Location = new System.Drawing.Point(511, 250);
            this.lblErros.Name = "lblErros";
            this.lblErros.Size = new System.Drawing.Size(220, 73);
            this.lblErros.TabIndex = 11;
            this.lblErros.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // timerBloqueio
            // 
            this.timerBloqueio.Interval = 1000;
            // 
            // btnVerSenha
            // 
            this.btnVerSenha.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerSenha.Image = global::loginCadastro.Properties.Resources.iconVisivel;
            this.btnVerSenha.Location = new System.Drawing.Point(692, 158);
            this.btnVerSenha.Name = "btnVerSenha";
            this.btnVerSenha.Size = new System.Drawing.Size(26, 25);
            this.btnVerSenha.TabIndex = 9;
            this.btnVerSenha.TabStop = false;
            this.btnVerSenha.Click += new System.EventHandler(this.btnVerSenha_Click);
            // 
            // iconSenha
            // 
            this.iconSenha.Image = global::loginCadastro.Properties.Resources.iconSenha;
            this.iconSenha.Location = new System.Drawing.Point(534, 133);
            this.iconSenha.Name = "iconSenha";
            this.iconSenha.Size = new System.Drawing.Size(24, 26);
            this.iconSenha.TabIndex = 7;
            this.iconSenha.TabStop = false;
            // 
            // fundoLogin
            // 
            this.fundoLogin.Image = ((System.Drawing.Image)(resources.GetObject("fundoLogin.Image")));
            this.fundoLogin.Location = new System.Drawing.Point(-3, 1);
            this.fundoLogin.Name = "fundoLogin";
            this.fundoLogin.Size = new System.Drawing.Size(472, 451);
            this.fundoLogin.TabIndex = 0;
            this.fundoLogin.TabStop = false;
            // 
            // iconUsuario
            // 
            this.iconUsuario.Image = global::loginCadastro.Properties.Resources.iconUsuario;
            this.iconUsuario.Location = new System.Drawing.Point(534, 47);
            this.iconUsuario.Name = "iconUsuario";
            this.iconUsuario.Size = new System.Drawing.Size(22, 21);
            this.iconUsuario.TabIndex = 6;
            this.iconUsuario.TabStop = false;
            this.iconUsuario.Click += new System.EventHandler(this.iconUsuario_Click);
            // 
            // FrmLogin
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(790, 469);
            this.Controls.Add(this.lblErros);
            this.Controls.Add(this.lblEsqueciSenha);
            this.Controls.Add(this.btnVerSenha);
            this.Controls.Add(this.iconSenha);
            this.Controls.Add(this.btnEntrar);
            this.Controls.Add(this.txtSenha);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.lblSenha);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.fundoLogin);
            this.Controls.Add(this.iconUsuario);
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmLogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.btnVerSenha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconSenha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fundoLogin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconUsuario)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox fundoLogin;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblSenha;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.Button btnEntrar;
        private System.Windows.Forms.PictureBox iconUsuario;
        private System.Windows.Forms.PictureBox iconSenha;
        private System.Windows.Forms.PictureBox btnVerSenha;
        private System.Windows.Forms.Label lblEsqueciSenha;
        private System.Windows.Forms.Label lblErros;
        private System.Windows.Forms.Timer timerBloqueio;
    }
}
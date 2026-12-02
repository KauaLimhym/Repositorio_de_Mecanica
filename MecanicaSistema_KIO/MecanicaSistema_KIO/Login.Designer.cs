namespace MecanicaSistema_KIO
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl_login = new Label();
            txtLogin = new TextBox();
            txtSenha = new TextBox();
            lbl_senha = new Label();
            btn_logar = new Button();
            SuspendLayout();
            // 
            // lbl_login
            // 
            lbl_login.AutoSize = true;
            lbl_login.Location = new Point(123, 93);
            lbl_login.Name = "lbl_login";
            lbl_login.Size = new Size(40, 15);
            lbl_login.TabIndex = 0;
            lbl_login.Text = "Login:";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(180, 93);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(186, 23);
            txtLogin.TabIndex = 1;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(180, 122);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(186, 23);
            txtSenha.TabIndex = 3;
            // 
            // lbl_senha
            // 
            lbl_senha.AutoSize = true;
            lbl_senha.Location = new Point(123, 122);
            lbl_senha.Name = "lbl_senha";
            lbl_senha.Size = new Size(45, 15);
            lbl_senha.TabIndex = 2;
            lbl_senha.Text = "Senha: ";
            // 
            // btn_logar
            // 
            btn_logar.Location = new Point(225, 171);
            btn_logar.Name = "btn_logar";
            btn_logar.Size = new Size(75, 23);
            btn_logar.TabIndex = 4;
            btn_logar.Text = "Logar";
            btn_logar.UseVisualStyleBackColor = true;
            btn_logar.Click += btn_logar_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(605, 450);
            Controls.Add(btn_logar);
            Controls.Add(txtSenha);
            Controls.Add(lbl_senha);
            Controls.Add(txtLogin);
            Controls.Add(lbl_login);
            Name = "Login";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_login;
        private TextBox txtLogin;
        private TextBox txtSenha;
        private Label lbl_senha;
        private Button btn_logar;
    }
}

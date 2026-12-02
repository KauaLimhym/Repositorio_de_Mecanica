namespace MecanicaSistema_KIO
{
    partial class Sobre
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sobre));
            lbl_autor = new Label();
            btn_retornar = new Button();
            SuspendLayout();
            // 
            // lbl_autor
            // 
            lbl_autor.AutoSize = true;
            lbl_autor.BackColor = SystemColors.Control;
            lbl_autor.Font = new Font("Segoe UI", 20F);
            lbl_autor.Location = new Point(135, 9);
            lbl_autor.Name = "lbl_autor";
            lbl_autor.Size = new Size(515, 37);
            lbl_autor.TabIndex = 0;
            lbl_autor.Text = "Autor do software: Kauã Inacio de Oliveira";
            // 
            // btn_retornar
            // 
            btn_retornar.Font = new Font("Segoe UI", 15F);
            btn_retornar.Location = new Point(328, 336);
            btn_retornar.Name = "btn_retornar";
            btn_retornar.Size = new Size(168, 58);
            btn_retornar.TabIndex = 1;
            btn_retornar.Text = "Retornar";
            btn_retornar.UseVisualStyleBackColor = true;
            btn_retornar.Click += btn_retornar_Click;
            // 
            // Sobre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_retornar);
            Controls.Add(lbl_autor);
            Name = "Sobre";
            Text = "Sobre";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_autor;
        private Button btn_retornar;
    }
}
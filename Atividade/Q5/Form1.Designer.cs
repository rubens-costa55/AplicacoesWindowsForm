namespace Q5
{
    partial class Form1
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
            lblNome = new Label();
            lblidade = new Label();
            txtNome = new TextBox();
            txtidade = new TextBox();
            btnAdicionar = new Button();
            lstpessoas = new ListBox();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(7, 19);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(43, 15);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome:";
            // 
            // lblidade
            // 
            lblidade.AutoSize = true;
            lblidade.Location = new Point(270, 20);
            lblidade.Name = "lblidade";
            lblidade.Size = new Size(39, 15);
            lblidade.TabIndex = 1;
            lblidade.Text = "Idade:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(56, 12);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(208, 23);
            txtNome.TabIndex = 2;
            // 
            // txtidade
            // 
            txtidade.Location = new Point(315, 12);
            txtidade.Name = "txtidade";
            txtidade.Size = new Size(44, 23);
            txtidade.TabIndex = 3;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(7, 58);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(106, 23);
            btnAdicionar.TabIndex = 4;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // lstpessoas
            // 
            lstpessoas.FormattingEnabled = true;
            lstpessoas.ItemHeight = 15;
            lstpessoas.Location = new Point(12, 113);
            lstpessoas.Name = "lstpessoas";
            lstpessoas.Size = new Size(347, 319);
            lstpessoas.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(395, 450);
            Controls.Add(lstpessoas);
            Controls.Add(btnAdicionar);
            Controls.Add(txtidade);
            Controls.Add(txtNome);
            Controls.Add(lblidade);
            Controls.Add(lblNome);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private Label lblidade;
        private TextBox txtNome;
        private TextBox txtidade;
        private Button btnAdicionar;
        private ListBox lstpessoas;
    }
}

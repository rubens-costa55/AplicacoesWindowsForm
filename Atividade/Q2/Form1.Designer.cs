namespace Q2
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
            lblcotacao = new Label();
            txtcotacao = new TextBox();
            lblquantidade = new Label();
            txtquantidade = new TextBox();
            btnconverter = new Button();
            lblresultado = new Label();
            SuspendLayout();
            // 
            // lblcotacao
            // 
            lblcotacao.AutoSize = true;
            lblcotacao.Location = new Point(29, 23);
            lblcotacao.Name = "lblcotacao";
            lblcotacao.Size = new Size(125, 15);
            lblcotacao.TabIndex = 0;
            lblcotacao.Text = "Cotação do dólar (R$):";
            // 
            // txtcotacao
            // 
            txtcotacao.Location = new Point(29, 54);
            txtcotacao.Name = "txtcotacao";
            txtcotacao.Size = new Size(100, 23);
            txtcotacao.TabIndex = 1;
            // 
            // lblquantidade
            // 
            lblquantidade.AutoSize = true;
            lblquantidade.Location = new Point(29, 97);
            lblquantidade.Name = "lblquantidade";
            lblquantidade.Size = new Size(164, 15);
            lblquantidade.TabIndex = 2;
            lblquantidade.Text = "Quantidade em dólares (US$):";
            // 
            // txtquantidade
            // 
            txtquantidade.Location = new Point(29, 137);
            txtquantidade.Name = "txtquantidade";
            txtquantidade.Size = new Size(100, 23);
            txtquantidade.TabIndex = 3;
            // 
            // btnconverter
            // 
            btnconverter.Location = new Point(29, 184);
            btnconverter.Name = "btnconverter";
            btnconverter.Size = new Size(89, 23);
            btnconverter.TabIndex = 4;
            btnconverter.Text = "Converter";
            btnconverter.UseVisualStyleBackColor = true;
            btnconverter.Click += btnconverter_Click;
            // 
            // lblresultado
            // 
            lblresultado.AutoSize = true;
            lblresultado.Location = new Point(276, 117);
            lblresultado.Name = "lblresultado";
            lblresultado.Size = new Size(28, 15);
            lblresultado.TabIndex = 5;
            lblresultado.Text = "0,00";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(536, 283);
            Controls.Add(lblresultado);
            Controls.Add(btnconverter);
            Controls.Add(txtquantidade);
            Controls.Add(lblquantidade);
            Controls.Add(txtcotacao);
            Controls.Add(lblcotacao);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblcotacao;
        private TextBox txtcotacao;
        private Label lblquantidade;
        private TextBox txtquantidade;
        private Button btnconverter;
        private Label lblresultado;
    }
}

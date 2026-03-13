namespace Q3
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
            lbldistancia = new Label();
            txtdistancia = new TextBox();
            btnconverter = new Button();
            lblresultado = new Label();
            SuspendLayout();
            // 
            // lbldistancia
            // 
            lbldistancia.AutoSize = true;
            lbldistancia.Location = new Point(22, 42);
            lbldistancia.Name = "lbldistancia";
            lbldistancia.Size = new Size(86, 15);
            lbldistancia.TabIndex = 0;
            lbldistancia.Text = "Distância (km):";
            // 
            // txtdistancia
            // 
            txtdistancia.Location = new Point(22, 86);
            txtdistancia.Name = "txtdistancia";
            txtdistancia.Size = new Size(100, 23);
            txtdistancia.TabIndex = 1;
            // 
            // btnconverter
            // 
            btnconverter.Location = new Point(22, 142);
            btnconverter.Name = "btnconverter";
            btnconverter.Size = new Size(100, 23);
            btnconverter.TabIndex = 2;
            btnconverter.Text = "Calcular";
            btnconverter.UseVisualStyleBackColor = true;
            btnconverter.Click += btnconverter_Click;
            // 
            // lblresultado
            // 
            lblresultado.AutoSize = true;
            lblresultado.Location = new Point(199, 94);
            lblresultado.Name = "lblresultado";
            lblresultado.Size = new Size(28, 15);
            lblresultado.TabIndex = 3;
            lblresultado.Text = "0,00";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(436, 203);
            Controls.Add(lblresultado);
            Controls.Add(btnconverter);
            Controls.Add(txtdistancia);
            Controls.Add(lbldistancia);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbldistancia;
        private TextBox txtdistancia;
        private Button btnconverter;
        private Label lblresultado;
    }
}

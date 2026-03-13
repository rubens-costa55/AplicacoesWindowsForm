namespace Q1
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
            lblcelsius = new Label();
            lblresultado = new Label();
            txtCelsius = new TextBox();
            btnconverter = new Button();
            SuspendLayout();
            // 
            // lblcelsius
            // 
            lblcelsius.AutoSize = true;
            lblcelsius.Location = new Point(185, 78);
            lblcelsius.Name = "lblcelsius";
            lblcelsius.Size = new Size(71, 15);
            lblcelsius.TabIndex = 0;
            lblcelsius.Text = "Celsius (°C):";
            // 
            // lblresultado
            // 
            lblresultado.AutoSize = true;
            lblresultado.Location = new Point(199, 216);
            lblresultado.Name = "lblresultado";
            lblresultado.Size = new Size(47, 15);
            lblresultado.TabIndex = 1;
            lblresultado.Text = "--------";
            // 
            // txtCelsius
            // 
            txtCelsius.Location = new Point(173, 121);
            txtCelsius.Name = "txtCelsius";
            txtCelsius.Size = new Size(100, 23);
            txtCelsius.TabIndex = 2;
            // 
            // btnconverter
            // 
            btnconverter.Location = new Point(185, 170);
            btnconverter.Name = "btnconverter";
            btnconverter.Size = new Size(75, 23);
            btnconverter.TabIndex = 3;
            btnconverter.Text = "Converter";
            btnconverter.UseVisualStyleBackColor = true;
            btnconverter.Click += btnconverter_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(455, 285);
            Controls.Add(btnconverter);
            Controls.Add(txtCelsius);
            Controls.Add(lblresultado);
            Controls.Add(lblcelsius);
            Name = "Form1";
            Text = "Conversor Celsius";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblcelsius;
        private Label lblresultado;
        private TextBox txtCelsius;
        private Button btnconverter;
    }
}

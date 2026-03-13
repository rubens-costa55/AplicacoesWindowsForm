namespace Q4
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
            lblnumero = new Label();
            txtnumero = new TextBox();
            button1 = new Button();
            lsttabuada = new ListBox();
            SuspendLayout();
            // 
            // lblnumero
            // 
            lblnumero.AutoSize = true;
            lblnumero.Location = new Point(31, 35);
            lblnumero.Name = "lblnumero";
            lblnumero.Size = new Size(51, 15);
            lblnumero.TabIndex = 0;
            lblnumero.Text = "Número";
            // 
            // txtnumero
            // 
            txtnumero.Location = new Point(31, 63);
            txtnumero.Name = "txtnumero";
            txtnumero.Size = new Size(100, 23);
            txtnumero.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(328, 62);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Gerar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lsttabuada
            // 
            lsttabuada.FormattingEnabled = true;
            lsttabuada.ItemHeight = 15;
            lsttabuada.Location = new Point(31, 127);
            lsttabuada.Name = "lsttabuada";
            lsttabuada.Size = new Size(386, 289);
            lsttabuada.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(456, 450);
            Controls.Add(lsttabuada);
            Controls.Add(button1);
            Controls.Add(txtnumero);
            Controls.Add(lblnumero);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblnumero;
        private TextBox txtnumero;
        private Button button1;
        private ListBox lsttabuada;
    }
}

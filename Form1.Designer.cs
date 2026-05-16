namespace Ventana_1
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
            TxtValor = new Label();
            SuspendLayout();
            // 
            // TxtValor
            // 
            TxtValor.AutoSize = true;
            TxtValor.Font = new Font("Segoe UI", 20F);
            TxtValor.ForeColor = SystemColors.ControlLightLight;
            TxtValor.Location = new Point(205, 147);
            TxtValor.Name = "TxtValor";
            TxtValor.Size = new Size(90, 37);
            TxtValor.TabIndex = 0;
            TxtValor.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuText;
            ClientSize = new Size(800, 450);
            Controls.Add(TxtValor);
            Name = "Form1";
            Text = "Mexico Lindo";
            KeyPress += Form1_KeyPress;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label TxtValor;
    }
}

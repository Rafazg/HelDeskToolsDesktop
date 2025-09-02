namespace HelDeskTools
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
            btnVerifyIp = new Button();
            btnPing = new Button();
            SuspendLayout();
            // 
            // btnVerifyIp
            // 
            btnVerifyIp.Location = new Point(12, 12);
            btnVerifyIp.Name = "btnVerifyIp";
            btnVerifyIp.Size = new Size(80, 23);
            btnVerifyIp.TabIndex = 0;
            btnVerifyIp.Text = "Verificar IP";
            btnVerifyIp.UseVisualStyleBackColor = true;
            btnVerifyIp.Click += btnVerifiyIp_Click;
            // 
            // btnPing
            // 
            btnPing.Location = new Point(98, 12);
            btnPing.Name = "btnPing";
            btnPing.Size = new Size(91, 23);
            btnPing.TabIndex = 1;
            btnPing.Text = "Ping 8.8.8.8";
            btnPing.UseVisualStyleBackColor = true;
            btnPing.Click += btnPing_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnPing);
            Controls.Add(btnVerifyIp);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnVerifyIp;
        private Button btnPing;
    }
}

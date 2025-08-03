namespace WinFormsApp1
{
    partial class frmWelcome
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
            lblWelcomeMessage = new Label();
            lblWelcome = new Label();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblWelcomeMessage
            // 
            lblWelcomeMessage.AutoSize = true;
            lblWelcomeMessage.Location = new Point(530, 94);
            lblWelcomeMessage.Name = "lblWelcomeMessage";
            lblWelcomeMessage.Size = new Size(23, 54);
            lblWelcomeMessage.TabIndex = 0;
            lblWelcomeMessage.Text = "\r\n";
            lblWelcomeMessage.Click += lblWelcomeMessage_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(530, 80);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(203, 54);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Welcome!";
            lblWelcome.Click += lblWelcome_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.cc17a49d9dc109088b4782c3e3ecb438;
            pictureBox2.Location = new Point(479, 164);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(292, 498);
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // frmWelcome
            // 
            AutoScaleDimensions = new SizeF(23F, 54F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(1244, 721);
            Controls.Add(pictureBox2);
            Controls.Add(lblWelcome);
            Controls.Add(lblWelcomeMessage);
            Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(7, 6, 7, 6);
            Name = "frmWelcome";
            Text = "Welcome Page";
            Load += frmWelcome_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcomeMessage;
        private Label lblWelcome;
        private PictureBox pictureBox2;
    }
}
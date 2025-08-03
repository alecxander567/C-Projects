namespace WinFormsApp1
{
    partial class frmRegister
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegister));
            lblRegister = new Label();
            lblFirstName = new Label();
            txtFirstname = new TextBox();
            lblLastName = new Label();
            txtLastname = new TextBox();
            btnSubmit = new Button();
            btnReset = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblRegister
            // 
            lblRegister.AutoSize = true;
            lblRegister.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRegister.Location = new Point(190, 66);
            lblRegister.Name = "lblRegister";
            lblRegister.Size = new Size(421, 54);
            lblRegister.TabIndex = 0;
            lblRegister.Text = "PLease Register Here :";
            lblRegister.Click += lblRegister_Click;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(180, 167);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(204, 45);
            lblFirstName.TabIndex = 1;
            lblFirstName.Text = "First Name : ";
            // 
            // txtFirstname
            // 
            txtFirstname.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstname.Location = new Point(190, 234);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(556, 39);
            txtFirstname.TabIndex = 2;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(180, 311);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(192, 45);
            lblLastName.TabIndex = 3;
            lblLastName.Text = "Last Name :";
            // 
            // txtLastname
            // 
            txtLastname.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastname.Location = new Point(190, 378);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(556, 39);
            txtLastname.TabIndex = 3;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = SystemColors.Info;
            btnSubmit.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(936, 556);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(237, 82);
            btnSubmit.TabIndex = 5;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = SystemColors.ScrollBar;
            btnReset.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReset.Location = new Point(683, 556);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(237, 82);
            btnReset.TabIndex = 6;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(799, 66);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(340, 456);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // frmRegister
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(1215, 665);
            Controls.Add(pictureBox1);
            Controls.Add(btnReset);
            Controls.Add(btnSubmit);
            Controls.Add(txtLastname);
            Controls.Add(lblLastName);
            Controls.Add(txtFirstname);
            Controls.Add(lblFirstName);
            Controls.Add(lblRegister);
            Name = "frmRegister";
            Text = "Register Form";
            Load += frmRegister_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRegister;
        private Label lblFirstName;
        private TextBox txtFirstname;
        private Label lblLastName;
        private TextBox txtLastname;
        private Button btnSubmit;
        private Button btnReset;
        private PictureBox pictureBox1;
    }
}
namespace Object_Oriented_Programming
{
    partial class Done_Page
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Done_Page));
            lblDoneReserve = new Label();
            pictureBox1 = new PictureBox();
            pnlSignUp = new Panel();
            this.btnHistory = new Button();
            lblGreenReserving = new Label();
            btnHome = new Button();
            lblSignUpValora = new Label();
            pctLogo = new PictureBox();
            lblCurrentPass = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlSignUp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pctLogo).BeginInit();
            SuspendLayout();
            // 
            // lblDoneReserve
            // 
            lblDoneReserve.AutoSize = true;
            lblDoneReserve.Font = new Font("Georgia", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDoneReserve.Location = new Point(90, 251);
            lblDoneReserve.Name = "lblDoneReserve";
            lblDoneReserve.Size = new Size(176, 25);
            lblDoneReserve.TabIndex = 0;
            lblDoneReserve.Text = "Done Reserving...";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._78fa9438077616f85ba9e31709011e64_removebg_preview;
            pictureBox1.Location = new Point(127, 154);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 80);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // pnlSignUp
            // 
            pnlSignUp.BackColor = Color.White;
            pnlSignUp.Controls.Add(lblCurrentPass);
            pnlSignUp.Controls.Add(pictureBox1);
            pnlSignUp.Controls.Add(this.btnHistory);
            pnlSignUp.Controls.Add(lblGreenReserving);
            pnlSignUp.Controls.Add(btnHome);
            pnlSignUp.Controls.Add(lblSignUpValora);
            pnlSignUp.Controls.Add(pctLogo);
            pnlSignUp.Controls.Add(lblDoneReserve);
            pnlSignUp.Location = new Point(12, 12);
            pnlSignUp.Name = "pnlSignUp";
            pnlSignUp.Size = new Size(340, 509);
            pnlSignUp.TabIndex = 30;
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = Color.White;
            this.btnHistory.FlatStyle = FlatStyle.Popup;
            this.btnHistory.ForeColor = Color.DarkGreen;
            this.btnHistory.Location = new Point(30, 397);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new Size(278, 33);
            this.btnHistory.TabIndex = 34;
            this.btnHistory.Text = "History";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Click += this.btnHistory_Click;
            // 
            // lblGreenReserving
            // 
            lblGreenReserving.AutoSize = true;
            lblGreenReserving.BackColor = Color.White;
            lblGreenReserving.Font = new Font("Georgia", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGreenReserving.ForeColor = Color.DarkGreen;
            lblGreenReserving.Location = new Point(143, 251);
            lblGreenReserving.Name = "lblGreenReserving";
            lblGreenReserving.Size = new Size(122, 25);
            lblGreenReserving.TabIndex = 32;
            lblGreenReserving.Text = "Reserving...";
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.DarkGreen;
            btnHome.FlatStyle = FlatStyle.Popup;
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(30, 450);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(278, 33);
            btnHome.TabIndex = 8;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // lblSignUpValora
            // 
            lblSignUpValora.AutoSize = true;
            lblSignUpValora.Font = new Font("Georgia", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSignUpValora.Location = new Point(134, 58);
            lblSignUpValora.Name = "lblSignUpValora";
            lblSignUpValora.Size = new Size(74, 25);
            lblSignUpValora.TabIndex = 0;
            lblSignUpValora.Text = "Valora";
            // 
            // pctLogo
            // 
            pctLogo.Image = (Image)resources.GetObject("pctLogo.Image");
            pctLogo.Location = new Point(143, 18);
            pctLogo.Name = "pctLogo";
            pctLogo.Size = new Size(53, 47);
            pctLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pctLogo.TabIndex = 23;
            pctLogo.TabStop = false;
            // 
            // lblCurrentPass
            // 
            lblCurrentPass.AutoSize = true;
            lblCurrentPass.Location = new Point(90, 276);
            lblCurrentPass.Name = "lblCurrentPass";
            lblCurrentPass.Size = new Size(169, 15);
            lblCurrentPass.TabIndex = 37;
            lblCurrentPass.Text = "Wait for the Owner Response...";
            // 
            // Done_Page
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(370, 537);
            Controls.Add(pnlSignUp);
            Name = "Done_Page";
            Text = "Done_Page";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlSignUp.ResumeLayout(false);
            pnlSignUp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pctLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblDoneReserve;
        private PictureBox pictureBox1;
        private Panel pnlSignUp;
        private Button btnHistory;
        private Label lblGreenReserving;
        private Button btnHome;
        private Label lblSignUpValora;
        private PictureBox pctLogo;
        private Label lblCurrentPass;
    }
}
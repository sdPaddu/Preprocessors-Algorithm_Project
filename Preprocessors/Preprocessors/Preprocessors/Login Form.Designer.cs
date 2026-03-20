namespace Preprocessors
{
    partial class LogInForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogInForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.Passwordpicbox = new System.Windows.Forms.PictureBox();
            this.Userpicbox = new System.Windows.Forms.PictureBox();
            this.PicboxLogo = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblLogIn = new System.Windows.Forms.Label();
            this.LogIn_btn = new System.Windows.Forms.Button();
            this.lblclear = new System.Windows.Forms.Label();
            this.lblExit = new System.Windows.Forms.Label();
            this.Username_txtbox = new System.Windows.Forms.TextBox();
            this.Password_txtbox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.Passwordpicbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Userpicbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicboxLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(118)))), ((int)(((byte)(0)))));
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Location = new System.Drawing.Point(12, 312);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(546, 1);
            this.panel1.TabIndex = 6;
            // 
            // Passwordpicbox
            // 
            this.Passwordpicbox.Image = global::Preprocessors.Properties.Resources.lock_2;
            this.Passwordpicbox.Location = new System.Drawing.Point(12, 349);
            this.Passwordpicbox.Name = "Passwordpicbox";
            this.Passwordpicbox.Size = new System.Drawing.Size(46, 50);
            this.Passwordpicbox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Passwordpicbox.TabIndex = 5;
            this.Passwordpicbox.TabStop = false;
            // 
            // Userpicbox
            // 
            this.Userpicbox.Image = global::Preprocessors.Properties.Resources.Sed_18_512;
            this.Userpicbox.Location = new System.Drawing.Point(12, 256);
            this.Userpicbox.Name = "Userpicbox";
            this.Userpicbox.Size = new System.Drawing.Size(46, 50);
            this.Userpicbox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Userpicbox.TabIndex = 4;
            this.Userpicbox.TabStop = false;
            // 
            // PicboxLogo
            // 
            this.PicboxLogo.Image = global::Preprocessors.Properties.Resources.redbot_logo;
            this.PicboxLogo.Location = new System.Drawing.Point(190, 12);
            this.PicboxLogo.Name = "PicboxLogo";
            this.PicboxLogo.Size = new System.Drawing.Size(157, 143);
            this.PicboxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PicboxLogo.TabIndex = 0;
            this.PicboxLogo.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(118)))), ((int)(((byte)(0)))));
            this.panel2.Location = new System.Drawing.Point(12, 405);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(546, 1);
            this.panel2.TabIndex = 7;
            // 
            // lblLogIn
            // 
            this.lblLogIn.AutoSize = true;
            this.lblLogIn.CausesValidation = false;
            this.lblLogIn.Font = new System.Drawing.Font("Wide Latin", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogIn.ForeColor = System.Drawing.Color.Red;
            this.lblLogIn.Location = new System.Drawing.Point(184, 175);
            this.lblLogIn.Name = "lblLogIn";
            this.lblLogIn.Size = new System.Drawing.Size(163, 33);
            this.lblLogIn.TabIndex = 8;
            this.lblLogIn.Text = "LogIn";
            // 
            // LogIn_btn
            // 
            this.LogIn_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(117)))), ((int)(((byte)(214)))));
            this.LogIn_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LogIn_btn.Font = new System.Drawing.Font("Bahnschrift", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LogIn_btn.ForeColor = System.Drawing.Color.White;
            this.LogIn_btn.Location = new System.Drawing.Point(49, 465);
            this.LogIn_btn.Name = "LogIn_btn";
            this.LogIn_btn.Size = new System.Drawing.Size(459, 45);
            this.LogIn_btn.TabIndex = 9;
            this.LogIn_btn.Text = "LOG IN";
            this.LogIn_btn.UseVisualStyleBackColor = false;
            this.LogIn_btn.Click += new System.EventHandler(this.LogIn_btn_Click);
            // 
            // lblclear
            // 
            this.lblclear.AutoSize = true;
            this.lblclear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblclear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(117)))), ((int)(((byte)(214)))));
            this.lblclear.Location = new System.Drawing.Point(464, 433);
            this.lblclear.Name = "lblclear";
            this.lblclear.Size = new System.Drawing.Size(51, 20);
            this.lblclear.TabIndex = 10;
            this.lblclear.Text = "Clear";
            this.lblclear.Click += new System.EventHandler(this.lblclear_Click);
            // 
            // lblExit
            // 
            this.lblExit.AutoSize = true;
            this.lblExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(117)))), ((int)(((byte)(214)))));
            this.lblExit.Location = new System.Drawing.Point(247, 536);
            this.lblExit.Name = "lblExit";
            this.lblExit.Size = new System.Drawing.Size(45, 24);
            this.lblExit.TabIndex = 11;
            this.lblExit.Text = "Exit";
            this.lblExit.Click += new System.EventHandler(this.lblExit_Click);
            // 
            // Username_txtbox
            // 
            this.Username_txtbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Username_txtbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Username_txtbox.ForeColor = System.Drawing.Color.Black;
            this.Username_txtbox.Location = new System.Drawing.Point(64, 265);
            this.Username_txtbox.Name = "Username_txtbox";
            this.Username_txtbox.Size = new System.Drawing.Size(491, 31);
            this.Username_txtbox.TabIndex = 12;
            // 
            // Password_txtbox
            // 
            this.Password_txtbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Password_txtbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Password_txtbox.ForeColor = System.Drawing.Color.Black;
            this.Password_txtbox.Location = new System.Drawing.Point(64, 358);
            this.Password_txtbox.Name = "Password_txtbox";
            this.Password_txtbox.PasswordChar = '*';
            this.Password_txtbox.Size = new System.Drawing.Size(491, 31);
            this.Password_txtbox.TabIndex = 13;
            // 
            // LogInForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(567, 605);
            this.Controls.Add(this.Password_txtbox);
            this.Controls.Add(this.Username_txtbox);
            this.Controls.Add(this.lblExit);
            this.Controls.Add(this.lblclear);
            this.Controls.Add(this.LogIn_btn);
            this.Controls.Add(this.lblLogIn);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Passwordpicbox);
            this.Controls.Add(this.Userpicbox);
            this.Controls.Add(this.PicboxLogo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "LogInForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LogIn Window";
            this.Load += new System.EventHandler(this.LogInForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Passwordpicbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Userpicbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicboxLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PicboxLogo;
        private System.Windows.Forms.PictureBox Userpicbox;
        private System.Windows.Forms.PictureBox Passwordpicbox;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblLogIn;
        private System.Windows.Forms.Button LogIn_btn;
        private System.Windows.Forms.Label lblclear;
        private System.Windows.Forms.Label lblExit;
        private System.Windows.Forms.TextBox Username_txtbox;
        private System.Windows.Forms.TextBox Password_txtbox;
    }
}
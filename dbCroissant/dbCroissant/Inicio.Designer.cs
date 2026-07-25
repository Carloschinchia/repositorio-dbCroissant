namespace dbCroissant
{
    partial class Inicio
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
            label1 = new Label();
            textBoxEmail = new TextBox();
            label2 = new Label();
            textBoxContraceña = new TextBox();
            buttonLogin = new Button();
            buttoncrearcuenta = new Button();
            label3 = new Label();
            linkLabelolvidastecontaseña = new LinkLabel();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 313);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Email:";
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(44, 336);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(319, 27);
            textBoxEmail.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(44, 382);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 2;
            label2.Text = "Password:";
            // 
            // textBoxContraceña
            // 
            textBoxContraceña.Location = new Point(44, 405);
            textBoxContraceña.Name = "textBoxContraceña";
            textBoxContraceña.Size = new Size(319, 27);
            textBoxContraceña.TabIndex = 3;
            // 
            // buttonLogin
            // 
            buttonLogin.Location = new Point(44, 502);
            buttonLogin.Name = "buttonLogin";
            buttonLogin.Size = new Size(119, 44);
            buttonLogin.TabIndex = 5;
            buttonLogin.Text = "Login";
            buttonLogin.UseVisualStyleBackColor = true;
            buttonLogin.Click += buttonLogin_Click;
            // 
            // buttoncrearcuenta
            // 
            buttoncrearcuenta.Location = new Point(227, 502);
            buttoncrearcuenta.Name = "buttoncrearcuenta";
            buttoncrearcuenta.Size = new Size(119, 44);
            buttoncrearcuenta.TabIndex = 5;
            buttoncrearcuenta.Text = "Create account";
            buttoncrearcuenta.UseVisualStyleBackColor = true;
            buttoncrearcuenta.Click += buttoncrearcuenta_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(42, 260);
            label3.Name = "label3";
            label3.Size = new Size(321, 31);
            label3.TabIndex = 6;
            label3.Text = "Bienvenido Croissant Lyonnais";
            // 
            // linkLabelolvidastecontaseña
            // 
            linkLabelolvidastecontaseña.AutoSize = true;
            linkLabelolvidastecontaseña.LinkColor = Color.Black;
            linkLabelolvidastecontaseña.Location = new Point(116, 464);
            linkLabelolvidastecontaseña.Name = "linkLabelolvidastecontaseña";
            linkLabelolvidastecontaseña.Size = new Size(178, 20);
            linkLabelolvidastecontaseña.TabIndex = 7;
            linkLabelolvidastecontaseña.TabStop = true;
            linkLabelolvidastecontaseña.Text = "¿Olvidaste tu contraseña?";
            linkLabelolvidastecontaseña.LinkClicked += linkLabelolvidastecontaseña_LinkClicked;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Captura_de_pantalla_2026_07_23_0931061;
            pictureBox1.Location = new Point(21, 20);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(372, 209);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // Inicio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 569);
            Controls.Add(pictureBox1);
            Controls.Add(linkLabelolvidastecontaseña);
            Controls.Add(label3);
            Controls.Add(buttoncrearcuenta);
            Controls.Add(buttonLogin);
            Controls.Add(textBoxContraceña);
            Controls.Add(label2);
            Controls.Add(textBoxEmail);
            Controls.Add(label1);
            Name = "Inicio";
            Text = "Inicio";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxEmail;
        private Label label2;
        private TextBox textBoxContraceña;
        private Button buttonLogin;
        private Button buttoncrearcuenta;
        private Label label3;
        private LinkLabel linkLabelolvidastecontaseña;
        private PictureBox pictureBox1;
    }
}

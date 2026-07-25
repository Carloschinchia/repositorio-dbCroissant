namespace dbCroissant.pantallas
{
    partial class Olvidé_mi_contraseña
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
            label1 = new Label();
            textBoxemail = new TextBox();
            textBoxPregunta = new TextBox();
            label2 = new Label();
            textBoxRespuesta = new TextBox();
            label3 = new Label();
            textBoxNuevacontraseña = new TextBox();
            label5 = new Label();
            textBoxConfirmarcontraseña = new TextBox();
            label4 = new Label();
            buttoncanseler = new Button();
            buttonguardar = new Button();
            buttonVuscar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 40);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Email:";
            // 
            // textBoxemail
            // 
            textBoxemail.Location = new Point(146, 40);
            textBoxemail.Name = "textBoxemail";
            textBoxemail.Size = new Size(338, 27);
            textBoxemail.TabIndex = 1;
            // 
            // textBoxPregunta
            // 
            textBoxPregunta.Location = new Point(145, 116);
            textBoxPregunta.Name = "textBoxPregunta";
            textBoxPregunta.Size = new Size(339, 27);
            textBoxPregunta.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 116);
            label2.Name = "label2";
            label2.Size = new Size(127, 20);
            label2.TabIndex = 2;
            label2.Text = "Security Question:";
            // 
            // textBoxRespuesta
            // 
            textBoxRespuesta.Location = new Point(145, 199);
            textBoxRespuesta.Name = "textBoxRespuesta";
            textBoxRespuesta.Size = new Size(339, 27);
            textBoxRespuesta.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 199);
            label3.Name = "label3";
            label3.Size = new Size(116, 20);
            label3.TabIndex = 4;
            label3.Text = "Security Answer:";
            // 
            // textBoxNuevacontraseña
            // 
            textBoxNuevacontraseña.Location = new Point(146, 276);
            textBoxNuevacontraseña.Name = "textBoxNuevacontraseña";
            textBoxNuevacontraseña.Size = new Size(338, 27);
            textBoxNuevacontraseña.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 276);
            label5.Name = "label5";
            label5.Size = new Size(107, 20);
            label5.TabIndex = 6;
            label5.Text = "New Password:";
            // 
            // textBoxConfirmarcontraseña
            // 
            textBoxConfirmarcontraseña.Location = new Point(146, 350);
            textBoxConfirmarcontraseña.Name = "textBoxConfirmarcontraseña";
            textBoxConfirmarcontraseña.Size = new Size(338, 27);
            textBoxConfirmarcontraseña.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 350);
            label4.Name = "label4";
            label4.Size = new Size(130, 20);
            label4.TabIndex = 10;
            label4.Text = "Confirm Password:";
            // 
            // buttoncanseler
            // 
            buttoncanseler.Location = new Point(326, 421);
            buttoncanseler.Name = "buttoncanseler";
            buttoncanseler.Size = new Size(107, 41);
            buttoncanseler.TabIndex = 12;
            buttoncanseler.Text = "Cancelar";
            buttoncanseler.UseVisualStyleBackColor = true;
            buttoncanseler.Click += buttoncanseler_Click;
            // 
            // buttonguardar
            // 
            buttonguardar.Location = new Point(58, 421);
            buttonguardar.Name = "buttonguardar";
            buttonguardar.Size = new Size(107, 41);
            buttonguardar.TabIndex = 13;
            buttonguardar.Text = "Guardar";
            buttonguardar.UseVisualStyleBackColor = true;
            buttonguardar.Click += buttonguardar_Click;
            // 
            // buttonVuscar
            // 
            buttonVuscar.Location = new Point(191, 421);
            buttonVuscar.Name = "buttonVuscar";
            buttonVuscar.Size = new Size(107, 41);
            buttonVuscar.TabIndex = 14;
            buttonVuscar.Text = "Buscar";
            buttonVuscar.UseVisualStyleBackColor = true;
            buttonVuscar.Click += buttonVuscar_Click;
            // 
            // Olvidé_mi_contraseña
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 506);
            Controls.Add(buttonVuscar);
            Controls.Add(buttonguardar);
            Controls.Add(buttoncanseler);
            Controls.Add(textBoxConfirmarcontraseña);
            Controls.Add(label4);
            Controls.Add(textBoxNuevacontraseña);
            Controls.Add(label5);
            Controls.Add(textBoxRespuesta);
            Controls.Add(label3);
            Controls.Add(textBoxPregunta);
            Controls.Add(label2);
            Controls.Add(textBoxemail);
            Controls.Add(label1);
            Name = "Olvidé_mi_contraseña";
            Text = "   ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxemail;
        private TextBox textBoxPregunta;
        private Label label2;
        private TextBox textBoxRespuesta;
        private Label label3;
        private TextBox textBoxNuevacontraseña;
        private Label label5;
        private TextBox textBoxConfirmarcontraseña;
        private Label label4;
        private Button buttoncanseler;
        private Button buttonguardar;
        private Button buttonVuscar;
    }
}
namespace dbCroissant.pantallas
{
    partial class Registro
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
            textBoxNombre = new TextBox();
            label2 = new Label();
            textBoxApellido = new TextBox();
            textBoxcontarseña = new TextBox();
            label3 = new Label();
            textBoxCorreo = new TextBox();
            label4 = new Label();
            textBoxverificasioncontarseña = new TextBox();
            label5 = new Label();
            label6 = new Label();
            comboBoxPreguntaseguridad = new ComboBox();
            label7 = new Label();
            textBoxRespuesta = new TextBox();
            checkBoxSuscripcion = new CheckBox();
            buttonRegistar = new Button();
            buttonCanselar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 43);
            label1.Name = "label1";
            label1.Size = new Size(83, 20);
            label1.TabIndex = 0;
            label1.Text = "First Name:";
            // 
            // textBoxNombre
            // 
            textBoxNombre.Location = new Point(155, 43);
            textBoxNombre.Name = "textBoxNombre";
            textBoxNombre.Size = new Size(211, 27);
            textBoxNombre.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 97);
            label2.Name = "label2";
            label2.Size = new Size(82, 20);
            label2.TabIndex = 2;
            label2.Text = "Last Name:";
            // 
            // textBoxApellido
            // 
            textBoxApellido.Location = new Point(157, 97);
            textBoxApellido.Name = "textBoxApellido";
            textBoxApellido.Size = new Size(211, 27);
            textBoxApellido.TabIndex = 3;
            // 
            // textBoxcontarseña
            // 
            textBoxcontarseña.Location = new Point(158, 209);
            textBoxcontarseña.Name = "textBoxcontarseña";
            textBoxcontarseña.Size = new Size(211, 27);
            textBoxcontarseña.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 209);
            label3.Name = "label3";
            label3.Size = new Size(73, 20);
            label3.TabIndex = 6;
            label3.Text = "Password:";
            // 
            // textBoxCorreo
            // 
            textBoxCorreo.Location = new Point(158, 153);
            textBoxCorreo.Name = "textBoxCorreo";
            textBoxCorreo.Size = new Size(211, 27);
            textBoxCorreo.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 153);
            label4.Name = "label4";
            label4.Size = new Size(106, 20);
            label4.TabIndex = 4;
            label4.Text = "Email Address:";
            // 
            // textBoxverificasioncontarseña
            // 
            textBoxverificasioncontarseña.Location = new Point(159, 263);
            textBoxverificasioncontarseña.Name = "textBoxverificasioncontarseña";
            textBoxverificasioncontarseña.Size = new Size(211, 27);
            textBoxverificasioncontarseña.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 263);
            label5.Name = "label5";
            label5.Size = new Size(130, 20);
            label5.TabIndex = 8;
            label5.Text = "Confirm Password:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(23, 327);
            label6.Name = "label6";
            label6.Size = new Size(127, 20);
            label6.TabIndex = 10;
            label6.Text = "Security Question:";
            // 
            // comboBoxPreguntaseguridad
            // 
            comboBoxPreguntaseguridad.FormattingEnabled = true;
            comboBoxPreguntaseguridad.Location = new Point(23, 359);
            comboBoxPreguntaseguridad.Name = "comboBoxPreguntaseguridad";
            comboBoxPreguntaseguridad.Size = new Size(297, 28);
            comboBoxPreguntaseguridad.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(23, 427);
            label7.Name = "label7";
            label7.Size = new Size(116, 20);
            label7.TabIndex = 12;
            label7.Text = "Security Answer:";
            // 
            // textBoxRespuesta
            // 
            textBoxRespuesta.Location = new Point(157, 423);
            textBoxRespuesta.Name = "textBoxRespuesta";
            textBoxRespuesta.Size = new Size(177, 27);
            textBoxRespuesta.TabIndex = 13;
            // 
            // checkBoxSuscripcion
            // 
            checkBoxSuscripcion.AutoSize = true;
            checkBoxSuscripcion.Location = new Point(23, 497);
            checkBoxSuscripcion.Name = "checkBoxSuscripcion";
            checkBoxSuscripcion.Size = new Size(190, 24);
            checkBoxSuscripcion.TabIndex = 14;
            checkBoxSuscripcion.Text = "Subscribe to Mailing list";
            checkBoxSuscripcion.UseVisualStyleBackColor = true;
            // 
            // buttonRegistar
            // 
            buttonRegistar.Location = new Point(23, 557);
            buttonRegistar.Name = "buttonRegistar";
            buttonRegistar.Size = new Size(126, 41);
            buttonRegistar.TabIndex = 15;
            buttonRegistar.Text = "Register";
            buttonRegistar.UseVisualStyleBackColor = true;
            buttonRegistar.Click += buttonRegistar_Click;
            // 
            // buttonCanselar
            // 
            buttonCanselar.Location = new Point(192, 559);
            buttonCanselar.Name = "buttonCanselar";
            buttonCanselar.Size = new Size(126, 41);
            buttonCanselar.TabIndex = 15;
            buttonCanselar.Text = "cancel";
            buttonCanselar.UseVisualStyleBackColor = true;
            buttonCanselar.Click += buttonCanselar_Click;
            // 
            // Registro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(383, 635);
            Controls.Add(buttonCanselar);
            Controls.Add(buttonRegistar);
            Controls.Add(checkBoxSuscripcion);
            Controls.Add(textBoxRespuesta);
            Controls.Add(label7);
            Controls.Add(comboBoxPreguntaseguridad);
            Controls.Add(label6);
            Controls.Add(textBoxverificasioncontarseña);
            Controls.Add(label5);
            Controls.Add(textBoxcontarseña);
            Controls.Add(label3);
            Controls.Add(textBoxCorreo);
            Controls.Add(label4);
            Controls.Add(textBoxApellido);
            Controls.Add(label2);
            Controls.Add(textBoxNombre);
            Controls.Add(label1);
            Name = "Registro";
            Text = " ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox4;
        private Label label4;
        private TextBox textBox5;
        private Label label5;
        private Label label6;
        private ComboBox comboBox1;
        private Label label7;
        private TextBox textBox6;
        private CheckBox checkBox1;
        private Button button1;
        private Button button2;
        private TextBox textBoxNombre;
        private TextBox textBoxApellido;
        private TextBox textBoxcontarseña;
        private TextBox textBoxCorreo;
        private TextBox textBoxverificasioncontarseña;
        private ComboBox comboBoxPreguntaseguridad;
        private TextBox textBoxRespuesta;
        private CheckBox checkBoxSuscripcion;
        private Button buttonRegistar;
        private Button buttonCanselar;
    }
}
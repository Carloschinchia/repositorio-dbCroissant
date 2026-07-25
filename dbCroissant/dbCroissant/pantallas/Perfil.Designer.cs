namespace dbCroissant.pantallas
{
    partial class Perfil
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
            textBoxApellido = new TextBox();
            label2 = new Label();
            textBoxNumero = new TextBox();
            label3 = new Label();
            textBoxcorreo = new TextBox();
            label4 = new Label();
            label5 = new Label();
            radioButtonPickup = new RadioButton();
            radioButtonDelivery = new RadioButton();
            checkBoxsucrision = new CheckBox();
            pictureBoximagen = new PictureBox();
            buttonsuvirhimagen = new Button();
            panel1 = new Panel();
            textBoxWork = new TextBox();
            textBoxHome = new TextBox();
            label6 = new Label();
            buttonDireccion = new Button();
            lblWork = new Label();
            lblHome = new Label();
            label9 = new Label();
            dataGridViewtabla = new DataGridView();
            buttonGuardar = new Button();
            buttonCancelar = new Button();
            buttonRegresar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoximagen).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewtabla).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 24);
            label1.Name = "label1";
            label1.Size = new Size(83, 20);
            label1.TabIndex = 0;
            label1.Text = "First Name:";
            // 
            // textBoxNombre
            // 
            textBoxNombre.Location = new Point(136, 24);
            textBoxNombre.Name = "textBoxNombre";
            textBoxNombre.Size = new Size(190, 27);
            textBoxNombre.TabIndex = 1;
            textBoxNombre.TextChanged += textBoxNombre_TextChanged;
            // 
            // textBoxApellido
            // 
            textBoxApellido.Location = new Point(136, 83);
            textBoxApellido.Name = "textBoxApellido";
            textBoxApellido.Size = new Size(190, 27);
            textBoxApellido.TabIndex = 3;
            textBoxApellido.TextChanged += textBoxApellido_TextChanged_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 86);
            label2.Name = "label2";
            label2.Size = new Size(82, 20);
            label2.TabIndex = 2;
            label2.Text = "Last Name:";
            // 
            // textBoxNumero
            // 
            textBoxNumero.Location = new Point(136, 203);
            textBoxNumero.Name = "textBoxNumero";
            textBoxNumero.Size = new Size(190, 27);
            textBoxNumero.TabIndex = 7;
            textBoxNumero.TextChanged += textBoxNumero_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 203);
            label3.Name = "label3";
            label3.Size = new Size(111, 20);
            label3.TabIndex = 6;
            label3.Text = "Phone Number:";
            // 
            // textBoxcorreo
            // 
            textBoxcorreo.Location = new Point(136, 141);
            textBoxcorreo.Name = "textBoxcorreo";
            textBoxcorreo.Size = new Size(190, 27);
            textBoxcorreo.TabIndex = 5;
            textBoxcorreo.TextChanged += textBoxcorreo_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 141);
            label4.Name = "label4";
            label4.Size = new Size(106, 20);
            label4.TabIndex = 4;
            label4.Text = "Email Address:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 284);
            label5.Name = "label5";
            label5.Size = new Size(131, 20);
            label5.TabIndex = 8;
            label5.Text = "Preferred Delivery:";
            // 
            // radioButtonPickup
            // 
            radioButtonPickup.AutoSize = true;
            radioButtonPickup.Location = new Point(173, 282);
            radioButtonPickup.Name = "radioButtonPickup";
            radioButtonPickup.Size = new Size(73, 24);
            radioButtonPickup.TabIndex = 9;
            radioButtonPickup.TabStop = true;
            radioButtonPickup.Text = "Pickup";
            radioButtonPickup.UseVisualStyleBackColor = true;
            radioButtonPickup.CheckedChanged += radioButtonPickup_CheckedChanged;
            // 
            // radioButtonDelivery
            // 
            radioButtonDelivery.AutoSize = true;
            radioButtonDelivery.Location = new Point(284, 284);
            radioButtonDelivery.Name = "radioButtonDelivery";
            radioButtonDelivery.Size = new Size(84, 24);
            radioButtonDelivery.TabIndex = 10;
            radioButtonDelivery.TabStop = true;
            radioButtonDelivery.Text = "Delivery";
            radioButtonDelivery.UseVisualStyleBackColor = true;
            radioButtonDelivery.CheckedChanged += radioButtonDelivery_CheckedChanged;
            // 
            // checkBoxsucrision
            // 
            checkBoxsucrision.AutoSize = true;
            checkBoxsucrision.Location = new Point(12, 335);
            checkBoxsucrision.Name = "checkBoxsucrision";
            checkBoxsucrision.Size = new Size(190, 24);
            checkBoxsucrision.TabIndex = 11;
            checkBoxsucrision.Text = "Subscribe to Mailing list";
            checkBoxsucrision.UseVisualStyleBackColor = true;
            checkBoxsucrision.CheckedChanged += checkBoxsucrision_CheckedChanged;
            // 
            // pictureBoximagen
            // 
            pictureBoximagen.BackColor = SystemColors.ButtonHighlight;
            pictureBoximagen.Location = new Point(351, 24);
            pictureBoximagen.Name = "pictureBoximagen";
            pictureBoximagen.Size = new Size(175, 160);
            pictureBoximagen.TabIndex = 13;
            pictureBoximagen.TabStop = false;
            // 
            // buttonsuvirhimagen
            // 
            buttonsuvirhimagen.Location = new Point(394, 201);
            buttonsuvirhimagen.Name = "buttonsuvirhimagen";
            buttonsuvirhimagen.Size = new Size(94, 29);
            buttonsuvirhimagen.TabIndex = 14;
            buttonsuvirhimagen.Text = "Upload";
            buttonsuvirhimagen.UseVisualStyleBackColor = true;
            buttonsuvirhimagen.Click += buttonsuvirhimagen_Click;
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.BackColor = SystemColors.ButtonHighlight;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(textBoxWork);
            panel1.Controls.Add(textBoxHome);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(buttonDireccion);
            panel1.Controls.Add(lblWork);
            panel1.Controls.Add(lblHome);
            panel1.Location = new Point(12, 391);
            panel1.Name = "panel1";
            panel1.Size = new Size(514, 192);
            panel1.TabIndex = 15;
            // 
            // textBoxWork
            // 
            textBoxWork.Location = new Point(138, 117);
            textBoxWork.Name = "textBoxWork";
            textBoxWork.Size = new Size(315, 27);
            textBoxWork.TabIndex = 26;
            // 
            // textBoxHome
            // 
            textBoxHome.Location = new Point(138, 59);
            textBoxHome.Name = "textBoxHome";
            textBoxHome.Size = new Size(315, 27);
            textBoxHome.TabIndex = 25;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 3);
            label6.Name = "label6";
            label6.Size = new Size(154, 20);
            label6.TabIndex = 24;
            label6.Text = "Address management";
            // 
            // buttonDireccion
            // 
            buttonDireccion.Location = new Point(464, 4);
            buttonDireccion.Name = "buttonDireccion";
            buttonDireccion.Size = new Size(45, 32);
            buttonDireccion.TabIndex = 23;
            buttonDireccion.Text = "+";
            buttonDireccion.UseVisualStyleBackColor = true;
            buttonDireccion.Click += buttonDireccion_Click;
            // 
            // lblWork
            // 
            lblWork.AutoSize = true;
            lblWork.Location = new Point(47, 118);
            lblWork.Name = "lblWork";
            lblWork.Size = new Size(43, 20);
            lblWork.TabIndex = 22;
            lblWork.Text = "Work";
            // 
            // lblHome
            // 
            lblHome.AutoSize = true;
            lblHome.Location = new Point(48, 66);
            lblHome.Name = "lblHome";
            lblHome.Size = new Size(50, 20);
            lblHome.TabIndex = 21;
            lblHome.Text = "Home";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(12, 604);
            label9.Name = "label9";
            label9.Size = new Size(98, 20);
            label9.TabIndex = 16;
            label9.Text = "Order History";
            // 
            // dataGridViewtabla
            // 
            dataGridViewtabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewtabla.Location = new Point(12, 641);
            dataGridViewtabla.Name = "dataGridViewtabla";
            dataGridViewtabla.RowHeadersWidth = 51;
            dataGridViewtabla.Size = new Size(514, 188);
            dataGridViewtabla.TabIndex = 17;
            // 
            // buttonGuardar
            // 
            buttonGuardar.Location = new Point(17, 851);
            buttonGuardar.Name = "buttonGuardar";
            buttonGuardar.Size = new Size(153, 46);
            buttonGuardar.TabIndex = 18;
            buttonGuardar.Text = "Guardar";
            buttonGuardar.UseVisualStyleBackColor = true;
            buttonGuardar.Click += buttonGuardar_Click;
            // 
            // buttonCancelar
            // 
            buttonCancelar.Location = new Point(197, 851);
            buttonCancelar.Name = "buttonCancelar";
            buttonCancelar.Size = new Size(153, 46);
            buttonCancelar.TabIndex = 19;
            buttonCancelar.Text = "Cancelar";
            buttonCancelar.UseVisualStyleBackColor = true;
            // 
            // buttonRegresar
            // 
            buttonRegresar.Location = new Point(373, 851);
            buttonRegresar.Name = "buttonRegresar";
            buttonRegresar.Size = new Size(153, 46);
            buttonRegresar.TabIndex = 20;
            buttonRegresar.Text = "Regresar";
            buttonRegresar.UseVisualStyleBackColor = true;
            buttonRegresar.Click += buttonRegresar_Click;
            // 
            // Perfil
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(549, 909);
            Controls.Add(buttonRegresar);
            Controls.Add(buttonCancelar);
            Controls.Add(buttonGuardar);
            Controls.Add(dataGridViewtabla);
            Controls.Add(label9);
            Controls.Add(panel1);
            Controls.Add(buttonsuvirhimagen);
            Controls.Add(pictureBoximagen);
            Controls.Add(checkBoxsucrision);
            Controls.Add(radioButtonDelivery);
            Controls.Add(radioButtonPickup);
            Controls.Add(label5);
            Controls.Add(textBoxNumero);
            Controls.Add(label3);
            Controls.Add(textBoxcorreo);
            Controls.Add(label4);
            Controls.Add(textBoxApellido);
            Controls.Add(label2);
            Controls.Add(textBoxNombre);
            Controls.Add(label1);
            Name = "Perfil";
            Text = "Perfil";
            ((System.ComponentModel.ISupportInitialize)pictureBoximagen).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewtabla).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxNombre;
        private TextBox textBoxApellido;
        private Label label2;
        private TextBox textBoxNumero;
        private Label label3;
        private TextBox textBoxcorreo;
        private Label label4;
        private Label label5;
        private RadioButton radioButtonPickup;
        private RadioButton radioButtonDelivery;
        private CheckBox checkBoxsucrision;
        private PictureBox pictureBoximagen;
        private Button buttonsuvirhimagen;
        private Panel panel1;
        private Label label9;
        private DataGridView dataGridViewtabla;
        private Button buttonGuardar;
        private Button buttonCancelar;
        private Button buttonRegresar;
        private Label lblWork;
        private Label lblHome;
        private TextBox textBoxWork;
        private TextBox textBoxHome;
        private Label label6;
        private Button buttonDireccion;
    }
}
namespace Sistema_Propuesto
{
    partial class Citas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Citas));
            label14 = new Label();
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            label1 = new Label();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            pictureBox6 = new PictureBox();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = SystemColors.Highlight;
            label14.ForeColor = SystemColors.ControlLightLight;
            label14.Location = new Point(200, 0);
            label14.Name = "label14";
            label14.Size = new Size(319, 15);
            label14.TabIndex = 70;
            label14.Text = "Sistema de Administración de Reportes Médicos Medumed";
            // 
            // button7
            // 
            button7.FlatStyle = FlatStyle.Popup;
            button7.Location = new Point(12, 241);
            button7.Name = "button7";
            button7.Size = new Size(176, 40);
            button7.TabIndex = 68;
            button7.Text = "Facturación";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button6
            // 
            button6.FlatStyle = FlatStyle.Popup;
            button6.Location = new Point(12, 195);
            button6.Name = "button6";
            button6.Size = new Size(176, 40);
            button6.TabIndex = 67;
            button6.Text = "Historial clínico";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.FlatStyle = FlatStyle.Popup;
            button5.Location = new Point(12, 149);
            button5.Name = "button5";
            button5.Size = new Size(176, 40);
            button5.TabIndex = 66;
            button5.Text = "Reportes médicos";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Enabled = false;
            button4.FlatStyle = FlatStyle.Popup;
            button4.Location = new Point(12, 102);
            button4.Name = "button4";
            button4.Size = new Size(176, 40);
            button4.TabIndex = 65;
            button4.Text = "Citas";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.FlatStyle = FlatStyle.Popup;
            button3.Location = new Point(12, 56);
            button3.Name = "button3";
            button3.Size = new Size(176, 40);
            button3.TabIndex = 64;
            button3.Text = "Pacientes";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Popup;
            button2.Location = new Point(12, 10);
            button2.Name = "button2";
            button2.Size = new Size(176, 40);
            button2.TabIndex = 63;
            button2.Text = "Inicio";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Highlight;
            label1.Font = new Font("Segoe UI", 24.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(207, 24);
            label1.Name = "label1";
            label1.Size = new Size(96, 45);
            label1.TabIndex = 61;
            label1.Text = "Citas";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.HotTrack;
            button1.FlatAppearance.BorderColor = SystemColors.HotTrack;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 13F);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(-5, 290);
            button1.Name = "button1";
            button1.Size = new Size(206, 44);
            button1.TabIndex = 60;
            button1.Text = "Salir";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ControlDark;
            pictureBox1.Location = new Point(-5, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(206, 356);
            pictureBox1.TabIndex = 62;
            pictureBox1.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = SystemColors.Highlight;
            pictureBox6.Location = new Point(154, -8);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(682, 91);
            pictureBox6.TabIndex = 69;
            pictureBox6.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(288, 102);
            label2.Name = "label2";
            label2.Size = new Size(470, 21);
            label2.TabIndex = 107;
            label2.Text = "Citas Pendientes: 0    Citas Para Hoy: 0    Citas Completadas: 0";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(222, 127);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(602, 193);
            dataGridView1.TabIndex = 106;
            // 
            // Citas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(836, 332);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(label14);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox6);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Citas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SARMM";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label14;
        private Button button7;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Label label1;
        private Button button1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox6;
        private Label label2;
        private DataGridView dataGridView1;
    }
}
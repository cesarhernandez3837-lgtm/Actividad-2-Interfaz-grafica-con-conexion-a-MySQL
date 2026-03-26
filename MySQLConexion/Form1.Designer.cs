namespace MySQLConexion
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
            dataview = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtuser = new TextBox();
            txtpassword = new TextBox();
            txthost = new TextBox();
            txtbase = new TextBox();
            txtport = new TextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataview).BeginInit();
            SuspendLayout();
            // 
            // dataview
            // 
            dataview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataview.Location = new Point(383, 34);
            dataview.Name = "dataview";
            dataview.Size = new Size(566, 293);
            dataview.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 72);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 1;
            label1.Text = "Usuario:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 101);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 2;
            label2.Text = "Contraseña:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 130);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 3;
            label3.Text = "Host:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(33, 164);
            label4.Name = "label4";
            label4.Size = new Size(83, 15);
            label4.TabIndex = 4;
            label4.Text = "Base de Datos:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 205);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 5;
            label5.Text = "Puerto:";
            // 
            // txtuser
            // 
            txtuser.Location = new Point(129, 72);
            txtuser.Name = "txtuser";
            txtuser.Size = new Size(201, 23);
            txtuser.TabIndex = 6;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(129, 101);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(201, 23);
            txtpassword.TabIndex = 7;
            txtpassword.UseSystemPasswordChar = true;
            // 
            // txthost
            // 
            txthost.Location = new Point(129, 130);
            txthost.Name = "txthost";
            txthost.Size = new Size(201, 23);
            txthost.TabIndex = 8;
            txthost.TextChanged += textBox3_TextChanged;
            // 
            // txtbase
            // 
            txtbase.Location = new Point(129, 164);
            txtbase.Name = "txtbase";
            txtbase.Size = new Size(201, 23);
            txtbase.TabIndex = 9;
            // 
            // txtport
            // 
            txtport.Location = new Point(129, 202);
            txtport.Name = "txtport";
            txtport.Size = new Size(201, 23);
            txtport.TabIndex = 10;
            // 
            // button1
            // 
            button1.Location = new Point(129, 287);
            button1.Name = "button1";
            button1.Size = new Size(114, 40);
            button1.TabIndex = 11;
            button1.Text = "Conectar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(975, 431);
            Controls.Add(button1);
            Controls.Add(txtport);
            Controls.Add(txtbase);
            Controls.Add(txthost);
            Controls.Add(txtpassword);
            Controls.Add(txtuser);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataview);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataview;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtuser;
        private TextBox txtpassword;
        private TextBox txthost;
        private TextBox txtbase;
        private TextBox txtport;
        private Button button1;
    }
}

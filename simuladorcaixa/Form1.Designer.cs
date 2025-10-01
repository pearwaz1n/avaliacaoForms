namespace simuladorCaixa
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
            btnExpo = new Button();
            txtdeb = new TextBox();
            txtCre = new TextBox();
            btnGravar = new Button();
            label1 = new Label();
            label2 = new Label();
            txtCreditos = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtDebitos = new TextBox();
            txtTotal = new TextBox();
            label6 = new Label();
            txtDesc = new TextBox();
            calendar = new DateTimePicker();
            label7 = new Label();
            txtNome = new TextBox();
            SuspendLayout();
            // 
            // btnExpo
            // 
            btnExpo.Location = new Point(696, 388);
            btnExpo.Name = "btnExpo";
            btnExpo.Size = new Size(75, 23);
            btnExpo.TabIndex = 0;
            btnExpo.Text = "Exportar";
            btnExpo.UseVisualStyleBackColor = true;
            btnExpo.Click += btnExpo_Click;
            // 
            // txtdeb
            // 
            txtdeb.Location = new Point(485, 194);
            txtdeb.Name = "txtdeb";
            txtdeb.Size = new Size(100, 23);
            txtdeb.TabIndex = 1;
            // 
            // txtCre
            // 
            txtCre.Location = new Point(485, 112);
            txtCre.Name = "txtCre";
            txtCre.Size = new Size(100, 23);
            txtCre.TabIndex = 2;
            // 
            // btnGravar
            // 
            btnGravar.Location = new Point(607, 150);
            btnGravar.Name = "btnGravar";
            btnGravar.Size = new Size(75, 23);
            btnGravar.TabIndex = 3;
            btnGravar.Text = "Gravar";
            btnGravar.UseVisualStyleBackColor = true;
            btnGravar.Click += btnGravar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(485, 94);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 4;
            label1.Text = "Creditos";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(485, 176);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 5;
            label2.Text = "Debitos";
            // 
            // txtCreditos
            // 
            txtCreditos.Location = new Point(237, 304);
            txtCreditos.Multiline = true;
            txtCreditos.Name = "txtCreditos";
            txtCreditos.Size = new Size(110, 107);
            txtCreditos.TabIndex = 6;
            txtCreditos.TextChanged += txtCreditos_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(237, 273);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 7;
            label3.Text = "Creditos";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(401, 273);
            label4.Name = "label4";
            label4.Size = new Size(47, 15);
            label4.TabIndex = 8;
            label4.Text = "Debitos";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(573, 280);
            label5.Name = "label5";
            label5.Size = new Size(33, 15);
            label5.TabIndex = 9;
            label5.Text = "Total";
            // 
            // txtDebitos
            // 
            txtDebitos.Location = new Point(401, 304);
            txtDebitos.Multiline = true;
            txtDebitos.Name = "txtDebitos";
            txtDebitos.Size = new Size(118, 107);
            txtDebitos.TabIndex = 10;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(573, 304);
            txtTotal.Multiline = true;
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(117, 107);
            txtTotal.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(318, 94);
            label6.Name = "label6";
            label6.Size = new Size(58, 15);
            label6.TabIndex = 15;
            label6.Text = "Descrição";
            // 
            // txtDesc
            // 
            txtDesc.Location = new Point(282, 112);
            txtDesc.Multiline = true;
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(144, 105);
            txtDesc.TabIndex = 12;
            txtDesc.TextChanged += textBox2_TextChanged;
            // 
            // calendar
            // 
            calendar.Location = new Point(289, 40);
            calendar.Name = "calendar";
            calendar.Size = new Size(296, 23);
            calendar.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(696, 341);
            label7.Name = "label7";
            label7.Size = new Size(40, 15);
            label7.TabIndex = 19;
            label7.Text = "Nome";
            label7.Click += label7_Click_1;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(696, 359);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(75, 23);
            txtNome.TabIndex = 18;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label7);
            Controls.Add(txtNome);
            Controls.Add(calendar);
            Controls.Add(label6);
            Controls.Add(txtDesc);
            Controls.Add(txtTotal);
            Controls.Add(txtDebitos);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtCreditos);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnGravar);
            Controls.Add(txtCre);
            Controls.Add(txtdeb);
            Controls.Add(btnExpo);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExpo;
        private TextBox txtdeb;
        private TextBox txtCre;
        private Button btnGravar;
        private Label label1;
        private Label label2;
        private TextBox txtCreditos;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtDebitos;
        private TextBox txtTotal;
        private Label label6;
        private TextBox txtDesc;
        private DateTimePicker calendar;
        private Label label7;
        private TextBox txtNome;
    }
}

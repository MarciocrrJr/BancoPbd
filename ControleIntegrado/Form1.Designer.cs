
namespace ControleIntegrado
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
            txtVal = new TextBox();
            IDEscolha = new ComboBox();
            datepicker = new DateTimePicker();
            attbtn = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtDesc = new TextBox();
            groupBox1 = new GroupBox();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            label4 = new Label();
            delbtn = new Button();
            savebtn = new Button();
            edtbutton = new Button();
            Saldo = new Label();
            label7 = new Label();
            groupBox2 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // txtVal
            // 
            txtVal.BackColor = SystemColors.InactiveBorder;
            txtVal.Location = new Point(114, 437);
            txtVal.Name = "txtVal";
            txtVal.Size = new Size(232, 25);
            txtVal.TabIndex = 0;
            // 
            // IDEscolha
            // 
            IDEscolha.FormattingEnabled = true;
            IDEscolha.Location = new Point(403, 45);
            IDEscolha.Name = "IDEscolha";
            IDEscolha.Size = new Size(121, 25);
            IDEscolha.TabIndex = 1;
            IDEscolha.SelectedIndexChanged += IDEscolha_SelectedIndexChanged;
            // 
            // datepicker
            // 
            datepicker.CalendarForeColor = Color.Black;
            datepicker.CalendarMonthBackground = Color.Gray;
            datepicker.Location = new Point(114, 497);
            datepicker.Name = "datepicker";
            datepicker.Size = new Size(232, 25);
            datepicker.TabIndex = 2;
            // 
            // attbtn
            // 
            attbtn.Font = new Font("Segoe UI Semibold", 15.2F, FontStyle.Bold);
            attbtn.Location = new Point(38, 35);
            attbtn.Name = "attbtn";
            attbtn.Size = new Size(133, 35);
            attbtn.TabIndex = 3;
            attbtn.Text = "Atualizar";
            attbtn.UseVisualStyleBackColor = true;
            attbtn.Click += attbtn_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.LightSeaGreen;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(38, 76);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(567, 500);
            dataGridView1.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(113, 407);
            label1.Name = "label1";
            label1.Size = new Size(47, 21);
            label1.TabIndex = 5;
            label1.Text = "Valor";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(115, 471);
            label2.Name = "label2";
            label2.Size = new Size(43, 21);
            label2.TabIndex = 6;
            label2.Text = "Data";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(113, 337);
            label3.Name = "label3";
            label3.Size = new Size(81, 21);
            label3.TabIndex = 8;
            label3.Text = "Descrição";
            // 
            // txtDesc
            // 
            txtDesc.BackColor = SystemColors.InactiveBorder;
            txtDesc.Location = new Point(114, 367);
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(232, 25);
            txtDesc.TabIndex = 7;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.LightSeaGreen;
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(delbtn);
            groupBox1.Controls.Add(savebtn);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtVal);
            groupBox1.Controls.Add(txtDesc);
            groupBox1.Controls.Add(datepicker);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(82, 92);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(470, 626);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Novo Lançamento";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.bank;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(142, 83);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(165, 156);
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(220, 303);
            label5.Name = "label5";
            label5.Size = new Size(43, 17);
            label5.TabIndex = 12;
            label5.Text = "label5";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(186, 303);
            label4.Name = "label4";
            label4.Size = new Size(28, 17);
            label4.TabIndex = 11;
            label4.Text = "ID: ";
            // 
            // delbtn
            // 
            delbtn.Location = new Point(239, 544);
            delbtn.Name = "delbtn";
            delbtn.Size = new Size(107, 32);
            delbtn.TabIndex = 10;
            delbtn.Text = "Excluir";
            delbtn.UseVisualStyleBackColor = true;
            delbtn.Click += delbtn_Click;
            // 
            // savebtn
            // 
            savebtn.Location = new Point(113, 544);
            savebtn.Name = "savebtn";
            savebtn.Size = new Size(107, 32);
            savebtn.TabIndex = 9;
            savebtn.Text = "Salvar";
            savebtn.UseVisualStyleBackColor = true;
            savebtn.Click += savebtn_Click;
            // 
            // edtbutton
            // 
            edtbutton.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            edtbutton.Location = new Point(530, 45);
            edtbutton.Name = "edtbutton";
            edtbutton.Size = new Size(75, 25);
            edtbutton.TabIndex = 10;
            edtbutton.Text = "Editar";
            edtbutton.UseVisualStyleBackColor = true;
            edtbutton.Click += edtbutton_Click;
            // 
            // Saldo
            // 
            Saldo.AutoSize = true;
            Saldo.Font = new Font("Segoe UI Semibold", 12.25F, FontStyle.Bold);
            Saldo.Location = new Point(159, 582);
            Saldo.Name = "Saldo";
            Saldo.Size = new Size(52, 23);
            Saldo.TabIndex = 15;
            Saldo.Text = "Saldo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(38, 579);
            label7.Name = "label7";
            label7.Size = new Size(115, 25);
            label7.TabIndex = 14;
            label7.Text = "Saldo Atual:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.LightSeaGreen;
            groupBox2.Controls.Add(attbtn);
            groupBox2.Controls.Add(Saldo);
            groupBox2.Controls.Add(IDEscolha);
            groupBox2.Controls.Add(edtbutton);
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Controls.Add(label7);
            groupBox2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(631, 92);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(642, 626);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Lançamentos";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Teal;
            ClientSize = new Size(1329, 801);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtVal;
        private ComboBox IDEscolha;
        private DateTimePicker datepicker;
        private Button attbtn;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtDesc;
        private GroupBox groupBox1;
        private Label label4;
        private Button delbtn;
        private Button savebtn;
        private Label label5;
        private Button edtbutton;
        private PictureBox pictureBox1;
        private Label Saldo;
        private Label label7;
        private GroupBox groupBox2;
    }
}

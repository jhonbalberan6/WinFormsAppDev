namespace _049_Balberan_JhonRey_FACT1
{
    partial class frmHome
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
            dgvStudents = new DataGridView();
            btnReload = new Button();
            btnViewUpdate = new Button();
            txtFName = new TextBox();
            txtLName = new TextBox();
            txtAddress = new TextBox();
            txtAge = new TextBox();
            btnSave = new Button();
            radMale = new RadioButton();
            radFemale = new RadioButton();
            groupBox1 = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(12, 12);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(445, 244);
            dgvStudents.TabIndex = 0;
            // 
            // btnReload
            // 
            btnReload.Location = new Point(12, 275);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(75, 23);
            btnReload.TabIndex = 1;
            btnReload.Text = "Reload";
            btnReload.UseVisualStyleBackColor = true;
            btnReload.Click += btnReload_Click;
            // 
            // btnViewUpdate
            // 
            btnViewUpdate.Location = new Point(307, 275);
            btnViewUpdate.Name = "btnViewUpdate";
            btnViewUpdate.Size = new Size(150, 23);
            btnViewUpdate.TabIndex = 2;
            btnViewUpdate.Text = "View Record and Update";
            btnViewUpdate.UseVisualStyleBackColor = true;
            btnViewUpdate.Click += btnViewUpdate_Click;
            // 
            // txtFName
            // 
            txtFName.Location = new Point(560, 30);
            txtFName.Name = "txtFName";
            txtFName.Size = new Size(100, 23);
            txtFName.TabIndex = 3;
            // 
            // txtLName
            // 
            txtLName.Location = new Point(560, 68);
            txtLName.Name = "txtLName";
            txtLName.Size = new Size(100, 23);
            txtLName.TabIndex = 4;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(560, 106);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(100, 23);
            txtAddress.TabIndex = 5;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(560, 146);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(40, 23);
            txtAge.TabIndex = 6;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(550, 275);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 23);
            btnSave.TabIndex = 9;
            btnSave.Text = "Save Record";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // radMale
            // 
            radMale.AutoSize = true;
            radMale.Location = new Point(20, 22);
            radMale.Name = "radMale";
            radMale.Size = new Size(51, 19);
            radMale.TabIndex = 7;
            radMale.TabStop = true;
            radMale.Text = "Male";
            radMale.UseVisualStyleBackColor = true;
            // 
            // radFemale
            // 
            radFemale.AutoSize = true;
            radFemale.Location = new Point(77, 22);
            radFemale.Name = "radFemale";
            radFemale.Size = new Size(63, 19);
            radFemale.TabIndex = 8;
            radFemale.TabStop = true;
            radFemale.Text = "Female";
            radFemale.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radFemale);
            groupBox1.Controls.Add(radMale);
            groupBox1.Location = new Point(500, 184);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(160, 54);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sex";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(514, 149);
            label1.Name = "label1";
            label1.Size = new Size(28, 15);
            label1.TabIndex = 11;
            label1.Text = "Age";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(493, 109);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 12;
            label2.Text = "Address";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(481, 71);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 13;
            label3.Text = "Last Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(480, 33);
            label4.Name = "label4";
            label4.Size = new Size(64, 15);
            label4.TabIndex = 14;
            label4.Text = "First Name";
            // 
            // frmHome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(703, 310);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Controls.Add(btnSave);
            Controls.Add(txtAge);
            Controls.Add(txtAddress);
            Controls.Add(txtLName);
            Controls.Add(txtFName);
            Controls.Add(btnViewUpdate);
            Controls.Add(btnReload);
            Controls.Add(dgvStudents);
            Name = "frmHome";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvStudents;
        private Button btnReload;
        private Button btnViewUpdate;
        private TextBox txtFName;
        private TextBox txtLName;
        private TextBox txtAddress;
        private TextBox txtAge;
        private Button btnSave;
        private RadioButton radMale;
        private RadioButton radFemale;
        private GroupBox groupBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}

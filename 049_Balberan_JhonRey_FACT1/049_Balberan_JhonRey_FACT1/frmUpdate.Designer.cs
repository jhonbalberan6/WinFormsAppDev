namespace _049_Balberan_JhonRey_FACT1
{
    partial class frmUpdate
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
            txtId = new TextBox();
            txtFName = new TextBox();
            txtLName = new TextBox();
            txtAddress = new TextBox();
            txtAge = new TextBox();
            groupBox1 = new GroupBox();
            radFemale = new RadioButton();
            radMale = new RadioButton();
            btnSave = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(97, 23);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(109, 23);
            txtId.TabIndex = 0;
            // 
            // txtFName
            // 
            txtFName.Location = new Point(97, 66);
            txtFName.Name = "txtFName";
            txtFName.Size = new Size(110, 23);
            txtFName.TabIndex = 1;
            // 
            // txtLName
            // 
            txtLName.Location = new Point(97, 107);
            txtLName.Name = "txtLName";
            txtLName.Size = new Size(110, 23);
            txtLName.TabIndex = 2;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(96, 146);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(110, 23);
            txtAddress.TabIndex = 3;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(96, 178);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(110, 23);
            txtAge.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radFemale);
            groupBox1.Controls.Add(radMale);
            groupBox1.Location = new Point(46, 220);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(160, 54);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sex";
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
            // btnSave
            // 
            btnSave.Location = new Point(82, 280);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(124, 23);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save Record";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 26);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 13;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 69);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 14;
            label2.Text = "First Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 110);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 15;
            label3.Text = "Last Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(37, 149);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 16;
            label4.Text = "Address";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(57, 181);
            label5.Name = "label5";
            label5.Size = new Size(28, 15);
            label5.TabIndex = 17;
            label5.Text = "Age";
            // 
            // frmUpdate
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(258, 338);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSave);
            Controls.Add(groupBox1);
            Controls.Add(txtAge);
            Controls.Add(txtAddress);
            Controls.Add(txtLName);
            Controls.Add(txtFName);
            Controls.Add(txtId);
            Name = "frmUpdate";
            Text = "frmUpdate";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnSave;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        public TextBox txtId;
        public TextBox txtFName;
        public TextBox txtLName;
        public TextBox txtAddress;
        public TextBox txtAge;
        public GroupBox groupBox1;
        public RadioButton radFemale;
        public RadioButton radMale;
    }
}
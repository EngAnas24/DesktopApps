namespace CrudReflectionAndSPAndDTOTest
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
            txtUserName = new TextBox();
            txtPassword = new TextBox();
            chbxIsActive = new CheckBox();
            label1 = new Label();
            label2 = new Label();
            lblID = new Label();
            btnAdd = new Button();
            btnDelet = new Button();
            btnUpdate = new Button();
            dataGridView1 = new DataGridView();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(140, 82);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(251, 23);
            txtUserName.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(140, 127);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(251, 23);
            txtPassword.TabIndex = 3;
            // 
            // chbxIsActive
            // 
            chbxIsActive.AutoSize = true;
            chbxIsActive.Location = new Point(140, 189);
            chbxIsActive.Name = "chbxIsActive";
            chbxIsActive.Size = new Size(67, 19);
            chbxIsActive.TabIndex = 4;
            chbxIsActive.Text = "IsActive";
            chbxIsActive.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 85);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 5;
            label1.Text = "UserName";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 130);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 6;
            label2.Text = "UserName";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(40, 47);
            lblID.Name = "lblID";
            lblID.Size = new Size(0, 15);
            lblID.TabIndex = 7;
            lblID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(140, 238);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(79, 23);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelet
            // 
            btnDelet.Location = new Point(312, 238);
            btnDelet.Name = "btnDelet";
            btnDelet.Size = new Size(79, 23);
            btnDelet.TabIndex = 9;
            btnDelet.Text = "Delete";
            btnDelet.UseVisualStyleBackColor = true;
            btnDelet.Click += btnDelet_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(225, 238);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(79, 23);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(442, 43);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(346, 314);
            dataGridView1.TabIndex = 11;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(55, 238);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(79, 23);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClear);
            Controls.Add(dataGridView1);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelet);
            Controls.Add(btnAdd);
            Controls.Add(lblID);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(chbxIsActive);
            Controls.Add(txtPassword);
            Controls.Add(txtUserName);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUserName;
        private TextBox textBox3;
        private TextBox txtPassword;
        private CheckBox chbxIsActive;
        private Label label1;
        private Label label2;
        private Label lblID;
        private Button btnAdd;
        private Button btnDelet;
        private Button btnUpdate;
        private DataGridView dataGridView1;
        private Button btnClear;
    }
}

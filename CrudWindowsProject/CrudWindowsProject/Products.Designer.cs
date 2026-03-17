using System.Xml.Linq;

namespace CrudWindowsProject
{
    partial class Products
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

            dgvProducts = new DataGridView();
            txtName = new TextBox();
            txtPrice = new TextBox();
            txtQty = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();

            // DataGridView
            dgvProducts.Location = new Point(20, 20);
            dgvProducts.Size = new Size(500, 200);
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // txtName
            txtName.Location = new Point(20, 240);
            txtName.PlaceholderText = "Product Name";

            // txtPrice
            txtPrice.Location = new Point(180, 240);
            txtPrice.PlaceholderText = "Price";

            // txtQty
            txtQty.Location = new Point(340, 240);
            txtQty.PlaceholderText = "Quantity";

            // btnAdd
            btnAdd.Location = new Point(20, 280);
            btnAdd.Text = "Add";
            btnAdd.Click += btnAdd_Click;

            // btnDelete
            btnDelete.Location = new Point(120, 280);
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;

            // Form
            Controls.Add(dgvProducts);
            Controls.Add(txtName);
            Controls.Add(txtPrice);
            Controls.Add(txtQty);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);

            Text = "Modern CRUD - Products";
            Size = new Size(560, 370);
            StartPosition = FormStartPosition.CenterScreen;
        }

    

    #endregion
}
}

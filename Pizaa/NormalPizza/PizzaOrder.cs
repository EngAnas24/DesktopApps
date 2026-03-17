using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizaa.NormalPizza
{
    public partial class PizzaOrder : Form
    {
        string cs = @"Server=DESKTOP-SPO32LR\SQLEXPRESS;Database=PizzaDB;Trusted_Connection=True;";

        Dictionary<string, float> sizePrices = new Dictionary<string, float>();
        Dictionary<string, float> toppingPrices = new Dictionary<string, float>();
        Dictionary<string, float> crustPrices = new Dictionary<string, float>();

        public PizzaOrder()
        {
            InitializeComponent();

        }

        private void PizzaOrder_Load(object sender, EventArgs e)
        {
            LoadPricesFromDB();
            UpdateTotalPrice();
        }
        void LoadPricesFromDB()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT Name, Price FROM PizzaSizes", con);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                    sizePrices[dr["Name"].ToString()] = Convert.ToSingle(dr["Price"]);
                dr.Close();

                cmd = new SqlCommand("SELECT Name, Price FROM Toppings", con);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                    toppingPrices[dr["Name"].ToString()] = Convert.ToSingle(dr["Price"]);
                dr.Close();

                cmd = new SqlCommand("SELECT Name, Price FROM CrustTypes", con);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                    crustPrices[dr["Name"].ToString()] = Convert.ToSingle(dr["Price"]);
                dr.Close();
            }
        }
        void InsertOrderToDB()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"INSERT INTO Orders
                       (Size, Toppings, Crust, WhereToEat, TotalPrice, OrderDate)
                       VALUES
                       (@Size, @Toppings, @Crust, @WhereToEat, @TotalPrice, @OrderDate)";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Size", lblSize.Text);
                    cmd.Parameters.AddWithValue("@Toppings", lblToppings.Text);
                    cmd.Parameters.AddWithValue("@Crust", lblCrustType.Text);
                    cmd.Parameters.AddWithValue("@WhereToEat", lblWhereToEat.Text);
                    cmd.Parameters.AddWithValue("@TotalPrice", CalculateTotalPrice());
                    cmd.Parameters.AddWithValue("@OrderDate", DateTime.Now);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        void UpdateSize()
        {
            UpdateTotalPrice();

            if (rbSamll.Checked)
            {
                lblSize.Text = "Small";
                return;
            }

            if (rbMedium.Checked)
            {
                lblSize.Text = "Medium";
                return;
            }

            if (rbLarge.Checked)
            {
                lblSize.Text = "Large";
                return;
            }
        }

        void UpdateToppings()
        {
            UpdateTotalPrice();

            string sToppings = "";

            if (chkExtraChees.Checked) sToppings = "Extra Chees";
            if (chkOnion.Checked) sToppings += ", Onion";
            if (chkMushrooms.Checked) sToppings += ", Mushrooms";
            if (chkOlives.Checked) sToppings += ", Olives";
            if (chkTomatos.Checked) sToppings += ", Tomatos";
            if (chkGreenPeppers.Checked) sToppings += ", Green Peppars";

            if (sToppings.StartsWith(","))
                sToppings = sToppings.Substring(1).Trim();

            if (sToppings == "")
                sToppings = "No Toppings";

            lblToppings.Text = sToppings;
        }

        void UpdateCrust()
        {
            UpdateTotalPrice();

            if (rbThinCrust.Checked)
            {
                lblCrustType.Text = "Think Crust";
                return;
            }

            if (rbThickCrust.Checked)
            {
                lblCrustType.Text = "Thick Crust";
                return;
            }
        }

        void UpdateWhereToEat()
        {
            UpdateTotalPrice();

            if (rbEatIn.Checked)
            {
                lblWhereToEat.Text = "Eat In.";
                return;
            }

            if (rbTakeOut.Checked)
            {
                lblWhereToEat.Text = "Take Out.";
                return;
            }
        }

        float GetSelectedSizePrice()
        {
            if (rbSamll.Checked)
                return sizePrices["Small"];
            else if (rbMedium.Checked)
                return sizePrices["Medium"];
            else
                return sizePrices["Large"];
        }

        float CalculateToppingsPrice()
        {
            float total = 0;

            if (chkExtraChees.Checked)
                total += toppingPrices["Extra Chees"];

            if (chkOnion.Checked)
                total += toppingPrices["Onion"];

            if (chkMushrooms.Checked)
                total += toppingPrices["Mushrooms"];

            if (chkOlives.Checked)
                total += toppingPrices["Olives"];

            if (chkTomatos.Checked)
                total += toppingPrices["Tomatos"];

            if (chkGreenPeppers.Checked)
                total += toppingPrices["Green Peppers"];

            return total;
        }

        float GetSelectedCrutPrice()
        {
            if (rbThinCrust.Checked)
                return crustPrices["Thin"];
            else
                return crustPrices["Thick"];
        }

        float CalculateTotalPrice()
        {
            return GetSelectedSizePrice() + CalculateToppingsPrice() + GetSelectedCrutPrice();
        }

        void UpdateTotalPrice()
        {
            lblTotalPrice.Text = "$" + CalculateTotalPrice().ToString();
        }

        void UpdateOrderSummary()
        {
            UpdateSize();
            UpdateToppings();
            UpdateCrust();
            UpdateWhereToEat();
            UpdateTotalPrice();
        }

        void ResetForm()
        {
            gbSize.Enabled = true;
            gbToppings.Enabled = true;
            gbCrustType.Enabled = true;
            gbWhereToEat.Enabled = true;

            rbMedium.Checked = true;

            chkExtraChees.Checked = false;
            chkOnion.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkTomatos.Checked = false;
            chkGreenPeppers.Checked = false;

            rbThinCrust.Checked = true;
            rbEatIn.Checked = true;

            btnOrderPizza.Enabled = true;
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                InsertOrderToDB();

                btnOrderPizza.Enabled = false;
                gbSize.Enabled = false;
                gbToppings.Enabled = false;
                gbCrustType.Enabled = false;
                gbWhereToEat.Enabled = false;
            }

            else
            {
                MessageBox.Show("Update your order", "Update",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadPricesFromDB();
            UpdateOrderSummary();
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e) => UpdateSize();
        private void rbLarge_CheckedChanged(object sender, EventArgs e) => UpdateSize();
        private void rbSamll_CheckedChanged(object sender, EventArgs e) => UpdateSize();

        private void chkExtraChees_CheckedChanged(object sender, EventArgs e) => UpdateToppings();
        private void chkOnion_CheckedChanged(object sender, EventArgs e) => UpdateToppings();
        private void chkMushrooms_CheckedChanged(object sender, EventArgs e) => UpdateToppings();
        private void chkOlives_CheckedChanged(object sender, EventArgs e) => UpdateToppings();
        private void chkTomatos_CheckedChanged(object sender, EventArgs e) => UpdateToppings();
        private void chckGreenPeppers_CheckedChanged(object sender, EventArgs e) => UpdateToppings();

        private void rbThinCrust_CheckedChanged(object sender, EventArgs e) => UpdateCrust();
        private void rbThickCrust_CheckedChanged(object sender, EventArgs e) => UpdateCrust();

        private void rbEatIn_CheckedChanged(object sender, EventArgs e) => UpdateWhereToEat();
        private void rbTakeOut_CheckedChanged(object sender, EventArgs e) => UpdateWhereToEat();

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {

        }

    }

}

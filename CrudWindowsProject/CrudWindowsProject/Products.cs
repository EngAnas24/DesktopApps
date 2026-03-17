using BLL.IServices;
using Entities;
using System.Xml.Linq;

namespace CrudWindowsProject;
public partial class Products : Form
{
    private readonly IProductService _service;

    private DataGridView dgvProducts;
    private TextBox txtName;
    private TextBox txtPrice;
    private TextBox txtQty;
    private Button btnAdd;
    private Button btnDelete;

    public Products(IProductService service)
    {
        _service = service;
        InitializeComponent();
        LoadData();
    }

    private async void LoadData()
    {
        dgvProducts.DataSource = await _service.GetAllAsync();
    }

    private async void btnAdd_Click(object sender, EventArgs e)
    {
        await _service.AddAsync(new Product
        {
            Name = txtName.Text,
            Price = decimal.Parse(txtPrice.Text),
            Quantity = int.Parse(txtQty.Text)
        });

        LoadData();
    }

    private async void btnDelete_Click(object sender, EventArgs e)
    {
        int id = (int)dgvProducts.CurrentRow.Cells["Id"].Value;
        await _service.DeleteAsync(id);
        LoadData();
    }
}

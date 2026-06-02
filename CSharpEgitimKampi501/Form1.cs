using CSharpEgitimKampi501.Dtos;
using Dapper;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpEgitimKampi501
{
    public partial class form : Form
    {
        public form()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection("Server=.\\SQLEXPRESS;initial Catalog=EgitimKampi501Db;integrated security=true");



        private async void btnList_Click(object sender, EventArgs e)
        {
            string query = "Select * From Tbl_Product";
            var values = await connection.QueryAsync<ResultProductDto>(query);
            dataGridView1.DataSource = values;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string query = "insert into Tbl_Product(ProductName,ProductStock,ProductPrice,ProductCategory) values (@productName,@productStock,@productPrice,@productCategory)";
            var parameters=new DynamicParameters();
            parameters.Add("@productName",txtProductName.Text);
            parameters.Add("@productStock", txtProducStock.Text);
            parameters.Add("@productPrice", txtProductPrice.Text);
            parameters.Add("@productCategory", txtProductCategory.Text);
            await connection.ExecuteAsync(query, parameters);
            MessageBox.Show("Eklendi!");
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            string query = "Delete From Tbl_Product where ProductID=@productId";
            var parameters = new DynamicParameters();
            parameters.Add("@productId",txtProductID.Text);
            await connection.ExecuteAsync(query,parameters);
            MessageBox.Show("Silindi!");
            
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            string query = "Update Tbl_Product Set ProductName=@productName,ProductPrice=@productPrice,ProductCategory=@productCategory,ProductStock=@productStock where ProductID=@productId";
            var parameters = new DynamicParameters();
            parameters.Add("@productName", txtProductName.Text);
            parameters.Add("@productPrice", txtProductPrice.Text);
            parameters.Add("@productCategory", txtProductCategory.Text);
            parameters.Add("@productStock", txtProducStock.Text);
            parameters.Add("@productId", txtProductID.Text);
            await connection.ExecuteAsync(query, parameters);
            MessageBox.Show("Güncellendi","Güncelleme",MessageBoxButtons.OK,MessageBoxIcon.Information);

        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            string query = "Select Count(*) From Tbl_Product";
            var productTotalCount = await connection.QueryFirstOrDefaultAsync<int>(query);
            lblTotalProductCount.Text = productTotalCount.ToString();

            string query2 = "Select ProductName from Tbl_Product where ProductPrice=(Select Max(ProductPrice) From Tbl_Product)";
            var productNameMaxPrice =await connection.QueryFirstOrDefaultAsync<string>(query2);
            lblProductNameMaxPrice.Text = productNameMaxPrice.ToString();
            string query3 = "Select Count(Distinct(ProductCategory)) From Tbl_Product";
            var distinctProductCount= await connection.QueryFirstOrDefaultAsync<int>(query3);
            lblCategorycount.Text = distinctProductCount.ToString();
        }
    }
}
/*         string query = "Select * From Tbl_Product";
var values = await connection.QueryAsync<ResultProductDto>(query);
dataGridView1.DataSource = values;
*/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdoNetCustomerAnalytics
{
    public partial class frmCity : Form
    {
        public frmCity()
        {
            InitializeComponent();
        }

        SqlConnection sqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DbCustomer"].ConnectionString);

        private void btnLists_Click(object sender, EventArgs e)
        {
            

            sqlConnection.Open();

            SqlCommand command = new SqlCommand("Execute CityList", sqlConnection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;

            sqlConnection.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();

            SqlCommand command = new SqlCommand("insert into TblCity (CityName,CityCountry) values (@CityName,@CityCountry)", sqlConnection);
            command.Parameters.AddWithValue("@CityName", txtCityName.Text);
            command.Parameters.AddWithValue("@CityCountry", txtCountry.Text);
            command.ExecuteNonQuery();
            sqlConnection.Close();

            MessageBox.Show("City Added");  
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand command = new SqlCommand("Delete From TblCity where CityId=@cityId", sqlConnection);
            command.Parameters.AddWithValue("@CityId", txtCityId.Text);
            command.ExecuteNonQuery();
            sqlConnection.Close();

            MessageBox.Show("City Deleted", "Warning", MessageBoxButtons.OK , MessageBoxIcon.Warning);    
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand command = new SqlCommand("Update TblCity set CityName=@CityName, CityCountry=@CityCountry where CityId=@CityId", sqlConnection);
            command.Parameters.AddWithValue("@CityId", txtCityId.Text);
            command.Parameters.AddWithValue("@CityName", txtCityName.Text);
            command.Parameters.AddWithValue("@CityCountry", txtCountry.Text);   
            command.ExecuteNonQuery();
            sqlConnection.Close();

            MessageBox.Show("City Updated", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand command = new SqlCommand("Select * From TblCity Where CityName=@cityName", sqlConnection);
            command.Parameters.AddWithValue("@CityName", txtCityName.Text);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;

            sqlConnection.Close();

        }
    }
}

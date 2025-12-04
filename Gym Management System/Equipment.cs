using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Gym_Management_System
{
    public partial class Equipment : Form
    {
        public Equipment()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            String EquipName = txtEquipmentName.Text;
            String Description = txtDescription.Text;
            String MUsed = txtMusclesUsed.Text;
            String Ddate = dateTimePickerDeliveryDate.Text;
            Int64 Cost = Int64.Parse(txtCost.Text);

            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source = desktop-87u0eev\\localdb#71657517.gym.dbo; database = gym; integrated security = True";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            cmd.CommandText = "insert into Equipment (EquipName, EDescription, MUsed, DDate values ('" + EquipName + "', '" + Description + "', '" + MUsed + "', '" + Ddate + "', " + Cost + ")";
            
            SqlDataAdapter DA = new SqlDataAdapter(cmd);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            MessageBox.Show("Data Saved Successfully", "Inserted",MessageBoxButtons.OK,MessageBoxIcon.Information);


        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtEquipmentName.Clear();
            txtDescription.Clear();
            txtMusclesUsed.Clear();
            txtCost.Clear();
            txtDescription.Clear();
            dateTimePickerDeliveryDate.Value = DateTime.Now;

        }

        private void btnViewEquipment_Click(object sender, EventArgs e)
        {
            ViewEquipment ve = new ViewEquipment();
            ve.Show();
        }
    }
}

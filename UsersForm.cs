using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using USeriesMachineManagement;

namespace USeriesMachineTest
{
    public partial class UsersForm : Form
    {
        public UsersForm()
        {
            InitializeComponent();
        } 
        public UsersForm(List<UserInfo> users)
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (users != null)
            {
                var viewData = users.Select(x => new UsersDs
                {
                    Name = x.Name,
                    EnrollNumber = x.EnrollNumber,
                    Privilege = x.Privilege,
                    Enable = x.Enable,
                }).ToList();
                dataGridView1.DataSource = viewData;
            }
        }



        private void UsersForm_Load(object sender, EventArgs e)
        {

        }

    }
}

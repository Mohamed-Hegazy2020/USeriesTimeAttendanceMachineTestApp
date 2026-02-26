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
    public partial class AttendanceForm : Form
    {
        public AttendanceForm()
        {
            InitializeComponent();            
        }
        public AttendanceForm(List<LogInfo> logData)
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (logData !=null)
            {
                var viewData = logData.Select(x => new AttendanceDs
                {
                    EmployeeId = x.dwEnrollNumber,
                    Direction = x.dwInout == 0 ? "IN" : "OUT",
                    LogTime = new DateTime(x.dwYear, x.dwMonth, x.dwDay, x.dwHour, x.dwMinute, x.dwSecond)
                }).ToList();
                dataGridView1.DataSource = viewData;
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

      
    }
}

namespace work02
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public partial class Form1 : Form
    {
        private readonly List<Employee> employees = new();

        public Form1()
        {
            InitializeComponent();
            if (this.cmbType.Items.Count > 0)
                this.cmbType.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var name = txtName.Text.Trim();
            var id = txtId.Text.Trim();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(id))
            {
                MessageBox.Show("กรุณากรอกชื่อและรหัสพนักงาน", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var wage = (double)numWage.Value;
            Employee emp;
            if (cmbType.SelectedIndex == 0 || (cmbType.SelectedItem?.ToString() ?? "").Contains("ประจำ"))
            {
                emp = new PermanentEmployee { FullName = name, Id = id, Salary = wage };
            }
            else
            {
                emp = new PartTimeEmployee { FullName = name, Id = id, DailyWage = wage };
            }

            employees.Add(emp);
            lstEmployees.Items.Add(emp.ToString());
            UpdateSummary();

            // clear inputs
            txtName.Clear();
            txtId.Clear();
            numWage.Value = 0;
            cmbType.SelectedIndex = 0;
            txtName.Focus();
        }

        private void UpdateSummary()
        {
            var total = employees.Sum(x => x.GetExtraIncome());
            lblTotalValue.Text = total.ToString("N2");
        }
    }
}

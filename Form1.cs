using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ListViewItem item = new ListViewItem(txtLastName.Text);

            item.SubItems.Add(txtFirstName.Text);
            item.SubItems.Add(txtPhone.Text);

            LvSP.Items.Add(item);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (LvSP.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
                return;
            }

            LvSP.Items.Remove(LvSP.SelectedItems[0]);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (LvSP.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!");
                return;
            }

            ListViewItem item = LvSP.SelectedItems[0];

            item.SubItems[0].Text = txtLastName.Text;
            item.SubItems[1].Text = txtFirstName.Text;
            item.SubItems[2].Text = txtPhone.Text;
        }

        private void LvSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LvSP.SelectedItems.Count == 0)
                return;

            ListViewItem item = LvSP.SelectedItems[0];

            txtLastName.Text = item.SubItems[0].Text;
            txtFirstName.Text = item.SubItems[1].Text;
            txtPhone.Text = item.SubItems[2].Text;
        }
    }
}

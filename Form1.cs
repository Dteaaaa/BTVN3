using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTVN3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ textbox
            string last = txtLastName.Text.Trim();
            string first = txtFirstName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            // Kiểm tra
            if (last == "" || first == "" || phone == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            // Tạo 1 ListViewItem
            ListViewItem item = new ListViewItem(last);
            item.SubItems.Add(first);
            item.SubItems.Add(phone);

            // Thêm vào listview
            listView1.Items.Add(item);

            // Xóa textbox sau khi thêm
            txtLastName.Clear();
            txtFirstName.Clear();
            txtPhone.Clear();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem item = listView1.SelectedItems[0];

                txtLastName.Text = item.SubItems[0].Text;
                txtFirstName.Text = item.SubItems[1].Text;
                txtPhone.Text = item.SubItems[2].Text;
            }
        }
    }
}

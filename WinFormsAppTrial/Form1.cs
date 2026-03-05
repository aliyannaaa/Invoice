using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WinFormsAppTrial
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool Found = false;
            if (dataGridView1.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (Convert.ToString(row.Cells[0].Value) == cmbProductName.Text && Convert.ToString(row.Cells[1].Value) == txtPrice.Text)
                    {
                        row.Cells[2].Value = Convert.ToString(1 + Convert.ToInt16(row.Cells[2].Value));
                        Found = true;
                    }

                }
                if (!Found)
                {
                    dataGridView1.Rows.Add(cmbProductName.Text, txtPrice.Text, 1);
                }
            }
            else
            {
                dataGridView1.Rows.Add(cmbProductName.Text, txtPrice.Text, 1);
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Ensure the cells aren't null to avoid a runtime crash
                if (row.Cells["price"].Value != null && row.Cells["qty"].Value != null)
                {
                    double price = Convert.ToDouble(row.Cells["price"].Value);
                    double qty = Convert.ToDouble(row.Cells["qty"].Value);

                    row.Cells["amount"].Value = price * qty;
                }
            }
        }
            

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            // Check if the cell is currently null or empty so we don't overwrite 
            // an existing invoice number by mistake
            if (dataGridView1.Rows[e.RowIndex].Cells["invno"].Value == null ||
                string.IsNullOrEmpty(dataGridView1.Rows[e.RowIndex].Cells["invno"].Value.ToString()))
            {
                dataGridView1.Rows[e.RowIndex].Cells["invno"].Value = textBox3.Text;
            }
        }
    }   
}

using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Tests.Test_Type
{
    public partial class frmListTestType : Form
    {
        private DataTable _dtAllTestType;

        public frmListTestType()
        {
            InitializeComponent();
        }

        private void clsListTestType_Load(object sender, EventArgs e)
        {
            _dtAllTestType = clsTestType.GetAllTestType();
            dgvTestTypes.DataSource = _dtAllTestType;
            lblRecordsCount.Text = _dtAllTestType.Rows.Count.ToString() ;

            if (_dtAllTestType.Rows.Count > 0)
            {
                dgvTestTypes.Columns[0].HeaderText = "ID";
                dgvTestTypes.Columns[0].Width = 50;

                dgvTestTypes.Columns[1].HeaderText = "Title";
                dgvTestTypes.Columns[1].Width = 200;

                dgvTestTypes.Columns[2].HeaderText = "Description";
                dgvTestTypes.Columns[2].Width = 550;

                dgvTestTypes.Columns[3].HeaderText = "Fees";
                dgvTestTypes.Columns[3].Width = 100;

                dgvTestTypes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dgvTestTypes.DefaultCellStyle.Font = new Font("Segoe UI", 10);
                dgvTestTypes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditTestType frmEdit = new frmEditTestType((clsTestType.enTestType)(int)dgvTestTypes.CurrentRow.Cells[0].Value);
            frmEdit.ShowDialog();
            clsListTestType_Load(null, null);
        }
    }
}

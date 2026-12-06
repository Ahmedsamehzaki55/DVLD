using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using DVLD_Business;
namespace DVLD.Pepole
{
    public partial class frmListPepole : Form
    {

        private static DataTable _dtAllPeople = clsPerson.GetAllPeople(); // Static DataTable to hold all people data
        private DataTable _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
                                                      "FirstName", "SecondName", "ThirdName", "LastName",
                                                      "GendorCaption", "DateOfBirth", "CountryName",
                                                      "Phone", "Email"); // Instance DataTable for filtered view

        private void _RefreshGrid()
        {
            _dtAllPeople = clsPerson.GetAllPeople(); 

            _dtPeople = _dtAllPeople.DefaultView.ToTable(false,
                "PersonID", "NationalNo",
                "FirstName", "SecondName", "ThirdName", "LastName",
                "GendorCaption", "DateOfBirth", "CountryName",
                "Phone", "Email");// Refresh the instance DataTable

            dgvPeople.DataSource = _dtPeople; // Rebind the DataGridView to the refreshed DataTable
            lblRecordsCount.Text = dgvPeople.Rows.Count.ToString(); // Update the records count label
        }



        public frmListPepole()
        {
            InitializeComponent();
        }

        private void frmListPepole_Load(object sender, EventArgs e)
        {
            dgvPeople.DataSource = _dtPeople; // Bind the DataGridView to the instance DataTable
            cbFilterBy.SelectedIndex = 0; // Set default filter option (None)
            lblRecordsCount.Text = dgvPeople.Rows.Count.ToString(); // Display number of rows in the grid

            if (dgvPeople.Rows.Count > 0) // Check if there are rows in the DataGridView
            {
                dgvPeople.Columns[0].HeaderText = "Person ID"; // Set header text for Person ID column
                dgvPeople.Columns[0].Width = 110;

                dgvPeople.Columns[1].HeaderText = "National No.";
                dgvPeople.Columns[1].Width = 150;


                dgvPeople.Columns[2].HeaderText = "First Name";
                dgvPeople.Columns[2].Width = 150;

                dgvPeople.Columns[3].HeaderText = "Second Name";
                dgvPeople.Columns[3].Width = 150;


                dgvPeople.Columns[4].HeaderText = "Third Name";
                dgvPeople.Columns[4].Width = 150;

                dgvPeople.Columns[5].HeaderText = "Last Name";
                dgvPeople.Columns[5].Width = 150;

                dgvPeople.Columns[6].HeaderText = "Gendor";
                dgvPeople.Columns[6].Width = 100;

                dgvPeople.Columns[7].HeaderText = "Date Of Birth";
                dgvPeople.Columns[7].Width = 180;

                dgvPeople.Columns[8].HeaderText = "Nationality";
                dgvPeople.Columns[8].Width = 120;


                dgvPeople.Columns[9].HeaderText = "Phone";
                dgvPeople.Columns[9].Width = 120;


                dgvPeople.Columns[10].HeaderText = "Email";
                dgvPeople.Columns[10].Width = 200;

                dgvPeople.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dgvPeople.DefaultCellStyle.Font = new Font("Segoe UI", 10);
                dgvPeople.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            {

                string FilterColumn = "";
                //Map Selected Filter to real Column name 
                switch (cbFilterBy.Text)
                {
                    case "Person ID":
                        FilterColumn = "PersonID";
                        break;

                    case "National No.":
                        FilterColumn = "NationalNo";
                        break;

                    case "First Name":
                        FilterColumn = "FirstName";
                        break;

                    case "Second Name":
                        FilterColumn = "SecondName";
                        break;

                    case "Third Name":
                        FilterColumn = "ThirdName";
                        break;

                    case "Last Name":
                        FilterColumn = "LastName";
                        break;

                    case "Nationality":
                        FilterColumn = "CountryName";
                        break;

                    case "Gendor":
                        FilterColumn = "GendorCaption";
                        break;

                    case "Phone":
                        FilterColumn = "Phone";
                        break;

                    case "Email":
                        FilterColumn = "Email";
                        break;

                    default:
                        FilterColumn = "None";
                        break;

                }

                //Reset the filters in case nothing selected or filter value conains nothing.
                if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
                {
                    _dtPeople.DefaultView.RowFilter = "";
                    lblRecordsCount.Text = dgvPeople.Rows.Count.ToString();
                    return;
                }


                if (FilterColumn == "PersonID")
                    //in this case we deal with integer not string.

                    _dtPeople.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
                else
                    _dtPeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

                lblRecordsCount.Text = dgvPeople.Rows.Count.ToString();
            }
        }
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None"); // Show or hide the filter textbox based on selection
            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = ""; // Clear the filter textbox
                txtFilterValue.Focus();
            }
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvPeople.CurrentRow.Cells[0].Value;
            frmShowPersonInfo frm = new frmShowPersonInfo(PersonID);
            frm.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson();
            frm.ShowDialog();
            _RefreshGrid();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvPeople.CurrentRow.Cells[0].Value;
            frmAddUpdatePerson frm = new frmAddUpdatePerson(PersonID);
            frm.ShowDialog();
            _RefreshGrid();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this person?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                //Perform Delele and refresh
                if (clsPerson.DeletePerson((int)dgvPeople.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Person Deleted Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshGrid();
                }

                else
                    MessageBox.Show("Person was not deleted because it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUpdatePerson();
            frm.ShowDialog();
            _RefreshGrid();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is under development.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is under development.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           this.Close();
        }

       
        private void dgvPeople_DoubleClick(object sender, EventArgs e) 
        {
            Form frm = new frmShowPersonInfo((int)dgvPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e) // Restrict input based on selected filter
        {
            //we allow number incase person id is selected.
            if (cbFilterBy.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void dgvPepole_DoubleClick(object sender, EventArgs e)
        {
            int PersonID = (int)dgvPeople.CurrentRow.Cells[0].Value;
            frmShowPersonInfo frm = new frmShowPersonInfo(PersonID);
            frm.ShowDialog();
        }

        private void dgvPeople_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            frmShowPersonInfo frm = new frmShowPersonInfo((int)dgvPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}

using DVLD.Pepole;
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

namespace DVLD.Controls
{
    public partial class cntrlPersonCardWithFilter : UserControl
    {
        // Define a custom event handler delegate with parameters
        public event Action<int> OnPersonSelected;
        // Create a protected method to raise the event with a parameter
        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = OnPersonSelected; 
            if (handler != null)
            {
                handler(PersonID); // Raise the event with the parameter
            }
        }


        private bool _ShowAddPerson = true; // Default to true
        public bool ShowAddPerson
        {
            get
            {
                return _ShowAddPerson;
            }
            set
            {
                _ShowAddPerson = value; // Set the private field
                btnAddNewPerson.Visible = _ShowAddPerson;
            }
        }

        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;
            }
            set
            {
                _FilterEnabled = value;
                gbFilters.Enabled = _FilterEnabled;
            }
        }



        private int _PersonID = -1; // Default value indicating no person selected

        public int PersonID
        {
            get { return cntrlPersonCard1.PersonID; } // Access PersonID from the inner control
        }

        public clsPerson SelectedPersonInfo
        {
            get { return cntrlPersonCard1.SelectedPersonInfo; }
        }

        public void LoadPersonInfo(int PersonID)
        {

            cbFilterBy.SelectedIndex = 1; // Set to "Person ID"
            txtFilterValue.Text = PersonID.ToString(); // Set the filter value
            FindNow();

        }

        private void FindNow()
        {
            switch (cbFilterBy.Text)
            {
                case "Person ID":

                    if (!int.TryParse(txtFilterValue.Text.Trim(), out int personID))
                    {
                        MessageBox.Show("Please enter a valid numeric Person ID",
                                        "Invalid Input",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                        txtFilterValue.Focus();
                        return;
                    }

                    cntrlPersonCard1.LoadPersonInfo(personID);
                    break;

                case "National No.":
                    cntrlPersonCard1.LoadPersonInfo(txtFilterValue.Text.Trim());
                    break;
            }

            if (OnPersonSelected != null && FilterEnabled) // Check if there are subscribers and filtering is enabled
                OnPersonSelected(cntrlPersonCard1.PersonID); // Raise the event with the selected PersonID
        }

        public cntrlPersonCardWithFilter()
        {
            InitializeComponent();
            txtFilterValue.Validating += txtFilterValue_Validating;
        }

        private void cntrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some Filde are not avalable");
                return;
            }
            FindNow();
        }

        private void cntrlPersonCard1_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Focus();
        }

        private void txtFilterValue_Validating(object sender, CancelEventArgs e) // Validation event handler
        {
            if (string.IsNullOrEmpty(txtFilterValue.Text.Trim()))
            {
                e.Cancel = true; // Cancel the event to prevent losing focus
                errorProvider1.SetError(txtFilterValue, "This field is required!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFilterValue, null);
            }
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {

            frmAddUpdatePerson frm = new frmAddUpdatePerson();
            frm.DataBack += DataBackEvent; // Subscribe to the DataBack event
            frm.ShowDialog();
        }

        private void DataBackEvent(object sender ,int PersonID) 
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilterValue.Text = PersonID.ToString();
            cntrlPersonCard1.LoadPersonInfo(PersonID);
        }
        public void FilterFocus()
        {
            txtFilterValue.Focus();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Check if the pressed key is Enter (character code 13)
            if (e.KeyChar == (char)13) // Enter key
            {

                btnFind.PerformClick(); // Trigger the Find button click event
            }

            //this will allow only digits if person id is selected
            if (cbFilterBy.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }
    }
}
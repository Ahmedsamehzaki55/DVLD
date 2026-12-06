using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Licenses
{
    public partial class frmShowPersonLicenseHistory : Form
    {
        private int _personID;
        public frmShowPersonLicenseHistory()
        {
            InitializeComponent();
        }
        public frmShowPersonLicenseHistory(int personID)
        {
            InitializeComponent();
            _personID = personID;
        }



        private void frmShowPersonLicenseHistory_Load(object sender, EventArgs e)
        {
            if (_personID != -1)
            {
                cntrlPersonCardWithFilter1.LoadPersonInfo(_personID);
                cntrlPersonCardWithFilter1.Enabled = false;
                ctrlDriverLicenses1.LoadInfoByPersonID(_personID);
            }
            else
            {
                cntrlPersonCardWithFilter1.Enabled = true;
                cntrlPersonCardWithFilter1.FilterFocus();
            }
        }

        private void ctrlPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _personID = obj;
            if (_personID == -1)
            {
                ctrlDriverLicenses1.Clear();
            }
            else
                ctrlDriverLicenses1.LoadInfoByPersonID(_personID);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
    
}

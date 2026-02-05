using DVLD.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Business;
using DVLD.Pepole;
using DVLD.Global_Class;
using System.Runtime.Remoting.Messaging;

namespace DVLD.User
{
    public partial class frmAddUpdateUser : Form
    {

        public enum enMode { AddUser = 0, UpdateUser = 1 }
        private enMode _Mode; // Form Mode
        private int _UserID = -1; // User ID
        clsUser _User; // User Object

        public frmAddUpdateUser()
        {
            InitializeComponent();
            _Mode = enMode.AddUser;
        }
        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();
            _Mode = enMode.UpdateUser;
            _UserID = UserID;

        }

        private void _ResetDefualtValues()
        {
            //this will initialize the reset the defaule values

            if (_Mode == enMode.AddUser)
            {
                lblTitle.Text = "Add New User";
                this.Text = "Add New User";
                _User = new clsUser(); // ? Create New User Object

                tpLoginInfo.Enabled = false; // Disable Login Info Tab

                cntrlPersonCardWithFilter1.FilterFocus();
            }
            else
            {
                lblTitle.Text = "Update User";
                this.Text = "Update User";

                tpLoginInfo.Enabled = true;
                btnSave.Enabled = true;


            }

            txtUserName.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            chkIsActive.Checked = true;


        }

        private void _LoadData()
        {
            _User = clsUser.FindUserByUserID(_UserID); // Get User Object by User ID
            cntrlPersonCardWithFilter1.Enabled = false; // Disable Person Control
            if (_User == null)
            {
                MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblUserID.Text = _User.UserID.ToString();
            txtUserName.Text = _User.UserName;
            txtPassword.Text = _User.Password;
            txtConfirmPassword.Text = _User.Password; // Set Confirm Password
            chkIsActive.Checked = _User.IsActive;
            cntrlPersonCardWithFilter1.LoadPersonInfo(_User.PersonID); // Load Person Info in Person Control
        }
       

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_User == null)  // If User Object is null (Add Mode)
            {
                _User = new clsUser();
            }

            _User.PersonID = cntrlPersonCardWithFilter1.PersonID;
            _User.UserName = txtUserName.Text.Trim();
            _User.Password = txtPassword.Text.Trim();
            _User.IsActive = chkIsActive.Checked;


            if (_User.Save())
            {
                lblUserID.Text = _User.UserID.ToString();
                _Mode = enMode.UpdateUser; // Change Mode to Update
                lblTitle.Text = "Update User"; // Change Title Label
                this.Text = "Update User"; // Change Form Title
                MessageBox.Show("User information saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Failed to save user information.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtConfirmPassword.Text.Trim() != txtPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Password Confirmation does not match Password!");
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, null);
            }
            ;

        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "Password cannot be blank");
            }
            else
            {
                errorProvider1.SetError(txtPassword, null);
            }
            

        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "Username cannot be blank");
                return;
            }
            else
            {
                errorProvider1.SetError(txtUserName, null);
            }
            ;


            if (_Mode == enMode.AddUser)
            {

                if (clsUser.IsUserExist(txtUserName.Text.Trim()))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtUserName, "username is used by another user");
                }
                else
                {
                    errorProvider1.SetError(txtUserName, null);
                }
                ;
            }
            else
            {
                //incase update make sure not to use anothers user name
                if (_User.UserName != txtUserName.Text.Trim())
                {
                    if (clsUser.IsUserExist(txtUserName.Text.Trim()))
                    {
                        e.Cancel = true;
                        errorProvider1.SetError(txtUserName, "username is used by another user");
                        return;
                    }
                    else
                    {
                        errorProvider1.SetError(txtUserName, null);
                    }

                }
            }
        }

        private void btnPersonInfoNext_Click(object sender, EventArgs e)
        {
            if (enMode.UpdateUser == _Mode)
            {
                btnSave.Enabled = true;
                tpLoginInfo.Enabled = true;
                tcUserInfo.SelectedTab = tcUserInfo.TabPages["tpLoginInfo"]; // Switch to Login Info Tab
                return;
            }
            if (cntrlPersonCardWithFilter1.PersonID != -1)
            {
                // Person is selected
                if (clsUser.isUserExistForPersonID(cntrlPersonCardWithFilter1.PersonID))
                {
                    MessageBox.Show("A user account already exists for the selected person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cntrlPersonCardWithFilter1.Focus();// Focus to Person Control
                    return;
                }
                else
                {
                    // No user account exists for the selected person
                    tpLoginInfo.Enabled = true;
                    btnSave.Enabled = true;
                    tcUserInfo.SelectedTab = tcUserInfo.TabPages["tpLoginInfo"]; // Switch to Login Info Tab
                }

            }
            else
            {
                MessageBox.Show("Please select a person to continue.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cntrlPersonCardWithFilter1.Focus();// Focus to Person Control
                return;
            }
        }

        private void frmAddUpdateUser_Activated(object sender, EventArgs e) 
        {
            cntrlPersonCardWithFilter1.FilterFocus(); // Focus to Person Control Filter
        }

        private void frmAddUpdateUser_Load_1(object sender, EventArgs e)
        {

            _ResetDefualtValues(); // Reset Default Values
            if (_Mode == enMode.UpdateUser) // If Update Mode
            {
                _LoadData(); // Load User Data
            }

        }

        
    }
}
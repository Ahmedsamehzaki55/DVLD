using DVLD.Global_Class;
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
using System.Diagnostics;

namespace DVLD.Login
{
    public partial class frmLogin : Form
    {
        int FailedAttempts = 0;

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUser user = clsUser.FindUserByUserNameAndPass(txtUserName.Text.Trim(), txtPassword.Text.Trim());

            if (user != null)
            {
                EventLog.WriteEntry("DVLD_LoginA",
                $"User {txtUserName.Text} logged in successfully at {DateTime.Now}",
                EventLogEntryType.Information);

                if (chkRememberMe.Checked)
                {
                    //store username and password
                    clsGlobal.RememberUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());//store username and password

                }
                else
                {
                    //store empty username and password
                    clsGlobal.RememberUsernameAndPassword("", "");

                }

                //incase the user is not active
                if (!user.IsActive)
                {

                    txtUserName.Focus();
                    MessageBox.Show("Your accound is not Active, Contact Admin.", "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                clsGlobal.CurrentUser = user;
                this.Hide();
                frmMain frm = new frmMain(this);
                frm.ShowDialog();


            }
            else
            {
                //txtUserName.Focus();
                //MessageBox.Show("Invalid Username/Password.", "Wrong Credintials", MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (FailedAttempts < 3)
                {
                    int remaining = 3 - FailedAttempts;

                    MessageBox.Show($"Invalid Username/Password.\nRemaining Attempts: {remaining}",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    EventLog.WriteEntry("DVLD_LoginA",
                        $"Application closed after 3 failed login attempts at {DateTime.Now}",
                        EventLogEntryType.Error);

                    MessageBox.Show("Application will close after 3 failed attempts.",
                        "Security Alert",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    Application.Exit();
                }

                FailedAttempts++;

                EventLog.WriteEntry("DVLD_LoginA",
                    $"Failed login attempt for user {txtUserName.Text} at {DateTime.Now}",
                    EventLogEntryType.Warning);
            }
        }

        private void CreateEventSource()
        {
            if (!EventLog.SourceExists("DVLD_LoginA"))
            {
                EventLog.CreateEventSource("DVLD_LoginA", "Application");
            }
        }

        private void frmLogin_Load_1(object sender, EventArgs e)
        {
            CreateEventSource();

            string UserName = "", Password = "";

            if (clsGlobal.GetStoredCredential(ref UserName, ref Password))
            {
                txtUserName.Text = UserName;
                txtPassword.Text = Password;
                chkRememberMe.Checked = true;//if there is stored credential, check the remember me checkbox

            }
            else
                chkRememberMe.Checked = false;

        }
    }
}

using DVLD.Controls;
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

namespace DVLD.User
{
    public partial class ctrlUserCard : UserControl
    {
        private clsUser _user;
        private int _userID = -1 ;
        public int UserID
        {
            get { return _userID; }
         
        }


        public ctrlUserCard()
        {
            InitializeComponent();
        }

        private void _ResetUserInfo()
        {

            cntrlPersonCard1.ResetPersonInfo();
            lblUserID.Text = "[???]";
            lblUserName.Text = "[???]";
            lblIsActive.Text = "[???]";
        }

        private void _FillUserInfo()
        {
            cntrlPersonCard1.LoadPersonInfo(_user.PersonID);
            lblUserID.Text = _user.UserID.ToString();
            lblUserName.Text = _user.UserName;
            lblIsActive.Text = _user.IsActive ? "Yes" : "No";

        }

        public void LoadUserInfo(int userID)
        {
            _userID = userID;
            _user = clsUser.FindUserByUserID(userID);
            if (_user == null)
            {
                _ResetUserInfo();
                MessageBox.Show("User not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillUserInfo();
        }

    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataLayer;



namespace DVLD_Business

{
    public class  clsUser
    {
        public enum enMode { AddNew=0 , Update=1};
        public enMode Mode = enMode.AddNew;

        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public clsPerson PersonInfo;

        public clsUser()
        {
            UserID = -1;
            UserName = string.Empty;
            Password = string.Empty;
            IsActive = true;
            this.Mode = enMode.AddNew;

        }

        private clsUser(int UserID , int PersonID , string UserName , string Passward , bool IsAcive)
        {
            this.UserID= UserID;
            this.PersonID= PersonID;
            this.UserName= UserName;
            this.Password= Passward;
            this.IsActive= IsAcive;
            PersonInfo = clsPerson.Find(PersonID); // Load Person Info
            this.Mode = enMode.Update;
        }

        private bool _AddNewUser()
        {
            // call Data Layer to add new user
            this.UserID = clsUserData.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);
            return (this.UserID != -1); // return true if added successfully
        }

        private bool UpdateUser()
        {
            // call Data Layer to update user
            return clsUserData.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive);

        }

        public static clsUser FindUserByUserID(int UserID)
        {
            int personID = -1;// to hold personID
            string userName = string.Empty;
            string password = string.Empty;
            bool isActive = false;
            bool found = clsUserData.GetUserInfoByUserID(UserID, ref personID, ref userName, ref password, ref isActive);
            if (found)
            {
                return new clsUser(UserID, personID, userName, password, isActive);
            }
            else
            {
                return null; // User not found
            }
        }

        public static clsUser FindByPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            bool IsFound = clsUserData.GetUserInfoByPersonID
                                (PersonID, ref UserID, ref UserName, ref Password, ref IsActive);

            if (IsFound)
                //we return new object of that User with the right data
                return new clsUser(UserID, UserID, UserName, Password, IsActive);
            else
                return null;
        }

        public static clsUser FindUserByUserNameAndPass(string UserName, string Password)
        {
            int userID = -1;
            int personID = -1;// to hold personID
            bool isActive = false;
            bool found = clsUserData.GetUserInfoByUsernameAndPassword(UserName, Password, ref userID, 
                ref personID, ref isActive);
            if (found)
            {
                return new clsUser(userID, personID, UserName, Password, isActive);
            }
            else
            {
                return null; // User not found
            }
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewUser()) 
                        {
                            Mode = enMode.Update; // change mode to update after adding
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                case enMode.Update:
                    {
                        return UpdateUser();
                    }
            }

            return false; // should not reach here

        }

        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }

        public static bool isUserExist(int UserID)
        {
            return clsUserData.IsUserExist(UserID);
        }

        public static bool IsUserExist(string UserName)
        {
            return clsUserData.IsUserExist(UserName);
        }

        public static bool isUserExistForPersonID(int PersonID)
        {
            return clsUserData.IsUserExistForPersonID(PersonID);
        }
    }
}

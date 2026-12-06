using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess;
using DVLD_DataLayer;


namespace DVLD_Business
{
    public class clsApplicationTypes
    {
        public enum enMode { AddNew =0 , Update = 1 };

        public enMode Mode = enMode.AddNew; // Default to AddNew

        public int ID { get; set; }
        public string Title { get; set; }
        public float Fees { get; set; }

        public clsApplicationTypes()
        {
            ID = -1;
            Title = string.Empty;
            Fees = 0.0f;
            Mode = enMode.AddNew;
        }


        public clsApplicationTypes(int ID, string ApplicationTypeTitel, float ApplicationTypeFees)
        {
         
            this.ID = ID;
            this.Title = ApplicationTypeTitel;
            this.Fees = ApplicationTypeFees;
            Mode = enMode.Update; // Set mode to Update when initialized with existing data
        }

        private bool _AddNewApplicationType()
        {
            // call Data Layer
            this.ID =  clsApplicationTypeData.AddNewApplicationType(this.Title, this.Fees);

            return (this.ID != -1); // Success if ID is not -1
        }

        private bool _UpdateApplicationType()
        {
            // call Data Layer
            return clsApplicationTypeData.UpdateApplicationType(this.ID, this.Title, this.Fees);

        }

        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypeData.GetAllApplicationTypes();

        }

        public static clsApplicationTypes Find(int ID)
        {
            string title = string.Empty;
            float fees = 0.0f;

            if (clsApplicationTypeData.GetApplicationTypeInfoByID((int)ID, ref title, ref fees))
            {
                return new clsApplicationTypes(ID, title, fees);

            }
            else
            {
                return null; // Not found
            }
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplicationType())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateApplicationType();

            }

            return false;
        }
    }
}

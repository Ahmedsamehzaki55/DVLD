using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataLayer;

namespace DVLD_Business
{
    public class clsTestType
    {
        public enum enMode { AddNew = 0 , Update = 1};
        public enum enTestType { Vision = 1, Written = 2, Road = 3 };

        public enMode Mode = enMode.AddNew;

        public clsTestType.enTestType ID { get; set; } // Test Type ID

        public string Title { get; set; } // Test Type Title
        public string Description { get; set; }
        public float Fess { get; set; } 

        public clsTestType()
        {
            // Default constructor
            this.ID = clsTestType.enTestType.Vision;
            this.Title = string.Empty;
            this.Description = string.Empty;
            this.Fess = 0 ;
             Mode = enMode.AddNew;

        }

        public clsTestType(enTestType id, string title, string description, float fees)
        {
            this.ID = id;
            this.Title = title;
            this.Description = description;
            this.Fess = fees;
             Mode = enMode.Update;
        }

        private bool _AddNewTestType()
        {
            // call the data layer to add a new test type

            this.ID = (clsTestType.enTestType)clsTestTypeData.AddNewTestType(this.Title, this.Description, this.Fess);

            return (this.Title != ""); // return true if added successfully

        }

        private bool _UpdateTestType()
        {
            // call the data layer to update an existing test type
            return clsTestTypeData.UpdateTestType((int)this.ID, this.Title, this.Description, this.Fess);
        }

        public static clsTestType Find(clsTestType.enTestType TestTypeID)
        {
            string Title = "", Description = ""; float Fees = 0;

            if (clsTestTypeData.GetTestTypeInfoByID((int)TestTypeID, ref Title, ref Description, ref Fees))

                return new clsTestType(TestTypeID, Title, Description, Fees);
            else
                return null;
        }

        public static DataTable GetAllTestType()
        {
            return clsTestTypeData.GetAllTestTypes();
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTestType())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:

                    return _UpdateTestType();
            }

            return false;
        }

    }
}

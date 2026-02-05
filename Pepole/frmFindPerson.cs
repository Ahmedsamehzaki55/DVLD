using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD.Pepole.frmAddUpdatePerson;

namespace DVLD
{
    
    public partial class frmFindPerson : Form
    {
        public delegate void DataBackEventHandler(object sender, int PersinID); // Define a delegate

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack; 
        public frmFindPerson()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e) 
        {
            // call Delegate 
            DataBack?.Invoke(this, cntrlPersonCardWithFilter1.PersonID); // Invoke the event to send data back
        }
    }
}

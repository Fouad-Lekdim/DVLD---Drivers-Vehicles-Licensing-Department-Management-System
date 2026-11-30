using DVLD___Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    public partial class FrmLicenseHistory : Form
    {
        private readonly clsPerson _Person;
        private readonly clsDriver _Driver;   // null if the person is not a driver

        // the parameter to put in the contructor should be "personID" because the form must know about it
        // as a person-related user control lives in the form   
        // And from the personID we can still extract the Driver so it is considered a good input 
        public FrmLicenseHistory(int personID)
        {
            InitializeComponent();
            _Person = clsPerson.FindPersonByID(personID);
            _Driver = clsDriver.FindDriverByPersonID(personID);
        }

        private void FrmLicenseHistory_Load(object sender, EventArgs e)
        {
            ctrlPersonDetails1.LoadControls(_Person);
            _LoadLocalLicenses();
            _LoadInternationalLicenses();
        }

        private void _LoadLocalLicenses()
        {
            if (_Driver == null)
            {
                dgvLocalLicenses.DataSource = null;
                lblLocalRecords.Text = "This person is not a driver yet, so there is no license history.";
                return;
            }

            dgvLocalLicenses.DataSource = clsDrivingLicense.GetLocalLicensesByDriverID(_Driver.DriverID.Value);

            if (dgvLocalLicenses.Columns.Count > 0)
            {
                dgvLocalLicenses.Columns["LicenseID"].HeaderText = "Lic.ID";
                dgvLocalLicenses.Columns["ApplicationID"].HeaderText = "App.ID";
                dgvLocalLicenses.Columns["ClassName"].HeaderText = "Class Name";
                dgvLocalLicenses.Columns["IssueDate"].HeaderText = "Issue Date";
                dgvLocalLicenses.Columns["ExpirationDate"].HeaderText = "Expiration Date";
                dgvLocalLicenses.Columns["IsActive"].HeaderText = "Is Active";
            }

            lblLocalRecords.Text = "# " + dgvLocalLicenses.RowCount + " Records";
        }

        // Placeholder until international licenses are implemented
        private void _LoadInternationalLicenses()
        {
            if (_Driver == null)
            {
                dgvLocalLicenses.DataSource = null;
                lblInterRecords.Text = "This person is not a driver yet, so there is no license history.";
                return;
            }

            dgvInternationalLicenses.DataSource =
               clsInternationalLicense.GetInternationalLicensesByDriverID(_Driver.DriverID.Value);

            if (dgvInternationalLicenses.Columns.Count > 0)
            {
                dgvInternationalLicenses.Columns["InternationalLicenseID"].HeaderText = "Int.License ID";
                dgvInternationalLicenses.Columns["ApplicationID"].HeaderText = "Application ID";
                dgvInternationalLicenses.Columns["LocalLicenseID"].HeaderText = "L.License ID";
                dgvInternationalLicenses.Columns["IssueDate"].HeaderText = "Issue Date";
                dgvInternationalLicenses.Columns["ExpirationDate"].HeaderText = "Expiration Date";
                dgvInternationalLicenses.Columns["IsActive"].HeaderText = "Is Active";
            }

            lblInterRecords.Text = "# " + dgvInternationalLicenses.RowCount + " Records";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void viewLocalLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedLocalLicenseID = (int)dgvLocalLicenses.CurrentRow.Cells["LicenseID"].Value;

            using (FrmDriverLicenseInfo frmDriverLicenseInfo = new FrmDriverLicenseInfo(selectedLocalLicenseID))
                frmDriverLicenseInfo.ShowDialog();
        }

        private void viewInterLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedIntLicenseID = (int)dgvInternationalLicenses.CurrentRow.Cells["InternationalLicenseID"].Value;

            using (FrmInternationalLicenseInfo frmInternationalLicenseInfo = new FrmInternationalLicenseInfo(selectedIntLicenseID))
                frmInternationalLicenseInfo.ShowDialog();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD___Business_Layer;

namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    public partial class FrmAddNewLDLApplication : Form
    {
        public FrmAddNewLDLApplication()
        {
            InitializeComponent();

        }

        public FrmAddNewLDLApplication(int ldlAppID)
        {
            InitializeComponent();

            _LdlAppID = ldlAppID;

            if (_LdlAppID == -1)
            {
                _LocalApplication = new clsLocalDLApplication();
            }
            else
            {
                _LocalApplication = clsLocalDLApplication.FindLocalAppByID(_LdlAppID);
                _Person = clsPerson.FindPersonByID(_LocalApplication.Application.PersonID);
                lblAddEditLDLAppTitle.Text = "Edit Local Driving License Application";
                ctrlPersonFilter1.Enabled = false;
            }

            ctrlPersonDetails1.PersonDetailsChanged += (s, p) =>
            {
                this.ApplicationAddedEdited?.Invoke(s, _LocalApplication);
            };
            
        }

        clsPerson _Person; // High Likely NOT Needed!!
        int _LdlAppID;
        clsLocalDLApplication _LocalApplication;

        public delegate void ApplicationAddEditEventHandler(object sender, clsLocalDLApplication localApp);
        public ApplicationAddEditEventHandler ApplicationAddedEdited;
        void _FillLicenseClassesCB()
        {
            List<String> LicenseClasses = clsLicenseClasse.GetAllClassesNames();

            foreach (String Class in LicenseClasses)
            {
                cbLicenseClasses.Items.Add(Class);
            }
        }
        private void _FillApplicationInfoControls()
        {
            if (_LocalApplication.Mode == clsLocalDLApplication.enMode.eEdit)
            {
                clsLicenseClasse licenseClasse = clsLicenseClasse.FindClassByID(_LocalApplication.LicenseClassID);

                this.ctrlPersonDetails1.LoadControls(_Person);
                this.lblLocalAppID.Text = _LdlAppID.ToString();
                this.lblApplicationDate.Text = _LocalApplication.Application.ApplicationDate.ToString("dd/mm/yyyy");
                this.cbLicenseClasses.Text = licenseClasse.ClassName;
                this.lblPaidFee.Text = _LocalApplication.Application.PaidFees.ToString();
                this.lblCreatedBy.Text = _LocalApplication.Application.CreatedByUserID.ToString();
            }

            if (_LocalApplication.Mode == clsLocalDLApplication.enMode.eAddNew)
            {
                this.lblApplicationDate.Text = DateTime.Now.ToString("dd/mm/yyyy");
                this.cbLicenseClasses.SelectedIndex = 0;
                //clsLicenseClasse licenseClass = clsLicenseClasse.FindClassByName(cbLicenseClasses.Text);
                //this.lblPaidFee.Text = licenseClass.ClassFee.ToString();
                this.lblCreatedBy.Text = clsGlobal.LoggedInUser.UserID.ToString();
            }
        }

        private void FrmAddNewLDLApplication_Load(object sender, EventArgs e)
        {
            _FillLicenseClassesCB();

            ctrlPersonFilter1.PersonFound += (s, p) =>
            {
                _Person = p;    // High Likely NOT Needed!!
                if (p.PersonID == -1)
                {
                    MessageBox.Show($"Person Not Found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                ctrlPersonDetails1.LoadControls(_Person);
            };

            _FillApplicationInfoControls();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_Person == null && _LocalApplication.Mode == clsLocalDLApplication.enMode.eAddNew)
            {
                MessageBox.Show($"Select Person First!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.tbcNewLDLApp.SelectedIndex = 1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (_Person == null)
            {
                MessageBox.Show($"Select Person First!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsLicenseClasse licenseClass = clsLicenseClasse.FindClassByName(cbLicenseClasses.Text);
            int licenseClassID = licenseClass.LicenseClassID;


            switch (clsLocalDLApplication.CheckCanApply(_Person.PersonID, licenseClassID))
            {
                case clsLocalDLApplication.enApplyCheck.eHasActiveApplication:
                    MessageBox.Show("This person already has an active application for this license class.",
                        "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;

                case clsLocalDLApplication.enApplyCheck.eAlreadyHasLicense:
                    MessageBox.Show("This person already possesses a license for this class.",
                        "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            if (_LocalApplication.Mode == clsLocalDLApplication.enMode.eAddNew)
            {
                _LocalApplication.Application.PersonID = _Person.PersonID;
                _LocalApplication.Application.ApplicationStatus = (int)clsApplication.enAppStatus.eNew;
                _LocalApplication.Application.LastStatusDate = DateTime.Now;
                _LocalApplication.Application.CreatedByUserID = clsGlobal.LoggedInUser.UserID;

                if (!_LocalApplication.IsPersonAgeMeetLicenseClass(cbLicenseClasses.Text))
                {
                    MessageBox.Show("This person is still young for applying to this license class"
                     + $" the minimum age for this License Class is: {licenseClass.MinimumAllowedAge}",
                       "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            _LocalApplication.LicenseClassID = licenseClassID;
            _LocalApplication.Application.PaidFees = licenseClass.ClassFee;
            
            // make the New Application Date label to be the one
            // at the moment of clicking the save button
            if (_LocalApplication.Mode == clsLocalDLApplication.enMode.eAddNew)
            {
                lblApplicationDate.Text = $"{DateTime.Now.Day}/{DateTime.Now.Month}" +
                                                $"/{DateTime.Now.Year}";
            }

            // Add new operation through Save method
            if (_LocalApplication.Save())
            {
                MessageBox.Show("Application Successfully Saved", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblAddEditLDLAppTitle.Text = "Edit Local Driving License Application";
                lblLocalAppID.Text = _LocalApplication.LDLApplicationID.ToString();
            }
            else
            {
                MessageBox.Show("Failed to Save Application", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Invoke the event to update related open forms.

            ApplicationAddedEdited?.Invoke(this, _LocalApplication);
        }

        private void cbLicenseClasses_SelectedIndexChanged(object sender, EventArgs e)
        {
            clsLicenseClasse licenceClass = clsLicenseClasse.FindClassByName(cbLicenseClasses.Text);
            lblPaidFee.Text = licenceClass.ClassFee.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

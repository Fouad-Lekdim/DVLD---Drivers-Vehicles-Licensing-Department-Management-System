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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    public partial class ctrlApplicationBasicInfo : UserControl
    {
        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
        }

        clsApplication _Application;

        public delegate void ApplicantInfoUpdatedEventHandler(object sender, clsPerson person);
        public ApplicantInfoUpdatedEventHandler ApplicantInfoUpdated;

        public void LoadControls(clsApplication application)
        {
            if (application == null) return;

            _Application = application;

            this.lblApplicationID.Text = application.ApplicationID.ToString();
            this.lblApplicationStatus.Text = application.ApplicationStatus.ToString();
            this.lblPaidFees.Text = application.PaidFees.ToString();
            this.lblApplicationType.Text = application.ApplicationTypeID.ToString();
            this.lblApplicantName.Text = clsPerson.FindPersonByID(application.PersonID).FullName;
            this.lblApplicationDate.Text = application.ApplicationDate.Day.ToString()
                                           + "/" + application.ApplicationDate.Month.ToString()
                                           + "/" + application.ApplicationDate.Year.ToString();

            this.lblApplicationStatus.Text = application.ConvertApplicationStatusToString();
            this.lblLastStatusDate.Text = application.LastStatusDate.Day.ToString()
                                             + "/" + application.LastStatusDate.Month.ToString()
                                             + "/" + application.LastStatusDate.Year.ToString();

            this.lblCreatedByName.Text = clsUser.FindUserByID(application.CreatedByUserID).UserName;

        }                                   
                                            

        private void ctrlApplicationBasicInfo_Load(object sender, EventArgs e)
        {

        }

        private void linklblViewApplicantInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsPerson person = clsPerson.FindPersonByID(_Application.PersonID);
            FrmPersonDetails frmApplicantInfo = new FrmPersonDetails(person);
            frmApplicantInfo.PersonUpdated += (s, p) =>
            {
                person = p;
                this.lblApplicantName.Text = person.FullName;
                ApplicantInfoUpdated?.Invoke(this, person);
            };
            frmApplicantInfo.ShowDialog();
        }
    }
}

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
    public partial class MainForm : Form
    {
        public enum enManageApplication { eManageLocalApp = 1, eManageInternationalApp = 2};
        public MainForm()
        {
            InitializeComponent();
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmManagePeople FrmManagePeople = new FrmManagePeople();
            FrmManagePeople.Show();
        }

        private void applicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Not implemented yet", "Applications", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUsers frmUsers = new FrmUsers();
            frmUsers.Show();
        }

        private void showAccountInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUserDetails frmUserDetails = new FrmUserDetails(clsGlobal.LoggedInUser);
            frmUserDetails.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmChangePassword frmChangePassword = new FrmChangePassword(clsGlobal.LoggedInUser);
            frmChangePassword.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmManageApplicationTypescs frmAppTypes = new FrmManageApplicationTypescs();
            frmAppTypes.ShowDialog();
        }

        private void ManageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmManageTestTypes frmTestTypes = new FrmManageTestTypes();
            frmTestTypes.Show();
        }

        private void replacementFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FrmReplacementForLostDamagedApplication frmReplaceLostDamagedLicense
                    = new FrmReplacementForLostDamagedApplication())
                frmReplaceLostDamagedLicense.ShowDialog();
        }

        private void localDrivingLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {

            FrmManageApplications frmLocalApps = new FrmManageApplications(enManageApplication.eManageLocalApp);
            frmLocalApps.ShowDialog();
        }

        private void internationalDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmIssueInternationalLicense frmIssueInternationalLicense = new FrmIssueInternationalLicense();
            frmIssueInternationalLicense.ShowDialog();
        }

        private void internationalDrivingLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmManageApplications frmLocalApps = new FrmManageApplications(enManageApplication.eManageInternationalApp);
            frmLocalApps.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FrmRenewLicenseApplication frmRenew = new FrmRenewLicenseApplication())
                frmRenew.ShowDialog();
        }

        private void detainLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FrmDetainLicense frmDetainLicense = new FrmDetainLicense())
                frmDetainLicense.ShowDialog();
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FrmReleaseLicense frmReleaseLicense = new FrmReleaseLicense())
                frmReleaseLicense.ShowDialog();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}

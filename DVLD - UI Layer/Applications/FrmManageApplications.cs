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
    public partial class FrmManageApplications : Form
    {
        private MainForm.enManageApplication _ApplicationsToManage;
        public FrmManageApplications(MainForm.enManageApplication ApplicationsToManage)
        {
            _ApplicationsToManage = ApplicationsToManage;
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _RefreshLocalApplicationsList()
        {
            dgvLocalApplications.DataSource = clsLocalDLApplication.GetAllLocalApplications();

            lblRecords.Text = "# " + dgvLocalApplications.RowCount.ToString() + " Records";
        }

        private void _RefreshInternationalApplicationsList()
        {
            dgvLocalApplications.DataSource = clsInternationalLicense.GetAllInternationalApplications();

            lblRecords.Text = "# " + dgvLocalApplications.RowCount.ToString() + " Records";
        }
        private void btnAddLocalApplication_Click(object sender, EventArgs e)
        {
            switch (_ApplicationsToManage)
            {
                case MainForm.enManageApplication.eManageLocalApp:
                    {
                        FrmAddNewLDLApplication frmAddLocalApp = new FrmAddNewLDLApplication(-1);
                        frmAddLocalApp.ApplicationAddedEdited += (s, app) =>
                        {
                            _RefreshLocalApplicationsList();
                        };
                        frmAddLocalApp.ShowDialog();
                        break;
                    }
                case MainForm.enManageApplication.eManageInternationalApp:
                    {
                        using (FrmIssueInternationalLicense frmIssueInternationalLicense = new FrmIssueInternationalLicense())
                        {
                            frmIssueInternationalLicense.LicenseIssued += (s, license) => _RefreshInternationalApplicationsList();
                            frmIssueInternationalLicense.ShowDialog();
                        }
                        break;
                    }
            }

        }

        private void FrmManageLocalApplications_Load(object sender, EventArgs e)
        {
            if (_ApplicationsToManage == MainForm.enManageApplication.eManageLocalApp)
            {
                this.pictureBox2.Image = Properties.Resources.home__1_;
                this.lblTitle.Text = "Local Driving Licenses Applications";
                dgvLocalApplications.ContextMenuStrip = contextMenuStrip1;
                _RefreshLocalApplicationsList();
            }

            else if (_ApplicationsToManage == MainForm.enManageApplication.eManageInternationalApp)
            {
                this.pictureBox2.Image = Properties.Resources.international;
                this.lblTitle.Text = "International Driving Licenses Applications";
                dgvLocalApplications.ContextMenuStrip = contextMenuStrip2;
                _RefreshInternationalApplicationsList();
            }

            _FillFilterByCB();
            cbFilterBy.Text = (_ApplicationsToManage == MainForm.enManageApplication.eManageLocalApp) ? 
                               _LocalAppFilters[0]
                               : _InternationalAppFilters[0];
            tbFilter.Enabled = false;
            tbFilter.Visible = false;
        }

        string[] _LocalAppFilters = { "None", "LDLApplicationID", "NationalNo", "FullName", "Status" };
        string[] _InternationalAppFilters = { "None", "ApplicationID", "NationalNo", "FullName" };
        DataTable _FilteredList;
        private void _FillFilterByCB()
        {
            switch (_ApplicationsToManage)
            {
                case MainForm.enManageApplication.eManageLocalApp:
                    foreach (string filter in _LocalAppFilters)
                    {
                        cbFilterBy.Items.Add(filter);
                    }
                    break;

                case MainForm.enManageApplication.eManageInternationalApp:
                    foreach (string filter in _InternationalAppFilters)
                    {
                        cbFilterBy.Items.Add(filter);
                    }
                    break;
            }

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text != _LocalAppFilters[0])
            {
                tbFilter.Enabled = true;
                tbFilter.Visible = true;
            }
            else
            {
                tbFilter.Enabled = false;
                tbFilter.Visible = false;

                switch (_ApplicationsToManage)
                {
                    case MainForm.enManageApplication.eManageLocalApp:
                        _RefreshLocalApplicationsList();
                        break;
                    case MainForm.enManageApplication.eManageInternationalApp:
                        _RefreshInternationalApplicationsList();
                        break;
                }
            }
        }

        private void tbFilter_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbFilter.Text))
            {
                switch (_ApplicationsToManage)
                {
                    case MainForm.enManageApplication.eManageLocalApp:
                        _RefreshLocalApplicationsList();
                        return;
                    case MainForm.enManageApplication.eManageInternationalApp:
                        _RefreshInternationalApplicationsList();
                        return;
                }    
            }

            DataTable unfilteredList = (_ApplicationsToManage == MainForm.enManageApplication.eManageLocalApp)?
                                        clsLocalDLApplication.GetAllLocalApplications()
                                        : clsInternationalLicense.GetAllInternationalApplications();

            _FilteredList = unfilteredList.Clone();

            foreach(DataRow row in unfilteredList.Rows)
            {
                if (row[cbFilterBy.Text].ToString().StartsWith(tbFilter.Text))
                {
                    _FilteredList.ImportRow(row);
                }
            }

            dgvLocalApplications.DataSource = _FilteredList;
            lblRecords.Text = "# " + dgvLocalApplications.RowCount.ToString() + " Records";
        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedLDLAppID = (int)dgvLocalApplications.CurrentRow.Cells["LDLApplicationID"].Value;
            FrmShowLocalApplicationDetails frmViewLDLAppDetails = new FrmShowLocalApplicationDetails(selectedLDLAppID);
            frmViewLDLAppDetails.ApplicantInfoUpdated += (s, p) =>
            {
                _RefreshLocalApplicationsList();
            };
            // => Add a subscription to an event for realtime data updates
            frmViewLDLAppDetails.ShowDialog();
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedLDLAppID = (int)dgvLocalApplications.CurrentRow.Cells["LDLApplicationID"].Value;
            FrmAddNewLDLApplication frmEditLDLApp = new FrmAddNewLDLApplication(selectedLDLAppID);
            frmEditLDLApp.ApplicationAddedEdited += (s, app) =>
            {
                _RefreshLocalApplicationsList();
            };
            frmEditLDLApp.ShowDialog();
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedLDLAppID = (int)dgvLocalApplications.CurrentRow.Cells["LDLApplicationID"].Value;

            clsLocalDLApplication localApplication = clsLocalDLApplication.FindLocalAppByID(selectedLDLAppID);

            if (MessageBox.Show($"Are you sure you want to delete local application with ID = {selectedLDLAppID}", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (localApplication.DeleteLocalApplication())
                {
                    MessageBox.Show($"local application with ID = {selectedLDLAppID} Deleted successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    localApplication = new clsLocalDLApplication();
                    _RefreshLocalApplicationsList();
                    return;
                }

                MessageBox.Show($"Faile to delete user with ID = {selectedLDLAppID}", "Failure",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedLDLAppID = (int)dgvLocalApplications.CurrentRow.Cells["LDLApplicationID"].Value;

            clsLocalDLApplication localApplication = clsLocalDLApplication.FindLocalAppByID(selectedLDLAppID);

            if (MessageBox.Show($"Are you sure you want to cancel application with ID = {selectedLDLAppID}", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (localApplication.CancelApplication())
                {
                    MessageBox.Show($"local application with ID = {selectedLDLAppID} Cancelled successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    localApplication = new clsLocalDLApplication();
                    _RefreshLocalApplicationsList();
                    return;
                }

                MessageBox.Show($"Failed to delete user with ID = {selectedLDLAppID}", "Failure",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void scheduleTestsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedLDLAppID = (int)dgvLocalApplications.CurrentRow.Cells["LDLApplicationID"].Value;

            clsLocalDLApplication localApplication = clsLocalDLApplication.FindLocalAppByID(selectedLDLAppID);

            switch (localApplication.PassedTests)
            {
                case 0:
                    visionTestToolStripMenuItem.Enabled = true;
                    writtenTestToolStripMenuItem.Enabled = false;
                    StreetTestToolStripMenuItem.Enabled = false;
                    break;
                case 1:
                    visionTestToolStripMenuItem.Enabled = false;
                    writtenTestToolStripMenuItem.Enabled = true;
                    StreetTestToolStripMenuItem.Enabled = false;
                    break;
                case 2:
                    visionTestToolStripMenuItem.Enabled = false;
                    writtenTestToolStripMenuItem.Enabled = false;
                    StreetTestToolStripMenuItem.Enabled = true;
                    break;
                case 3:
                    visionTestToolStripMenuItem.Enabled = false;
                    writtenTestToolStripMenuItem.Enabled = false;
                    StreetTestToolStripMenuItem.Enabled = false;
                    break;
                default:
                    visionTestToolStripMenuItem.Enabled = false;
                    writtenTestToolStripMenuItem.Enabled = false;
                    StreetTestToolStripMenuItem.Enabled = false;
                    break;
            }
        }
        private void _ContextMenuConfig_ForLocalApplications()
        {
            int selectedLDLAppID = (int)dgvLocalApplications.CurrentRow.Cells["LDLApplicationID"].Value;

            clsLocalDLApplication localApplication = clsLocalDLApplication.FindLocalAppByID(selectedLDLAppID);

            showPersonsLicenseHistoryToolStripMenuItem.Enabled = true;
            showApplicationDetailsToolStripMenuItem.Enabled = true;
            editApplicationToolStripMenuItem.Enabled = true;
            deleteApplicationToolStripMenuItem.Enabled = true;
            cancelApplicationToolStripMenuItem.Enabled = true;
            issueDrivingLicenseToolStripMenuItem.Enabled = false;
            showLicenseToolStripMenuItem.Enabled = false;
            scheduleTestsToolStripMenuItem.Enabled = true;


            switch (localApplication.Application.ApplicationStatus)
            {
                case (int)clsApplication.enAppStatus.eNew:
                    if (localApplication.PassedTests == 3)
                    {
                        issueDrivingLicenseToolStripMenuItem.Enabled = true;
                        scheduleTestsToolStripMenuItem.Enabled = false;
                    }
                    break;
                case (int)clsApplication.enAppStatus.eCancelled:
                    cancelApplicationToolStripMenuItem.Enabled = false;
                    editApplicationToolStripMenuItem.Enabled = false;
                    deleteApplicationToolStripMenuItem.Enabled = false;
                    scheduleTestsToolStripMenuItem.Enabled = false;
                    break;
                case (int)clsApplication.enAppStatus.eCompleted:
                    scheduleTestsToolStripMenuItem.Enabled = false;
                    issueDrivingLicenseToolStripMenuItem.Enabled = false;
                    showLicenseToolStripMenuItem.Enabled = true;
                    editApplicationToolStripMenuItem.Enabled = false;
                    deleteApplicationToolStripMenuItem.Enabled = false;
                    cancelApplicationToolStripMenuItem.Enabled = false;
                    break;
            }
        }
        private void dgvLocalApplications_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            switch (_ApplicationsToManage)
            {
                case MainForm.enManageApplication.eManageLocalApp:
                    _ContextMenuConfig_ForLocalApplications();
                    break;
                case MainForm.enManageApplication.eManageInternationalApp:
                    break;
            }

        }

        private void visionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedLDLAppID = (int)dgvLocalApplications.CurrentRow.Cells["LDLApplicationID"].Value;
            
            FrmVisionTestAppointment frmVisionTest = new FrmVisionTestAppointment(selectedLDLAppID, clsTestAppointment.enTestType.eVision);
            frmVisionTest.ShowDialog();
        }

        private void writtenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedLDLAppID = (int)dgvLocalApplications.CurrentRow.Cells["LDLApplicationID"].Value;

            FrmVisionTestAppointment frmVisionTest = new FrmVisionTestAppointment(selectedLDLAppID, clsTestAppointment.enTestType.eWritten);
            frmVisionTest.ShowDialog();
        }

        private void StreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedLDLAppID = (int)dgvLocalApplications.CurrentRow.Cells["LDLApplicationID"].Value;

            FrmVisionTestAppointment frmVisionTest = new FrmVisionTestAppointment(selectedLDLAppID, clsTestAppointment.enTestType.eStreet);
            frmVisionTest.ShowDialog();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void issueDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedLDLAppID = (int)dgvLocalApplications.CurrentRow.Cells["LDLApplicationID"].Value;
            FrmIssueLicenseFirstTime frmIssueLicenseFirstTime = new FrmIssueLicenseFirstTime(selectedLDLAppID);
            frmIssueLicenseFirstTime.ApplicationStatusChanged += (s, data) =>
            {
                this._RefreshLocalApplicationsList();
            }; 

            frmIssueLicenseFirstTime.ShowDialog();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedLDLAppID = (int)dgvLocalApplications.CurrentRow.Cells["LDLApplicationID"].Value;
            int? licensID = clsDrivingLicense.FindLicenseByApplicationID(selectedLDLAppID)?.LicenseID;

            if (licensID == null)
            {
                MessageBox.Show("No license has been issued for this application yet.");
                return;
            }

            using (var frm = new FrmDriverLicenseInfo(licensID.Value))
                frm.ShowDialog();
        }

        private void showPersonsLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedLDLAppID = (int)dgvLocalApplications.CurrentRow.Cells["LDLApplicationID"].Value;
            int personID = clsLocalDLApplication.FindLocalAppByID(selectedLDLAppID).Application.PersonID;
            using (FrmLicenseHistory frmLicenseHistory = new FrmLicenseHistory(personID))
            {
                frmLicenseHistory.ShowDialog();
            }
            
        }

        private void showPersonsDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedDriverID = (int)dgvLocalApplications.CurrentRow.Cells["DriverID"].Value;
            clsPerson Person = clsDriver.FindDriverByID(selectedDriverID).Person;

            using (FrmPersonDetails frmPersonDetails = new FrmPersonDetails(Person))
                frmPersonDetails.ShowDialog();
            
        }

        private void showPersonsLicensesHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedDriverID = (int)dgvLocalApplications.CurrentRow.Cells["DriverID"].Value;
            int PersonID = clsDriver.FindDriverByID(selectedDriverID).Person.PersonID;

            using (FrmLicenseHistory frmLicenseHistory = new FrmLicenseHistory(PersonID))
                frmLicenseHistory.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int SelectedIntLicenseID = (int)dgvLocalApplications.CurrentRow.Cells["InternationalLicenseID"].Value;

            using (FrmInternationalLicenseInfo frmInternationalLicenseInfo = new FrmInternationalLicenseInfo(SelectedIntLicenseID))
                frmInternationalLicenseInfo.ShowDialog();
        }
    }
}

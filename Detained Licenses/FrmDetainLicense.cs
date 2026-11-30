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
    public partial class FrmDetainLicense : Form
    {
        clsDrivingLicense _LocalLicense;
        clsDetainedLicense _Detain;

        readonly decimal FineFee = 50;
        public FrmDetainLicense()
        {
            InitializeComponent();
        }
        private void LoadDetainInfoControls()
        {
            if (_Detain != null)
                lblDetainID.Text = _Detain.DetainedLicenseID.ToString();

            string dateFormat = "dd/MM/yyyy";
            lblLicenseID.Text = _LocalLicense.LicenseID.ToString();
            lblDetainDate.Text = (_Detain == null) ? DateTime.Now.ToString(dateFormat) 
                                                   : _Detain.DetainDate.ToString(dateFormat);
            lblFineFee.Text = FineFee.ToString();
            lblCreatedByName.Text = (_Detain == null) ? clsGlobal.LoggedInUser.UserName
                                                      : _Detain.CreatedByUser.UserName;
        }
        private void _OnLicenseFound(object sender, clsDrivingLicense localLicense)
        {
            lblDetainID.Text = "N/A";
            llShowLicenseInfo.Enabled = false;

            _LocalLicense = localLicense;

            if (_LocalLicense == null)
            {
                MessageBox.Show("License Not Found!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnDetainLicense.Enabled = false;
                return;
            }

            llShowLicenseHistory.Enabled = true;
            llShowLicenseInfo.Enabled = true;

            if (!_LocalLicense.IsActive)
            {
                MessageBox.Show("License Not Active, Can't Detain License!", "Not Eligible",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnDetainLicense.Enabled = false;
            }
            else
            {
                _Detain = clsDetainedLicense.FindActiveDetainByLicenseID(_LocalLicense.LicenseID.Value);

                if (_Detain != null)
                {
                    MessageBox.Show("License is Already Detained, Choose another License", "Not Eligible",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    btnDetainLicense.Enabled = false;
                }
                else
                {
                    btnDetainLicense.Enabled = true;
                }
            }

            ctrlDriverLicenseInfo1.LoadControls(_LocalLicense);

            LoadDetainInfoControls();

        }

        private void FrmDetainLicense_Load(object sender, EventArgs e)
        {
            ctrlFilterLicense1.LocalLicenseFound += _OnLicenseFound;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            _Detain = new clsDetainedLicense(_LocalLicense, clsGlobal.LoggedInUser);

            if (_Detain.DetainLicense())
            {
                MessageBox.Show($@"Driving License with ID = {_LocalLicense.LicenseID} Detained Successfully
                                   with ID = {_Detain.DetainedLicenseID}",
                                "Detained", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //lblDetainID.Text = application.ApplicationID.ToString();
                lblDetainID.Text = _Detain.DetainedLicenseID.ToString();
                btnDetainLicense.Enabled = false;
            }
            else
            {
                MessageBox.Show("Failed to Detain License!", "Failed", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (FrmDriverLicenseInfo frmDriverLicenseInfo = new FrmDriverLicenseInfo(_LocalLicense.LicenseID.Value))
                frmDriverLicenseInfo.ShowDialog();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (FrmLicenseHistory frmLicenseHistory =
                    new FrmLicenseHistory(_LocalLicense.Driver.Person.PersonID))
                                frmLicenseHistory.ShowDialog();
        }
    }
}

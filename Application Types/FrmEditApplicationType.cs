using DVLD___Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    public partial class FrmEditApplicationType : Form
    {

        clsApplicationType _ApplicationType;
        int _ID;

        public delegate void ApplicationTypeSavedEventHandler(object sender, EventArgs e);
        public ApplicationTypeSavedEventHandler ApplicationTypeSaved;

        bool _IsValid;
        bool _IsTitleValid, _IsFeeValid;

        bool _ValidateFields()
        {
            _IsValid = true;

            _IsValid &= _IsTitleValid;
            _IsValid &= _IsFeeValid;

            return _IsValid;
        }

        public FrmEditApplicationType()
        {
            InitializeComponent();
        }
        public FrmEditApplicationType(int ApplicationTypeID)
        {
            InitializeComponent();
            _ID = ApplicationTypeID;
            
            _FillControls();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void _FillControls()
        {
            _ApplicationType = clsApplicationType.FindApplicationTypeByID(this._ID);

            this.lblApplicationTypeID.Text = _ApplicationType.ApplicationTypeID.ToString();
            this.tbApplicationTypeTitle.Text = _ApplicationType.ApplicationTypeTitle.ToString();
            this.tbApplicationFee.Text = _ApplicationType.ApplicationFee.ToString();
        }
        void LoadApplicationType()
        {
            _ApplicationType = clsApplicationType.FindApplicationTypeByID(this._ID);

            if (_ApplicationType != null)
            {
                _ApplicationType.ApplicationTypeTitle = tbApplicationTypeTitle.Text;
                if (decimal.TryParse(tbApplicationFee.Text, out decimal fee))
                {
                    _ApplicationType.ApplicationFee = fee;
                }
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            LoadApplicationType();

            if (_ApplicationType.Save())
            {
                MessageBox.Show("Success", "Changes Saved Successfully!", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ApplicationTypeSaved?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show("Failure", "Failed to Save Changes!", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void tbApplicationTypeTitle_TextChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(tbApplicationTypeTitle.Text))
            {
                errorProvider1.SetError(tbApplicationTypeTitle, "Title should not be empty!");
                _IsTitleValid = false;
            }
            else
            {
                errorProvider1.SetError(tbApplicationTypeTitle, string.Empty);
                _IsTitleValid = true;
            }

            if (!_ValidateFields())
                btnSave.Enabled = false;

            else btnSave.Enabled = true;
        }

        private void tbApplicationFee_TextChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(tbApplicationFee.Text))
            {
                errorProvider1.SetError(tbApplicationFee, "Fee should not be empty!");
                _IsFeeValid = false;
            }
            else
            {
                errorProvider1.SetError(tbApplicationFee, string.Empty);
                _IsFeeValid = true;
            }

            if (!_ValidateFields())
                btnSave.Enabled = false;

            else btnSave.Enabled = true;
        }

        private void FrmEditApplicationType_Load(object sender, EventArgs e)
        {

        }
    }
}

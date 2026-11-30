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
    public partial class FrmEditTestType : Form
    {
        public FrmEditTestType()
        {
            InitializeComponent();
        }

        public FrmEditTestType(int id)
        {
            InitializeComponent();
            
            _TestType = clsTestType.FindTestTypeByID(id);
            _FillControls();
        }

        clsTestType _TestType;

        public delegate void TestTypeChangedEventHandler(object Sender);
        public TestTypeChangedEventHandler TestTypeChanged;

        bool _IsValid;
        bool _IsTitleValid, _IsDescriptionValid, _IsFeeValid;

        bool _ValidateFields()
        {
            _IsValid = true;

            _IsValid &= _IsTitleValid;
            _IsValid &= _IsDescriptionValid;
            _IsValid &= _IsFeeValid;

            return _IsValid;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmEditTestType_Load(object sender, EventArgs e)
        {
            
        }

        private void _FillControls()
        {
            this.lblTestTypeID.Text = _TestType.ID.ToString();
            this.tbTitle.Text = _TestType.Title;
            this.tbDescription.Text = _TestType.Description;
            this.tbFee.Text = _TestType.Fee.ToString();
        }

        private void _LoadTestType()
        {
            _TestType.Title = this.tbTitle.Text;
            _TestType.Description = this.tbDescription.Text;
            _TestType.Fee = Convert.ToDecimal(this.tbFee.Text);
        }

        private void tbDescription_TextChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(tbDescription.Text))
            {
                errorProvider1.SetError(tbDescription, "Description should not be empty!");
                _IsDescriptionValid = false;
            }
            else
            {
                errorProvider1.SetError(tbDescription, string.Empty);
                _IsDescriptionValid = true;
            }

            if (!_ValidateFields())
                btnSave.Enabled = false;

            else btnSave.Enabled = true;
        }

        private void tbFee_TextChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(tbFee.Text))
            {
                errorProvider1.SetError(tbFee, "Fee should not be empty!");
                _IsFeeValid = false;
            }
            else
            {
                errorProvider1.SetError(tbFee, string.Empty);
                _IsFeeValid = true;
            }

            if (!_ValidateFields())
                btnSave.Enabled = false;

            else btnSave.Enabled = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _LoadTestType();

            if (_TestType.Save() == clsTestType.enSave.eSuccessSave)
            {
                TestTypeChanged?.Invoke(this);
                MessageBox.Show("the changes are saved successfully!", "Success", MessageBoxButtons.OK
                    , MessageBoxIcon.Information);
            }
            else if (_TestType.Save() == clsTestType.enSave.eFailureSave)
            {
                MessageBox.Show("Saving changes Failed!", "Failure", MessageBoxButtons.OK
                    , MessageBoxIcon.Error);
            }
        }

        private void tbTitle_TextChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(tbTitle.Text))
            {
                errorProvider1.SetError(tbTitle, "Title should not be empty!");
                _IsTitleValid = false;
            }
            else
            {
                errorProvider1.SetError(tbTitle, string.Empty);
                _IsTitleValid = true;
            }

            if (!_ValidateFields())
                btnSave.Enabled = false;

            else btnSave.Enabled = true;
        }
    }
}

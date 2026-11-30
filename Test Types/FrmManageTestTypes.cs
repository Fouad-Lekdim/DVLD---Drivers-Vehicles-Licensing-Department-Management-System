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
    public partial class FrmManageTestTypes : Form
    {
        public FrmManageTestTypes()
        {
            InitializeComponent();
        }

        void _RefreshTestTypesList()
        {
            dgvTestTypes.DataSource = clsTestType.GetAllTestTypes();
        }

        private void FrmManageTestTypes_Load(object sender, EventArgs e)
        {
            _RefreshTestTypesList();
            lblNbRecords.Text = $"# Records: {dgvTestTypes.RowCount.ToString()}";
        }

        private void editRecordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedID = (int)dgvTestTypes.CurrentRow.Cells[0].Value;
            FrmEditTestType frmEditTestType = new FrmEditTestType(selectedID);
            frmEditTestType.TestTypeChanged += (s) =>
            {
                this._RefreshTestTypesList();
            };
            frmEditTestType.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

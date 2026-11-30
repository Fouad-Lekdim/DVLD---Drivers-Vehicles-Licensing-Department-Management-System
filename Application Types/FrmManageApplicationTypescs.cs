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
    public partial class FrmManageApplicationTypescs : Form
    {
        public FrmManageApplicationTypescs()
        {
            InitializeComponent();
        }

        private void _RefreshApplicationTypesList()
        {
            dgvApplicationTypes.DataSource = clsApplicationType.GetAllApplicationTypes();
        }
        private void FrmManageApplicationTypescs_Load(object sender, EventArgs e)
        {
            DataTable dtAppTypes = clsApplicationType.GetAllApplicationTypes();
            dtAppTypes.Columns[0].ColumnName = "ID";
            dtAppTypes.Columns[1].ColumnName = "Title";
            dtAppTypes.Columns[2].ColumnName = "Fee";
            dgvApplicationTypes.DataSource = dtAppTypes;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedId = (int)dgvApplicationTypes.CurrentRow.Cells[0].Value;
            FrmEditApplicationType frmEditAppType = new FrmEditApplicationType(selectedId);
            frmEditAppType.ApplicationTypeSaved += (s, dt) =>
            {
                _RefreshApplicationTypesList();
            };

            frmEditAppType.ShowDialog();
        }
    }
}

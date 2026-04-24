using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Herrera_IT201WM_LabExam1_Midterm
{
    public partial class Mainform : Form
    {
        private bool isFullscreen = false;
        private FormBorderStyle previousBorderStyle;
        private FormWindowState previousWindowState;

        public Mainform()
        {
            InitializeComponent();
        }

        private void jeePOSIncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POSInc newMdiChild = new POSInc();
            newMdiChild.MdiParent = this;
            newMdiChild.Show();
        }

        private void jeePOSOrderingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POSOrder newMdiChild = new POSOrder();
            newMdiChild.MdiParent = this;
            newMdiChild.Show();
        }
        

        private void pOSCashierToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SimplePOS newMdiChild = new SimplePOS();
            newMdiChild.MdiParent = this;
            newMdiChild.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void jeePOSIncToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            POS_Admin newMdiChild = new POS_Admin();
            newMdiChild.MdiParent = this;
            newMdiChild.Show();
        }

        private void jeePOSOrderingToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OrderingPOS_Admin newMdiChild = new OrderingPOS_Admin();
            newMdiChild.MdiParent = this;
            newMdiChild.Show();
        }

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User_AccountFrm newMdiChild = new User_AccountFrm();
            newMdiChild.MdiParent = this;
            newMdiChild.Show();
        }

        private void parolToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Payrol newMdiChild = new Payrol();
            newMdiChild.MdiParent = this;
            newMdiChild.Show();
        }

        private void employeeRegistrationPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeRegistrationPage newMdiChild = new EmployeeRegistrationPage();
            newMdiChild.MdiParent = this;
            newMdiChild.Show();
        }

        private void tIleVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {

        }

        private void Mainform_Load(object sender, EventArgs e)
        {

        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F11)
            {
                ToggleFullscreen();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ToggleFullscreen()
        {
            if (!isFullscreen)
            {
                previousBorderStyle = this.FormBorderStyle;
                previousWindowState = this.WindowState;

                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
                isFullscreen = true;
            }
            else
            {
                this.FormBorderStyle = previousBorderStyle;
                this.WindowState = previousWindowState;
                isFullscreen = false;
            }
        }
    }
}
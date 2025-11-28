using System;
using System.Drawing;
using System.Windows.Forms;

namespace SalaryHw
{
    public class AddUserForm : Form
    {
        public Image SelectedImage { get; private set; }

        public AddUserForm()
        {
            // Minimal implementation for demonstration
            this.DialogResult = DialogResult.OK;
            this.SelectedImage = null; // Set this as needed in your real implementation
        }
    }
}
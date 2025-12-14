using Core.Sites.ServerForms.Utilities;
using System.Windows.Forms;

namespace Core.Sites.ServerForms.Forms
{
    public class FormBase : Form
    {
        public FormServer FormServer { set; get; }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FormBase
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormBase";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);

        }
    }
}
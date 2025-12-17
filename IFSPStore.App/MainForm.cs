using IFSPStore.App.Infra;
using IFSPStore.App.Register;
using IFSPStore.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;

namespace IFSPStore.App
{
    public partial class MainForm : MaterialForm
    {
        public static User user;
        public MainForm()
        {
            InitializeComponent();
            FormClosing += FormPrincipal_FormClosing;
        }



        private void FormLoad<TForm>() where TForm : Form
        {
            var cad = ConfigureDI.serviceProvider!.GetService<TForm>();
            if (cad != null && !cad.IsDisposed)
            {
                cad.MdiParent = this;
                cad.Show();
            }
        }
        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLoad<UserForm>();
        }

        private void categoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLoad<CategoryForm>();
        }

        private void cityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLoad<CityForm>();
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLoad<CustomerForm>();
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void productToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLoad<ProductForm>();
        }

        private void saleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLoad<SaleForm>();
        }

        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
            {
                e.Cancel = true;
            }
        }
    }
}
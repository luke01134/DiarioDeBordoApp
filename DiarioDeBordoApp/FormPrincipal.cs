using System;
using System.Windows.Forms;
using ReaLTaiizor.Forms;
using DiarioDeBordoApp.Cadastros;
using DiarioDeBordoApp.Infra;
using Microsoft.Extensions.DependencyInjection;

namespace DiarioDeBordoApp
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void ExibeFormulario<TFormulario>() where TFormulario : Form
        {
            var cad = ConfigureDI.ServiceProvider!.GetRequiredService<TFormulario>();
            if (cad != null && !cad.IsDisposed)
            {
                cad.MdiParent = this;
                cad.Show();
            }
        }

        private void motocicletasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroMotocicleta>();
        }

        private void fornecedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroFornecedor>();
        }

        private void manutencoesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroManutencao>();
        }

        private void custumizacoesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroCustomizacao>();
        }
    }
}
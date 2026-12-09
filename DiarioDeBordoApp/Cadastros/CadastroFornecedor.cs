using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DiarioDeBordoApp.Base;
using DiarioDeBordoDomain;
using DiarioDeBordoService.Base;

namespace DiarioDeBordoApp.Cadastros
{
    public partial class CadastroFornecedor : CadastroBase
    {
        private readonly IBaseService<Fornecedor> _fornecedorService;
        private IList<Fornecedor>? _fornecedores;

        public CadastroFornecedor(IBaseService<Fornecedor> fornecedorService)
        {
            _fornecedorService = fornecedorService;
            InitializeComponent();

            txtId.Hint = "ID";
            txtNome.Hint = "Nome";
            txtTelefone.Hint = "Telefone";

            txtId.Text = "";
            txtNome.Text = "";
            txtTelefone.Text = "";
        }

        private void PreencheObjeto(Fornecedor fornecedor)
        {
            fornecedor.Nome = txtNome.Text.Trim();
            fornecedor.Telefone = txtTelefone.Text.Trim();
        }

        protected override void Salvar()
        {
            try
            {
                if (IsAlteracao)
                {
                    if (int.TryParse(txtId.Text, out var id))
                    {
                        var fornecedor = _fornecedorService.GetById(id);
                        if (fornecedor != null)
                        {
                            PreencheObjeto(fornecedor);
                            _fornecedorService.Update(fornecedor);
                        }
                    }
                }
                else
                {
                    var fornecedor = new Fornecedor();
                    PreencheObjeto(fornecedor);
                    _fornecedorService.Add(fornecedor);
                }

                MessageBox.Show("Fornecedor salvo com sucesso!", "Diário de Bordo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpaCampos();
                tabControl1.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                var erroReal = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show(erroReal, "Erro ao salvar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Deletar(int id)
        {
            try
            {
                _fornecedorService.Delete(id);
            }
            catch (Exception ex)
            {
                var erroReal = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show(erroReal, "Erro ao excluir",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _fornecedores = _fornecedorService.Get();
            dataGridViewConsulta.DataSource = _fornecedores;
            dataGridViewConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        protected override void CarregaRegistro(DataGridViewRow? linha)
        {
            if (linha == null) return;

            txtId.Text = linha.Cells["Id"].Value?.ToString();
            txtNome.Text = linha.Cells["Nome"].Value?.ToString();
            txtTelefone.Text = linha.Cells["Telefone"].Value?.ToString();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using DiarioDeBordoApp.Base;
using DiarioDeBordoDomain;
using DiarioDeBordoService.Base;
using System.Linq;

namespace DiarioDeBordoApp.Cadastros
{
    public partial class CadastroCustomizacao : CadastroBase
    {
        private readonly IBaseService<Customizacao> _customizacaoService;
        private readonly IBaseService<Fornecedor> _fornecedorService;
        private IList<Customizacao>? _customizacoes;

        public CadastroCustomizacao(
            IBaseService<Customizacao> customizacaoService,
            IBaseService<Fornecedor> fornecedorService)
        {
            _customizacaoService = customizacaoService;
            _fornecedorService = fornecedorService;
            InitializeComponent();

            txtId.Hint = "ID";
            txtDescricao.Hint = "Descrição";
            txtCusto.Hint = "Custo (R$)";
            txtQuilometragem.Hint = "Km no Dia";
            txtMarcaDaPeca.Hint = "Marca da Peça";

            txtId.Text = "";
            txtDescricao.Text = "";
            txtCusto.Text = "";
            txtQuilometragem.Text = "";
            txtMarcaDaPeca.Text = "";

            CarregaFornecedores();
        }

        private void CarregaFornecedores()
        {
            cboFornecedor.ValueMember = "Id";
            cboFornecedor.DisplayMember = "Nome";
            cboFornecedor.DataSource = _fornecedorService.Get();
        }

        private void PreencheObjeto(Customizacao customizacao)
        {
            customizacao.Data = DateTime.SpecifyKind(dtpData.Value.Date, DateTimeKind.Utc);
            customizacao.Descricao = txtDescricao.Text.Trim();
            customizacao.Custo = decimal.TryParse(txtCusto.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out var custo) ? custo : 0;
            customizacao.QuilometragemNoDia = int.TryParse(txtQuilometragem.Text, out var km) ? km : 0;
            customizacao.MarcaDaPeca = txtMarcaDaPeca.Text.Trim();

            if (cboFornecedor.SelectedValue != null && int.TryParse(cboFornecedor.SelectedValue.ToString(), out var idFornecedor))
            {
                var fornecedor = _fornecedorService.GetById(idFornecedor);
                if (fornecedor != null)
                {
                    customizacao.Fornecedor = fornecedor;
                }
            }
        }

        protected override void Salvar()
        {
            try
            {
                if (IsAlteracao)
                {
                    if (int.TryParse(txtId.Text, out var id))
                    {
                        var customizacao = _customizacaoService.GetById(id);
                        if (customizacao != null)
                        {
                            PreencheObjeto(customizacao);
                            _customizacaoService.Update(customizacao);
                        }
                    }
                }
                else
                {
                    var customizacao = new Customizacao();
                    PreencheObjeto(customizacao);
                    _customizacaoService.Add(customizacao);
                }

                MessageBox.Show("Customização salva com sucesso!", "Diário de Bordo",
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
                _customizacaoService.Delete(id);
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
            _customizacoes = _customizacaoService.Get();
            dataGridViewConsulta.DataSource = _customizacoes;
            dataGridViewConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var total = _customizacoes.Sum(m => m.Custo);
            lblTotalGasto.Text = $"Total gasto: R$ {total:F2}";
        }

        protected override void CarregaRegistro(DataGridViewRow? linha)
        {
            if (linha == null) return;

            txtId.Text = linha.Cells["Id"].Value?.ToString();
            txtDescricao.Text = linha.Cells["Descricao"].Value?.ToString();
            txtCusto.Text = linha.Cells["Custo"].Value?.ToString();
            txtQuilometragem.Text = linha.Cells["QuilometragemNoDia"].Value?.ToString();
            txtMarcaDaPeca.Text = linha.Cells["MarcaDaPeca"].Value?.ToString();

            if (DateTime.TryParse(linha.Cells["Data"].Value?.ToString(), out var data))
            {
                dtpData.Value = data;
            }

            if (linha.Cells["Fornecedor"].Value is Fornecedor fornecedor)
            {
                cboFornecedor.SelectedValue = fornecedor.Id;
            }
        }
    }
}

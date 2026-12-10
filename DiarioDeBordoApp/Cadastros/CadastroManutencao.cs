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
    public partial class CadastroManutencao : CadastroBase
    {
        private readonly IBaseService<Manutencao> _manutencaoService;
        private readonly IBaseService<Fornecedor> _fornecedorService;
        private IList<Manutencao>? _manutencoes;

        public CadastroManutencao(
            IBaseService<Manutencao> manutencaoService,
            IBaseService<Fornecedor> fornecedorService)
        {
            _manutencaoService = manutencaoService;
            _fornecedorService = fornecedorService;
            InitializeComponent();

            txtId.Hint = "ID";
            txtDescricao.Hint = "Descrição";
            txtCusto.Hint = "Custo (R$)";
            txtQuilometragem.Hint = "Km no Dia";
            txtKmProximaTroca.Hint = "Km Próxima Troca";

            txtId.Text = "";
            txtDescricao.Text = "";
            txtCusto.Text = "";
            txtQuilometragem.Text = "";
            txtKmProximaTroca.Text = "";

            CarregaFornecedores();
        }

        private void CarregaFornecedores()
        {
            cboFornecedor.ValueMember = "Id";
            cboFornecedor.DisplayMember = "Nome";
            cboFornecedor.DataSource = _fornecedorService.Get();
        }

        private void PreencheObjeto(Manutencao manutencao)
        {
        
            manutencao.Data = DateTime.SpecifyKind(dtpData.Value.Date, DateTimeKind.Utc);
            manutencao.Descricao = txtDescricao.Text.Trim();
            manutencao.Custo = decimal.TryParse(txtCusto.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out var custo) ? custo : 0;
            manutencao.QuilometragemNoDia = int.TryParse(txtQuilometragem.Text, out var km) ? km : 0;
            manutencao.KmProximaTroca = int.TryParse(txtKmProximaTroca.Text, out var proxKm) ? proxKm : 0;

            if (cboFornecedor.SelectedValue != null && int.TryParse(cboFornecedor.SelectedValue.ToString(), out var idFornecedor))
            {
                var fornecedor = _fornecedorService.GetById(idFornecedor);
                if (fornecedor != null)
                {
                    manutencao.Fornecedor = fornecedor;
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
                        var manutencao = _manutencaoService.GetById(id);
                        if (manutencao != null)
                        {
                            PreencheObjeto(manutencao);
                            _manutencaoService.Update(manutencao);
                        }
                    }
                }
                else
                {
                    var manutencao = new Manutencao();
                    PreencheObjeto(manutencao);
                    _manutencaoService.Add(manutencao);
                }

                MessageBox.Show("Manutenção salva com sucesso!", "Diário de Bordo",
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
                _manutencaoService.Delete(id);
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
            _manutencoes = _manutencaoService.Get();
            dataGridViewConsulta.DataSource = _manutencoes;
            dataGridViewConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var total = _manutencoes.Sum(m => m.Custo);
            lblTotalGasto.Text = $"Total gasto: R$ {total:F2}";
        }

        protected override void CarregaRegistro(DataGridViewRow? linha)
        {
            if (linha == null) return;

            txtId.Text = linha.Cells["Id"].Value?.ToString();
            txtDescricao.Text = linha.Cells["Descricao"].Value?.ToString();
            txtCusto.Text = linha.Cells["Custo"].Value?.ToString();
            txtQuilometragem.Text = linha.Cells["QuilometragemNoDia"].Value?.ToString();
            txtKmProximaTroca.Text = linha.Cells["KmProximaTroca"].Value?.ToString();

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
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DiarioDeBordoApp.Base;
using DiarioDeBordoDomain;
using DiarioDeBordoService.Base;

namespace DiarioDeBordoApp.Cadastros
{
    public partial class CadastroMotocicleta : CadastroBase
    {
        private readonly IBaseService<Motocicleta> _motocicletaService;
        private IList<Motocicleta>? _motocicletas;

        public CadastroMotocicleta(IBaseService<Motocicleta> motocicletaService)
        {
            _motocicletaService = motocicletaService;
            InitializeComponent();

            txtId.Hint = "ID";
            txtModelo.Hint = "Modelo";
            txtPlaca.Hint = "Placa";
            txtQuilometragem.Hint = "Quilometragem Atual";

            txtId.Text = "";
            txtModelo.Text = "";
            txtPlaca.Text = "";
            txtQuilometragem.Text = "";
        }

        private void PreencheObjeto(Motocicleta motocicleta)
        {
            motocicleta.Modelo = txtModelo.Text.Trim();
            motocicleta.Placa = txtPlaca.Text.Trim().ToUpper();
            motocicleta.QuilometragemAtual = int.TryParse(txtQuilometragem.Text, out int km) ? km : 0;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsAlteracao)
                {
                    if (int.TryParse(txtId.Text, out var id))
                    {
                        var motocicleta = _motocicletaService.GetById(id);
                        if (motocicleta != null)
                        {
                            PreencheObjeto(motocicleta);
                            _motocicletaService.Update(motocicleta);
                        }
                    }
                }
                else
                {
                    var motocicleta = new Motocicleta();
                    PreencheObjeto(motocicleta);
                    _motocicletaService.Add(motocicleta);
                }

                MessageBox.Show("Motocicleta salva com sucesso!", "Diário de Bordo",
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
                _motocicletaService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao excluir",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _motocicletas = _motocicletaService.Get();
            dataGridViewConsulta.DataSource = _motocicletas;
            dataGridViewConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        protected override void CarregaRegistro(DataGridViewRow? linha)
        {
            if (linha == null) return;

            txtId.Text = linha.Cells["Id"].Value?.ToString();
            txtModelo.Text = linha.Cells["Modelo"].Value?.ToString();
            txtPlaca.Text = linha.Cells["Placa"].Value?.ToString();
            txtQuilometragem.Text = linha.Cells["QuilometragemAtual"].Value?.ToString();
        }
    }
}
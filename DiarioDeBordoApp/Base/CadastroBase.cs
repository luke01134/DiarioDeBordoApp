using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;

namespace DiarioDeBordoApp.Base
{
    public partial class CadastroBase : MaterialForm
    {
        protected bool IsAlteracao = false;

        public CadastroBase()
        {
            InitializeComponent();
            ConfigurarEventos();
        }

        private void ConfigurarEventos()
        {
            btnSalvar.Click += (s, e) => Salvar();
            btnCancelar.Click += (s, e) =>
            {
                if (MessageBox.Show("Deseja realmente cancelar?", "Diário de Bordo",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    LimpaCampos();
                    tabControl1.SelectedIndex = 1; // Vai para a aba Consulta
                }
            };

            btnNovo.Click += (s, e) => Novo();
            btnEditar.Click += (s, e) => Editar();
            btnExcluir.Click += (s, e) =>
            {
                if (dataGridViewConsulta.SelectedRows.Count > 0)
                {
                    if (MessageBox.Show("Deseja realmente excluir este registo?", "Diário de Bordo",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        int id = (int)dataGridViewConsulta.SelectedRows[0].Cells["Id"].Value;
                        Deletar(id);
                        CarregaGrid();
                    }
                }
                else
                {
                    MessageBox.Show("Selecione um registo para excluir.", "Diário de Bordo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            tabControl1.SelectedIndexChanged += (s, e) =>
            {
                if (tabControl1.SelectedIndex == 1)
                    CarregaGrid();
            };
        }

        protected void LimpaCampos()
        {
            IsAlteracao = false;
            foreach (Control control in tabPage1.Controls)
            {
                if (control is TextBox textBox) textBox.Clear();
                if (control is MaterialTextBoxEdit materialTextBox) materialTextBox.Clear();
                if (control is ComboBox comboBox) comboBox.SelectedIndex = -1;
            }
        }

        protected virtual void Novo()
        {
            LimpaCampos();
            tabControl1.SelectedIndex = 0; // Vai para a aba Cadastro
        }

        protected virtual void Editar()
        {
            if (dataGridViewConsulta.SelectedRows.Count > 0)
            {
                IsAlteracao = true;
                var linha = dataGridViewConsulta.SelectedRows[0];
                CarregaRegistro(linha);
                tabControl1.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Selecione um registo para editar.", "Diário de Bordo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected virtual void Salvar() { }
        protected virtual void Deletar(int id) { }
        protected virtual void CarregaGrid() { }
        protected virtual void CarregaRegistro(DataGridViewRow? linha) { }

        private void btnEditar_Click(object sender, EventArgs e)
        {

        }
    }
}
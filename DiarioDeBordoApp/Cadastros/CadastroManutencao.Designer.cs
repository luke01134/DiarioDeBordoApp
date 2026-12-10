namespace DiarioDeBordoApp.Cadastros
{
    partial class CadastroManutencao
    {
       
        private System.ComponentModel.IContainer components = null;

      
        
        // <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// </summary>
        private void InitializeComponent()
        {
            txtId = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtDescricao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtCusto = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtQuilometragem = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtKmProximaTroca = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            dtpData = new DateTimePicker();
            cboFornecedor = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            SuspendLayout();
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(cboFornecedor);
            tabPage1.Controls.Add(dtpData);
            tabPage1.Controls.Add(txtKmProximaTroca);
            tabPage1.Controls.Add(txtQuilometragem);
            tabPage1.Controls.Add(txtCusto);
            tabPage1.Controls.Add(txtDescricao);
            tabPage1.Controls.Add(txtId);
            tabPage1.Controls.SetChildIndex(btnSalvar, 0);
            tabPage1.Controls.SetChildIndex(btnCancelar, 0);
            tabPage1.Controls.SetChildIndex(txtId, 0);
            tabPage1.Controls.SetChildIndex(txtDescricao, 0);
            tabPage1.Controls.SetChildIndex(txtCusto, 0);
            tabPage1.Controls.SetChildIndex(txtQuilometragem, 0);
            tabPage1.Controls.SetChildIndex(txtKmProximaTroca, 0);
            tabPage1.Controls.SetChildIndex(dtpData, 0);
            tabPage1.Controls.SetChildIndex(cboFornecedor, 0);
            tabPage1.Controls.SetChildIndex(label1, 0);
            tabPage1.Controls.SetChildIndex(label2, 0);
            // 
            // txtId
            // 
            txtId.AnimateReadOnly = false;
            txtId.AutoCompleteMode = AutoCompleteMode.None;
            txtId.AutoCompleteSource = AutoCompleteSource.None;
            txtId.BackgroundImageLayout = ImageLayout.None;
            txtId.CharacterCasing = CharacterCasing.Normal;
            txtId.Depth = 0;
            txtId.Enabled = false;
            txtId.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtId.HideSelection = true;
            txtId.LeadingIcon = null;
            txtId.Location = new Point(3, 18);
            txtId.MaxLength = 32767;
            txtId.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtId.Name = "txtId";
            txtId.PasswordChar = '\0';
            txtId.PrefixSuffixText = null;
            txtId.ReadOnly = false;
            txtId.RightToLeft = RightToLeft.No;
            txtId.SelectedText = "";
            txtId.SelectionLength = 0;
            txtId.SelectionStart = 0;
            txtId.ShortcutsEnabled = true;
            txtId.Size = new Size(250, 48);
            txtId.TabIndex = 2;
            txtId.TabStop = false;
            txtId.Text = "ID";
            txtId.TextAlign = HorizontalAlignment.Left;
            txtId.TrailingIcon = null;
            txtId.UseSystemPasswordChar = false;
            // 
            // txtDescricao
            // 
            txtDescricao.AnimateReadOnly = false;
            txtDescricao.AutoCompleteMode = AutoCompleteMode.None;
            txtDescricao.AutoCompleteSource = AutoCompleteSource.None;
            txtDescricao.BackgroundImageLayout = ImageLayout.None;
            txtDescricao.CharacterCasing = CharacterCasing.Normal;
            txtDescricao.Depth = 0;
            txtDescricao.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDescricao.HideSelection = true;
            txtDescricao.LeadingIcon = null;
            txtDescricao.Location = new Point(6, 72);
            txtDescricao.MaxLength = 32767;
            txtDescricao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.PasswordChar = '\0';
            txtDescricao.PrefixSuffixText = null;
            txtDescricao.ReadOnly = false;
            txtDescricao.RightToLeft = RightToLeft.No;
            txtDescricao.SelectedText = "";
            txtDescricao.SelectionLength = 0;
            txtDescricao.SelectionStart = 0;
            txtDescricao.ShortcutsEnabled = true;
            txtDescricao.Size = new Size(250, 48);
            txtDescricao.TabIndex = 3;
            txtDescricao.TabStop = false;
            txtDescricao.Text = "Descricao";
            txtDescricao.TextAlign = HorizontalAlignment.Left;
            txtDescricao.TrailingIcon = null;
            txtDescricao.UseSystemPasswordChar = false;
            // 
            // txtCusto
            // 
            txtCusto.AnimateReadOnly = false;
            txtCusto.AutoCompleteMode = AutoCompleteMode.None;
            txtCusto.AutoCompleteSource = AutoCompleteSource.None;
            txtCusto.BackgroundImageLayout = ImageLayout.None;
            txtCusto.CharacterCasing = CharacterCasing.Normal;
            txtCusto.Depth = 0;
            txtCusto.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCusto.HideSelection = true;
            txtCusto.LeadingIcon = null;
            txtCusto.Location = new Point(6, 126);
            txtCusto.MaxLength = 32767;
            txtCusto.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCusto.Name = "txtCusto";
            txtCusto.PasswordChar = '\0';
            txtCusto.PrefixSuffixText = null;
            txtCusto.ReadOnly = false;
            txtCusto.RightToLeft = RightToLeft.No;
            txtCusto.SelectedText = "";
            txtCusto.SelectionLength = 0;
            txtCusto.SelectionStart = 0;
            txtCusto.ShortcutsEnabled = true;
            txtCusto.Size = new Size(250, 48);
            txtCusto.TabIndex = 4;
            txtCusto.TabStop = false;
            txtCusto.Text = "Custo";
            txtCusto.TextAlign = HorizontalAlignment.Left;
            txtCusto.TrailingIcon = null;
            txtCusto.UseSystemPasswordChar = false;
            // 
            // txtQuilometragem
            // 
            txtQuilometragem.AnimateReadOnly = false;
            txtQuilometragem.AutoCompleteMode = AutoCompleteMode.None;
            txtQuilometragem.AutoCompleteSource = AutoCompleteSource.None;
            txtQuilometragem.BackgroundImageLayout = ImageLayout.None;
            txtQuilometragem.CharacterCasing = CharacterCasing.Normal;
            txtQuilometragem.Depth = 0;
            txtQuilometragem.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtQuilometragem.HideSelection = true;
            txtQuilometragem.LeadingIcon = null;
            txtQuilometragem.Location = new Point(7, 180);
            txtQuilometragem.MaxLength = 32767;
            txtQuilometragem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtQuilometragem.Name = "txtQuilometragem";
            txtQuilometragem.PasswordChar = '\0';
            txtQuilometragem.PrefixSuffixText = null;
            txtQuilometragem.ReadOnly = false;
            txtQuilometragem.RightToLeft = RightToLeft.No;
            txtQuilometragem.SelectedText = "";
            txtQuilometragem.SelectionLength = 0;
            txtQuilometragem.SelectionStart = 0;
            txtQuilometragem.ShortcutsEnabled = true;
            txtQuilometragem.Size = new Size(250, 48);
            txtQuilometragem.TabIndex = 5;
            txtQuilometragem.TabStop = false;
            txtQuilometragem.Text = "Quilometragem";
            txtQuilometragem.TextAlign = HorizontalAlignment.Left;
            txtQuilometragem.TrailingIcon = null;
            txtQuilometragem.UseSystemPasswordChar = false;
            // 
            // txtKmProximaTroca
            // 
            txtKmProximaTroca.AnimateReadOnly = false;
            txtKmProximaTroca.AutoCompleteMode = AutoCompleteMode.None;
            txtKmProximaTroca.AutoCompleteSource = AutoCompleteSource.None;
            txtKmProximaTroca.BackgroundImageLayout = ImageLayout.None;
            txtKmProximaTroca.CharacterCasing = CharacterCasing.Normal;
            txtKmProximaTroca.Depth = 0;
            txtKmProximaTroca.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtKmProximaTroca.HideSelection = true;
            txtKmProximaTroca.LeadingIcon = null;
            txtKmProximaTroca.Location = new Point(7, 234);
            txtKmProximaTroca.MaxLength = 32767;
            txtKmProximaTroca.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtKmProximaTroca.Name = "txtKmProximaTroca";
            txtKmProximaTroca.PasswordChar = '\0';
            txtKmProximaTroca.PrefixSuffixText = null;
            txtKmProximaTroca.ReadOnly = false;
            txtKmProximaTroca.RightToLeft = RightToLeft.No;
            txtKmProximaTroca.SelectedText = "";
            txtKmProximaTroca.SelectionLength = 0;
            txtKmProximaTroca.SelectionStart = 0;
            txtKmProximaTroca.ShortcutsEnabled = true;
            txtKmProximaTroca.Size = new Size(250, 48);
            txtKmProximaTroca.TabIndex = 6;
            txtKmProximaTroca.TabStop = false;
            txtKmProximaTroca.Text = "Km da Proxima Troca";
            txtKmProximaTroca.TextAlign = HorizontalAlignment.Left;
            txtKmProximaTroca.TrailingIcon = null;
            txtKmProximaTroca.UseSystemPasswordChar = false;
            // 
            // dtpData
            // 
            dtpData.Location = new Point(426, 36);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(200, 23);
            dtpData.TabIndex = 7;
            // 
            // cboFornecedor
            // 
            cboFornecedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFornecedor.FormattingEnabled = true;
            cboFornecedor.Location = new Point(283, 36);
            cboFornecedor.Name = "cboFornecedor";
            cboFornecedor.Size = new Size(121, 23);
            cboFornecedor.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(283, 18);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 9;
            label1.Text = "Fornecedor";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(426, 18);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 10;
            label2.Text = "Data";
            // 
            // CadastroManutencao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Location = new Point(0, 0);
            Name = "CadastroManutencao";
            Text = "CadastroManutencao";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker dtpData;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtKmProximaTroca;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtQuilometragem;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCusto;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDescricao;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtId;
        private Label label1;
        private ComboBox cboFornecedor;
        private Label label2;
    }
}
namespace DiarioDeBordoApp
{
    partial class FormPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            motocicletasToolStripMenuItem = new ToolStripMenuItem();
            fornecedoresToolStripMenuItem = new ToolStripMenuItem();
            manutencoesToolStripMenuItem = new ToolStripMenuItem();
            custumizacoesToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem });
            menuStrip1.Location = new Point(3, 64);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(794, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // cadastrosToolStripMenuItem
            // 
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { motocicletasToolStripMenuItem, fornecedoresToolStripMenuItem, manutencoesToolStripMenuItem, custumizacoesToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(71, 20);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // motocicletasToolStripMenuItem
            // 
            motocicletasToolStripMenuItem.Name = "motocicletasToolStripMenuItem";
            motocicletasToolStripMenuItem.Size = new Size(180, 22);
            motocicletasToolStripMenuItem.Text = "Motocicletas";
            motocicletasToolStripMenuItem.Click += motocicletasToolStripMenuItem_Click;
            // 
            // fornecedoresToolStripMenuItem
            // 
            fornecedoresToolStripMenuItem.Name = "fornecedoresToolStripMenuItem";
            fornecedoresToolStripMenuItem.Size = new Size(180, 22);
            fornecedoresToolStripMenuItem.Text = "Fornecedores";
            fornecedoresToolStripMenuItem.Click += fornecedoresToolStripMenuItem_Click;
            // 
            // manutencoesToolStripMenuItem
            // 
            manutencoesToolStripMenuItem.Name = "manutencoesToolStripMenuItem";
            manutencoesToolStripMenuItem.Size = new Size(180, 22);
            manutencoesToolStripMenuItem.Text = "Manutencoes";
            manutencoesToolStripMenuItem.Click += manutencoesToolStripMenuItem_Click;
            // 
            // custumizacoesToolStripMenuItem
            // 
            custumizacoesToolStripMenuItem.Name = "custumizacoesToolStripMenuItem";
            custumizacoesToolStripMenuItem.Size = new Size(180, 22);
            custumizacoesToolStripMenuItem.Text = "Custumizacoes";
            custumizacoesToolStripMenuItem.Click += custumizacoesToolStripMenuItem_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Diário de Bordo - Motocicleta";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cadastrosToolStripMenuItem;
        private ToolStripMenuItem motocicletasToolStripMenuItem;
        private ToolStripMenuItem fornecedoresToolStripMenuItem;
        private ToolStripMenuItem manutencoesToolStripMenuItem;
        private ToolStripMenuItem custumizacoesToolStripMenuItem;
    }
}
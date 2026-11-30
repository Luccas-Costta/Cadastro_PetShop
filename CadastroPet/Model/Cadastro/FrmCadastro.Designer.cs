namespace CadastroPet.Model
{
    partial class FrmCadastro
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblCodUsu = new System.Windows.Forms.Label();
            this.lblDatCad = new System.Windows.Forms.Label();
            this.lblUltAlt = new System.Windows.Forms.Label();
            this.lblCodUsulbl = new System.Windows.Forms.Label();
            this.lblDatCadlbl = new System.Windows.Forms.Label();
            this.lblUltAltlbl = new System.Windows.Forms.Label();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblCodUsu
            // 
            this.lblCodUsu.AutoSize = true;
            this.lblCodUsu.Location = new System.Drawing.Point(22, 314);
            this.lblCodUsu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCodUsu.Name = "lblCodUsu";
            this.lblCodUsu.Size = new System.Drawing.Size(94, 13);
            this.lblCodUsu.TabIndex = 3;
            this.lblCodUsu.Text = "Codigo do Usuário";
            // 
            // lblDatCad
            // 
            this.lblDatCad.AutoSize = true;
            this.lblDatCad.Location = new System.Drawing.Point(124, 314);
            this.lblDatCad.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDatCad.Name = "lblDatCad";
            this.lblDatCad.Size = new System.Drawing.Size(90, 13);
            this.lblDatCad.TabIndex = 4;
            this.lblDatCad.Text = "Data do Cadastro";
            // 
            // lblUltAlt
            // 
            this.lblUltAlt.AutoSize = true;
            this.lblUltAlt.Location = new System.Drawing.Point(220, 314);
            this.lblUltAlt.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUltAlt.Name = "lblUltAlt";
            this.lblUltAlt.Size = new System.Drawing.Size(84, 13);
            this.lblUltAlt.TabIndex = 5;
            this.lblUltAlt.Text = "Ultima Alteração";
            // 
            // lblCodUsulbl
            // 
            this.lblCodUsulbl.AutoSize = true;
            this.lblCodUsulbl.Location = new System.Drawing.Point(22, 338);
            this.lblCodUsulbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCodUsulbl.Name = "lblCodUsulbl";
            this.lblCodUsulbl.Size = new System.Drawing.Size(0, 13);
            this.lblCodUsulbl.TabIndex = 6;
            // 
            // lblDatCadlbl
            // 
            this.lblDatCadlbl.AutoSize = true;
            this.lblDatCadlbl.Location = new System.Drawing.Point(124, 338);
            this.lblDatCadlbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDatCadlbl.Name = "lblDatCadlbl";
            this.lblDatCadlbl.Size = new System.Drawing.Size(0, 13);
            this.lblDatCadlbl.TabIndex = 7;
            // 
            // lblUltAltlbl
            // 
            this.lblUltAltlbl.AutoSize = true;
            this.lblUltAltlbl.Location = new System.Drawing.Point(220, 338);
            this.lblUltAltlbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUltAltlbl.Name = "lblUltAltlbl";
            this.lblUltAltlbl.Size = new System.Drawing.Size(0, 13);
            this.lblUltAltlbl.TabIndex = 8;
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(434, 332);
            this.btnSalvar.Margin = new System.Windows.Forms.Padding(2);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(76, 23);
            this.btnSalvar.TabIndex = 27;
            this.btnSalvar.Text = "&Salvar";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // FrmCadastro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.lblUltAltlbl);
            this.Controls.Add(this.lblDatCadlbl);
            this.Controls.Add(this.lblCodUsulbl);
            this.Controls.Add(this.lblUltAlt);
            this.Controls.Add(this.lblDatCad);
            this.Controls.Add(this.lblCodUsu);
            this.Name = "FrmCadastro";
            this.Load += new System.EventHandler(this.FrmCadastro_Load);
            this.Controls.SetChildIndex(this.txtCodigo, 0);
            this.Controls.SetChildIndex(this.lblCodigo, 0);
            this.Controls.SetChildIndex(this.btnSair, 0);
            this.Controls.SetChildIndex(this.lblCodUsu, 0);
            this.Controls.SetChildIndex(this.lblDatCad, 0);
            this.Controls.SetChildIndex(this.lblUltAlt, 0);
            this.Controls.SetChildIndex(this.lblCodUsulbl, 0);
            this.Controls.SetChildIndex(this.lblDatCadlbl, 0);
            this.Controls.SetChildIndex(this.lblUltAltlbl, 0);
            this.Controls.SetChildIndex(this.btnSalvar, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        protected System.Windows.Forms.Label lblCodUsu;
        protected System.Windows.Forms.Label lblDatCad;
        protected System.Windows.Forms.Label lblUltAlt;
        protected System.Windows.Forms.Label lblCodUsulbl;
        protected System.Windows.Forms.Label lblDatCadlbl;
        protected System.Windows.Forms.Label lblUltAltlbl;
        public System.Windows.Forms.Button btnSalvar;
    }
}

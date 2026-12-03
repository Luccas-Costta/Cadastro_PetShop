namespace CadastroPet.Model
{
    partial class FrmCadEspecies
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
            this.components = new System.ComponentModel.Container();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.txtEspecie = new System.Windows.Forms.TextBox();
            this.lblEspecie = new System.Windows.Forms.Label();
            this.rdSim = new System.Windows.Forms.RadioButton();
            this.rdNao = new System.Windows.Forms.RadioButton();
            this.lblDomestico = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // txtEspecie
            // 
            this.txtEspecie.Location = new System.Drawing.Point(137, 32);
            this.txtEspecie.Name = "txtEspecie";
            this.txtEspecie.Size = new System.Drawing.Size(324, 20);
            this.txtEspecie.TabIndex = 29;
            // 
            // lblEspecie
            // 
            this.lblEspecie.AutoSize = true;
            this.lblEspecie.Location = new System.Drawing.Point(135, 14);
            this.lblEspecie.Name = "lblEspecie";
            this.lblEspecie.Size = new System.Drawing.Size(45, 13);
            this.lblEspecie.TabIndex = 30;
            this.lblEspecie.Text = "Espécie";
            // 
            // rdSim
            // 
            this.rdSim.AutoSize = true;
            this.rdSim.Location = new System.Drawing.Point(467, 34);
            this.rdSim.Name = "rdSim";
            this.rdSim.Size = new System.Drawing.Size(42, 17);
            this.rdSim.TabIndex = 31;
            this.rdSim.TabStop = true;
            this.rdSim.Text = "Sim";
            this.rdSim.UseVisualStyleBackColor = true;
            // 
            // rdNao
            // 
            this.rdNao.AutoSize = true;
            this.rdNao.Location = new System.Drawing.Point(510, 35);
            this.rdNao.Name = "rdNao";
            this.rdNao.Size = new System.Drawing.Size(45, 17);
            this.rdNao.TabIndex = 32;
            this.rdNao.TabStop = true;
            this.rdNao.Text = "Não";
            this.rdNao.UseVisualStyleBackColor = true;
            // 
            // lblDomestico
            // 
            this.lblDomestico.AutoSize = true;
            this.lblDomestico.Location = new System.Drawing.Point(464, 16);
            this.lblDomestico.Name = "lblDomestico";
            this.lblDomestico.Size = new System.Drawing.Size(91, 13);
            this.lblDomestico.TabIndex = 33;
            this.lblDomestico.Text = "Animal Doméstico";
            // 
            // FrmCadEspecies
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.lblDomestico);
            this.Controls.Add(this.rdNao);
            this.Controls.Add(this.rdSim);
            this.Controls.Add(this.lblEspecie);
            this.Controls.Add(this.txtEspecie);
            this.Name = "FrmCadEspecies";
            this.Load += new System.EventHandler(this.FrmCadEspecies_Load);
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
            this.Controls.SetChildIndex(this.txtEspecie, 0);
            this.Controls.SetChildIndex(this.lblEspecie, 0);
            this.Controls.SetChildIndex(this.rdSim, 0);
            this.Controls.SetChildIndex(this.rdNao, 0);
            this.Controls.SetChildIndex(this.lblDomestico, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        protected System.Windows.Forms.TextBox txtEspecie;
        protected System.Windows.Forms.Label lblEspecie;
        protected System.Windows.Forms.RadioButton rdSim;
        protected System.Windows.Forms.Label lblDomestico;
        protected System.Windows.Forms.RadioButton rdNao;
    }
}

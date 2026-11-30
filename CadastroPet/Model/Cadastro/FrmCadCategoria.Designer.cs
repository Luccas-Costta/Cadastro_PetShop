namespace CadastroPet.Model
{
    partial class FrmCadCategoria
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtCategoria = new System.Windows.Forms.TextBox();
            this.txtEspecie = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.lblAlturaMédia = new System.Windows.Forms.Label();
            this.txtAlturaMedia = new System.Windows.Forms.TextBox();
            this.txtPesoMedio = new System.Windows.Forms.TextBox();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnSalvar
            // 
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(382, 16);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 16;
            this.label1.Text = "Espécie";
            // 
            // txtCategoria
            // 
            this.txtCategoria.Location = new System.Drawing.Point(136, 32);
            this.txtCategoria.Margin = new System.Windows.Forms.Padding(2);
            this.txtCategoria.Name = "txtCategoria";
            this.txtCategoria.Size = new System.Drawing.Size(117, 20);
            this.txtCategoria.TabIndex = 15;
            // 
            // txtEspecie
            // 
            this.txtEspecie.Location = new System.Drawing.Point(385, 32);
            this.txtEspecie.Margin = new System.Windows.Forms.Padding(2);
            this.txtEspecie.Name = "txtEspecie";
            this.txtEspecie.Size = new System.Drawing.Size(126, 20);
            this.txtEspecie.TabIndex = 18;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(255, 16);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 19;
            this.label2.Text = "Peso médio";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(134, 16);
            this.lblCategoria.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(52, 13);
            this.lblCategoria.TabIndex = 20;
            this.lblCategoria.Text = "Categoria";
            this.lblCategoria.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblAlturaMédia
            // 
            this.lblAlturaMédia.AutoSize = true;
            this.lblAlturaMédia.Location = new System.Drawing.Point(319, 16);
            this.lblAlturaMédia.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAlturaMédia.Name = "lblAlturaMédia";
            this.lblAlturaMédia.Size = new System.Drawing.Size(65, 13);
            this.lblAlturaMédia.TabIndex = 22;
            this.lblAlturaMédia.Text = "Altura média";
            this.lblAlturaMédia.Click += new System.EventHandler(this.label3_Click_1);
            // 
            // txtAlturaMedia
            // 
            this.txtAlturaMedia.Location = new System.Drawing.Point(321, 32);
            this.txtAlturaMedia.Margin = new System.Windows.Forms.Padding(2);
            this.txtAlturaMedia.Name = "txtAlturaMedia";
            this.txtAlturaMedia.Size = new System.Drawing.Size(60, 20);
            this.txtAlturaMedia.TabIndex = 23;
            // 
            // txtPesoMedio
            // 
            this.txtPesoMedio.Location = new System.Drawing.Point(257, 32);
            this.txtPesoMedio.Margin = new System.Windows.Forms.Padding(2);
            this.txtPesoMedio.Name = "txtPesoMedio";
            this.txtPesoMedio.Size = new System.Drawing.Size(60, 20);
            this.txtPesoMedio.TabIndex = 24;
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.Location = new System.Drawing.Point(514, 27);
            this.btnPesquisar.Margin = new System.Windows.Forms.Padding(2);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(76, 23);
            this.btnPesquisar.TabIndex = 25;
            this.btnPesquisar.Text = "&Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = true;
            this.btnPesquisar.Click += new System.EventHandler(this.btnPesquisar_Click);
            // 
            // FrmCadCategoria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.btnPesquisar);
            this.Controls.Add(this.txtPesoMedio);
            this.Controls.Add(this.txtAlturaMedia);
            this.Controls.Add(this.lblAlturaMédia);
            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtEspecie);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtCategoria);
            this.Name = "FrmCadCategoria";
            this.Load += new System.EventHandler(this.FrmCadCategoria_Load);
            this.Controls.SetChildIndex(this.txtCodigo, 0);
            this.Controls.SetChildIndex(this.lblCodigo, 0);
            this.Controls.SetChildIndex(this.btnSair, 0);
            this.Controls.SetChildIndex(this.lblCodUsu, 0);
            this.Controls.SetChildIndex(this.lblDatCad, 0);
            this.Controls.SetChildIndex(this.lblUltAlt, 0);
            this.Controls.SetChildIndex(this.lblCodUsulbl, 0);
            this.Controls.SetChildIndex(this.lblDatCadlbl, 0);
            this.Controls.SetChildIndex(this.lblUltAltlbl, 0);
            this.Controls.SetChildIndex(this.txtCategoria, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.txtEspecie, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.lblCategoria, 0);
            this.Controls.SetChildIndex(this.lblAlturaMédia, 0);
            this.Controls.SetChildIndex(this.txtAlturaMedia, 0);
            this.Controls.SetChildIndex(this.txtPesoMedio, 0);
            this.Controls.SetChildIndex(this.btnPesquisar, 0);
            this.Controls.SetChildIndex(this.btnSalvar, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        protected System.Windows.Forms.Label lblCategoria;
        protected System.Windows.Forms.Label lblAlturaMédia;
        protected System.Windows.Forms.Button btnPesquisar;
        protected System.Windows.Forms.TextBox txtCategoria;
        protected System.Windows.Forms.TextBox txtEspecie;
        protected System.Windows.Forms.TextBox txtAlturaMedia;
        protected System.Windows.Forms.TextBox txtPesoMedio;
    }
}

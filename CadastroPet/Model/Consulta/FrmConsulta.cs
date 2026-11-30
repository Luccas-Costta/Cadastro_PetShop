using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CadastroPet
{
    public partial class FrmConsulta : CadastroPet.FrmPai
    {
        public FrmConsulta()
        {
            InitializeComponent();
        }
        public virtual void Incluir()
        {

        }
        public virtual void Alterar()
        {

        }
        public virtual void Excluir()
        {

        }
        public virtual void Pesquisar()
        {

        }
        private void FrmConsulta_Load(object sender, EventArgs e)
        {
            
        }
        public virtual void setFrmCadastro(Object obj)
        {

        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {
            Incluir();
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            Alterar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Excluir();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Sair();
        }
    }
}

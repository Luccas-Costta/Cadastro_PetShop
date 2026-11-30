using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CadastroPet.Model
{
    public partial class FrmCadastro : CadastroPet.FrmPai
    {
        public FrmCadastro()
        {
            InitializeComponent();
        }
        public virtual void LimpaTxt()
        {

        }
        public virtual void CarregaTxt()
        {

        }
        public virtual void BloquearTxt()
        {

        }
        public virtual void DesbloquearTxt()
        {

        }
        public virtual void Salvar()
        {
            this.Sair();
        }
        public virtual void Pesquisar()
        {

        }
        private void FrmCadastro_Load(object sender, EventArgs e)
        {

        }
        public virtual void setFrmConsulta(object obj, object ctrl)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Salvar();
        }
    }
}

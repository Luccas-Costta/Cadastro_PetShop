using CadastroPet.Controller;
using CadastroPet.Model.Consulta;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CadastroPet.Model
{
    public partial class FrmCadEspecies : CadastroPet.Model.FrmCadastro
    {
        private CtrlEspecies aCtrlEspecie;
        private Especies aEspecie;
        private FrmConEspecies aFrmConEspecies;

        public FrmCadEspecies()
        {
            InitializeComponent();
        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            aEspecie = (Especies)obj;
            aCtrlEspecie = (CtrlEspecies)ctrl;
        }
        public override void setFrmConsulta(object obj)
        {
            aFrmConEspecies = (FrmConEspecies)obj;
        }
        public override void LimpaTxt()
        {
            this.txtCodigo.Text = "0";
            this.txtEspecie.Clear();
            this.rdNao.Checked = false;
            this.rdSim.Checked = false;


            this.lblCodUsulbl.Text = "";
            this.lblDatCadlbl.Text = "";
            this.lblUltAltlbl.Text = "";

        }
        public override void CarregaTxt()
        {
            this.txtCodigo.Text = Convert.ToString(aEspecie.Codigo);
            this.txtEspecie.Text = Convert.ToString(aEspecie.NomeEspecie);
            if(aEspecie.Domestico == true)
            {
                this.rdSim.Checked = true;
            }
            else
            {
                this.rdNao.Checked = true;
            }


            this.lblCodUsulbl.Text = Convert.ToString(aEspecie.CodigoUsuario);
            this.lblDatCadlbl.Text = Convert.ToString(aEspecie.DataCadastro);
            this.lblUltAltlbl.Text = Convert.ToString(aEspecie.UltimaAtualizacao);

        }
        public override void BloquearTxt()
        {
            this.txtCodigo.Enabled = false;
            this.txtEspecie.Enabled = false;
            this.rdNao.Enabled = false;
            this.rdSim.Enabled = false;

        }
        public override void DesbloquearTxt()
        {
            this.txtCodigo.Enabled = true;
            this.txtEspecie.Enabled = true;
            this.rdNao.Enabled = true;
            this.rdSim.Enabled = true;

        }
        public override void Salvar()
        {
            if (txtEspecie.Text == "")
            {
                MessageBox.Show("Preencha todos os campos obrigatorios para continuar!");
                return;
            }
            if (!this.rdSim.Checked && !this.rdNao.Checked)
            {
                MessageBox.Show("Selecione se o animal é doméstico (Sim ou Não)!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            aEspecie.Codigo = Convert.ToInt32(txtCodigo.Text);
            aEspecie.NomeEspecie = txtEspecie.Text;
            aEspecie.Domestico = this.rdSim.Checked;
            if (aCtrlEspecie == null)
            {
                aCtrlEspecie = new CtrlEspecies();
            }
            string msg = (btnSalvar.Text == "Deletar") ? aCtrlEspecie.Excluir(aEspecie) : aCtrlEspecie.Salvar(aEspecie);
            if (msg != null)
            {
                MessageBox.Show(msg);
            }
            this.Sair();
        }
        public override void Pesquisar()
        {
            aFrmConEspecies.ShowDialog();
        }

        private void FrmCadEspecies_Load(object sender, EventArgs e)
        {

        }
    }
}

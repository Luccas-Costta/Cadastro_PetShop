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
    public partial class FrmCadCategoria : CadastroPet.Model.FrmCadastro
    {
        private CtrlCategorias aCtrlCategoria;
        private CtrlEspecies aCtrlEspecies;
        private Categoria aCategoria;
        private FrmConEspecies aFrmConEspecies;

        public FrmCadCategoria()
        {
            InitializeComponent();
            aCategoria = new Categoria();
        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            aCategoria = (Categoria)obj;
            aCtrlCategoria = (CtrlCategorias)ctrl;
        }
        public override void setFrmConsulta(object obj, object ctrl)
        {
            aFrmConEspecies = (FrmConEspecies)obj;
            aCtrlEspecies = (CtrlEspecies)ctrl;
        }
        public override void LimpaTxt()
        {
            this.txtCodigo.Text = "0";
            this.txtCategoria.Clear();
            this.txtPesoMedio.Clear();
            this.txtAlturaMedia.Clear();
            this.txtEspecie.Clear();

            this.lblCodUsulbl.Text = "";
            this.lblDatCadlbl.Text = "";
            this.lblUltAltlbl.Text = "";

        }
        public override void CarregaTxt()
        {
            this.txtCodigo.Text = Convert.ToString(aCategoria.Codigo);
            this.txtCategoria.Text = Convert.ToString(aCategoria.NomeCategoria);
            this.txtPesoMedio.Text = Convert.ToString(aCategoria.PesoMedio);
            this.txtAlturaMedia.Text = Convert.ToString(aCategoria.AlturaMedia);
            this.txtEspecie.Text = Convert.ToString(aCategoria.AEspecie.NomeEspecie);

            this.lblCodUsulbl.Text = Convert.ToString(aCategoria.CodigoUsuario);
            this.lblDatCadlbl.Text = Convert.ToString(aCategoria.DataCadastro);
            this.lblUltAltlbl.Text = Convert.ToString(aCategoria.UltimaAtualizacao);

        }
        public override void BloquearTxt()
        {
            this.txtCodigo.Enabled = false;
            this.txtCategoria.Enabled = false;
            this.txtPesoMedio.Enabled = false;
            this.txtAlturaMedia.Enabled = false;
            this.txtEspecie.Enabled = false;
        }
        public override void DesbloquearTxt()
        {
            this.txtCodigo.Enabled = true;
            this.txtCategoria.Enabled = true;
            this.txtPesoMedio.Enabled = true;
            this.txtAlturaMedia.Enabled = true;
            this.txtEspecie.Enabled = true;
        }
        public override void Salvar()
        {
            if(txtCategoria.Text == "" || txtPesoMedio.Text == "" || txtAlturaMedia.Text == "" || txtEspecie.Text == "")
            {
                MessageBox.Show("Preencha todos os campos obrigatorios para continuar!");
                return;
            }
            aCategoria.Codigo = Convert.ToInt32(txtCodigo.Text);
            aCategoria.NomeCategoria = txtCategoria.Text;
            aCategoria.PesoMedio = Convert.ToInt32(txtPesoMedio.Text);
            aCategoria.AlturaMedia = Convert.ToInt32(txtAlturaMedia.Text);
            aCategoria.AEspecie.NomeEspecie = txtEspecie.Text;
            if(aCtrlCategoria == null)
            {
                aCtrlCategoria = new CtrlCategorias();
            }
            string msg = aCtrlCategoria.Salvar(aCategoria);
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

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void FrmCadCategoria_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {

        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Pesquisar();

        }
    }
}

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
    public partial class FrmCadPets : CadastroPet.Model.FrmCadastro
    {
        private CtrlPets aCtrlPets;
        private CtrlCategorias aCtrlCategoria;
        private Pets oPet;
        private FrmConCategoria aFrmConCategorias;

        public FrmCadPets()
        {
            InitializeComponent();
        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            oPet = (Pets)obj;
            aCtrlPets = (CtrlPets)ctrl;
        }
        public override void setFrmConsulta(object obj, object ctrl)
        {
            aFrmConCategorias = (FrmConCategoria)obj;
            aCtrlCategoria = (CtrlCategorias)ctrl;
        }
        public override void LimpaTxt()
        {
            this.txtCodigo.Text = "0";
            this.txtNome.Text = "";
            this.txtCor.Text = "";
            this.txtPeso.Text = "0";
            this.txtAltura.Text = "0";
            this.txtRaca.Text = "";
            this.txtCategoria.Text = "";      
            this.dataNascimento.Value = DateTime.Now;
            this.rdMasculino.Checked = false;
            this.rdFeminino.Checked = false;


            this.lblCodUsulbl.Text = "";
            this.lblDatCadlbl.Text = "";
            this.lblUltAltlbl.Text = "";

        }
        public override void CarregaTxt()
        {
            this.txtCodigo.Text = Convert.ToString(oPet.Codigo);
            this.txtNome.Text = Convert.ToString(oPet.NomePet);
            this.txtCor.Text = Convert.ToString(oPet.Cor);
            this.txtPeso.Text = Convert.ToString(oPet.Peso);
            this.txtAltura.Text = Convert.ToString(oPet.Altura);
            this.txtRaca.Text = Convert.ToString(oPet.Raca);
            this.txtCategoria.Text = Convert.ToString(oPet.ACategoria.NomeCategoria);
            this.dataNascimento.Text = Convert.ToString(oPet.Nascimento);

            if (oPet.Sexo == 'M' || oPet.Sexo == 'm')
            {
                this.rdMasculino.Checked = true;
            }
            else if (oPet.Sexo == 'F' || oPet.Sexo == 'f')
            {
                this.rdFeminino.Checked = true;
            }

            this.lblCodUsulbl.Text = Convert.ToString(oPet.CodigoUsuario);
            this.lblDatCadlbl.Text = Convert.ToString(oPet.DataCadastro);
            this.lblUltAltlbl.Text = Convert.ToString(oPet.UltimaAtualizacao);

        }
        public override void BloquearTxt()
        {
            this.txtCodigo.Enabled = false;
            this.txtNome.Enabled = false;
            this.txtCor.Enabled = false;
            this.txtPeso.Enabled = false;
            this.txtAltura.Enabled = false;
            this.txtRaca.Enabled = false;
            this.txtCategoria.Enabled = false;
            this.dataNascimento.Enabled = false;

        }
        public override void DesbloquearTxt()
        {
            this.txtCodigo.Enabled = true;
            this.txtNome.Enabled = true;
            this.txtCor.Enabled = true;
            this.txtPeso.Enabled = true;
            this.txtAltura.Enabled = true;
            this.txtRaca.Enabled = true;
            this.txtCategoria.Enabled = true;
            this.dataNascimento.Enabled = true;

        }
        public override void Salvar()
        {
            if (txtCategoria.Text == "")
            {
                MessageBox.Show("Preencha todos os campos obrigatorios para continuar!");
                return;
            }
            if (!this.rdFeminino.Checked && !this.rdMasculino.Checked)
            {
                MessageBox.Show("Selecione se o animal é doméstico (Sim ou Não)!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            oPet.Codigo = Convert.ToInt32(txtCodigo.Text);
            oPet.NomePet = txtNome.Text;
            oPet.Cor = txtCor.Text;
            oPet.Peso = Convert.ToInt32(txtPeso.Text);
            oPet.Altura = Convert.ToInt32(txtAltura.Text);
            oPet.Raca = txtRaca.Text;
            oPet.ACategoria.NomeCategoria = txtCategoria.Text;


            if (this.rdMasculino.Checked == true)
            {
                oPet.Sexo = 'M';
            }
            else
            {
                oPet.Sexo = 'F';
            }
            if (aCtrlPets == null)
            {
                aCtrlPets = new CtrlPets();
            }
            string msg = aCtrlPets.Salvar(oPet);
            if (msg != null)
            {
                MessageBox.Show(msg);
            }
            this.Sair();
        }
        public override void Pesquisar()
        {
            aFrmConCategorias.ShowDialog();
        }

        private void FrmCadPets_Load(object sender, EventArgs e)
        {

        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Pesquisar();
        }
    }
}

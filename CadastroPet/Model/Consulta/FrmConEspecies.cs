using CadastroPet.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CadastroPet.Model.Consulta
{
    public partial class FrmConEspecies : CadastroPet.FrmConsulta
    {
        private CtrlEspecies aCtrlEspecies;
        private FrmCadEspecies aFrmCadEspecies;
        private Especies aEspecie;
        public FrmConEspecies()
        {
            InitializeComponent();
            aCtrlEspecies = new CtrlEspecies();
            aEspecie = new Especies();
        }
        public override void Incluir()
        {
            aFrmCadEspecies.ConhecaObj(aEspecie, aCtrlEspecies);
            aFrmCadEspecies.LimpaTxt();
            aFrmCadEspecies.ShowDialog();

        }
        public override void Alterar()
        {
            aFrmCadEspecies.ConhecaObj(aEspecie, aCtrlEspecies);
            aFrmCadEspecies.LimpaTxt();
            aFrmCadEspecies.CarregaTxt();
            aFrmCadEspecies.ShowDialog();
        }
        public override void Excluir()
        {
            string aux = aFrmCadEspecies.btnSalvar.Text;
            aFrmCadEspecies.btnSalvar.Text = "Deletar";

            aFrmCadEspecies.ConhecaObj(aEspecie, aCtrlEspecies);
            aFrmCadEspecies.LimpaTxt();
            aFrmCadEspecies.BloquearTxt();
            aFrmCadEspecies.CarregaTxt();
            aFrmCadEspecies.ShowDialog();
            aFrmCadEspecies.DesbloquearTxt();
            aFrmCadEspecies.btnSalvar.Text = aux;
        }
        public override void Pesquisar()
        {
        }
        public override void setFrmCadastro(Object obj)
        {
            aFrmCadEspecies = (FrmCadEspecies)obj;
        }



        private void FrmConCategoria_Load(object sender, EventArgs e)
        {

        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            aEspecie = (Especies)obj;
            aCtrlEspecies = (CtrlEspecies)ctrl;
        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {

        }

        private void FrmConEspecies_Load(object sender, EventArgs e)
        {

        }
    }
}

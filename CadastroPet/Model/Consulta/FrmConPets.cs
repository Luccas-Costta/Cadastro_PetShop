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
    public partial class FrmConPets : CadastroPet.FrmConsulta
    {
        private CtrlPets aCtrlPets;
        private FrmCadPets oFrmCadPets;
        private Pets oPet;

        public FrmConPets()
        {
            InitializeComponent();
            aCtrlPets = new CtrlPets();
            oPet = new Pets();
        }
        public override void Incluir()
        {
            oFrmCadPets.ConhecaObj(oPet, aCtrlPets);
            oFrmCadPets.LimpaTxt();
            oFrmCadPets.ShowDialog();
        }
        public override void Alterar()
        {
            oFrmCadPets.ConhecaObj(oPet, aCtrlPets);
            oFrmCadPets.LimpaTxt();
            oFrmCadPets.CarregaTxt();
            oFrmCadPets.ShowDialog();
        }
        public override void Excluir()
        {
            string aux = oFrmCadPets.btnSalvar.Text;
            oFrmCadPets.btnSalvar.Text = "Deletar";

            oFrmCadPets.ConhecaObj(oPet, aCtrlPets);
            oFrmCadPets.LimpaTxt();
            oFrmCadPets.BloquearTxt();
            oFrmCadPets.CarregaTxt();
            oFrmCadPets.ShowDialog();
            oFrmCadPets.DesbloquearTxt();
            oFrmCadPets.btnSalvar.Text = aux;
        }
        public override void Pesquisar()
        {
        }
        public override void setFrmCadastro(Object obj)
        {
            oFrmCadPets = (FrmCadPets)obj;
        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            oPet = (Pets)obj;
            aCtrlPets = (CtrlPets)ctrl;
        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {

        }

        private void FrmConPets_Load(object sender, EventArgs e)
        {

        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {

        }
    }
}

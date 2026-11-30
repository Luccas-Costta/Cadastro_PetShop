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
    public partial class FrmConCategoria : CadastroPet.FrmConsulta
    {
        private CtrlCategorias aCtrlCategorias;
        private FrmCadCategoria oFrmCadCategoria;
        private Categoria aCategoria;
        public FrmConCategoria()
        {
            InitializeComponent();
            aCtrlCategorias = new CtrlCategorias();
            aCategoria = new Categoria();
        }
        public override void Incluir()
        {
            oFrmCadCategoria.ConhecaObj(aCategoria, aCtrlCategorias);
            oFrmCadCategoria.LimpaTxt();
            oFrmCadCategoria.CarregaTxt();
            oFrmCadCategoria.ShowDialog();

        }
        public override void Alterar()
        {
            oFrmCadCategoria.ConhecaObj(aCategoria, aCtrlCategorias);
            oFrmCadCategoria.LimpaTxt();
            oFrmCadCategoria.CarregaTxt();
            oFrmCadCategoria.ShowDialog();
        }
        public override void Excluir()
        {
            string aux = oFrmCadCategoria.btnSalvar.Text;
            oFrmCadCategoria.btnSalvar.Text = "Deletar";

            oFrmCadCategoria.ConhecaObj(aCategoria, aCtrlCategorias);
            oFrmCadCategoria.LimpaTxt();
            oFrmCadCategoria.BloquearTxt();
            oFrmCadCategoria.CarregaTxt();
            oFrmCadCategoria.ShowDialog();
            oFrmCadCategoria.DesbloquearTxt();
            oFrmCadCategoria.btnSalvar.Text = aux;
        }
        public override void Pesquisar()
        {
        }
        public override void setFrmCadastro(Object obj)
        {
            oFrmCadCategoria = (FrmCadCategoria)obj;
        }



        private void FrmConCategoria_Load(object sender, EventArgs e)
        {

        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            aCategoria = (Categoria)obj;
            aCtrlCategorias = (CtrlCategorias)ctrl;
        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {

        }
    }
}

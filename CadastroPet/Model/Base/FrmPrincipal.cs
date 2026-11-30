using CadastroPet.Controller;
using CadastroPet.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CadastroPet
{
    public partial class FrmPrincipal : Form
    {
        private Interfaces aInter;
        private Pets oPet;
        private Categoria aCategoria;
        private Especies aEspecie;

        private CtrlCategorias aCtrlCategorias;
        private CtrlEspecies aCtrlEspecies;
        private CtrlPets aCtrlPets;
        public FrmPrincipal()
        {
            InitializeComponent();
            aInter = new Interfaces();
            oPet = new Pets();
            aCategoria = new Categoria();
            aEspecie = new Especies();
            aCtrlCategorias = new CtrlCategorias();
            aCtrlEspecies = new CtrlEspecies();
            aCtrlPets = new CtrlPets();
        }

        private void lançamentosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void outrosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sair();
        }
        public void Sair()
        {
            Close();
        }

        private void petsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            aInter.PecaPet(oPet, aCtrlPets);
        }

        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            aInter.PecaCategoria(aCategoria, aCtrlCategorias);
        }

        private void especiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            aInter.PecaEspecie(aEspecie, aCtrlEspecies);
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }
    }
}

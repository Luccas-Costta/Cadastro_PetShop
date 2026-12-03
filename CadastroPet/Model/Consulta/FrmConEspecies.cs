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
            btnPesquisar.Click += (s, e) => Pesquisar();
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
        }
        public override void Incluir()
        {
            aFrmCadEspecies.ConhecaObj(aEspecie, aCtrlEspecies);
            aFrmCadEspecies.LimpaTxt();
            aFrmCadEspecies.ShowDialog();
            CarregaListView();

        }
        public override void Alterar()
        {
            aFrmCadEspecies.ConhecaObj(aEspecie, aCtrlEspecies);
            aFrmCadEspecies.LimpaTxt();
            aFrmCadEspecies.CarregaTxt();
            aFrmCadEspecies.ShowDialog();
            CarregaListView();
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
            CarregaListView();
        }
        public override void Pesquisar()
        {
            CarregaListView();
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
            CarregaListView();
        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {

        }

        private void FrmConEspecies_Load(object sender, EventArgs e)
        {
            ConfigurarListView();
            CarregaListView();
        }

        private void ConfigurarListView()
        {
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.MultiSelect = false;
            listView1.Columns.Clear();
            listView1.Columns.Add("Código", 60);
            listView1.Columns.Add("Espécie", 220);
            listView1.Columns.Add("Doméstico", 90);
        }

        public void CarregaListView()
        {
            listView1.Items.Clear();
            try
            {
                List<object> lista = aCtrlEspecies.Pesquisar(null);
                if (lista == null) return;

                string filtro = txtCodigo.Text.Trim();
                listView1.BeginUpdate();
                foreach (object o in lista)
                {
                    Especies esp = (Especies)o;
                    if (filtro != "" && esp.Codigo.ToString() != filtro) continue;
                    ListViewItem item = new ListViewItem(esp.Codigo.ToString());
                    item.SubItems.Add(esp.NomeEspecie);
                    item.SubItems.Add(esp.Domestico ? "Sim" : "Não");
                    item.Tag = esp;
                    listView1.Items.Add(item);
                }
                listView1.EndUpdate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar as espécies: " + ex.Message);
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            Especies sel = (Especies)listView1.SelectedItems[0].Tag;
            aEspecie.Codigo = sel.Codigo;
            aEspecie.NomeEspecie = sel.NomeEspecie;
            aEspecie.Domestico = sel.Domestico;
        }
    }
}

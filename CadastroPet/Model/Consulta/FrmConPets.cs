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
            btnPesquisar.Click += (s, e) => Pesquisar();
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            Pets sel = (Pets)listView1.SelectedItems[0].Tag;
            oPet.Codigo = sel.Codigo;
            oPet.NomePet = sel.NomePet;
            oPet.Nascimento = sel.Nascimento;
            oPet.Sexo = sel.Sexo;
            oPet.Raca = sel.Raca;
            oPet.Cor = sel.Cor;
            oPet.Peso = sel.Peso;
            oPet.Altura = sel.Altura;
            oPet.Mae = sel.Mae;
            oPet.ACategoria = sel.ACategoria;
        }
        public override void Incluir()
        {
            oFrmCadPets.ConhecaObj(oPet, aCtrlPets);
            oFrmCadPets.LimpaTxt();
            oFrmCadPets.ShowDialog();
            CarregaListView();
        }
        public override void Alterar()
        {
            oFrmCadPets.ConhecaObj(oPet, aCtrlPets);
            oFrmCadPets.LimpaTxt();
            oFrmCadPets.CarregaTxt();
            oFrmCadPets.ShowDialog();
            CarregaListView();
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
            CarregaListView();
        }
        public override void Pesquisar()
        {
            CarregaListView();
        }
        public override void setFrmCadastro(Object obj)
        {
            oFrmCadPets = (FrmCadPets)obj;
        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            oPet = (Pets)obj;
            aCtrlPets = (CtrlPets)ctrl;
            CarregaListView();
        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {

        }

        private void FrmConPets_Load(object sender, EventArgs e)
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
            listView1.Columns.Add("Nome", 120);
            listView1.Columns.Add("Espécie", 90);
            listView1.Columns.Add("Categoria", 100);
            listView1.Columns.Add("Nascimento", 85);
            listView1.Columns.Add("Sexo", 45);
            listView1.Columns.Add("Raça", 90);
            listView1.Columns.Add("Cor", 70);
            listView1.Columns.Add("Peso", 55);
            listView1.Columns.Add("Altura", 55);
            listView1.Columns.Add("Mãe", 90);
        }

        public void CarregaListView()
        {
            listView1.Items.Clear();
            try
            {
                List<object> lista = aCtrlPets.Pesquisar(null);
                if (lista == null) return;

                listView1.BeginUpdate();
                string filtro = txtCodigo.Text.Trim();
                foreach (object o in lista)
                {
                    Pets p = (Pets)o;
                    if (filtro != "" && p.Codigo.ToString() != filtro) continue;
                    ListViewItem item = new ListViewItem(p.Codigo.ToString());
                    item.SubItems.Add(p.NomePet);
                    item.SubItems.Add(p.ACategoria.AEspecie != null ? p.ACategoria.AEspecie.NomeEspecie : "");
                    item.SubItems.Add(p.ACategoria.NomeCategoria);
                    item.SubItems.Add(p.Nascimento);
                    item.SubItems.Add(p.Sexo.ToString());
                    item.SubItems.Add(p.Raca);
                    item.SubItems.Add(p.Cor);
                    item.SubItems.Add(p.Peso.ToString("0.##"));
                    item.SubItems.Add(p.Altura.ToString("0.##"));
                    item.SubItems.Add(p.Mae);
                    item.Tag = p;
                    listView1.Items.Add(item);
                }
                listView1.EndUpdate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar os pets: " + ex.Message);
            }
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {

        }
    }
}

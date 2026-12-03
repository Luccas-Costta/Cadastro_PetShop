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
            btnPesquisar.Click += (s, e) => Pesquisar();
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
        }
        public override void Incluir()
        {
            oFrmCadCategoria.ConhecaObj(aCategoria, aCtrlCategorias);
            oFrmCadCategoria.LimpaTxt();
            oFrmCadCategoria.CarregaTxt();
            oFrmCadCategoria.ShowDialog();
            CarregaListView();

        }
        public override void Alterar()
        {
            oFrmCadCategoria.ConhecaObj(aCategoria, aCtrlCategorias);
            oFrmCadCategoria.LimpaTxt();
            oFrmCadCategoria.CarregaTxt();
            oFrmCadCategoria.ShowDialog();
            CarregaListView();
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
            CarregaListView();
        }
        public override void Pesquisar()
        {
            CarregaListView();
        }
        public override void setFrmCadastro(Object obj)
        {
            oFrmCadCategoria = (FrmCadCategoria)obj;
        }



        private void FrmConCategoria_Load(object sender, EventArgs e)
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
            listView1.Columns.Add("Categoria", 180);
            listView1.Columns.Add("Espécie", 150);
            listView1.Columns.Add("Peso médio", 90);
            listView1.Columns.Add("Altura média", 90);
        }

        public void CarregaListView()
        {
            listView1.Items.Clear();
            try
            {
                List<object> lista = aCtrlCategorias.Pesquisar(null);
                if (lista == null) return;

                string filtro = txtCodigo.Text.Trim();
                listView1.BeginUpdate();
                foreach (object o in lista)
                {
                    Categoria c = (Categoria)o;
                    if (filtro != "" && c.Codigo.ToString() != filtro) continue;
                    ListViewItem item = new ListViewItem(c.Codigo.ToString());
                    item.SubItems.Add(c.NomeCategoria);
                    item.SubItems.Add(c.AEspecie != null ? c.AEspecie.NomeEspecie : "");
                    item.SubItems.Add(c.PesoMedio.ToString("0.##"));
                    item.SubItems.Add(c.AlturaMedia.ToString("0.##"));
                    item.Tag = c;
                    listView1.Items.Add(item);
                }
                listView1.EndUpdate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar as categorias: " + ex.Message);
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            Categoria sel = (Categoria)listView1.SelectedItems[0].Tag;
            aCategoria.Codigo = sel.Codigo;
            aCategoria.NomeCategoria = sel.NomeCategoria;
            aCategoria.PesoMedio = sel.PesoMedio;
            aCategoria.AlturaMedia = sel.AlturaMedia;
            aCategoria.AEspecie = sel.AEspecie;
        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            aCategoria = (Categoria)obj;
            aCtrlCategorias = (CtrlCategorias)ctrl;
            CarregaListView();
        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {

        }
    }
}

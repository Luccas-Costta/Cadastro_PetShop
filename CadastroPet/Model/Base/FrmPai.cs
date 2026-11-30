using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CadastroPet
{
    public partial class FrmPai : Form
    {
        public FrmPai()
        {
            InitializeComponent();
        }
        public virtual void ConhecaObj(object obj, object ctrl)
        {

        }
        public void Sair()
        {
            Close();
        }
        private void btnSair_Click(object sender, EventArgs e)
        {
            Sair();
        }

        private void FrmPai_Load(object sender, EventArgs e)
        {

        }
    }
}

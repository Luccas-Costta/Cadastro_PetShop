using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPet.Controller
{
    internal class CtrlPets : Controller
    {
        public CtrlCategorias aCtrlCategorias;
        public override string Salvar(object obj)
        {
            return new DaoPets().Salvar(obj);
        }
        public override string CarregaObj(object obj)
        {
            return new DaoPets().CarregaObj(obj);
        }
        public override string Excluir(object obj)
        {
            return new DaoPets().Excluir(obj);
        }
        public override List<Object> Pesquisar(object obj)
        {
            return new DaoPets().Pesquisar(obj);
        }
        public CtrlCategorias ACtrlCategorias
        {
            get => aCtrlCategorias;
            set => aCtrlCategorias = value;
        }
    }
}

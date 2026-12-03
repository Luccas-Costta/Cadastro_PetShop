using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPet.Controller
{
    internal class CtrlCategorias : Controller
    {
        private CtrlPets aCtrlPets;
        public override string Salvar(object obj)
        {
            return new DaoCategoria().Salvar(obj);
        }
        public override string CarregaObj(object obj)
        {
            return new DaoCategoria().CarregaObj(obj);
        }
        public override string Excluir(object obj)
        {
            return new DaoCategoria().Excluir(obj);
        }
        public override List<Object> Pesquisar(object obj)
        {
            return new DaoCategoria().Pesquisar(obj);
        }
        public CtrlPets ACtrlPets
        {
            get => aCtrlPets;
            set => aCtrlPets = value;
        }

    }
}

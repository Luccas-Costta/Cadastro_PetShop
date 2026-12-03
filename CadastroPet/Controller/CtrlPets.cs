using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPet.Controller
{
    internal class CtrlPets : Controller
    {
        public override string Salvar(object obj)
        {
            return null;
        }
        public override string CarregaObj(object obj)
        {
            return null;
        }
        public override string Excluir(object obj)
        {
            return null;
        }
        public override List<Object> Pesquisar(object obj)
        {
            return new DaoPets().Pesquisar(obj);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPet.Controller
{
    internal class CtrlEspecies : Controller
    {
        public override string Salvar(object obj)
        {
            return new DaoEspecies().Salvar(obj);
        }
        public override string CarregaObj(object obj)
        {
            return new DaoEspecies().CarregaObj(obj);
        }
        public override string Excluir(object obj)
        {
            return new DaoEspecies().Excluir(obj);
        }
        public override List<Object> Pesquisar(object obj)
        {
            return new DaoEspecies().Pesquisar(obj);
        }


    }
}



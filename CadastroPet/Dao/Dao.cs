using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPet
{
    internal abstract class Dao
    {
        public abstract string Salvar(object obj);
        public abstract string CarregaObj(object obj);
        public abstract string Excluir(object obj);
        public abstract List<Object> Pesquisar(object obj);

    }
}

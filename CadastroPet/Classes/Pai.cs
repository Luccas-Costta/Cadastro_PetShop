using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPet
{
    internal class Pai
    {
        protected int codigo;
        protected int codigoUsuario;
        protected DateTime dataCadastro;
        protected DateTime ultimaAtualizacao;

        public Pai()
        {
            codigo = 0;
            codigoUsuario = 0;
            dataCadastro = DateTime.Now;
            ultimaAtualizacao = DateTime.Now;
        }
        public Pai(int codigo, int codigoUsuario, DateTime dataCadstro, DateTime ultimaAtualizacao)
        {
            this.codigo = codigo;
            this.codigoUsuario = codigoUsuario;
            this.dataCadastro = dataCadstro;
            this.ultimaAtualizacao = ultimaAtualizacao;
        }
        public virtual Pai Clone()
        {
            return new Pai(codigo, codigoUsuario, dataCadastro, ultimaAtualizacao);
        }
        public int Codigo
        {
            get => codigo;
            set => codigo = value;
        }
        public int CodigoUsuario
        {
            get => codigoUsuario;
            set => codigoUsuario = value;
        }
        public DateTime DataCadastro
        {
            get => dataCadastro;
            set => dataCadastro = value;
        }
        public DateTime UltimaAtualizacao
        {
            get => ultimaAtualizacao;
            set => ultimaAtualizacao = value;
        }

    }
}

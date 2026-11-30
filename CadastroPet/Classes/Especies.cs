using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPet
{
    internal class Especies : Pai
    {
        protected string nomeEspecie;
        protected bool domestico;
        public Especies() : base()
        {
            nomeEspecie = "";
            domestico = false;
        }
        public Especies(int codigo, int codigoUsuario, DateTime dataCadastro, DateTime UltimaAtualizacao, string nomeEspecie, bool domestico) : base(codigo, codigoUsuario, dataCadastro, UltimaAtualizacao)
        {
            this.nomeEspecie = nomeEspecie;
            this.domestico = domestico; 
        }
        public new Especies Clone()
        {
            return new Especies(codigo, codigoUsuario, dataCadastro, ultimaAtualizacao, nomeEspecie, domestico);
        }
        public string NomeEspecie
        {
            get => nomeEspecie;
            set => nomeEspecie = value;
        }
        public bool Domestico
        {
            get => domestico;
            set => domestico = value;
        }

    }

}

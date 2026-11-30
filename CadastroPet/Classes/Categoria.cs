using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPet
{
    internal class Categoria : Pai
    {
        protected string nomeCategoria;
        protected float pesoMedio;
        protected float alturaMedia;
        protected Especies aEspecie;

        public Categoria() : base ()
        {
            nomeCategoria = "";
            pesoMedio = 0;
            alturaMedia = 0;
            aEspecie = new Especies();
        }
        public Categoria(int codigo, int codigoUsuario, DateTime dataCadastro, DateTime ultimaAtualizacao, string nomeCategoria, float pesoMedio, float alturaMedia, Especies aEspecie) : base(codigo, codigoUsuario, dataCadastro, ultimaAtualizacao)
        {

            this.nomeCategoria = nomeCategoria;
            this.pesoMedio = pesoMedio;
            this.alturaMedia = alturaMedia;
            this.aEspecie = aEspecie;
        }
        public new Categoria Clone()
        {
            return new Categoria(codigo, codigoUsuario, dataCadastro, ultimaAtualizacao, nomeCategoria, pesoMedio, alturaMedia, aEspecie);
        }
        public string NomeCategoria
        {
            get => nomeCategoria;
            set => nomeCategoria = value;
        }
        public float PesoMedio
        {
            get => pesoMedio;
            set => pesoMedio = value;
        }
        public float AlturaMedia
        {
            get => alturaMedia;
            set => alturaMedia = value;
        }
        public Especies AEspecie
        {
            get => aEspecie;
            set => aEspecie = value;
        }
    }
}

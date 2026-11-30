using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPet
{
    internal class Pets : Pai
    {
        protected string nomePet;
        protected string nascimento;
        protected char sexo;
        protected string raca;
        protected string cor;
        protected double peso;
        protected double altura;
        protected string mae;
        protected Categoria aCategoria;

        public Pets() : base()
        {
            nomePet = "";
            nascimento = "";
            sexo = ' ';
            raca = "";
            cor = "";
            peso = 0;
            altura = 0;
            mae = "";
            aCategoria = new Categoria();
        }
        public Pets(int codigo, int codigoUsuario, DateTime dataCadastro, DateTime ultimaAtualizacao, string nomePet, string nascimento, char sexo, string raca, string cor, double peso, double altura, string mae, Categoria aCategoria)
        {
            this.nomePet = nomePet;
            this.nascimento = nascimento;
            this.sexo = sexo;
            this.raca = raca;
            this.cor = cor;
            this.peso = peso;
            this.altura = altura;
            this.mae = mae;
            this.aCategoria = aCategoria;
        }
        public new Pets Clone()
        {
            return new Pets(codigo, codigoUsuario, dataCadastro, ultimaAtualizacao, nomePet, nascimento, sexo, raca, cor, peso, altura, mae, aCategoria);
        }
        public string NomePet
        {
            get => nomePet;
            set => nomePet = value;
        }
        public string Nascimento
        {
            get => nascimento;
            set => nascimento = value;
        }
        public char Sexo
        {
            get => sexo;
            set => sexo = value;
        }
        public string Raca
        {
            get => raca;
            set => raca = value;
        }
        public string Cor
        {
            get => cor;
            set => cor = value;
        }
        public double Peso
        {
            get => peso;
            set => peso = value;
        }
        public double Altura
        {
            get => altura;
            set => altura = value;
        }
        public string Mae
        {
            get => mae;
            set => mae = value;
        }
        public Categoria ACategoria
        {
            get => aCategoria;
            set => aCategoria = value;
        }


    }
}

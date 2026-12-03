using CadastroPet.Controller;
using CadastroPet.Model;
using CadastroPet.Model.Consulta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPet.Classes
{
    internal class Interfaces
    {
        protected FrmCadCategoria oFrmCadCategoria;
        protected FrmCadEspecies oFrmCadEspecies;
        protected FrmCadPets oFrmCadPets;
        protected FrmConCategoria oFrmConCategoria;
        protected FrmConEspecies oFrmConEspecies;
        protected FrmConPets oFrmConPets;

        public Interfaces()
        {
            oFrmCadCategoria = new FrmCadCategoria();
            oFrmCadEspecies = new FrmCadEspecies();
            oFrmCadPets = new FrmCadPets();
            oFrmConCategoria = new FrmConCategoria();
            oFrmConEspecies = new FrmConEspecies();
            oFrmConPets = new FrmConPets();

            oFrmConCategoria.setFrmCadastro(oFrmCadCategoria);
            oFrmConEspecies.setFrmCadastro(oFrmCadEspecies);
            oFrmConPets.setFrmCadastro(oFrmCadPets);

            oFrmCadCategoria.setFrmConsulta(oFrmConEspecies);
            oFrmCadPets.setFrmConsulta(oFrmConCategoria);
        }
        public void PecaCategoria(object obj, object ctrl)
        {
            oFrmConCategoria.ConhecaObj(obj, ctrl);
            oFrmConCategoria.ShowDialog();
        }
        public void PecaEspecie(object obj, object ctrl)
        {
            oFrmConEspecies.ConhecaObj(obj, ctrl);
            oFrmConEspecies.ShowDialog();
        }
        public void PecaPet(object obj, object ctrl)
        {
            oFrmConPets.ConhecaObj(obj, ctrl);
            oFrmConPets.ShowDialog();
        }

    }
}

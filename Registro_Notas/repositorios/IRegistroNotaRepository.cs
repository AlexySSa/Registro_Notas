using System.Collections.Generic;
using Registro_Notas.Clases;

namespace Registro_Notas.Repositorios
{
    public interface IRegistroNotaRepository
    {
        IEnumerable<RegistroNota> GetAll();
        RegistroNota GetById(int id);
        object Insert(RegistroNota entity);  // 🔥 aquí cambiamos a object
        int Update(RegistroNota entity);
        int Delete(int id);
    }
}

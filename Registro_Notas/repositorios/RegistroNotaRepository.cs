using System.Collections.Generic;
using System.Linq;
using RepoDb;
using Registro_Notas.Clases;
using Registro_Notas.UoW;

namespace Registro_Notas.Repositorios
{
    public class RegistroNotaRepository : IRegistroNotaRepository
    {
        private readonly UnitOfWork _uow;
        public RegistroNotaRepository(UnitOfWork uow)
        {
            _uow = uow;
        }

        public IEnumerable<RegistroNota> GetAll()
        {
            return _uow.Connection.QueryAll<RegistroNota>(transaction: _uow.Transaction);
        }

        public RegistroNota GetById(int id)
        {
            return _uow.Connection.Query<RegistroNota>(e => e.Id == id, transaction: _uow.Transaction).FirstOrDefault();
        }

        // RepoDB devuelve object → por eso usamos object en la interfaz también ✅
        public object Insert(RegistroNota entity)
        {
            return _uow.Connection.Insert(entity, transaction: _uow.Transaction);
        }

        public int Update(RegistroNota entity)
        {
            return _uow.Connection.Update(entity, transaction: _uow.Transaction);
        }

        public int Delete(int id)
        {
            return _uow.Connection.Delete<RegistroNota>(id, transaction: _uow.Transaction);
        }
    }
}

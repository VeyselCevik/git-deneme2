using BusinesLayer.Abstract;
using DataAccessLayer.Abstract;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Concrete
{
    public class WriterMnager : IWriterService
    {
        IWriterDal _writerDal;

        public WriterMnager(IWriterDal writerDal)
        {
            _writerDal = writerDal;
        }

        public Writer GetBywriter(string Surname, string pasword)
        {
             return _writerDal.Get(x=>x.WriterMail==Surname && x.WriterPasword==pasword);
        }

        public Writer GetWriterById(int id)
        {
            return _writerDal.Get(x => x.WriterID == id);
        }

        public List<Writer> GetWriterList()
        {
            return _writerDal.list();
        }

        public void WriteAdd(Writer WriterServiceAdd)
        {
            _writerDal.Insert(WriterServiceAdd);
        }

        public void WriterDelete(Writer WriterServiceDelete)
        {
            _writerDal.Insert(WriterServiceDelete);
        }

        public void WriterUpdate(Writer WriterServiceUpdate)
        {
            _writerDal.Update(WriterServiceUpdate);
        }
    }
}

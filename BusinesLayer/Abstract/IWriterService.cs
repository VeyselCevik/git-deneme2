using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Abstract
{
    public interface IWriterService
    {
        List<Writer> GetWriterList();
        void WriteAdd(Writer WriterServiceAdd);
        void WriterDelete(Writer WriterServiceDelete);
        void WriterUpdate(Writer WriterServiceUpdate);
        Writer GetWriterById(int id);
        Writer GetBywriter(string Surname, string pasword);

    }
}
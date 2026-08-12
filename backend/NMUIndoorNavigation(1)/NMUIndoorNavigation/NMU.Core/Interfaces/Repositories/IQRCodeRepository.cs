using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.Entities;

namespace NMU.Core.Interfaces.Repositories
{
    public interface IQRCodeRepository
    {
       Task<QRCode?> GetByCodeAsync(string code);
    }
}

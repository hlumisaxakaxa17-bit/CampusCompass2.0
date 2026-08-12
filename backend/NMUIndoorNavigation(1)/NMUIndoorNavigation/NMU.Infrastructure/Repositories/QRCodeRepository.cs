using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

using NMU.Core.Entities;

using NMU.Core.Interfaces.Repositories;

using NMU.Infrastructure.Data;



namespace NMU.Infrastructure.Repositories;



public class QRCodeRepository : IQRCodeRepository

{

    private readonly ApplicationDbContext _context;



    public QRCodeRepository(ApplicationDbContext context)

    {

        _context = context;

    }



    public async Task<QRCode?> GetByCodeAsync(string code)

    {

        return await _context.QRCodes

            .Include(q => q.NavigationNode)

            .FirstOrDefaultAsync(q => q.Code == code);

    }

}

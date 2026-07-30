using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.Entities;
using NMU.Core.Interfaces.Repositories;
using NMU.Core.Interfaces.Services;

namespace NMU.Application.Services;

public class QRCodeService : IQRCodeService
{
    private readonly IQRCodeRepository _repository;

    public QRCodeService(IQRCodeRepository repository)
    {
        _repository = repository;
    }

    public async Task<QRCode?> ScanAsync(string code)
    {
        return await _repository.GetByCodeAsync(code);
    }
    public async Task<NavigationNode?> GetCurrentLocationAsync(string code)
    {
        var qr = await _repository.GetByCodeAsync(code);

        return qr?.NavigationNode;
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.Entities;

namespace NMU.Core.Interfaces.Services;

public interface IQRCodeService
{
    Task<QRCode?> ScanAsync(string code);
    Task<NavigationNode?> GetCurrentLocationAsync(string code);
}

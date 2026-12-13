using TecnoFixBack.DTOs;

namespace TecnoFixBack.Interfaces;

public interface IAuthService
{
    Task<string> RegisterClientAsync(RegisterClientDto dto);
    Task<string> RegisterTechnicianAsync(RegisterTechnicianDto dto);
}


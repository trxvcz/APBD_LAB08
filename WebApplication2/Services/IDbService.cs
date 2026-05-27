using WebApplication2.DTOs;

namespace WebApplication2.Services;

public interface IDbService
{
    public Task<List<PatientDto>> getAllPatients(string? likely);
    Task<AddedBedDto> UpdatePatient(string pesel, UpdateBedAssigmentsDto patient);
}
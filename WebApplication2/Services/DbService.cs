using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.DTOs;
using WebApplication2.Exceptions;
using WebApplication2.Models;

namespace WebApplication2.Services;

public class DbService : IDbService
{
    private readonly ApbdContext _context;

    public DbService(ApbdContext context)
    {
        _context = context;
    }

    public async Task<List<PatientDto>> getAllPatients(string? likely)
    {
        var patientsList = await _context.Patients
            .Select(p => new PatientDto
            {
                Pesel = p.Pesel,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Age = p.Age,
                Sex = p.Sex ? "Male" : "Female", 
        
                Admissions = p.Admissions.Select(a => new AdmissionDto
                {
                    Id = a.Id,
                    AdmissionDate = a.AdmissionDate,
                    DischargeDate = a.DischargeDate,
                    Ward = new WardDto
                    {
                        Id = a.Ward.Id,
                        Name = a.Ward.Name,
                        Description = a.Ward.Description
                    }
                }).ToList(),
        
                BedAssigmentsDtos = p.BedAssignments.Select(ba => new BedAssigmentsDto
                {
                    Id = ba.Id,
                    From = ba.From,
                    To = ba.To,
                    Bed = new BedDto
                    {
                        Id = ba.Bed.Id,
                        BedType = new BedTypeDto
                        {
                            Id = ba.Bed.BedType.Id,
                            Name = ba.Bed.BedType.Name,
                            Description = ba.Bed.BedType.Description
                        },
                        Room = new RoomDto
                        {
                            RoomId = ba.Bed.Room.Id,
                            HasTv = ba.Bed.Room.HasTv,
                            Ward = new WardDto
                            {
                                Id = ba.Bed.Room.Ward.Id,
                                Name = ba.Bed.Room.Ward.Name,
                                Description = ba.Bed.Room.Ward.Description
                            }
                        }
                    }
                }).ToList()
            })
            .ToListAsync();
        return patientsList;
    }

    public async Task<AddedBedDto> UpdatePatient(string pesel,UpdateBedAssigmentsDto request)
    {
        var patientExists = await _context.Patients.AnyAsync(p => p.Pesel == pesel);
        if (!patientExists)
        {
            throw new NotFoundException($"Pacjent o numerze PESEL {pesel} nie istnieje w bazie.");
        }

        var wardExists = await _context.Wards.AnyAsync(w => w.Name == request.Ward);
        if (!wardExists)
        {
            throw new NotFoundException($"Oddział o nazwie '{request.Ward}' nie został znaleziony." );
        }

        var bedTypeExists = await _context.BedTypes.AnyAsync(bt => bt.Name == request.BedType);
        if (!bedTypeExists)
        {
            throw new NotFoundException( $"Typ łóżka '{request.BedType}' nie został znaleziony w systemie." );
        }

        
        var availableBed = await _context.Beds
            .Include(b => b.Room)
                .ThenInclude(r => r.Ward)
            .Include(b => b.BedType)
            .Where(b => b.Room.Ward.Name == request.Ward && b.BedType.Name == request.BedType)
            .Where(b => !b.BedAssignments.Any(ba => 
                ba.From < (request.To ?? DateTime.MaxValue) && 
                (ba.To ?? DateTime.MaxValue) > request.From
            ))
            .FirstOrDefaultAsync();
        
        if (availableBed == null)
        {
           throw new NotFoundException($"Brak wolnego łóżka typu '{request.BedType}' na oddziale '{request.Ward}' we wskazanym okresie.");
        }

        var newAssignment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId = availableBed.Id,
            From = request.From,
            To = request.To
        };

        _context.BedAssignments.Add(newAssignment);
        await _context.SaveChangesAsync();


        return new AddedBedDto()
        {
            Msg = "łózko dodane",
            Id = availableBed.Id,
        };
    }

}
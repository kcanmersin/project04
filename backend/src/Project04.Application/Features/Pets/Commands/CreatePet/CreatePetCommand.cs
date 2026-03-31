using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;
using Project04.Application.Features.Pets.DTOs;
using Project04.Domain.Entities;
using Project04.Domain.Enums;
using Project04.Domain.Interfaces;

namespace Project04.Application.Features.Pets.Commands.CreatePet;

public record CreatePetCommand(Guid TemplateId, string Name) : IRequest<Result<PetDto>>;

public class CreatePetCommandValidator : AbstractValidator<CreatePetCommand>
{
    public CreatePetCommandValidator()
    {
        RuleFor(x => x.TemplateId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
    }
}

public class CreatePetCommandHandler : IRequestHandler<CreatePetCommand, Result<PetDto>>
{
    private readonly IGenericRepository<Pet> _petRepo;
    private readonly IGenericRepository<PetTemplate> _templateRepo;
    private readonly IGenericRepository<Couple> _coupleRepo;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePetCommandHandler(
        IGenericRepository<Pet> petRepo,
        IGenericRepository<PetTemplate> templateRepo,
        IGenericRepository<Couple> coupleRepo,
        ICurrentUserService currentUser,
        IUnitOfWork unitOfWork)
    {
        _petRepo = petRepo;
        _templateRepo = templateRepo;
        _coupleRepo = coupleRepo;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PetDto>> Handle(CreatePetCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId == null)
            return Result<PetDto>.Unauthorized();

        var userId = _currentUser.UserId.Value;

        // Kullanicinin cifti var mi? Yoksa otomatik olustur
        var couple = await _coupleRepo.Query()
            .Include(c => c.Pet)
            .FirstOrDefaultAsync(c =>
                (c.CreatorId == userId || c.PartnerId == userId)
                && c.Status != CoupleStatus.Dissolved, cancellationToken);

        if (couple != null && couple.Pet != null)
            return Result<PetDto>.Failure("Zaten bir hayvaniniz var.");

        if (couple == null)
        {
            // Cifti yoksa otomatik olustur (solo oyuncu)
            string code;
            do
            {
                code = GenerateCode();
            } while (await _coupleRepo.Query().AnyAsync(c => c.InviteCode == code, cancellationToken));

            couple = new Couple
            {
                CreatorId = userId,
                InviteCode = code,
                Status = CoupleStatus.Waiting
            };
            await _coupleRepo.AddAsync(couple, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var template = await _templateRepo.Query()
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == request.TemplateId, cancellationToken);

        if (template == null)
            return Result<PetDto>.NotFound("Hayvan sablonu bulunamadi.");

        var pet = new Pet
        {
            CoupleId = couple.Id,
            TemplateId = request.TemplateId,
            Name = request.Name,
            Hunger = 100,
            Happiness = 100,
            Cleanliness = 100,
            Health = 100
        };

        await _petRepo.AddAsync(pet, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = new PetDto(
            pet.Id, pet.Name,
            pet.Hunger, pet.Happiness, pet.Cleanliness, pet.Health,
            template.Name, template.ImageUrl,
            template.Category.Name, template.Category.Icon,
            pet.CreatedAt, pet.LastFedAt, pet.LastCleanedAt, pet.LastPlayedAt,
            pet.Hunger < 30 || pet.Happiness < 30 || pet.Cleanliness < 30);

        return Result<PetDto>.Created(dto);
    }

    private static string GenerateCode()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var random = new Random();
        return new string(Enumerable.Range(0, 6).Select(_ => chars[random.Next(chars.Length)]).ToArray());
    }
}

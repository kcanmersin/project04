using FluentValidation;
using MediatR;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;

namespace Project04.Application.Features.Auth.Commands.ForgotPassword;

public record ForgotPasswordCommand(string Email) : IRequest<Result<bool>>;

public class ForgotPasswordCommandValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, Result<bool>>
{
    private readonly IIdentityService _identityService;
    private readonly IEmailService _emailService;

    public ForgotPasswordCommandHandler(IIdentityService identityService, IEmailService emailService)
    {
        _identityService = identityService;
        _emailService = emailService;
    }

    public async Task<Result<bool>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var tokenResult = await _identityService.GeneratePasswordResetTokenAsync(request.Email);
        if (!tokenResult.IsSuccess)
            return Result<bool>.Success(true);

        await _emailService.SendPasswordResetEmailAsync(request.Email, tokenResult.Data!);
        return Result<bool>.Success(true);
    }
}

using FluentValidation;
using Watchlist.API.Contracts;
using static Watchlist.API.Contracts.ContractDto;

namespace Watchlist.API.Validation;

public class AddWatchlistItemRequestValidator : AbstractValidator<AddWatchlistItemRequest>
{
    public AddWatchlistItemRequestValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.ImdbId).NotEmpty(); 
    }
}

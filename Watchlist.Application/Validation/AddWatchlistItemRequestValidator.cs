using FluentValidation;
using Watchlist.Application.DTOs;

namespace Watchlist.Application.Validation
{
    public class AddWatchlistItemRequestValidator : AbstractValidator<AddWatchlistItemRequest>
    {
        public AddWatchlistItemRequestValidator()
        {
            RuleFor(x => x.UserId).NotEmpty();
            RuleFor(x => x.ImdbId).NotEmpty();
        }
    }
}

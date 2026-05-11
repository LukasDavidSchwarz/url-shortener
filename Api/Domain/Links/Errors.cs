using Domain.Shared;

namespace Domain.Links;

public record LinkIsAlreadyPresentError() : Error(409);
public record NoMatchingLinkForSlugError() : Error(404);
public record LinkIsDeactivatedError() : Error(410);
public record LinkExpiredError() : Error(410);

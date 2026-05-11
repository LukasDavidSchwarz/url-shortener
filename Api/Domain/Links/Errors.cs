using Domain.Shared;

namespace Domain.Links;

public record LinkIsAlreadyPresentError() : Error(409,
    "Link Already Present",
    "A link with the same slug already exists.");

public record NoMatchingLinkForSlugError() : Error(404,
    "Link Not Found",
    "No link was found for the provided slug.");

public record LinkIsDeactivatedError() : Error(410,
    "Link Deactivated",
    "The requested link has been deactivated.");

public record LinkExpiredError() : Error(410,
    "Link Expired", 
    "The requested link has expired.");

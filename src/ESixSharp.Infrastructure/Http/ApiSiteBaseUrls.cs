using ESixSharp.Domain.Enums;

namespace ESixSharp.Infrastructure.Http;

public static class ApiSiteBaseUrls
{
    public const string Safe = "https://e926.net";
    public const string UnsafeNsfw = "https://e621.net";

    public static string For(ApiSiteVariant apiSiteVariant)
    {
        return apiSiteVariant switch
        {
            ApiSiteVariant.Safe => Safe,
            ApiSiteVariant.UnsafeNsfw => UnsafeNsfw,
            _ => UnsafeNsfw
        };
    }
}
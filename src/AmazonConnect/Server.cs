using AmazonConnect.Core.Models;
using AmazonConnect.Servers;

namespace AmazonConnect;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonConnectServiceApplicationsApi(string path) =>
        _options.DefaultAmazonConnectServiceApplicationsApi.Resolve(_environment, path);
    internal UrlTemplate Secondary(string path) => _options.Secondary.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonConnectServiceCampaignsApi(string path) =>
        _options.DefaultAmazonConnectServiceCampaignsApi.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonConnectServiceCaseRulesApi(string path) =>
        _options.DefaultAmazonConnectServiceCaseRulesApi.Resolve(_environment, path);
    internal UrlTemplate Tertiary(string path) => _options.Tertiary.Resolve(_environment, path);
    internal UrlTemplate TertiaryAmazonConnectServiceOperationsApi(string path) =>
        _options.TertiaryAmazonConnectServiceOperationsApi.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonConnectServiceParticipantApi(string path) =>
        _options.DefaultAmazonConnectServiceParticipantApi.Resolve(_environment, path);
}

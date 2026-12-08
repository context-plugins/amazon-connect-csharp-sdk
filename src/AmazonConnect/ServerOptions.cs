using AmazonConnect.Servers;

namespace AmazonConnect;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAmazonConnectServiceApplicationsApiOptions DefaultAmazonConnectServiceApplicationsApi { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
    public DefaultAmazonConnectServiceCampaignsApiOptions DefaultAmazonConnectServiceCampaignsApi { get; set; } = new();
    public DefaultAmazonConnectServiceCaseRulesApiOptions DefaultAmazonConnectServiceCaseRulesApi { get; set; } = new();
    public TertiaryOptions Tertiary { get; set; } = new();
    public TertiaryAmazonConnectServiceOperationsApiOptions TertiaryAmazonConnectServiceOperationsApi { get; set; } = new();
    public DefaultAmazonConnectServiceParticipantApiOptions DefaultAmazonConnectServiceParticipantApi { get; set; } = new();
}

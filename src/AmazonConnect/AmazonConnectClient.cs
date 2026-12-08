using System.Net.Http;
using AmazonConnect.Api;
using AmazonConnect.Core;
using AmazonConnect.Core.Configuration;
using AmazonConnect.Core.Logging;
using AmazonConnect.Core.Models;

namespace AmazonConnect;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Connect Service. 4 operation(s).
/// </summary>
public sealed class AmazonConnectClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonConnectClient(HttpClient httpClient, AmazonConnectClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonConnectClient/2017-08-08 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2017-08-08"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CONNECT_LOG"),
            "AmazonConnectClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AgentStatusApi AgentStatusApi => field ??= new AgentStatusApi(_rawClient, _server, _auth);

    public AgentStatuses AgentStatuses => field ??= new AgentStatuses(_rawClient, _server, _auth);

    public Alias Alias => field ??= new Alias(_rawClient, _server, _auth);

    public Applications Applications => field ??= new Applications(_rawClient, _server, _auth);

    public Association Association => field ??= new Association(_rawClient, _server, _auth);

    public AttachedFiles AttachedFiles => field ??= new AttachedFiles(_rawClient, _server, _auth);

    public AttachedFilesConfigurations AttachedFilesConfigurations =>
        field ??= new AttachedFilesConfigurations(_rawClient, _server, _auth);

    public AttributesApi AttributesApi => field ??= new AttributesApi(_rawClient, _server, _auth);

    public AuthenticationApi AuthenticationApi => field ??= new AuthenticationApi(_rawClient, _server, _auth);

    public CalculatedAttributes CalculatedAttributes => field ??= new CalculatedAttributes(_rawClient, _server, _auth);

    public Campaigns Campaigns => field ??= new Campaigns(_rawClient, _server, _auth);

    public CaseRules CaseRules => field ??= new CaseRules(_rawClient, _server, _auth);

    public Cases Cases => field ??= new Cases(_rawClient, _server, _auth);

    public CommunicationLimitsApi CommunicationLimitsApi =>
        field ??= new CommunicationLimitsApi(_rawClient, _server, _auth);

    public Config Config => field ??= new Config(_rawClient, _server, _auth);

    public ContactEvaluations ContactEvaluations => field ??= new ContactEvaluations(_rawClient, _server, _auth);

    public ContactFlowModules ContactFlowModules => field ??= new ContactFlowModules(_rawClient, _server, _auth);

    public ContactFlows ContactFlows => field ??= new ContactFlows(_rawClient, _server, _auth);

    public Contacts Contacts => field ??= new Contacts(_rawClient, _server, _auth);

    public Content Content => field ??= new Content(_rawClient, _server, _auth);

    public DataTables DataTables => field ??= new DataTables(_rawClient, _server, _auth);

    public Dataintegrations Dataintegrations => field ??= new Dataintegrations(_rawClient, _server, _auth);

    public DomainApi DomainApi => field ??= new DomainApi(_rawClient, _server, _auth);

    public DomainObjectTypes DomainObjectTypes => field ??= new DomainObjectTypes(_rawClient, _server, _auth);

    public Domains Domains => field ??= new Domains(_rawClient, _server, _auth);

    public EmailAddresses EmailAddresses => field ??= new EmailAddresses(_rawClient, _server, _auth);

    public EvaluationForms EvaluationForms => field ??= new EvaluationForms(_rawClient, _server, _auth);

    public EventStreams EventStreams => field ??= new EventStreams(_rawClient, _server, _auth);

    public EventTriggers EventTriggers => field ??= new EventTriggers(_rawClient, _server, _auth);

    public Eventintegrations Eventintegrations => field ??= new Eventintegrations(_rawClient, _server, _auth);

    public ExtractionDefinitions ExtractionDefinitions =>
        field ??= new ExtractionDefinitions(_rawClient, _server, _auth);

    public Fields Fields => field ??= new Fields(_rawClient, _server, _auth);

    public FlowAssociations FlowAssociations => field ??= new FlowAssociations(_rawClient, _server, _auth);

    public FraudsterApi FraudsterApi => field ??= new FraudsterApi(_rawClient, _server, _auth);

    public FraudsterRegistrationJobApi FraudsterRegistrationJobApi =>
        field ??= new FraudsterRegistrationJobApi(_rawClient, _server, _auth);

    public HoursOfOperations HoursOfOperations => field ??= new HoursOfOperations(_rawClient, _server, _auth);

    public IdentityResolutionJobs IdentityResolutionJobs =>
        field ??= new IdentityResolutionJobs(_rawClient, _server, _auth);

    public Instances Instances => field ??= new Instances(_rawClient, _server, _auth);

    public IntegrationAssociations IntegrationAssociations =>
        field ??= new IntegrationAssociations(_rawClient, _server, _auth);

    public Integrations Integrations => field ??= new Integrations(_rawClient, _server, _auth);

    public Layouts Layouts => field ??= new Layouts(_rawClient, _server, _auth);

    public Media Media => field ??= new Media(_rawClient, _server, _auth);

    public Metadata Metadata => field ??= new Metadata(_rawClient, _server, _auth);

    public Metrics Metrics => field ??= new Metrics(_rawClient, _server, _auth);

    public NameApi NameApi => field ??= new NameApi(_rawClient, _server, _auth);

    public Notifications Notifications => field ??= new Notifications(_rawClient, _server, _auth);

    public ObjectTypes ObjectTypes => field ??= new ObjectTypes(_rawClient, _server, _auth);

    public Onboarding Onboarding => field ??= new Onboarding(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Overrides Overrides => field ??= new Overrides(_rawClient, _server, _auth);

    public Pages Pages => field ??= new Pages(_rawClient, _server, _auth);

    public Participant Participant => field ??= new Participant(_rawClient, _server, _auth);

    public PhoneNumber PhoneNumber => field ??= new PhoneNumber(_rawClient, _server, _auth);

    public PredefinedAttributes PredefinedAttributes => field ??= new PredefinedAttributes(_rawClient, _server, _auth);

    public Profiles Profiles => field ??= new Profiles(_rawClient, _server, _auth);

    public Prompts Prompts => field ??= new Prompts(_rawClient, _server, _auth);

    public Queues Queues => field ??= new Queues(_rawClient, _server, _auth);

    public QuickConnects QuickConnects => field ??= new QuickConnects(_rawClient, _server, _auth);

    public RecommenderFilters RecommenderFilters => field ??= new RecommenderFilters(_rawClient, _server, _auth);

    public RecommenderSchemas RecommenderSchemas => field ??= new RecommenderSchemas(_rawClient, _server, _auth);

    public Recommenders Recommenders => field ??= new Recommenders(_rawClient, _server, _auth);

    public RelatedItems RelatedItems => field ??= new RelatedItems(_rawClient, _server, _auth);

    public RoutingProfiles RoutingProfiles => field ??= new RoutingProfiles(_rawClient, _server, _auth);

    public Rules Rules => field ??= new Rules(_rawClient, _server, _auth);

    public SecurityProfiles SecurityProfiles => field ??= new SecurityProfiles(_rawClient, _server, _auth);

    public SegmentDefinitions SegmentDefinitions => field ??= new SegmentDefinitions(_rawClient, _server, _auth);

    public SegmentStreams SegmentStreams => field ??= new SegmentStreams(_rawClient, _server, _auth);

    public SpeakerApi SpeakerApi => field ??= new SpeakerApi(_rawClient, _server, _auth);

    public SpeakerEnrollmentJobApi SpeakerEnrollmentJobApi =>
        field ??= new SpeakerEnrollmentJobApi(_rawClient, _server, _auth);

    public Start Start => field ??= new Start(_rawClient, _server, _auth);

    public Stop Stop => field ??= new Stop(_rawClient, _server, _auth);

    public StorageConfig StorageConfig => field ??= new StorageConfig(_rawClient, _server, _auth);

    public Subscriptions Subscriptions => field ??= new Subscriptions(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public TaskApi TaskApi => field ??= new TaskApi(_rawClient, _server, _auth);

    public Templates Templates => field ??= new Templates(_rawClient, _server, _auth);

    public TestCases TestCases => field ??= new TestCases(_rawClient, _server, _auth);

    public TrafficDistributionGroupApi TrafficDistributionGroupApi =>
        field ??= new TrafficDistributionGroupApi(_rawClient, _server, _auth);

    public UploadJobs UploadJobs => field ??= new UploadJobs(_rawClient, _server, _auth);

    public UseCases UseCases => field ??= new UseCases(_rawClient, _server, _auth);

    public UserHierarchyGroups UserHierarchyGroups => field ??= new UserHierarchyGroups(_rawClient, _server, _auth);

    public Users Users => field ??= new Users(_rawClient, _server, _auth);

    public Values Values => field ??= new Values(_rawClient, _server, _auth);

    public VersionApi VersionApi => field ??= new VersionApi(_rawClient, _server, _auth);

    public Views Views => field ??= new Views(_rawClient, _server, _auth);

    public WatchlistApi WatchlistApi => field ??= new WatchlistApi(_rawClient, _server, _auth);

    public Workflows Workflows => field ??= new Workflows(_rawClient, _server, _auth);

    public Workspaces Workspaces => field ??= new Workspaces(_rawClient, _server, _auth);
}

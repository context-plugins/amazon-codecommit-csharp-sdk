using System.Net.Http;
using AmazonCodecommit.Api;
using AmazonCodecommit.Core;
using AmazonCodecommit.Core.Configuration;
using AmazonCodecommit.Core.Logging;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit;

/// <summary>
/// Generated from AWS's published Smithy model for AWS CodeCommit. 8 operation(s).
/// </summary>
public sealed class AmazonCodecommitClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCodecommitClient(HttpClient httpClient, AmazonCodecommitClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCodecommitClient/2015-04-13 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2015-04-13"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CODECOMMIT_LOG"),
            "AmazonCodecommitClient",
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

    public ApprovalRuleTemplateApi ApprovalRuleTemplateApi =>
        field ??= new ApprovalRuleTemplateApi(_rawClient, _server, _auth);

    public Branch Branch => field ??= new Branch(_rawClient, _server, _auth);

    public CommentApi CommentApi => field ??= new CommentApi(_rawClient, _server, _auth);

    public CommitApi CommitApi => field ??= new CommitApi(_rawClient, _server, _auth);

    public FileApi FileApi => field ??= new FileApi(_rawClient, _server, _auth);

    public MergeConflict MergeConflict => field ??= new MergeConflict(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public PullRequestApi PullRequestApi => field ??= new PullRequestApi(_rawClient, _server, _auth);

    public Repository Repository => field ??= new Repository(_rawClient, _server, _auth);

    public RepositoryTriggerApi RepositoryTriggerApi => field ??= new RepositoryTriggerApi(_rawClient, _server, _auth);
}

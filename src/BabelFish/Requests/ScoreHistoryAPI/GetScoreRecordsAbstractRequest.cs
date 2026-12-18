using System.Globalization;
using Scopos.BabelFish.DataModel.Definitions;
using Scopos.BabelFish.Runtime.Authentication;

namespace Scopos.BabelFish.Requests.ScoreHistoryAPI {

    /// <summary>Requests all-time and seasonal competition records for specific courses of fire.</summary>
    public abstract class GetScoreRecordsAbstractRequest : Request {
        protected GetScoreRecordsAbstractRequest() : base( "GetScoreRecords" ) { }
        protected GetScoreRecordsAbstractRequest( UserAuthentication credentials )
            : base( "GetScoreRecords", credentials ) { }

        public static GetScoreRecordsAbstractRequest Factory( UserAuthentication credentials ) {
            if (credentials == null)
                return new GetScoreRecordsPublicRequest();
            return new GetScoreRecordsAuthenticatedRequest( credentials );
        }

        public override string RelativePath => "/athlete/score/records";

        public List<SetName> CourseOfFireDefs { get; set; } = new List<SetName>();

        /// <summary>Optional style for all requested courses. Omit to use each course's default style.</summary>
        public SetName? EventStyleDef { get; set; }

        /// <summary>Required configuration name, such as Integer or Decimal, shared by all courses.</summary>
        public string ScoreConfigName { get; set; }

        /// <summary>Required for public requests. Omit to request the authenticated athlete's records.</summary>
        public List<string> UserIds { get; set; } = new List<string>();

        /// <summary>Season start year. Omit for the current season of each course.</summary>
        public int? Season { get; set; }

        public override Dictionary<string, List<string>> QueryParameters {
            get {
                if (CourseOfFireDefs == null || CourseOfFireDefs.Count == 0 || CourseOfFireDefs.Any( c => c == null ))
                    throw new APIRequestParameterException( "Specify the course of fire definitions." );
                if (string.IsNullOrEmpty( ScoreConfigName ))
                    throw new APIRequestParameterException( "Specify the score configuration name." );
                if (!RequiresCredentials && (UserIds == null || UserIds.Count == 0))
                    throw new APIRequestParameterException( "Public record requests require a user ID." );

                var parameters = new Dictionary<string, List<string>> {
                    ["course-of-fire-def"] = CourseOfFireDefs.Select( c => c.ToString() ).ToList(),
                    ["score-config-name"] = new List<string> { ScoreConfigName }
                };
                if (EventStyleDef != null)
                    parameters["event-style-def"] = new List<string> { EventStyleDef.ToString() };
                if (UserIds != null && UserIds.Count > 0)
                    parameters["user-id"] = UserIds.ToList();
                if (Season.HasValue)
                    parameters["season"] = new List<string> { Season.Value.ToString( CultureInfo.InvariantCulture ) };
                return parameters;
            }
        }

        public override Request Copy() {
            var copy = (GetScoreRecordsAbstractRequest)MemberwiseClone();
            copy.CourseOfFireDefs = CourseOfFireDefs?.ToList();
            copy.UserIds = UserIds?.ToList();
            copy.HeaderKeyValuePairs = HeaderKeyValuePairs == null ? null
                : new Dictionary<string, string>( HeaderKeyValuePairs, HeaderKeyValuePairs.Comparer );
            return copy;
        }
    }
}

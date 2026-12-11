using System.ComponentModel;
using Scopos.BabelFish.APIClients;
using Scopos.BabelFish.DataActors.OrionMatch;
using Scopos.BabelFish.DataModel.Common;
using Scopos.BabelFish.DataModel.Definitions;

namespace Scopos.BabelFish.DataModel.OrionMatch {
    /// <summary>
    /// Formally, a Result List (capitol R and L) is raw data of competitor performance from an event.
    /// Includes all competitors and all (reasonable) data from the competition. During the Future and
    /// Intermediate status of the competition Includes an absolute and predictive ranking of competitors based on their performance.
    /// </summary>
    [Serializable]
    public class ResultList :
        ITokenItems<ResultEvent>,
        IRLIFList,
        IGetResultListFormatDefinition,
        IGetCourseOfFireDefinition,
        IGetRankingRuleDefinition,
        IPublishTransactions,
        IMatchObjectFile {

        #region Private Variables
        private ResultStatus _localStatus = ResultStatus.UNOFFICIAL;

        /// <summary>
        /// Relative directory name, under <see cref="MatchProject.ProjectDirectory"/>, used for result list storage.
        /// </summary>
        private static string _relativeDirectory = "ResultLists";

        private Logger _logger = LogManager.GetCurrentClassLogger();
        #endregion

        #region Constructors, Initialization, and Deserialization
        /// <summary>
        /// Default constructor, initializes the list of ResultEvents to an empty list.
        /// </summary>
        public ResultList() {
            Items = new List<ResultEvent>();
        }

        public ResultList( Match match, ResultListAbbr resultListAbbr ) {
            if (match == null) {
                throw new ArgumentNullException( nameof( match ) );
            }
            if (resultListAbbr == null) {
                throw new ArgumentNullException( nameof( resultListAbbr ) );
            }
            this.MatchName = match.Name;
            this.EventName = resultListAbbr.EventName;
            this.CourseOfFireId = resultListAbbr.CourseOfFireId;
            this.ResultName = resultListAbbr.ResultName;
            this.Primary = resultListAbbr.Primary;
            this.Team = resultListAbbr.Team;
            this.RankingRuleDef = resultListAbbr.RankingRuleDef;
            //The next line is to be completed, after the Match data model is updated to allow multiple courses of fire. 
            //this.CourseOfFireDef = resultListAbbr.CourseOfFireDef.ToString();
            this.ScoreConfigName = resultListAbbr.ScoreConfigName;
            this.ResultListFormatDef = resultListAbbr.ResultListFormatDef;
            this.AttributeFilter = resultListAbbr.AttributeFilter.Clone();
            this.UserDefinedText = resultListAbbr.UserDefinedText.Clone();

            this.Metadata.Add( match.MatchID, new ResultListMetadata() {
                Creator = match.Creator,
                OwnerId = match.OwnerId,
                MatchID = match.MatchID,
                StartDate = match.StartDate,
                EndDate = match.EndDate
            } );
        }
        #endregion

        #region Event Handlers

        #endregion

        #region Data Model Properties

        /// <summary>
        /// The name of the match, that this Result List was generated from.
        /// </summary>
        [G_NS.JsonProperty( Order = 1 )]
        public string MatchName { get; set; } = string.Empty;

        /// <summary>
        /// The name of this Result List.
        /// </summary>
        [G_NS.JsonProperty( Order = 2 )]
        public string ResultName { get; set; } = string.Empty;

        /// <summary>
        /// EventName is the name of the top level Event for this Result List.
        /// </summary>
        [G_NS.JsonProperty( Order = 3 )]
        public string EventName { get; set; } = string.Empty;

        /// <summary>
        /// A value of 1 or greater indicates the Course of Fire that this Result List is associated with within the match.
        /// A value of 0 would indicate that this is a Merged Result List, and not associated with a single Course of Fire within a Match.
        /// <para>Most Matches only contain one Course of Fire (prior to Orion 3.0 (and BabelFish 2.0) Orion only supported 1 coruse of fire in a match). 1 is the starting index. </para>
        /// </summary>
        [G_STJ_SER.JsonPropertyOrder( 4 )]
        [G_NS.JsonProperty( Order = 4 )]
        public int CourseOfFireId { get; set; } = 1;

        /// <summary>
        /// Calculating .Status is an expensive operations, since every child result list MetaData has to be checked. Then this gets really expensive
        /// in a Result List Intermediate where Status is cheecked repeatedly, usually every row. To get around this performance hit, we will
        /// cache ResultStatus and return it for any virtual match. 
        /// </summary>
        private ResultStatus? _resultStatusCache = null;
        private DateTime _resultStatusCacheLastUpdated = DateTime.MinValue; // Expire the cache after 2 minute, since the status of a virtual match can change as child matches are updated.

        /// <summary>
        /// Readonly. Gets the completion status of this Result List. 
        /// If this is a Virtual Match, the overall Result List status is based on the composite statuses of each parent and child result list.
        /// </summary>
        /// <remarks>This value is calculated from .MetaData and is also serialzied.</remarks>
        [G_NS.JsonProperty( Order = 4, DefaultValueHandling = G_NS.DefaultValueHandling.Include )]
        public ResultStatus Status {
            get {
                if (Metadata == null || Metadata.Count == 0) {
                    // This is likely a improperly constructed ResultList, but we will assume it's official, since there is no metadata to indicate otherwise.
                    return ResultStatus.OFFICIAL;
                }

                if (Metadata.Count == 1) {
                    // This is likely a local match or one we are currently editing / updating.
                    // By not caching the value, as the result list is updated, we will aleays return the current status of the result list, which is what we want.
                    var meta = Metadata.First().Value;

                    if (meta.EndDate < DateTime.Today) {
                        return ResultStatus.OFFICIAL;
                    }

                    return meta.Status;
                } else if (_resultStatusCache != null && (DateTime.UtcNow - _resultStatusCacheLastUpdated).TotalSeconds < 120) {
                    // Returned the cached value, which would exist if this were a Virtual Match that we read from the REST API. This is a performance optimization, since calculating the status of a virtual match is expensive.
                    return _resultStatusCache.Value;
                }

                // If we get here, this is likely a virtual match that we read from the REST API, and we need to determine the status based on the parent and child result lists.

                //If we get here, this would be a virtual match
                //Find the parent's meta data
                ResultListMetadata parentMetaData = null;
                MatchID matchId;
                foreach (var meta in Metadata) {
                    //The Key is the match id
                    try {
                        if (meta.Key.VirtualMatchParent) {
                            parentMetaData = meta.Value;
                            break;
                        }
                    } catch (FormatException fe) {
                        ; //Assume this is not the parent
                    }
                }

                /*
                # The rules of determining the status of the merged Result List is as follows
                # OFFICIAL if parent says its official, or today's date is past the end date set by the parent
                # FUTURE if parent and all children are FUTURE
                # INTERMEDIATE if the parent or one child says INTERMEDIATE
                # UNOFFICIAL if the parent and all children say UNOFFICIAL or OFFICIAL or in the past
                */

                //If the parent's end date is in the past, or it's status is official, then the VM status is official
                if (parentMetaData != null) {
                    if (parentMetaData.EndDate < DateTime.Today) {
                        _resultStatusCache = ResultStatus.OFFICIAL;
                        _resultStatusCacheLastUpdated = DateTime.UtcNow;
                        return _resultStatusCache.Value;
                    }

                    if (parentMetaData.Status == ResultStatus.OFFICIAL) {
                        _resultStatusCache = ResultStatus.OFFICIAL;
                        _resultStatusCacheLastUpdated = DateTime.UtcNow;
                        return _resultStatusCache.Value;
                    }
                }

                bool allFuture = true;
                bool oneIsIntermediate = false;
                bool oneIsUnofficial = false;
                foreach (var rlmd in Metadata.Values) {
                    if (rlmd.Creator == "No creator found.")
                        //Skip, since this child match was created with an old version of Orion that is unreliable reporting status.
                        continue;
                    allFuture &= rlmd.Status == ResultStatus.FUTURE;
                    oneIsIntermediate |= rlmd.Status == ResultStatus.INTERMEDIATE;
                    oneIsUnofficial |= (rlmd.Status == ResultStatus.UNOFFICIAL || rlmd.Status == ResultStatus.OFFICIAL || rlmd.EndDate < DateTime.Today);
                }

                if (allFuture) {
                    _resultStatusCache = ResultStatus.FUTURE;
                    _resultStatusCacheLastUpdated = DateTime.UtcNow;
                    return _resultStatusCache.Value;
                }
                if (oneIsIntermediate) {
                    _resultStatusCache = ResultStatus.INTERMEDIATE;
                    _resultStatusCacheLastUpdated = DateTime.UtcNow;
                    return _resultStatusCache.Value;
                }
                if (oneIsUnofficial) {
                    _resultStatusCache = ResultStatus.UNOFFICIAL;
                    _resultStatusCacheLastUpdated = DateTime.UtcNow;
                    return _resultStatusCache.Value;
                }

                //Theoretically, should never get here
                _resultStatusCache = ResultStatus.OFFICIAL;
                return _resultStatusCache.Value;
            }
        }

        /// <summary>
        /// Readonly. Gets the start date that the underlying event, in this Result List, started on.
        /// In a Virtual Match, this value is the composite value of each parent and child match.
        /// </summary>
        /// <remarks>This value is calculated from .MetaData and is also serialzied.</remarks>
        [G_NS.JsonProperty( Order = 6, DefaultValueHandling = G_NS.DefaultValueHandling.Include )]
        [G_STJ_SER.JsonConverter( typeof( G_BF_STJ_CONV.ScoposDateOnlyConverter ) )]
        [G_NS.JsonConverter( typeof( G_BF_NS_CONV.DateConverter ) )]
        public DateTime StartDate {
            get {
                if (Metadata == null || Metadata.Count == 0)
                    return DateTime.Today;

                DateTime startDate = DateTime.MaxValue;
                foreach (var rlmd in Metadata.Values) {
                    if (rlmd.StartDate < startDate)
                        startDate = rlmd.StartDate;
                }
                return startDate;
            }
        }

        /// <summary>
        /// Readonly. Gets the end date that the underlying event, in this Result List, ended on.
        /// In a Virtual Match, this value is the composite value of each parent and child match.
        /// </summary>
        /// <remarks>This value is calculated from .MetaData and is also serialzied.</remarks>
        [G_NS.JsonProperty( Order = 7, DefaultValueHandling = G_NS.DefaultValueHandling.Include )]
        [G_STJ_SER.JsonConverter( typeof( G_BF_STJ_CONV.ScoposDateOnlyConverter ) )]
        [G_NS.JsonConverter( typeof( G_BF_NS_CONV.DateConverter ) )]
        public DateTime EndDate {
            get {
                if (Metadata == null || Metadata.Count == 0)
                    return DateTime.Today;

                DateTime endDate = DateTime.MinValue;
                foreach (var rlmd in Metadata.Values) {
                    if (rlmd.EndDate > endDate)
                        endDate = rlmd.EndDate;
                }
                return endDate;
            }
        }

        /// <summary>
        /// Set to true if this ResultList is considered one of the most important and should be featured
        /// </summary>
        [G_NS.JsonProperty( Order = 8, DefaultValueHandling = G_NS.DefaultValueHandling.Include )]
        [DefaultValue( false )]
        public bool Primary { get; set; } = false;

        /// <summary>
        /// Indicates if this Result List is for a team event.
        /// </summary>
        [G_NS.JsonProperty( Order = 9 )]
        [DefaultValue( false )]
        public bool Team { get; set; } = false;

        /// <summary>
        /// If True, Participants are listed in order of their projected score. 
        /// Should only ever be true if Status is FUTURE or INTERMEDIATE
        /// </summary>
        [G_NS.JsonProperty( Order = 10 )]
        [DefaultValue( false )]
        public bool Projected { get; set; } = false;

        /// <summary>
        /// Indicates if the Result List has been truncated. and the values in .Items are not all of the results.
        /// 
        /// <para>Currently known to be set in the Reat API Get Result List lambda, when pulling result lists
        /// from dynamo that are too large. There is some remaining question if this field is needed. In 
        /// theory .Partial is the opposite of .HasMoreItems</para>
        /// </summary>
        [G_NS.JsonProperty( Order = 11 )]
        public bool Partial { get; set; } = false;

        /// <summary>
        /// Key is the local match ID.
        /// Value is the Metadate for the generative match.
        /// When Orion generates a ResultList there will only be 1 value in Metadata.
        /// When a Virtual Match is merged, each parent / child ID will be listed.
        /// Local Matches will have exactly one value.
        /// </summary>
        [G_NS.JsonProperty( Order = 15 )]
        public Dictionary<MatchID, ResultListMetadata> Metadata { get; set; } = new Dictionary<MatchID, ResultListMetadata>();

        /// <summary>
        /// Set name of the RANKING RULE definition used to rank this result list.
        /// </summary>
        [G_NS.JsonProperty( Order = 20 )]
        public SetName RankingRuleDef { get; set; } = new SetName();

        /// <summary>
        /// The SetName of the Course of Fire
        /// </summary>
        [G_NS.JsonProperty( Order = 21 )]
        public SetName CourseOfFireDef { get; set; } = new SetName();

        /// <summary>
        /// The ScoreConfigName to use, within the SCORE FORMAT COLLECTION definition to format scores.
        /// <para>NOTE: The SCORE FORMAT COLLECTION is specified within the RESULT LIST FORMAT definition.</para>
        /// </summary>
        [G_NS.JsonProperty( Order = 22 )]
        public string ScoreConfigName { get; set; } = string.Empty;

        /// <summary>
        /// Set name of the RESULT LIST FORMAT definition to use when displaying this result list.
        /// </summary>
        [G_NS.JsonProperty( Order = 23 )]
        public SetName ResultListFormatDef { get; set; } = new SetName();

        /// <summary>
        /// An AttributeFilter describes how a This ResultList will be filtered. That is to say, of the
        /// participants who shot the Evente, which of those should be included in this ResultList.
        /// <para>For example, a Result List could show all the Sporter Air Rifle marksmen (excluding
        /// the Precision Air Rifle marksmen).</para>
        /// </summary>
        [G_NS.JsonProperty( Order = 24 )]
        public AttributeFilter AttributeFilter { get; set; } = new AttributeFilterNone();

        /// <inheritdoc />
        [G_NS.JsonProperty( Order = 25 )]
        public Dictionary<UserDefinedFieldNames, string> UserDefinedText { get; set; } = new Dictionary<UserDefinedFieldNames, string>() {
            [UserDefinedFieldNames.USER_DEFINED_FIELD_1] = string.Empty,
            [UserDefinedFieldNames.USER_DEFINED_FIELD_2] = string.Empty,
            [UserDefinedFieldNames.USER_DEFINED_FIELD_3] = string.Empty,
        };

        /// <summary>
        /// The ranked (and should be sorted) list of participants.
        /// </summary>
        [G_NS.JsonProperty( Order = 30 )]
        public List<ResultEvent> Items { get; set; } = new List<ResultEvent>();

        [G_NS.JsonProperty( Order = 97 )]
        public string CheckSum { get; set; } = string.Empty;

        /// <summary>
        /// When serialized, this is the BableFish version string that the data model of this ResultList instance adheres to.
        /// </summary>
        [G_NS.JsonProperty( Order = 98 )]
        public string JSONVersion { get; set; } = Helpers.Common.DATA_MODEL_VERSION;

        /// <summary>
        /// Readonly. Gets the UTC time that this Result List was updated.
        /// </summary>
        [G_NS.JsonProperty( Order = 99 )]
        [G_STJ_SER.JsonConverter( typeof( G_BF_STJ_CONV.ScoposDateTimeConverter ) )]
        [G_NS.JsonConverter( typeof( G_BF_NS_CONV.DateTimeConverter ) )]
        public DateTime LastUpdated {
            get {
                DateTime lastUpdated = DateTime.MinValue;
                foreach (var meta in Metadata.Values) {
                    if (meta.LastUpdated > lastUpdated)
                        lastUpdated = meta.LastUpdated;
                }
                return lastUpdated;
            }
        }

        #region Helper Data Model Properties

        /// <summary>
        /// Read only property, returning the MatchId of the Match this ResultList is from.
        /// <para>If this is a local match, returns the local match id.
        /// If this is from a virtual match, retur s the virtual match id.</para>
        /// </summary>
        /// <remarks>This value is not serialized.</remarks>
        [G_NS.JsonIgnore]
        [G_STJ_SER.JsonIgnore]
        public MatchID MatchID {
            get {
                if (this.Metadata.Count == 0) {
                    //This shouldn't happen
                    return MatchID.DEFAULT;
                }

                if (this.Metadata.Count == 1)
                    return this.Metadata.First().Key;

                //Likely a Virtual Match
                foreach (var matchID in this.Metadata.Keys) {
                    if (matchID.League || matchID.VirtualMatchParent || matchID.MatchGroup) {
                        return matchID;
                    }
                }

                //Um, not really sure how we got this far.
                return this.Metadata.First().Key;

            }
        }

        /// <inheritdoc/>
        [G_NS.JsonIgnore]
        [G_STJ_SER.JsonIgnore]
        public MatchID ParentID {
            get {
                return this.MatchID.GetParentMatchID();
            }
        }

        /// <summary>
        /// Readonly facade property that returns the same as .ResultName
        /// </summary>
        /// <remarks>Property is not serialized.</remarks>
        [G_NS.JsonIgnore]
        public string Name {
            get {
                return this.ResultName;
            }
        }

        #endregion

        #region Deprecated Data Model Properties
        /// <summary>
        /// String holding the software (Orion Scoring System) and Version number of the software.
        /// </summary>
        [G_NS.JsonProperty( Order = 90 )]
        [Obsolete( "Use .Metadata.Creator" )]
        public string Creator { get; set; } = string.Empty;

        /// <summary>
        /// The orion account or at home account who owns this match.
        /// </summary>
        /// <example>OrionAcct000001 or AtHomeAcct123456</example>
        [Obsolete( "Use .MetaData.OwnerId" )]
        [G_NS.JsonProperty( Order = 91 )]
        public string OwnerId { get; set; } = string.Empty;

        /// <summary>
        /// EKA Note Jan 2026: Not really sure what this property does. Likely a artjifact of saveing Result Lists in dynamo.
        /// </summary>
        [Obsolete( "Likely will remove soon." )]
        [G_NS.JsonProperty( Order = 92 )]
        public string UniqueID { get; set; } = string.Empty;

        /// <summary>
        /// EKA Note Jan 2026: Not really sure what this property does. Likely a artjifact of saveing Result Lists in dynamo.
        /// </summary>
        [Obsolete( "Likely will remove soon." )]
        [G_NS.JsonProperty( Order = 93 )]
        public string ResultListID { get; set; } = string.Empty;

        #endregion


        #endregion

        #region Methods

        /// <inheritdoc />
        public List<IRLIFItem> GetAsIRLItemsList() {
            return Items.ToList<IRLIFItem>();
        }

        #region ITokenItems implementation
        /// <inheritdoc />
        [DefaultValue( "" )]
        [G_NS.JsonProperty( Order = 50 )]
        [G_STJ_SER.JsonConverter( typeof( G_BF_STJ_CONV.NextTokenConverter ) )]
        public string NextToken { get; set; } = string.Empty;

        /// <inheritdoc />
        [G_NS.JsonProperty( Order = 51 )]
        [DefaultValue( 0 )]
        public int Limit { get; set; } = 0;

        /// <inheritdoc />
        [G_NS.JsonProperty( Order = 52 )]
        [DefaultValue( false )]
        public bool HasMoreItems {
            get {
                return !string.IsNullOrEmpty( NextToken );
            }
        }
        #endregion

        #region IPublishTransactions Implementation
        /// <inheritdoc />
        [G_NS.JsonProperty( Order = 55 )]
        [DefaultValue( "" )]
        public string PublishTransactionId { get; set; } = string.Empty;

        /// <inheritdoc />
        [G_NS.JsonProperty( Order = 56 )]
        [DefaultValue( 0 )]
        public int TransactionSequence { get; set; } = 0;

        /// <inheritdoc />
        [G_NS.JsonProperty( Order = 57 )]
        [DefaultValue( 1 )]
        public int TransactionCount { get; set; } = 1;
        #endregion



        /// <summary>
        /// Newtonsoft.json helper method, to determine if UserDefinedText should be serialized.
        /// </summary>
        /// <returns></returns>
        public bool ShouldSerializeUserDefinedText() {
            //Serialized when UserDefinedText has at least one value that's not an empty string.
            return (UserDefinedText is not null) &&
                ((UserDefinedText.TryGetValue( UserDefinedFieldNames.USER_DEFINED_FIELD_1, out string text1 ) && !string.IsNullOrEmpty( text1 )) ||
                (UserDefinedText.TryGetValue( UserDefinedFieldNames.USER_DEFINED_FIELD_2, out string text2 ) && !string.IsNullOrEmpty( text2 )) ||
                (UserDefinedText.TryGetValue( UserDefinedFieldNames.USER_DEFINED_FIELD_3, out string text3 ) && !string.IsNullOrEmpty( text3 )));
        }

        /// <inheritdoc />
        /// <exception cref="XApiKeyNotSetException" ></exception>
        /// <exception cref="DefinitionNotFoundException" ></exception>
        /// <exception cref="ScoposAPIException" ></exception>
        public async Task<CourseOfFire> GetCourseOfFireDefinitionAsync() {

            return await DefinitionCache.GetCourseOfFireDefinitionAsync( CourseOfFireDef );
        }

        /// <inheritdoc />
        /// <exception cref="XApiKeyNotSetException" ></exception>
        /// <exception cref="DefinitionNotFoundException" ></exception>
        /// <exception cref="ScoposAPIException" ></exception>
        public async Task<RankingRule> GetRankingRuleDefinitionAsync() {
            return await DefinitionCache.GetRankingRuleDefinitionAsync( RankingRuleDef );
        }

        /// <inheritdoc />
        /// <exception cref="XApiKeyNotSetException" ></exception>
        /// <exception cref="DefinitionNotFoundException" ></exception>
        /// <exception cref="ScoposAPIException" ></exception>
        public async Task<ResultListFormat> GetResultListFormatDefinitionAsync() {
            return await DefinitionCache.GetResultListFormatDefinitionAsync( ResultListFormatDef );
        }

        /// <summary>
        /// Calculates a checksum value that represents the current state of the object's properties, excluding the
        /// LastUpdated and CheckSum properties.
        /// <para>After an object is deserialized, this method can be used to verify the integrity of the deserialized data by comparing
        /// the calculated value against the stored CheckSum.</para>
        /// </summary>
        /// <returns>A ulong containing the calculated checksum value for the object.</returns>
        public ulong CalculateChecksum() {
            string combined = $"{MatchName}|{ResultName}|{EventName}|{ParentID}|{Status}|{StartDate.ToString( DateTimeFormats.DATE_FORMAT )}|{EndDate.ToString( DateTimeFormats.DATE_FORMAT )}|{Team}|{Projected}|{RankingRuleDef}|{CourseOfFireDef}|{ResultListFormatDef}";
            var hash = Helpers.Common.Md5ToUlong( combined );

            // We are safe to not care about the order of the items, since if any item is re-arranged, the SortOrder property (within the item) is updated and thus their CalculateCheckSum will change.
            foreach (var item in this.Items) {
                hash ^= item.CalculateChecksum();
            }
            return hash;
        }

        /// <inheritdoc />
        public override string ToString() {
            return $"ResultList for {ResultName}";
        }

        /// <summary>
        /// Attempts to fine the ResultEvent in the list of Items, by the Result Cof ID.
        /// </summary>
        /// <param name="resultCofId"></param>
        /// <param name="resultEvent"></param>
        /// <returns></returns>
        public bool TryGetByResultCOFID( string resultCofId, out ResultEvent resultEvent ) {

            foreach (var re in this.Items) {
                if (re.ResultCOFID == resultCofId) {
                    resultEvent = re;
                    return true;
                }
            }

            resultEvent = null;
            return false;
        }

        /// <summary>
        /// Checks for the unusual condition that the returned result list is ordered by projected rank, 
        /// but the status is UNOFFICIAL or OFFICIAL. This could happen if a user turns Orion off, 
        /// before having all scores turned in, and we're past the end date of the match.
        /// </summary>
        public void ReOrderIfOfficial() {

            if (this.Projected &&
                (this.Status == ResultStatus.UNOFFICIAL || this.Status == ResultStatus.OFFICIAL)) {
                var sorter = new CompareResultByRank( CompareResultByRank.CompareMethod.RANK_ORDER, Scopos.BabelFish.Helpers.SortBy.ASCENDING );
                this.Items.Sort( sorter );

                this.Projected = false;
            }
        }

        #region ISaveToFile Implementation
        /// <inheritdoc />
        /// <remarks>A ResultList should be saved, relative to the base MatchProject's <see cref="MatchProject.ProjectDirectory"/>, in the directory "ResultLists/{Cof Id}/ </remarks>
        public string GetFileName() {

            return $"{ResultName}.json";
        }

        /// <summary>
        /// Saves the current object as JSON to a file under the specified base match directory, creating any missing parent
        /// directories.
        /// </summary>
        /// <param name="matchDirectory">The base match directory used to build the output file path.</param>
        /// <returns>The full path of the file written to disk.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="matchDirectory"/> is <see langword="null"/>.</exception>
        public string SaveToFile( DirectoryInfo matchDirectory ) {

            if (matchDirectory == null)
                throw new ArgumentNullException( nameof( matchDirectory ) );

            string filePath = Path.Combine( matchDirectory.FullName, GetRelativePath() );

            var directoryPath = Path.GetDirectoryName( filePath );

            if (!Directory.Exists( directoryPath )) {
                Directory.CreateDirectory( directoryPath );
            }

            string json = SerializeToJson();

            File.WriteAllText( filePath, json );

            return filePath;
        }

        /// <summary>
        /// Serializes the current instance to JSON and writes it to the specified file.
        /// </summary>
        /// <remarks>If the target file already exists, its contents are overwritten.</remarks>
        /// <param name="fileInfo">The file to write the JSON content to.</param>
        /// <returns>The full path of the file that was written.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="fileInfo"/> is <see langword="null"/>.</exception>
        public string SaveToFile( FileInfo fileInfo ) {

            if (fileInfo == null)
                throw new ArgumentNullException( nameof( fileInfo ) );

            string json = SerializeToJson();

            File.WriteAllText( fileInfo.FullName, json );

            return fileInfo.FullName;
        }

        /// <summary>
        /// Return the relative path, from the base match directory, where this ResultList should be saved.
        /// A ResultList should be saved, relative to the base MatchProject's <see cref="MatchProject.ProjectDirectory"/>, in the directory "ResultLists/{CourseOfFireId}/
        /// </summary>
        /// <remarks>Equivalent to <see cref="GetFileName"/>.</remarks>
        /// <returns>The file name that represents the relative path.</returns>
        public string GetRelativePath() {
            return $"{_relativeDirectory}/{CourseOfFireId}/{this.GetFileName()}";
        }

        /// <inheritdoc />
        public string SerializeToJson() {
            string json = G_NS.JsonConvert.SerializeObject( this, Helpers.SerializerOptions.NewtonsoftJsonSerializer );

            return json;
        }

        #endregion

        #endregion
    }
}

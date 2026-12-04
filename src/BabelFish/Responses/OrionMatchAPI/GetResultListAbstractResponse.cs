using Scopos.BabelFish.APIClients;
using Scopos.BabelFish.DataModel.OrionMatch;
using Scopos.BabelFish.Requests.OrionMatchAPI;

namespace Scopos.BabelFish.Responses.OrionMatchAPI {

    public abstract class GetResultListAbstractResponse : Response<ResultListWrapper>, ITokenResponse<GetResultListAbstractRequest> {

        public GetResultListAbstractResponse() : base() {
        }

        /// <summary>
        /// Facade function that returns the same as this.Value
        /// </summary>
        public ResultList ResultList {
            get { return Value.ResultList; }
        }

        /// <inheritdoc/>
		public GetResultListAbstractRequest GetNextRequest() {
            if (!this.HasMoreItems)
                throw new NoMoreItemsException( "GetNextRequest() can not return a new request object because there are no more items to return. Always check .HasMoreItems before calling .GetNextRequest()." );

            if (Request is GetResultListPublicRequest) {
                var nextRequest = (GetResultListPublicRequest)Request.Copy();
                nextRequest.Token = Value.ResultList.NextToken;
                return nextRequest;
            } else if (Request is GetResultListAuthenticatedRequest) {
                var nextRequest = (GetResultListAuthenticatedRequest)Request.Copy();
                nextRequest.Token = Value.ResultList.NextToken;
                return nextRequest;
            } else {
                throw new ArgumentException( $"Parameter Request is of unexpected type ${Request.GetType()}." );
            }
        }

        /// <inheritdoc />
		public bool HasMoreItems {
            get {
                return this.HasOkStatusCode && !string.IsNullOrEmpty( Value.ResultList.NextToken );
            }
        }

        /// <summary>
        /// Deserilization of a AttributeValueDataPacket is handled by the overridden ReadJson()
        /// method of AttributeValueDataPacketConverter class. Because to deserialize an AttributeValue
        /// the Definition of the Attribute must be known. And reading the Definition is an IO bound
        /// Async call. But ReadJson() is not Async and can't be made async because it is overridden.
        /// To get around this limitation, the Task is assigned to AttributeValueTask (instead
        /// of awaiting and assigning to AttributeValue. The awaiting of AttributeValueTask
        /// is then handled in an async call sepeartly.
        /// </summary>
        /// <returns></returns>
        protected internal async Task PostResponseProcessingAsync() {
            //Value (and subsequently Value.ResultCOF) could be null if the asked for result cof id doesn't exist or can not be converted.
            if (Value != null) {
                foreach (var resultEvent in Value.ResultList.Items) {
                    await PostResponseProcessingForResultEventsAsync( resultEvent );
                }
            }
        }

        private async Task PostResponseProcessingForResultEventsAsync( ResultEvent resultEvent ) {
            //If the Attr Definition can not be found, remove it.
            List<AttributeValueDataPacketMatch> avToRemove = new List<AttributeValueDataPacketMatch>();
            foreach (var attributeValue in resultEvent.Participant.AttributeValues) {
                try {
                    if (attributeValue.AttributeValueTask != null) {
                        await attributeValue.FinishInitializationAsync();
                    }
                } catch (DefinitionNotFoundException nfe) {
                    avToRemove.Add( attributeValue );
                }
            }

            foreach (var attributeValue in avToRemove) {
                resultEvent.Participant.AttributeValues.Remove( attributeValue );
            }

            //Recursively call this function to also finish processing the Team Members
            if (resultEvent.TeamMembers != null) {
                foreach (var tm in resultEvent.TeamMembers) {
                    await PostResponseProcessingForResultEventsAsync( tm );
                }
            }

        }

        /// <inheritdoc />
        protected internal override DateTime GetCacheValueExpiryTime() {

            try {
                if (DateTime.Today >= ResultList.StartDate && DateTime.Today <= ResultList.EndDate) {
                    // If the match is going on today, then we can cache the result for 18 seconds if the result list is small.
                    // If the result list is large, then we will cache the result for a longer period of time, since it takes longer to process the result list and it is more likely to change.
                    var itemCount = ResultList.Items.Count;
                    if (ResultList.Team) {
                        if (itemCount <= 4) {
                            return DateTime.UtcNow.AddSeconds( 18 );
                        } else {
                            return DateTime.UtcNow.AddSeconds( 18 + Math.Min( 102, itemCount << 3 ) );
                        }
                    } else {
                        if (itemCount <= 24) {
                            return DateTime.UtcNow.AddSeconds( 18 );
                        } else {
                            return DateTime.UtcNow.AddSeconds( 18 + Math.Min( 102, itemCount >> 2 ) );
                        }
                    }
                } else {
                    // If the match is not going on today, then we can cache the result for 5 minutes, since it is unlikely to change.
                    return DateTime.UtcNow.AddMinutes( 5 );
                }
            } catch (Exception ex) {
                //Likely will never get here, if so, likely from a very old match.
                return DateTime.UtcNow.AddMinutes( 5 );
            }
        }
    }
}

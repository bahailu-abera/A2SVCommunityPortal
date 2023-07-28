namespace Infrastructure.Codeforces
{
    public class CodeforceUrl
    {
        private readonly string _baseUrl;
        private readonly string _enterPath;
        private readonly string _gymPath;

        public CodeforceUrl(string baseUrl, string enterPath, string gymPath)
        {
            _baseUrl = baseUrl;
            _enterPath = enterPath;
            _gymPath = gymPath;
        }

        public string GetEnterUrl()
        {
            return _baseUrl + _enterPath;
        }

        public string GetGymUrl(long gymId)
        {
            return _baseUrl + _gymPath + gymId;
        }

        public string GetStandingUrl(long gymId, int page = 1)
        {
            return _baseUrl + _gymPath + gymId + "/standings/page/" + page;
        }

        public string GetStatusUrl(long gymId, int page = 1)
        {
            return _baseUrl
                + _gymPath
                + gymId
                + "/status?pageIndex="
                + page
                + "&order=BY_JUDGED_DESC";
        }

        public string GetProblemsUrl(long gymId)
        {
            return _baseUrl + gymId;
        }
    }
}

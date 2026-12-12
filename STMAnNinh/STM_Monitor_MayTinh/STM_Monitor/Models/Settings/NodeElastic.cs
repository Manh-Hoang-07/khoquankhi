namespace STM_Monitor.Models.Settings
{
    public class NodeElastic
    {
        // constructor
        public NodeElastic()
        {
            uriES = "";
            userES = "";
            passES = "";
            keyES = "";
        }

        public string uriES { get; set; }
        public string userES { get; set; }
        public string passES { get; set; }
        public string keyES { get; set; }

    }
}

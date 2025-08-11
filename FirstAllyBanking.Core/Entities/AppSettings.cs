namespace FirstAllyBanking.Core.Entities
{
    public class AppSettings
    {
        public string ConnectionString { get; set; }
        public string SymetricKey { get; set; }
        public string IvKey { get; set; }
        public string RedisConnectionString { get; set; }
    }
}

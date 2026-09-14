namespace NewConsig.ApiAppServidor.Domain
{
    public static class CidadeMapper
    {
        private static readonly Dictionary<string, string> _cidades = new()
    {
        { "Abaetetuba", "Abaetetuba" },
        { "Ananindeua", "Ananindeua" },
        { "AugustoCorrea", "Augusto Corrêa" },
        { "Caapiranga", "Caapiranga" },
        { "CamposNew", "Campos dos Goytacazes" },
        { "Capanema", "Capanema" },
        { "IPMCCapanema", "IPMC Capanema" },
        { "MonteMor", "Monte Mor" },
        { "SaoRoque", "São Roque" },
        { "VigiaDeNazare", "Vigia de Nazaré" },
        { "Santana", "Santana de Parnaíba" }
    };

        public static string ToDisplay(string dbName)
        {
            return _cidades.TryGetValue(dbName, out var display)
                ? display
                : dbName;
        }

        public static string ToDbName(string displayName)
        {
            return _cidades
                .FirstOrDefault(x => x.Value.Equals(displayName, StringComparison.OrdinalIgnoreCase))
                .Key
                ?? displayName;
        }
    }
}

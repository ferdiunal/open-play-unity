using System;

namespace OpenPlay.Plugins
{
    /// <summary>Plugin işleminin türü.</summary>
    public enum OperationKind
    {
        /// <summary>Salt okunur sorgu (<c>GET</c>).</summary>
        Query,

        /// <summary>Durum değiştiren komut (<c>POST</c>, CSRF şeridi, Idempotency-Key).</summary>
        Command,
    }

    /// <summary>İşleme kimin erişebildiği (artifact <c>access</c> alanı).</summary>
    public enum OperationAccess
    {
        /// <summary>Oturum açmış oyuncu.</summary>
        Player,

        /// <summary>Herkes (kimlik bilgisiz).</summary>
        Public,
    }

    /// <summary>İşlemin HTTP yöntemi (yalnız SDK'nın desteklediği ikisi).</summary>
    public enum OperationMethod
    {
        /// <summary><c>GET</c>.</summary>
        Get,

        /// <summary><c>POST</c>.</summary>
        Post,
    }

    /// <summary>
    /// Bir plugin işleminin salt-okunur tanımı (SPEC-0198 P27; TS <c>PluginOperationDefinition</c> karşılığı).
    ///
    /// <para><b>Neden yazıldı:</b> genel <see cref="PluginClient"/> eklentiyi bilmez; yol, ileti türü, şema sürümü ve başarı durumunu bu tanımdan
    /// alır. Üretilmiş (tipli) bağlama bu tanımları artifact'tan üretir. Yol ve belirteç alanları istek anında doğrulanır
    /// (<c>/v1/...</c> güvenli karakterler, <c>//</c> ve <c>.</c>/<c>..</c> parçası yok); bozuk tanım ağa çıkmadan <see cref="ErrorKind.Contract"/> olur.</para>
    /// </summary>
    public sealed class OperationDescriptor
    {
        /// <summary>Tanımı oluşturur.</summary>
        /// <param name="name">İşlem adı (bağlama içinde benzersiz).</param>
        /// <param name="kind">Sorgu ya da komut.</param>
        /// <param name="method">HTTP yöntemi.</param>
        /// <param name="path">API köküne göreli yol (<c>/v1/plugins/...</c>).</param>
        /// <param name="requestMessageType">İstek ileti türü (<c>x-crx-message-type</c>).</param>
        /// <param name="responseMessageType">Yanıt ileti türü (yanıt başlığıyla eşit olmalı).</param>
        /// <param name="schemaVersion">İleti şema sürümü (<c>x-crx-schema-version</c>).</param>
        /// <param name="resultPath">Komut sonuç sorgusu yolu; yoksa <c>null</c> (sorgulanamaz).</param>
        /// <param name="success">Beklenen başarı HTTP durumu (varsayılan 200).</param>
        /// <param name="access">Erişim.</param>
        /// <param name="idempotencyRequired"><c>true</c> ise komut <c>Idempotency-Key</c> taşır ve aynı anahtarla yeniden gönderilebilir.</param>
        public OperationDescriptor(
            string name,
            OperationKind kind,
            OperationMethod method,
            string path,
            string requestMessageType,
            string responseMessageType,
            int schemaVersion,
            string resultPath = null,
            int success = 200,
            OperationAccess access = OperationAccess.Player,
            bool idempotencyRequired = true)
        {
            Name = name;
            Kind = kind;
            Method = method;
            Path = path;
            ResultPath = resultPath;
            RequestMessageType = requestMessageType;
            ResponseMessageType = responseMessageType;
            SchemaVersion = schemaVersion;
            Success = success;
            Access = access;
            IdempotencyRequired = idempotencyRequired;
        }

        /// <summary>İşlem adı.</summary>
        public string Name { get; }

        /// <summary>Sorgu ya da komut.</summary>
        public OperationKind Kind { get; }

        /// <summary>HTTP yöntemi.</summary>
        public OperationMethod Method { get; }

        /// <summary>İstek yolu.</summary>
        public string Path { get; }

        /// <summary>Komut sonuç sorgusu yolu; yoksa <c>null</c>.</summary>
        public string ResultPath { get; }

        /// <summary>İstek ileti türü.</summary>
        public string RequestMessageType { get; }

        /// <summary>Yanıt ileti türü.</summary>
        public string ResponseMessageType { get; }

        /// <summary>İleti şema sürümü.</summary>
        public int SchemaVersion { get; }

        /// <summary>Beklenen başarı durumu.</summary>
        public int Success { get; }

        /// <summary>Erişim.</summary>
        public OperationAccess Access { get; }

        /// <summary>Komut anahtar taşır mı.</summary>
        public bool IdempotencyRequired { get; }

        internal string HttpMethod
        {
            get
            {
                switch (Method)
                {
                    case OperationMethod.Get: return "GET";
                    case OperationMethod.Post: return "POST";
                    default: throw new OpenPlayException(ErrorKind.Contract, null, 0, "plugin_method_unknown", "plugin.descriptor");
                }
            }
        }
    }

    /// <summary>
    /// Plugin modülünün tanımı (üretilmiş bağlamanın modül listesi için).
    ///
    /// <para><b>Neden yazıldı:</b> realtime <c>Join</c>/<c>Input</c> çerçeveleri <c>moduleId</c> taşır; bağlama hangi modüllerin var olduğunu bildirir.</para>
    /// </summary>
    public sealed class ModuleDescriptor
    {
        /// <summary>Tanımı oluşturur.</summary>
        /// <param name="moduleId">Modül kimliği.</param>
        /// <param name="name">Okunur ad.</param>
        public ModuleDescriptor(string moduleId, string name)
        {
            ModuleId = moduleId;
            Name = name;
        }

        /// <summary>Modül kimliği.</summary>
        public string ModuleId { get; }

        /// <summary>Okunur ad.</summary>
        public string Name { get; }
    }
}

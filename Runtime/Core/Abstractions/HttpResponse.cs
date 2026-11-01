using System;
using System.Collections.Generic;

namespace OpenPlay.Transport
{
    /// <summary>
    /// <see cref="IHttpTransport"/>'un döndürdüğü HTTP yanıtı.
    ///
    /// <para><b>Neden yazıldı:</b> <c>Set-Cookie</c> gibi çok değerli başlıkların ayrı girdiler olarak görünmesi gerekir
    /// (CSRF çerezini elle ayıklayan <c>SetCookieParser</c> virgülle birleştirilmiş tek dizgeye güvenemez; DESIGN §12.82).
    /// Bu yüzden başlıklar sıralı çift listesidir ve okuma büyük/küçük harf duyarsızdır.</para>
    /// </summary>
    public sealed class HttpResponse
    {
        /// <summary>Yanıtı oluşturur.</summary>
        /// <param name="status">HTTP durum kodu.</param>
        /// <param name="headers">Yanıt başlıkları, her değer ayrı girdi; <c>null</c> boş liste sayılır.</param>
        /// <param name="body">Yanıt gövdesi (çözülmüş bayt); <c>null</c> boş gövde sayılır.</param>
        public HttpResponse(int status, IReadOnlyList<KeyValuePair<string, string>> headers, byte[] body)
        {
            Status = status;
            Headers = headers ?? Array.Empty<KeyValuePair<string, string>>();
            Body = body ?? Array.Empty<byte>();
        }

        /// <summary>HTTP durum kodu.</summary>
        public int Status { get; }

        /// <summary>Yanıt başlıkları (sıralı çift listesi; çok değerli başlıklar ayrı girdiler).</summary>
        public IReadOnlyList<KeyValuePair<string, string>> Headers { get; }

        /// <summary>Çözülmüş yanıt gövdesi; asla <c>null</c> değildir.</summary>
        public byte[] Body { get; }

        /// <summary>Adı verilen başlığın bütün değerlerini sırayla döndürür (ad büyük/küçük harf duyarsız).</summary>
        /// <param name="name">Başlık adı.</param>
        /// <returns>Eşleşen değerler; başlık yoksa boş liste.</returns>
        public IReadOnlyList<string> GetHeaders(string name)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));
            List<string> values = null;
            for (var i = 0; i < Headers.Count; i++)
            {
                if (string.Equals(Headers[i].Key, name, StringComparison.OrdinalIgnoreCase))
                {
                    if (values == null) values = new List<string>();
                    values.Add(Headers[i].Value);
                }
            }
            return values ?? (IReadOnlyList<string>)Array.Empty<string>();
        }

        /// <summary>Adı verilen başlığın ilk değerini döndürür (ad büyük/küçük harf duyarsız).</summary>
        /// <param name="name">Başlık adı.</param>
        /// <returns>İlk değer; başlık yoksa <c>null</c>.</returns>
        public string GetHeader(string name)
        {
            var all = GetHeaders(name);
            return all.Count == 0 ? null : all[0];
        }
    }
}

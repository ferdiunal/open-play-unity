using System;
using System.Globalization;

namespace OpenPlay.Session
{
    /// <summary>
    /// Oyuncu oturumunun sırsız anlık görüntüsü (SPEC-0198 §8.3, spec §7 invariant 9).
    ///
    /// <para><b>Neden yazıldı:</b> arayüz oturumun durumunu ve kimliğini bu nesneden okur. Oturum ve yenileme belirteçleri, bootstrap sırrı ve parola
    /// bu nesneye ASLA girmez; <see cref="ToString"/> yalnız durumu ve üretimi yazar (e-posta dahil kişisel veri yazılmaz).
    /// Oturum açık değilken kimlik ve profil alanları <c>null</c>'dır (profil unutulur).</para>
    /// </summary>
    public sealed class SessionState
    {
        internal SessionState(
            SessionStatus status,
            Guid environmentId,
            long generation,
            Guid? playerId = null,
            Guid? sessionId = null,
            bool? isGuest = null,
            string displayName = null,
            string email = null)
        {
            Status = status;
            EnvironmentId = environmentId;
            Generation = generation;
            PlayerId = playerId;
            SessionId = sessionId;
            IsGuest = isGuest;
            DisplayName = displayName;
            Email = email;
        }

        /// <summary>Durum makinesi değeri.</summary>
        public SessionStatus Status { get; }

        /// <summary>İstemcinin bağlı olduğu ortam kimliği.</summary>
        public Guid EnvironmentId { get; }

        /// <summary>Kapsam üretimi (generation): oturum her kurulduğunda, kapandığında ya da yenilendiğinde artar; eski işlemleri çitlemek içindir.</summary>
        public long Generation { get; }

        /// <summary>Oyuncu kimliği; yalnız <see cref="SessionStatus.Authenticated"/> iken dolu.</summary>
        public Guid? PlayerId { get; }

        /// <summary>Sunucu oturum kimliği; yalnız <see cref="SessionStatus.Authenticated"/> iken dolu.</summary>
        public Guid? SessionId { get; }

        /// <summary>Oturum misafir mi (<c>null</c>: sunucu bildirmedi ya da oturum yok).</summary>
        public bool? IsGuest { get; }

        /// <summary>Görünen ad (profil okuması yoksa ya da geçersizse <c>null</c>).</summary>
        public string DisplayName { get; }

        /// <summary>E-posta adresi (misafir ve e-postasız oturumlarda <c>null</c>).</summary>
        public string Email { get; }

        /// <summary>Yalnız durum ve üretim; belirteç, e-posta ve ad yazılmaz.</summary>
        /// <returns>Sırsız özet.</returns>
        public override string ToString()
        {
            return "SessionState(status=" + Status + ", generation=" + Generation.ToString(CultureInfo.InvariantCulture) + ")";
        }
    }
}

using System;
using OpenPlay.Support;

namespace OpenPlay
{
    /// <summary>
    /// SDK'nın tek hata türü (spec §8.8; TS <c>CrxError</c> karşılığı).
    ///
    /// <para><b>Neden yazıldı:</b> uygulama <see cref="Kind"/>, <see cref="Status"/> ve <see cref="Code"/> ile karar verir; ham
    /// yanıt gövdesi, istek adresi, başlıklar, belirteçler ve iç istisna ZİNCİRİ bu türe girmez (spec §7 invariant 9). Metin
    /// alanları (<see cref="Code"/>, <see cref="Operation"/>, <see cref="Reference"/>, <see cref="Reason"/>) yalnız
    /// <c>[A-Za-z0-9._:-]{1,128}</c> desenine uyarsa korunur, aksi halde <c>null</c> olur. <see cref="Exception.Message"/> sabit biçimlidir
    /// (<c>OpenPlay SDK: Kind (Status)</c>); <see cref="ToString"/> yığın izi ve iç istisna yazmaz.</para>
    /// </summary>
    public sealed class OpenPlayException : Exception
    {
        /// <summary>Hata nesnesini oluşturur.</summary>
        /// <param name="kind">Sabit hata kategorisi.</param>
        /// <param name="status">Gerçek HTTP durum kodu; yerel/bağlantı hatasında <c>null</c>.</param>
        /// <param name="attempts">Gerçekten yapılan HTTP deneme sayısı; gönderim öncesi 0.</param>
        /// <param name="code">Sunucunun makine kodu (örn. <c>account_banned</c>); desene uymazsa <c>null</c> olur.</param>
        /// <param name="operation">Güvenli işlem etiketi (örn. <c>auth.sign_in_email</c>); desene uymazsa <c>null</c> olur.</param>
        /// <param name="deliveryState">Mutasyon teslim durumu; mutasyon değilse <c>null</c>.</param>
        /// <param name="reference">Sonuç referansı (sır içeremez); desene uymazsa <c>null</c> olur.</param>
        /// <param name="reason">Sunucunun makine nedeni (örn. <c>insufficient_balance</c>); desene uymazsa <c>null</c> olur.</param>
        public OpenPlayException(
            ErrorKind kind,
            int? status = null,
            int attempts = 0,
            string code = null,
            string operation = null,
            DeliveryState? deliveryState = null,
            string reference = null,
            string reason = null)
            : base(FormatMessage(kind, status))
        {
            Kind = kind;
            Status = status;
            Attempts = attempts;
            Code = Guard.SafeMetadata(code);
            Operation = Guard.SafeMetadata(operation);
            DeliveryState = deliveryState;
            Reference = Guard.SafeMetadata(reference);
            Reason = Guard.SafeMetadata(reason);
        }

        /// <summary>Sabit hata kategorisi.</summary>
        public ErrorKind Kind { get; }

        /// <summary>Gerçek HTTP durum kodu; yerel/bağlantı hatasında <c>null</c>.</summary>
        public int? Status { get; }

        /// <summary>Gerçekten yapılan HTTP deneme sayısı; gönderim öncesi 0.</summary>
        public int Attempts { get; }

        /// <summary>Süzülmüş makine kodu ya da <c>null</c>.</summary>
        public string Code { get; }

        /// <summary>Süzülmüş işlem etiketi ya da <c>null</c>.</summary>
        public string Operation { get; }

        /// <summary>Mutasyonun teslim durumu ya da <c>null</c>.</summary>
        public DeliveryState? DeliveryState { get; }

        /// <summary>Süzülmüş sonuç referansı ya da <c>null</c>.</summary>
        public string Reference { get; }

        /// <summary>Süzülmüş ret nedeni ya da <c>null</c>.</summary>
        public string Reason { get; }

        /// <summary>Yalnız kategori, durum, kod ve işlem içeren tek satırlık gösterim (yığın izi ve iç istisna yok).</summary>
        /// <returns>Örn. <c>OpenPlayException: kind=Http status=403 code=account_banned operation=auth.sign_in_email</c>.</returns>
        public override string ToString()
        {
            var text = "OpenPlayException: kind=" + Kind;
            if (Status.HasValue) text += " status=" + Status.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (Code != null) text += " code=" + Code;
            if (Operation != null) text += " operation=" + Operation;
            return text;
        }

        private static string FormatMessage(ErrorKind kind, int? status)
        {
            return status.HasValue
                ? "OpenPlay SDK: " + kind + " (" + status.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")"
                : "OpenPlay SDK: " + kind;
        }
    }
}

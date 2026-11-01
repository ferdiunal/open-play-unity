using System;
using OpenPlay.Support;

namespace OpenPlay.Plugins
{
    /// <summary>
    /// Plugin tel kodlama profili (SPEC-0198 P27; TS <c>PluginCodecProfile</c> karşılığı).
    ///
    /// <para><b>Neden yazıldı:</b> profil bir enum'dur (AGENTS §11); tel dizgesi yalnız <see cref="PluginCodecProfiles"/> üzerinden okunur ve yazılır,
    /// bilinmeyen değer <see cref="ErrorKind.Contract"/> hatasıdır.</para>
    /// </summary>
    public enum PluginCodecProfile
    {
        /// <summary>Eski profil: sayılar kayıpsız JSON sayısı (<c>rest-v0-lossless-number</c>).</summary>
        RestV0LosslessNumber,

        /// <summary>Güncel profil: <c>int64</c>/<c>uint64</c> ondalık metin olarak taşınır (<c>plugin-v1-decimal-int64</c>).</summary>
        PluginV1DecimalInt64,
    }

    /// <summary>
    /// <see cref="PluginCodecProfile"/> için tek dönüştürücü kanal (tel dizgesi ↔ enum).
    ///
    /// <para><b>Neden yazıldı:</b> elle <c>switch</c> dizgesi yazmak yasaktır (AGENTS §11); bilinmeyen dizge sessizce geçilmez.</para>
    /// </summary>
    public static class PluginCodecProfiles
    {
        /// <summary>Profili tel dizgesine çevirir.</summary>
        /// <param name="profile">Profil.</param>
        /// <returns>Örn. <c>plugin-v1-decimal-int64</c>.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Contract"/>: tanımsız enum değeri.</exception>
        public static string ToWire(PluginCodecProfile profile)
        {
            switch (profile)
            {
                case PluginCodecProfile.RestV0LosslessNumber: return "rest-v0-lossless-number";
                case PluginCodecProfile.PluginV1DecimalInt64: return "plugin-v1-decimal-int64";
                default: throw new OpenPlayException(ErrorKind.Contract, null, 0, "plugin_codec_profile_unknown", "plugin.codec_profile");
            }
        }

        /// <summary>Tel dizgesini profile çevirir.</summary>
        /// <param name="wire">Tel dizgesi.</param>
        /// <param name="profile">Başarılıysa profil.</param>
        /// <returns>Bilinen bir dizgeyse <c>true</c>.</returns>
        public static bool TryParse(string wire, out PluginCodecProfile profile)
        {
            foreach (PluginCodecProfile candidate in Enum.GetValues(typeof(PluginCodecProfile)))
            {
                if (string.Equals(ToWire(candidate), wire, StringComparison.Ordinal))
                {
                    profile = candidate;
                    return true;
                }
            }
            profile = default;
            return false;
        }
    }

    /// <summary>
    /// Bir plugin bağlamasının (ya da oyunun kabul ettiği beklentinin) tam eşitlik kimliği (SPEC-0198 P27; TS <c>PluginCompatibilityPin</c>).
    ///
    /// <para><b>Neden yazıldı:</b> üretilmiş kod belirli bir şema özetine (<see cref="SchemaSha256"/>) karşı üretilmiştir; sunucu ya da oyun
    /// manifesti başka bir şemayı gösteriyorsa istemci sessizce çalışmak yerine <see cref="ErrorKind.UpgradeRequired"/> verir.
    /// <b>Sürüm semver olarak yorumlanmaz:</b> <see cref="Version"/> verilmişse birebir metin eşitliği aranır; <c>null</c> ise karşılaştırılmaz.</para>
    /// </summary>
    public sealed class PluginPin
    {
        /// <summary>Uyuşmazlık hatasının makine kodu.</summary>
        public const string MismatchCode = "plugin_binding_mismatch";

        /// <summary>Pin'i oluşturur (doğrulama <see cref="AssertCompatible"/> ve bağlama sırasındadır).</summary>
        /// <param name="pluginId">Plugin ad alanı (örn. <c>package-ride</c>).</param>
        /// <param name="schemaSha256">Çözümlenmiş şemanın küçük harf 64 onaltılık SHA-256 özeti.</param>
        /// <param name="protocolVersion">Realtime protokol ana sürümü (en az 1).</param>
        /// <param name="codecProfile">Tel kodlama profili.</param>
        /// <param name="version">Verilirse birebir eşleşecek artifact sürümü; <c>null</c> ise denetlenmez.</param>
        public PluginPin(string pluginId, string schemaSha256, int protocolVersion, PluginCodecProfile codecProfile, string version = null)
        {
            PluginId = pluginId;
            SchemaSha256 = schemaSha256;
            ProtocolVersion = protocolVersion;
            CodecProfile = codecProfile;
            Version = version;
        }

        /// <summary>Plugin ad alanı.</summary>
        public string PluginId { get; }

        /// <summary>Çözümlenmiş şema SHA-256 (küçük harf onaltılık, 64 karakter).</summary>
        public string SchemaSha256 { get; }

        /// <summary>Realtime protokol ana sürümü.</summary>
        public int ProtocolVersion { get; }

        /// <summary>Tel kodlama profili.</summary>
        public PluginCodecProfile CodecProfile { get; }

        /// <summary>Beklenen birebir sürüm metni; <c>null</c> ise denetlenmez.</summary>
        public string Version { get; }

        /// <summary>
        /// Bağlamanın pin'ini beklentiyle karşılaştırır: kimlik, şema özeti, protokol ve kodlama profili her zaman, sürüm yalnız
        /// beklentide verilmişse birebir eşit olmalıdır; bozuk pin (biçim) de uyuşmazlıktır (fail-closed).
        /// </summary>
        /// <param name="binding">Bağlamanın pin'i.</param>
        /// <param name="expected">Oyunun beklentisi.</param>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.UpgradeRequired"/> + <see cref="MismatchCode"/>.</exception>
        public static void AssertCompatible(PluginPin binding, PluginPin expected)
        {
            if (binding == null || expected == null || !binding.IsWellFormed() || !expected.IsWellFormed()
                || !string.Equals(binding.PluginId, expected.PluginId, StringComparison.Ordinal)
                || !string.Equals(binding.SchemaSha256, expected.SchemaSha256, StringComparison.Ordinal)
                || binding.ProtocolVersion != expected.ProtocolVersion
                || binding.CodecProfile != expected.CodecProfile
                || (expected.Version != null && !string.Equals(binding.Version, expected.Version, StringComparison.Ordinal)))
            {
                throw Mismatch("plugin.binding");
            }
        }

        internal static OpenPlayException Mismatch(string operation)
        {
            return new OpenPlayException(ErrorKind.UpgradeRequired, null, 0, MismatchCode, operation);
        }

        internal bool IsWellFormed()
        {
            return PluginPaths.IsSafeIdentifier(PluginId, 256)
                && PluginPaths.IsSha256(SchemaSha256)
                && ProtocolVersion >= 1
                && Enum.IsDefined(typeof(PluginCodecProfile), CodecProfile)
                && (Version == null || (Version.Length >= 1 && Version.Length <= 128 && PluginPaths.IsSafeToken(Version, 128)));
        }
    }
}

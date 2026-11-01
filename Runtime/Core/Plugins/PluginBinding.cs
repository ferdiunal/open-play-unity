using System;
using System.Collections.Generic;

namespace OpenPlay.Plugins
{
    /// <summary>
    /// Bir eklentiye bağlama: pin + işlem listesi + modül listesi (SPEC-0198 P27; TS <c>PluginBinding</c>).
    ///
    /// <para><b>Neden yazıldı:</b> üretilmiş package-ride bağlaması (Görev 14) ve elle yazılmış bağlamalar aynı veri biçimini kullanır;
    /// <see cref="PluginClient"/> yalnız bu nesneyi bilir. Nesne değişmezdir; işlem adları benzersiz olmalıdır.</para>
    /// </summary>
    public sealed class PluginBinding
    {
        private readonly Dictionary<string, OperationDescriptor> _byName = new Dictionary<string, OperationDescriptor>(StringComparer.Ordinal);

        /// <summary>Bağlamayı oluşturur.</summary>
        /// <param name="pin">Bağlamanın üretildiği şemanın pin'i.</param>
        /// <param name="operations">İşlemler (adlar benzersiz).</param>
        /// <param name="modules">Modüller; <c>null</c> boş sayılır.</param>
        /// <exception cref="ArgumentNullException"><paramref name="pin"/> ya da <paramref name="operations"/> <c>null</c> ise.</exception>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Codegen"/>: yinelenen ya da boş işlem adı.</exception>
        public PluginBinding(PluginPin pin, IReadOnlyList<OperationDescriptor> operations, IReadOnlyList<ModuleDescriptor> modules = null)
        {
            Pin = pin ?? throw new ArgumentNullException(nameof(pin));
            if (operations == null) throw new ArgumentNullException(nameof(operations));
            var list = new List<OperationDescriptor>(operations.Count);
            foreach (var operation in operations)
            {
                if (operation == null || string.IsNullOrEmpty(operation.Name) || _byName.ContainsKey(operation.Name))
                {
                    throw new OpenPlayException(ErrorKind.Codegen, null, 0, "plugin_operation_invalid", "plugin.binding");
                }
                _byName.Add(operation.Name, operation);
                list.Add(operation);
            }
            Operations = list;
            Modules = modules == null ? new List<ModuleDescriptor>() : new List<ModuleDescriptor>(modules);
        }

        /// <summary>Bağlamanın pin'i.</summary>
        public PluginPin Pin { get; }

        /// <summary>İşlemler.</summary>
        public IReadOnlyList<OperationDescriptor> Operations { get; }

        /// <summary>Modüller.</summary>
        public IReadOnlyList<ModuleDescriptor> Modules { get; }

        /// <summary>Bağlamanın pin'ini beklentiyle birebir karşılaştırır (<see cref="PluginPin.AssertCompatible"/>).</summary>
        /// <param name="expected">Oyunun beklentisi.</param>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.UpgradeRequired"/>.</exception>
        public void AssertCompatible(PluginPin expected) => PluginPin.AssertCompatible(Pin, expected);

        internal bool TryGetOperation(string name, out OperationDescriptor operation)
        {
            if (name == null)
            {
                operation = null;
                return false;
            }
            return _byName.TryGetValue(name, out operation);
        }
    }
}

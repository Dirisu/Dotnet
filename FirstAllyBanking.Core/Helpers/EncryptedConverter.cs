using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FirstAllyBanking.Core.Helpers
{
    public class EncryptedConverter : ValueConverter<string, string>
    {
        public EncryptedConverter(ICryptographyService crypto, ConverterMappingHints? hints = null)
            : base(v => crypto.Encrypt(v), v => crypto.Decrypt(v), hints) { }
    }
}

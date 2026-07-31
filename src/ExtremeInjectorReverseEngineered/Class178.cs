// Class178 — original string decrypter (Babel .NET obfuscated resource lookup).
//
// In the original assembly, smethod_0(N) loads the {f4f5d655-...} resource,
// decompresses it (LZMA via Ionic.Zip wrapper), and decodes string N from
// a base64-encoded blob. The whole chain depends on Babel's runtime tamper
// checks and the f4f5d655-... manifest resource.
//
// For the reverse-engineered build we pre-extracted all 405 strings at
// analysis time (see /tools/StringDumper) and ship them as a static
// dictionary in StringTable.cs. smethod_0 just does a dictionary lookup.
//
// Callers are unchanged: Class178.smethod_0(int) -> string.

using System.Collections.Generic;

internal sealed class Class178
{
    public static string smethod_0(int id)
    {
        string v;
        if (StringTable.Values.TryGetValue(id, out v))
        {
            return v;
        }
        return null;
    }
}

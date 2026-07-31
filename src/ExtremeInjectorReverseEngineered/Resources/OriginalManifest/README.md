# Original manifest resources

The inspected `ExtremeInjector-stage1b-crx-bl.exe` (SHA-256
`59E5F70F1AC0CAB47F265F6566B872AA901553D9C38EF135E29D260A5CB9288D`) contains
14 embedded manifest resources. This directory retains the 11 resources used by
the reconstructed application byte-for-byte. The two protector payloads and one
empty obfuscated-name artifact are documented below but deliberately omitted
from the clean build.

Logical names are recorded below as Base64 of their UTF-8 bytes. This avoids
ambiguity for backslashes, quotes, XML metacharacters, and the U+0014 name of
`manifest-010.bin`.

- `manifest-000.bin` (removed) — Goliath string-table blob, replaced by verified inline literals; name `e2Y0ZjVkNjU1LWQzZjUtNGVjZi05YTUzLTNhMmZlNGFmYmE5Yn0=`; 10,596 bytes; SHA-256 `9D83675296F0DA3B47F84B2AF42D0F357B3CBB93FBBEF74F4E674BECD8EF5275`
- `manifest-001.bin` — name `Rm9ybTEucmVzb3VyY2Vz`; 4,614 bytes; SHA-256 `636EAE33898522FE8D0BC6A3BC493883A2382FC41F16669342D2DD3646D477A3`
- `manifest-002.bin` — name `Rm9ybTQucmVzb3VyY2Vz`; 15,652 bytes; SHA-256 `CF645C574C8A89DF3D7B7A9EDADF5F7E923E17ED5CBF5C74AFE3A7047543AB4F`
- `manifest-003.bin` (removed) — empty resource set with no runtime references; name `PzE4WlwsWWNUdDUhXCtVckpoN3NISkJjYjkoLnJlc291cmNlcw==`; 180 bytes; SHA-256 `E13ED2C59366D0EEA74863FD71A81F0CB977CCE1EDFDE304FC538690A4F6AC89`
- `manifest-004.bin` — name `TmJcJlY0P1g5IlxdaFVidEctPklqbktHWSEhLnJlc291cmNlcw==`; 15,652 bytes; SHA-256 `CF645C574C8A89DF3D7B7A9EDADF5F7E923E17ED5CBF5C74AFE3A7047543AB4F`
- `manifest-005.bin` — name `ckY5RlhCcGducHBuXFskei8tXk9kNC1BIyQucmVzb3VyY2Vz`; 15,652 bytes; SHA-256 `CF645C574C8A89DF3D7B7A9EDADF5F7E923E17ED5CBF5C74AFE3A7047543AB4F`
- `manifest-006.bin` — name `enopal9EPkM1NSI8eXgpfjBCXCZJPGR7RCMucmVzb3VyY2Vz`; 15,652 bytes; SHA-256 `CF645C574C8A89DF3D7B7A9EDADF5F7E923E17ED5CBF5C74AFE3A7047543AB4F`
- `manifest-007.bin` — name `RXh0cmVtZUluamVjdG9yLlByb3BlcnRpZXMuUmVzb3VyY2VzLnJlc291cmNlcw==`; 180 bytes; SHA-256 `E13ED2C59366D0EEA74863FD71A81F0CB977CCE1EDFDE304FC538690A4F6AC89`
- `manifest-008.bin` — name `e2M2MWNkNDZkLTlkNzUtNDM3Zi04MjcwLTUyNDk4NTRmOTMxZn0=`; 520,396 bytes; SHA-256 `6D1DB166CC98521B11F217D987686AB905693F94CFFC2FB5A5BBF494778CF5ED`
- `manifest-009.bin` — name `IXdGIjchV2pDVXo2ID9cJkN5XCZUc29gPE4iLnJlc291cmNlcw==`; 15,652 bytes; SHA-256 `CF645C574C8A89DF3D7B7A9EDADF5F7E923E17ED5CBF5C74AFE3A7047543AB4F`
- `manifest-010.bin` (removed) — Goliath dynamic-method/anti-tamper control blob; name `FA==`; 842 bytes; SHA-256 `A033B1312834E03D7A91E00E55384011CACA7198F9D6862C148C9023F3C5C76D`
- `manifest-011.bin` — name `PU09dTtTXCxOe3BlT2twI059XFtaR1xcUWVIIi5yZXNvdXJjZXM=`; 15,652 bytes; SHA-256 `CF645C574C8A89DF3D7B7A9EDADF5F7E923E17ED5CBF5C74AFE3A7047543AB4F`
- `manifest-012.bin` — name `ezVhM2U1NGMzLTA1NTYtNDc4MC1iZDE5LWU2OTJjNGM1NTMyM30=`; 153,740 bytes; SHA-256 `4EC082599646120924AD0139BAE101CFE76F487A38E4DB68360870F34A73D61C`
- `manifest-013.bin` — name `N3JMUHZsNWdHXFwnZHxkWDhyQ2k8bE1JRiMucmVzb3VyY2Vz`; 15,652 bytes; SHA-256 `CF645C574C8A89DF3D7B7A9EDADF5F7E923E17ED5CBF5C74AFE3A7047543AB4F`

## Runtime form-name normalization

`ComponentResourceManager(typeof(T))` searches for `T.FullName +
".resources"`. Six form types had obfuscated resource names in the cleaned
binary even though all seven icon-only resource payloads are byte-identical and
contain the single key `$this.Icon`. The project therefore uses these clean
logical names while this document retains the original names above:

- `manifest-001.bin` -> `Form1.resources` (contains `logoPictureBox.BackgroundImage`)
- `manifest-004.bin` -> `Form2.resources`
- `manifest-005.bin` -> `Form3.resources`
- `manifest-002.bin` -> `Form4.resources`
- `manifest-006.bin` -> `Form5.resources`
- `manifest-009.bin` -> `GForm0.resources`
- `manifest-011.bin` -> `GForm1.resources`
- `manifest-013.bin` -> `GForm2.resources`

`Form0` does not construct a `ComponentResourceManager` and has no corresponding
form resource lookup in the reconstructed source.

The original manifest also lists three linked resources (`4eOIfHoFDD6`,
`HdSyDCMcYK`, and `58vISEOz0SZ4`). They are not embedded in the executable and
no corresponding files were present beside the inspected target, so they are
not synthesized here.

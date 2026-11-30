# Hosted installation 18.12.12412.261 bound to the existing Windows cipher package (D-1241)

## What changed on the hosted image

GitHub's hosted image `windows-2025-vs2026` moved to version 20261123.321. Its
[official inventory](https://github.com/actions/runner-images/blob/win25-vs2026/20261123.321/images/windows/Windows2025-VS2026-Readme.md)
names Visual Studio installation 18.12.12412.261. The CI job "Windows build" of run 46416603786 on commit
22df2b49 observed it (`Observe-WindowsToolchain.ps1`, raised as a notice): tool set 14.52.37025, Windows SDK
10.0.26100.0, and the already reviewed `cl.exe` 19.52.37029.0 with SHA-256
`87b094e4fb3c646247b8eb515b5daa4fd73f991fe7cc42e98c0c9e3d3805d6fb` and a valid Microsoft signature. The
step "Review Windows native toolchain" refused the installation, because it was not reviewed. That refusal
was correct: a matching compiler is not a matching output (D-478, D-683, D-1240).

## Producer run

Branch `shahram/native-producer-4.19.0-candidate.12`, commit c44e8137, workflow "Native cipher candidates"
in producer-only mode. The commit adds the installation to `windows.compiler.acceptance.json` and names it
in `windows.producer.request.json` with the unpublished export identity 4.19.0-candidate.12. No compiler
hash, no signature, tool set or SDK predicate and no package pin changed; `inputs.lock.json` is
byte-identical (SHA-256 of the CRLF working copy `770688af8a3774f695f8a2119574376e8c2b5b34bc6af4d777f62654b2d07de6`).

All five independent attempts received the requested installation and completed every producer step:

| Job | Installation received | Result |
| --- | --- | --- |
| 141861004674 (attempt 1) | 18.12.12412.261 | success |
| 141861004753 (attempt 2) | 18.12.12412.261 | success |
| 141861004470 (attempt 3) | 18.12.12412.261 | success |
| 141861004685 (attempt 4) | 18.12.12412.261 | success |
| 141861004699 (attempt 5) | 18.12.12412.261 | success |

Each job, according to its steps and notices:

* passed the identity and request fixtures and qualified the installed compiler: `cl.exe` 19.52.37029.0,
  SHA-256 87b094e4…d6fb, tool set 14.52.37025, SDK 10.0.26100.0 (both host proofs name 18.12.12412.261);
* built two fresh `sqlcipher.dll` with the same SHA-256
  `2648334b7bf285e697571c486dbeb2d729d9ba57f7f6b8be99661643e841c87c` – ten fresh builds with one result;
* passed the original schema qualification (`Test-Windows.ps1`);
* found the diagnostics equal to the recorded inventory of tool set 14.52.37025
  (`windows.warnings.msvc-14.52.37025.baseline.json`), so no proposal was raised and nothing new had to be
  reviewed, and passed the diagnostic refusal cases;
* exported the same unpublished package `Vafadar.Native.SqlCipher.Windows.4.19.0-candidate.12.nupkg`,
  SHA-256 `e9bc56c0a7a5963f4329a75caee4fe47e48a10ef8c65a170fa987077dca63bb6`, 1,718,851 bytes.

The Android job is skipped in the producer-only lane.

## Comparison with candidate.11

Package entries (SHA-256), equal in all five jobs:

| Entry | SHA-256 | Compared with pinned candidate.11 |
| --- | --- | --- |
| `Vafadar.Native.SqlCipher.Windows.nuspec` | `90f5369fd47452c6fbda20eeaa2afc224c00d5b50a0ca882dc1dac465a373b28` | differs in the version field only |
| `buildTransitive/Vafadar.Native.SqlCipher.Windows.targets` | `ae6bf2c63879b3742b664d7e591111a66e30d3f8860024db548095210298eb12` | equal |
| `licenses/ThirdPartyNotices.txt` | `bc6ff61372c8c7a98b0fce76dc7375026e5fd7076155323d8632534d4f62b22b` | equal |
| `manifest.json` | `e1f4b7b509ddf3c44992cd233be3a8907268274b0fbfeeed23b754c9122b2008` | equal |
| `runtimes/win-x64/native/sqlcipher.dll` | `2648334b7bf285e697571c486dbeb2d729d9ba57f7f6b8be99661643e841c87c` | equal |

The nuspec was checked without the artifact: the template of `Pack-Windows.ps1`, expanded locally with the
managed provider version of the unchanged lock, has SHA-256 90f5369f…3b28 for version 4.19.0-candidate.12
(the value of the notices), 647de2e7…8ee9 for 4.19.0-candidate.11 (the pinned value) and 1e9395b1…6e4f for
4.19.0-candidate.9 (its pinned value). So the only difference between the export and the pinned package is
the version number of the export identity. The manifest read from the notice is the manifest of
candidate.11: the same sources and tag objects, `inputLockSha256` 770688af…7de6, crypto profile
48709be0…4980, options, native dependencies, compiler record and the one reviewed executable.

## Decision

As for installation 18.11.12328.437 and candidate.9 (D-683): the installation reproduces an existing
immutable package byte for byte, so it is bound to that package and no new package identity is created.

* `windows.hosted20261116.package.contents.json`: `hostedInstallationVersions` gains 18.12.12412.261.
  Version 4.19.0-candidate.11 and its five entry hashes are unchanged.
* `Resolve-ReviewedWindowsProducer` selects `hosted20261116` for 18.12.12405.243 and 18.12.12412.261 with
  compiler 87b094e4…d6fb only; the fixtures of `Test-WindowsToolchain.ps1` gain the positive selection and
  the refusal of the earlier compiler on the new installation.
* Candidate.12 was an export identity of the producer run only. It is not published, not selected and not
  a consumer identity; a later producer request uses candidate.13 or newer.
* An installation whose producer run gives other bytes still needs an immutable variant and version of its
  own, as before.

## Limits

* The development machine has no Visual Studio C++ tools. Locally only the metadata fixtures (12
  producer-identity and 19 producer-request cases), the selection of the variant for the new installation
  with its two refusals, and the nuspec comparison ran. Compiler acceptance, native builds, schema
  qualification and packaging ran on GitHub only.
* Logs and artifacts of the jobs were not read (no GitHub login on the development machine); the evidence
  is the public check runs, their steps and their notices. The producer artifacts stay on GitHub for 14 days.
* This qualifies a build host for the Windows development build. It is not acceptance of the app, of
  Android or iOS, of key recovery or of a release. The Android package and its pins are unchanged.

## Ordinary lanes on main

Merge commit 947e9a24, one check of the public check runs:

* "Windows build" (CI), job 141874780609, received installation 18.12.12412.261 with tool set 14.52.37025
  and succeeded in every step: it qualified the compiler, selected hosted20261116, built the package from
  the official sources and reproduced every pinned entry of candidate.11, including its nuspec.
* "Windows reproducibility and actual protected persistence" (Native cipher candidates), job 141874782178,
  received the same installation and completed the ordinary native lane: compiler qualification and
  refusal fixtures, two equal fresh outputs with the diagnostic gate inside each build, every pinned entry
  of candidate.11 reproduced, diagnostic refusals, fresh-process reopening and the protected workloads.
* "Official Android slices and stock cipher suite", job 141874781714, failed in the step "Check non-root
  Linux workspace ownership", which restores the reviewed Linux host image, before any native build. The
  commit changes no file of that lane (`eng/native/sqlcipher/Linux`, the Android scripts and both locks
  are unchanged). The log was not read. A probe from the development machine shortly afterwards received
  HTTP 502 from `snapshot.ubuntu.com` for the `noble-updates` and `noble-security` indexes of the pinned
  snapshot and HTTP 200 a minute later; this is a plausible cause, not an established one. The gate was not
  changed. The result of the next run of the lane is recorded in `eng/native/sqlcipher/README.md`.
* On the following commit ee86c2c4 (documentation only) "Windows build" (141890277318) and the native Windows
  job (141890278635) succeeded again on installation 18.12.12412.261, and the Android job (141890277848)
  failed again in the same step after eight minutes. So that failure is not a single transient event. The
  package step of the pinned snapshot (`apt-get update` and the installation of the host packages) was
  repeated in a disposable container on the development machine and succeeded; the cause lies elsewhere in
  the restoration of the host image or in `Test-ContainerWorkspace.ps1` and is not established. It is an
  open problem of the Android lane, independent of the Windows installation, and nothing was weakened for it.
* "Libraries and tests" and CodeQL for C# completed successfully on 947e9a24, so every job of the CI
  workflow succeeded on that commit.
* "Android build" and the three browser jobs of Dastan succeeded; "Libraries and tests" and CodeQL for C#
  were still running at that check.

# Source-built native cipher producers

Source, compiler, diagnostic, compatibility and immutable package checks are independent gates.

`Observe-WindowsToolchain.ps1` records only public installed compiler metadata before
the existing qualification in CI. It neither executes nor admits an unreviewed compiler.
The31October host18.11.12328.437 is now bound to the existing candidate9 producer only
after its actual signed executable, two fresh outputs and complete package entries are
reviewed below; local baseline evidence alone is not hosted proof.
[Current observed drift and unchanged gates](../../../src/Apps/Zanance/docs/quality/retired-billing-review-and-hosted-compiler-drift.md).

## Producer request for hosted installation 18.12.12412.261 (candidate.12)

Hosted image `windows-2025-vs2026` 20261123.321 carries installation 18.12.12412.261. The CI job
"Windows build" 46416603786 on commit 22df2b49 observed it with tool set 14.52.37025 and the already
reviewed `cl.exe` 19.52.37029.0 (SHA-256 `87b094e4fb3c646247b8eb515b5daa4fd73f991fe7cc42e98c0c9e3d3805d6fb`,
valid Microsoft signature), and refused it, because the installation was not reviewed. A matching compiler
is not a matching output (D-478, D-683, D-1240): the branch `shahram/native-producer-4.19.0-candidate.12`
admits only this installation to the producer-only lane. Candidate.12 is an unpublished export identity.
Two equal fresh outputs, the schema and diagnostic gates and the actual package entries decide whether the
installation is bound to the identical existing package or needs an immutable variant of its own. The
compiler hashes, the signature, tool set and SDK predicates and `inputs.lock.json` are unchanged.

On commit c44e8137 all five producer attempts (jobs 141861004674, 141861004753, 141861004470, 141861004685,
141861004699) received the requested installation and completed every step. Each built two fresh outputs
with SHA-256 `2648334b7bf285e697571c486dbeb2d729d9ba57f7f6b8be99661643e841c87c`, found the diagnostics equal
to the recorded inventory of tool set 14.52.37025, passed the schema qualification and exported the same
package (`e9bc56c0a7a5963f4329a75caee4fe47e48a10ef8c65a170fa987077dca63bb6`). Library, manifest, targets and
notices are byte-identical to pinned candidate.11; the nuspec differs in its version field only. Therefore,
as in D-683, only the installation is added to `hostedInstallationVersions` of
`windows.hosted20261116.package.contents.json`. Candidate.11 and its five entry hashes are unchanged, and
candidate.12 is not a consumer identity.
On merge commit 947e9a24 the CI job "Windows build" (141874780609) and the ordinary native Windows job
(141874782178) both received installation 18.12.12412.261, built from source and reproduced every pinned
entry of candidate.11. The Android job of that run (141874781714) failed while restoring the reviewed Linux
host image, before any native build and without a change to its inputs; its log was not read. On ee86c2c4 both
Windows jobs succeeded again (141890277318, 141890278635) and the Android job (141890277848) failed again in
the same step; this open problem of the Android lane is independent of the Windows installation.
[Evidence and limits](../../../src/Apps/Zanance/docs/quality/hosted-installation-18-12-12412-windows-producer.md) (D-1241).

## Producer request for MSVC 14.52.37025 (candidate.11)

Hosted image `windows-2025-vs2026` 20261116.315 carries installation 18.12.12405.243 with the MSVC
tool sets 14.29.30133, 14.44.35207 and 14.52.37025; the reviewed tool set 14.51.36231 is gone from it.
`windows.compiler.acceptance.json` (schema 3) therefore names the tool set of every accepted compiler,
and a host qualifies with exactly one reviewed tool set whose installed `cl.exe` has the reviewed bytes,
file version and Microsoft signature. `inputs.lock.json` is unchanged: it keeps naming the first
reviewed tool set, because its hash is bound into the qualified Android package, and it is no longer
the source of the tool set that is used.

The branch `shahram/native-producer-4.19.0-candidate.11` requests installation 18.12.12405.243 with
`cl.exe` 19.52.37029.0 (SHA-256 `87b094e4fb3c646247b8eb515b5daa4fd73f991fe7cc42e98c0c9e3d3805d6fb`).
The image is rolled out gradually. The first run on commit 5842e4fa received the earlier installation
18.11.12328.437 and was refused before any native build, as requested; it qualifies nothing.

Producer job 135550645721 on commit 6b6ee158 received the requested installation. The signed compiler
qualified, both fresh native outputs have SHA-256
`2648334b7bf285e697571c486dbeb2d729d9ba57f7f6b8be99661643e841c87c`, and the original schema
qualification passed. The job then stopped at the diagnostic gate, because no inventory was recorded
for tool set 14.52.37025, and raised the proposed inventory as notices (SHA-256
`e7620eb221340da41f116fa1d775146b5b35379daaddc29eb012386ff45d210c`, verified after reassembly).
Its 508 diagnostics at 503 sites in 160 official sources equal the inventory of tool set 14.51.36231 in
every site, code, message, multiplicity and source binding; it is recorded as
`windows.warnings.msvc-14.52.37025.baseline.json`. An inventory records drift only and accepts the
safety of no warning. The jobs on commits ff0fcabd and c644c14a received the earlier installation again and
were refused.

Producer qualification then makes five independent attempts. On commit 70b3fde6 two attempts received the
earlier installation and were refused; jobs 135563662849, 135563663445 and 135563664010 received the requested
one and completed every step. Each built the same two fresh outputs (2648334b…c87c), passed schema and
diagnostic gates and exported the same unpublished package, SHA-256
`0de4f749c75418726d0bb67ce5739bfa5337a28627589ab96ebbc73a2b0d17f2`. Its five entries are pinned in
`windows.hosted20261116.package.contents.json` as version 4.19.0-candidate.11, selected only for installation
18.12.12405.243 with compiler 87b094e4…d6fb. Candidate.7, .8 and .9 are unchanged; candidate.10 was never a
consumer identity. Ordinary lanes build from the official sources and must reproduce every pinned entry.
On merge commit 49130231 the CI job "Windows build" (135576183792) received installation 18.12.12405.243,
built from source and reproduced every pinned entry of candidate.11. The native job of the same commit
(135576005580) received installation 18.11.12328.437 and reproduced candidate.9 under the new policy schema.
[Evidence and limits](../../../src/Apps/Zanance/docs/quality/msvc-14-52-windows-producer.md).

## Qualified 31 October hosted producer identity (D-683)

Original native run41185441600/job124491318973 on e1cbb1be observes installer
18.11.12328.437 with actual compiler19.51.36260.0/SHA256
`b0a1818ebae6da7f18230a84e76ce839212584ac4c2ab55b97a0d5268085da57`, valid Microsoft
signature, pinned tools14.51.36231 and SDK10.0.26100.0 present. These executable bytes
already belong to the reviewed compiler policy; this is actual hosted evidence, not
a substituted local installer fixture. The exact official runner inventory is linked
from the policy. Neither compiler hashes nor signature/tools/SDK predicates change.

The separate `shahram/native-producer-4.19.0-candidate.10` branch admits only this
observed installer metadata to the existing producer-only lane. Candidate.10 is an
unpublished export identity; it is not a consumer or Main adoption. Require two fresh
equal native outputs, original source/diagnostic/schema gates and actual archive-entry
review before deciding whether this host can reuse an already identical consumer or
requires a new immutable package version. Never merge the installer-only policy as
completed consumer recovery, change existing package-entry pins or rerun Android here.

The corrected producer [run41190613268](https://github.com/shahramvafadar/Vafadar.Apps/actions/runs/41190613268)
actually uses the requested installer18.11.12328.437 and completes successfully on
commitc465169fd6032ca74753da8c917a0fb15d05c954. Both fresh DLLs have SHA256
`b02ca2545492b8584b2c15010ac24f6fc5a2b5e6e45a11c6c4ba825ccf277744`, exactly the
existing immutable candidate9. The actual53 migrations, compiled model, key/tamper,
encrypted portable restore and complete staging schema/typed-row checks pass. These
are the original Windows compatibility checks, not phone/key-recovery acceptance.

The archived producer ZIP digest is
`d8889d8115d8e6046350e040e1189d14f31f92cd868864138e56193289f037c7`.
Its exported candidate10 package digest is
`2726d8f274d4a4cb055a7b92867b677c15c74d3ab93ddfe78ba62a538a9d8a75`.
All five entry names match candidate9: native DLL, targets, notices and manifest are
byte-identical; the nuspec is byte-identical after restoring only its one version field
from candidate10 to candidate9 for comparison. Candidate10 is not published or selected.
Only the newly qualified installer is added to candidate9's hosted provenance list;
its version and every immutable entry hash remain unchanged. Twenty-nine compiler and
producer-selection checks pass, including rejection of the wrong reviewed compiler on
the new installer. No local native/schema execution or Android success is replayed.
The ordinary Main lane must still demonstrate its complete current-head result after
this exact producer binding; producer-only green is not overall CI or release acceptance.

The first producer run41186798703 actually receives the older image20261021.278.1/
installer18.11.12315.225. Its two fresh native outputs both equal the existing candidate9
DLL, but they do not qualify the requested newer host. Original schema execution then
stops at a real current source-closure compile error: both independent compatibility
projects omit `BackupRestorePublication`, now required by the original protected receiver.
Link that actual production helper rather than removing its publication checks or
introducing a stub. Strict Windows compile-only closure passes with the unchanged,
exact reviewed local candidate7 DLL; no original native-schema run is claimed from that build.
The complete Android compatibility build also passes with the two unchanged reviewed
candidate5 native slices. An initial invocation omitted their required directory and
failed packaging after C# compilation; the corrected build supplies both exact slices.
Both projects now refuse missing native inputs during `PrepareForBuild`, before compiling
their compatibility callers. These local checks do not execute schema or device acceptance.

Producer-only requests now bind the actual observed image/compiler to
`windows.producer.request.json` before fresh native compilation. Seventeen public-metadata
fixture cases preserve wrong-image/signature/compiler/SDK/candidate refusals; fixtures
are not actual hosted output acceptance. An older rolling image must stop before
repeating its already successful native work. The ordinary reviewed compiler and package
gates remain separate. Future producer artifacts also retain the exact fresh DLLs and
their required notices, so a later failed step does not erase completed native evidence.
These artifacts are diagnostic outputs, not consumer-admitted packages or release approval.
An approved compiler executable is insufficient to reuse an existing native package identity.
`Pack-Windows.ps1` refuses changed DLL or package-entry bytes under a pinned consumer version.
Keep baseline and serviced producers separate; never allow alternative bytes for one version.

## Hosted Windows drift observed on 2026-10-22 (D-478)

Native run39852707414 on commit8aeb8f02 qualifies the actual Microsoft-signed compiler
19.51.36260.0/SHA256b0a1818ebae6da7f18230a84e76ce839212584ac4c2ab55b97a0d5268085da57.
Installation18.11.12315.225 is listed in official windows-2025-vs2026 image20261021.278.1.
Two fresh outputs both have native SHA256
b02ca2545492b8584b2c15010ac24f6fc5a2b5e6e45a11c6c4ba825ccf277744.
Original schema/key/tamper/portable checks pass before the immutable consumer refuses those bytes:
candidate.8 remains exclusively45d430bcabce5daf3f8513fdc27ec25ff48590c064fe9ce55c7bbadd26ee6521.
The public evidence artifact12458666625 has ZIP SHA256
efabfe48fa8075b4f6404dcb993bfa9af4f421a2afabbfff3492e99db0c969af.
These observations establish host-output drift with the same reviewed compiler; they do not
identify an internal compiler, linker or SDK cause. Android native qualification already succeeds.

The existing native workflow supports producer-only branches named
`shahram/native-producer-<stable-source>-candidate.<number>`. That mode keeps actual compiler,
two-fresh-output, source, diagnostics and original-schema checks, exports an unpublished candidate
package, and skips unrelated Android/consumer workloads. It does not accept that package for Main.
For this drift, candidate.9 is prospective until the original producer result and exact archive
entries are inspected. Never infer qualification from branch creation, a local metadata fixture
or an elapsed wait; do not overwrite candidate.8 or weaken its guard to make the job pass.

Consumer adoption must preserve old identities, bind a new qualified host to its own immutable
version, and then pass ordinary main/PR package, production-assembly persistence and workload gates.
This engineering qualification does not accept the app, Android/iOS, private-key recovery or release.

## D-478 producer archive qualification

Producer-only run39857667608 on9823a734 succeeds and exports candidate.9. Original artifact12460073284
has SHA256634d81028eba5401ab90ca6f590f2316fb28cbf806a7d9680d7861e5e725768d; actual nupkg SHA256 is
bc5b553c0392c7afc806bf17564255a45a9ee175e11cac7f43fbad48818f1f72. Every one of its five entries
matches windows.hosted20261021.package.contents.json, including the original matching b02ca254 DLL.
Keep candidate.7/baseline and candidate.8/servicing unchanged. Select-HostedWindowsProducer.ps1
qualifies the actual signed host, resolves the exact variant and persists it only to the current
job environment before native/consumer work. Installation18.11.12315.225 with reviewed b0a1818e
compiler selects hosted20261021/candidate.9. Unknown or wrong host/compiler pairs refuse selection.
Ordinary main/PR consumers retain their full source-build, archive, persistence and workload gates;
the downloaded producer package is evidence, never a replacement source-built consumer feed.

## D-521 - Actual API24/16KiB storage and controller evidence

The immutable current Android native slices are reused, not rebuilt or repackaged. The independent
103AOT x86_64 compatibility APK qualifies actual original model/migrations/snapshots, controlled
candidate/selection process interruption, missing-key refusal and protected recovery on actual
API24/4096 and API35/16384. A late host poll is not an export barrier: use the shared guarded
AndroidExportObservation module to arm before launch and validate original KeyPrepared afterward.
Read-only checkpoint diagnosis and explicit retained-source adoption preserve failed observations
and avoid another financial seed. Both old late observations remain failed; successful source,
phone and financial cohorts are not repeated. The intentionally debuggable helper and private
fixtures remain outside Main; only public phase facts leave its own UID.
[Native evidence and cleanup](../../../src/Apps/Zanance/docs/quality/android-storage-runtime-compatibility.md).


### D-522 - Reuse the qualified package for profile runtime cohorts

Reuse D-521 signed441faf38 without rebuilding for nine previously unobserved original profile/
restore cohorts on each isolated API24/4096 and API35/16384 x86_64 runtime. Preserve each owned
source run across its cold phases, claim a fresh public receipt nonce before dispatch and prove
prior PID absence; never replay an accepted phase. Audit all36 records and installed public code
before uninstalling only new helpers and stopping owned emulators. Private fixtures stay in their
UID; retain existing signed code and public local evidence. No Main/phone/global SDK changes.
See [actual cohort and limits](../../../src/Apps/Zanance/docs/quality/android-profile-runtime-compatibility.md).

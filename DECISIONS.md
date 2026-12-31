# Engineering decisions

1. Use the supported Desktop theme API and Toolbox packaging. The generated Blend project is for authoring. Distribute only the reviewed package contents. The existing theme ID keeps upgrade discovery stable.
2. Treat scores as Playnite fields. Native controls honour Details visibility. The optional card shows separate critic and community values and provides a time browser. No conversion between personal, community and critic scores.
3. Keep data loading asynchronous and immutable within one process. Reject duplicate record keys and skip malformed rows with a notice. Keep edition aliases separate. Rebuild on restart until refresh can switch both files consistently.
4. Load thumbnails only for the latest selected local game. Cache frozen previews by path, timestamp and length. Do not retain source file handles. Bound image and cache sizes. Preserve originals, packaging and proportions.
5. Use isolated profiles for release validation. Introducing a diagnostic plugin changes the test environment. Always run the uninstrumented profile separately. Never change the installation or user security settings to make a test pass.
6. Use the installed Windows compiler and an SDK-only fixture for CI. Pin external inputs and compare the package digest before extraction. No personal datasets in CI. See THIRD-PARTY-NOTICES.md for upstream attribution.
